using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace CatChaos
{
    // All dimensions are full extents. Collision stays separate from the visual meshes.
    public static class Art
    {
        static readonly Dictionary<string, Material> palette = new();
        static readonly Dictionary<Vector3, Mesh> boxes = new();
        static Mesh ball, cylinder;
        static Material baseMaterial;

        public static Transform Node(Transform parent, string name, Vector3 localPosition)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.localPosition = localPosition;
            return t;
        }

        public static Material Mat(string hex)
        {
            if (palette.TryGetValue(hex, out var m) && m) return m;
            if (!baseMaterial) baseMaterial = Resources.Load<Material>("CatClay");
            ColorUtility.TryParseHtmlString("#" + hex, out Color color);
            m = new Material(baseMaterial) { name = "Clay " + hex, color = color };
            m.SetFloat("_Smoothness", .21f);
            palette[hex] = m;
            return m;
        }

        public static BoxCollider Solid(Transform parent, Vector3 localCenter, Vector3 fullSize)
        {
            var col = parent.gameObject.AddComponent<BoxCollider>();
            col.center = localCenter;
            col.size = fullSize;
            return col;
        }

        static Transform Shape(Transform parent, string name, Vector3 pos, Vector3 size, string color, Mesh mesh)
        {
            var t = Node(parent, name, pos);
            t.localScale = size;
            t.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Mat(color);
            return t;
        }

        public static Transform Box(Transform parent, string name, Vector3 pos, Vector3 size, string hex)
            => Shape(parent, name, pos, size, hex, Bevel(Vector3.zero));

        public static Transform Round(Transform parent, string name, Vector3 pos, Vector3 size,
            string hex, float radius = .06f)
        {
            float r = Mathf.Min(radius, Mathf.Min(size.x, size.y, size.z) * .495f);
            return Shape(parent, name, pos, size, hex, Bevel(r <= 0 ? Vector3.zero :
                new Vector3(r / size.x, r / size.y, r / size.z)));
        }

        public static Transform Ball(Transform parent, string name, Vector3 pos, Vector3 size, string hex)
        {
            if (!ball) ball = Revolve(true);
            return Shape(parent, name, pos, size, hex, ball);
        }

        public static Transform Cylinder(Transform parent, string name, Vector3 pos, Vector3 size, string hex)
        {
            if (!cylinder) cylinder = Revolve(false);
            return Shape(parent, name, pos, size, hex, cylinder);
        }

        static Mesh Revolve(bool sphere)
        {
            int sides = sphere ? 20 : 32, rows = sphere ? 12 : 5;
            var v = new List<Vector3>();
            var n = new List<Vector3>();
            var indices = new List<int>();
            for (int j = 0; j <= rows; j++)
            {
                float angle = Mathf.PI * (j / (float)rows - .5f);
                for (int i = 0; i < sides; i++)
                {
                    float theta = 2 * Mathf.PI * i / sides;
                    Vector3 radial = new Vector3(Mathf.Cos(theta), 0, Mathf.Sin(theta));
                    Vector3 up = j < 3 ? Vector3.down : Vector3.up;
                    Vector3 dir = radial * Mathf.Cos(angle) + Vector3.up * Mathf.Sin(angle);
                    v.Add(.5f * (sphere ? dir : (j == 0 || j == 5 ? up : up + radial)));
                    n.Add(sphere ? dir : j == 2 || j == 3 ? radial : up);
                    if (j == rows || (!sphere && (j == 1 || j == 3))) continue;
                    int a = j * sides + i, b = j * sides + (i + 1) % sides;
                    indices.AddRange(new[] { a, a + sides, b, b, a + sides, b + sides });
                }
            }
            return MeshOf(sphere ? "Pearl" : "Drum", v, n, indices);
        }

        // Sample a rounded cuboid by projecting each border patch onto a fillet.
        static Mesh Bevel(Vector3 r)
        {
            if (boxes.TryGetValue(r, out var mesh) && mesh) return mesh;
            var v = new List<Vector3>();
            var n = new List<Vector3>();
            var triangles = new List<int>();
            bool square = r == Vector3.zero;
            int count = square ? 2 : 6;
            float Coord(int i, float radius) => square ? i - .5f :
                (i < 3 ? -.5f + radius * i * .5f : .5f - radius * (5 - i) * .5f);
            for (int f = 0; f < 6; f++)
            {
                int axis = f % 3, x = (axis + 1) % 3, y = (axis + 2) % 3;
                Vector3 face = Vector3.zero;
                face[axis] = f < 3 ? 1 : -1;
                for (int j = 0; j < count; j++)
                for (int i = 0; i < count; i++)
                {
                    Vector3 p = .5f * face;
                    p[x] = Coord(i, r[x]) * face[axis];
                    p[y] = Coord(j, r[y]);
                    Vector3 normal = face;
                    if (!square)
                    {
                        Vector3 max = Vector3.one * .5f - r;
                        Vector3 core = Vector3.Min(max, Vector3.Max(-max, p));
                        Vector3 delta = p - core;
                        Vector3 unit = new Vector3(delta.x / r.x, delta.y / r.y, delta.z / r.z).normalized;
                        p = core + Vector3.Scale(unit, r);
                        normal = new Vector3(unit.x / r.x, unit.y / r.y, unit.z / r.z).normalized;
                    }
                    int a = v.Count;
                    v.Add(p);
                    n.Add(normal);
                    if (i + 1 < count && j + 1 < count)
                        triangles.AddRange(new[] { a, a+1, a+count, a+count, a+1, a+count+1 });
                }
            }
            return boxes[r] = MeshOf("Soft box", v, n, triangles);
        }

        static Mesh MeshOf(string name, List<Vector3> vertices, List<Vector3> normals, List<int> triangles)
        {
            var mesh = new Mesh { name = name };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetTriangles(triangles, 0);
            return mesh;
        }

        // Batch only the apartment. The cat joints and individual props move independently.
        public static void BatchRoom(Transform room)
        {
            var batches = new Dictionary<(Material, ShadowCastingMode), List<CombineInstance>>();
            foreach (var rend in room.GetComponentsInChildren<MeshRenderer>())
            {
                if (!rend.enabled || rend.sharedMaterials.Length != 1) continue;
                var filter = rend.GetComponent<MeshFilter>();
                var key = (rend.sharedMaterial, rend.shadowCastingMode);
                if (!batches.TryGetValue(key, out var batch)) batches[key] = batch = new();
                batch.Add(new CombineInstance { mesh = filter.sharedMesh,
                    transform = room.worldToLocalMatrix * rend.transform.localToWorldMatrix });
                rend.enabled = false;
            }
            foreach (var pair in batches)
            {
                var mesh = new Mesh { name = "Interior", indexFormat = IndexFormat.UInt32 };
                mesh.CombineMeshes(pair.Value.ToArray(), true, true, false);
                var t = Node(room, pair.Key.Item1.name, Vector3.zero);
                t.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = t.gameObject.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = pair.Key.Item1;
                renderer.shadowCastingMode = pair.Key.Item2;
            }
        }
    }
}
