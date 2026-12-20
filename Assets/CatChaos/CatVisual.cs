using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace CatChaos
{
    // The skeleton lives in metres, with the origin between the paws.
    public sealed class CatVisual : MonoBehaviour
    {
        const string Ginger = "F99938", Cream = "FFF2D7", Stripe = "BD521E";
        const string Ink = "372231", Coral = "E53241", Gold = "FFD350";
        readonly Transform[] legs = new Transform[4], paws = new Transform[4];
        readonly Transform[] eyes = new Transform[2], ears = new Transform[2], lids = new Transform[2];
        readonly List<Mesh> owned = new List<Mesh>();
        Transform chest, head, bell, collar;
        float stride, pace, sleep, flight, clock;

        const int Sides = 10, Links = 24;
        readonly Vector3[] tailPoints = new Vector3[(Links + 1) * Sides];
        readonly Vector3[] tailNormals = new Vector3[(Links + 1) * Sides];
        Mesh tail;

        void Awake()
        {
            chest = Art.Node(transform, "Spine", Vector3.zero);
            head = Art.Node(chest, "Head", Vector3.zero);
            Coat(chest, false);
            Coat(head, true);
            Face();
            Ribbon();
            Feet();
            BuildTail();
            Pose(0, true, 0, 0, false, false);
        }

        void OnDestroy()
        {
            foreach (Mesh mesh in owned) if (mesh) Destroy(mesh);
        }

        Mesh Surface(Transform parent, string name, Vector3[] vertices, Vector3[] normals,
            List<int>[] faces, params string[] shades)
        {
            Mesh mesh = new Mesh { name = name, vertices = vertices, subMeshCount = faces.Length };
            owned.Add(mesh);
            for (int i = 0; i < faces.Length; i++) mesh.SetTriangles(faces[i], i);
            if (normals == null) mesh.RecalculateNormals();
            else mesh.normals = normals;
            var part = Art.Node(parent, name, Vector3.zero);
            part.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            Material[] materials = new Material[shades.Length];
            for (int i = 0; i < shades.Length; i++) materials[i] = Art.Mat(shades[i]);
            part.gameObject.AddComponent<MeshRenderer>().sharedMaterials = materials;
            return mesh;
        }

        static List<int>[] Panels(int count)
        {
            var lists = new List<int>[count];
            for (int i = 0; i < count; i++) lists[i] = new List<int>();
            return lists;
        }

        static void Quad(List<int> face, int a, int b, int c, int d)
        {
            face.Add(a); face.Add(b); face.Add(c);
            face.Add(a); face.Add(c); face.Add(d);
        }

        // Move the ring boundaries to draw tapered stripes and a white blaze
        // directly in the surface. No decals or intersecting shells.
        void Coat(Transform parent, bool face)
        {
            const int columns = 64, rows = 24;
            Vector3 radii = face ? new Vector3(.336f, .265f, .286f) : new Vector3(.258f, .253f, .461f);
            var positions = new Vector3[(rows + 1) * columns];
            var normals = new Vector3[positions.Length];
            var panels = Panels(3);
            for (int x = 0; x < columns; x++)
            {
                int k = x - columns / 2;
                float angle = k * PI / 32, abs = Abs(angle);
                float band = .117f * Clamp01(1.2f - .71f * abs) + .002f;
                float curve = .10f * (1 - Cos(2 * angle));
                float[] profile = {
                    -PI / 2, -1.32f, -1.08f, -.88f,
                    -.70f - band + curve, -.70f + curve, -.70f + band + curve,
                    -.39f + curve, -.22f + curve,
                    -.09f - band + curve, -.09f + curve, -.09f + band + curve,
                    .17f + curve, .32f + curve,
                    .465f - band + curve, .465f + curve, .465f + band + curve,
                    .70f + curve, .95f, 1.06f, 1.17f, 1.27f, 1.37f, 1.47f, PI / 2
                };
                for (int y = 0; y <= rows; y++)
                {
                    int id = y * columns + x, shade;
                    Vector3 n;
                    if (face)
                    {
                        int col = Abs(k);
                        int mark = col <= 3 ? 0 : col <= 16 ? 6 : col <= 28 ? 26 : 32;
                        float taper = SmoothStep(.042f, 1, Abs(y - 15) / 4f);
                        float theta = angle;
                        if (Abs(col - mark) <= 2)
                            theta = Sign(k) * Lerp(mark, col, taper) * PI / 32;
                        // Evaluate latitude at the adjusted longitude to keep triangles facing out.
                        float blaze = -.76f + .42f * Exp(-theta * theta) + .62f * Exp(-21 * theta * theta);
                        float stripeStart = .29f + .19f * Cos(theta) - .055f * Cos(5 * theta);
                        float lat = y < 9 ? Lerp(-PI / 2, blaze, y / 9f) :
                            y < 15 ? Lerp(blaze, stripeStart, (y - 9) / 6f) :
                            Lerp(stripeStart, PI / 2, (y - 15) / 9f);
                        n = new Vector3(Sin(theta) * Cos(lat), Sin(lat), Cos(theta) * Cos(lat));
                        bool tabby = Abs(Abs(k + .5f) - mark) < 2 && y >= 15 && y < 23;
                        shade = y < 9 ? 1 : tabby ? 2 : 0;
                    }
                    else
                    {
                        float lat = profile[y];
                        n = new Vector3(-Sin(angle) * Cos(lat), Cos(angle) * Cos(lat), Sin(lat));
                        bool tabby = (y == 4 || y == 5 || y == 9 || y == 10 || y == 14 || y == 15);
                        shade = Abs(k + .5f) >= 20 ? 1 : tabby && Abs(k + .5f) < 17 ? 2 : 0;
                    }
                    positions[id] = Vector3.Scale(radii, n) + (face ? Vector3.zero : Vector3.back * .067f);
                    normals[id] = new Vector3(n.x / radii.x, n.y / radii.y, n.z / radii.z).normalized;
                    int next = y * columns + (x + 1) % columns;
                    if (y < rows) Quad(panels[shade], id, next, next + columns, id + columns);
                }
            }
            Surface(parent, face ? "Blaze" : "Tabby", positions, normals, panels, Ginger, Cream, Stripe);
        }

        void Ear(int index, float side)
        {
            var ear = ears[index] = Art.Node(head, "Ear", new Vector3(side * .204f, .147f, -.019f));
            ear.localScale = new Vector3(side, 1, 1);
            Vector2[] edge = {
                new Vector2(-.139f, -.004f), new Vector2(.106f, -.086f),
                new Vector2(.122f, -.022f), new Vector2(.106f, .168f),
                new Vector2(.096f, .237f), new Vector2(.084f, .253f),
                new Vector2(.064f, .251f), new Vector2(-.111f, .066f)
            };
            int count = edge.Length;
            var positions = new Vector3[count * 4 + 2];
            var panels = Panels(3);
            var centre = new Vector3(.027f, .078f, 0);
            for (int i = 0; i < count; i++)
            {
                Vector3 p = edge[i];
                positions[i] = p + Vector3.back * .04f;
                positions[i + count] = p + Vector3.forward * .05f;
                positions[i + count * 2] = Vector3.Lerp(centre, p, .81f) + Vector3.forward * .072f;
                positions[i + count * 3] = Vector3.Lerp(centre, p, .66f) + Vector3.forward * .065f;
                int j = (i + 1) % count;
                for (int r = 0; r < 3; r++)
                    Quad(panels[r == 2 ? 1 : 0], i + r * count, j + r * count,
                        j + (r + 1) * count, i + (r + 1) * count);
                panels[0].Add(j); panels[0].Add(i); panels[0].Add(count * 4);
                panels[2].Add(i + 3 * count); panels[2].Add(j + 3 * count); panels[2].Add(count * 4 + 1);
            }
            positions[count * 4] = centre + Vector3.back * .102f;
            positions[count * 4 + 1] = centre + Vector3.forward * .041f;
            Surface(ear, "Shell", positions, null, panels, Ginger, Cream, "F58C83");
        }

        static Transform Stroke(Transform root, Vector3 start, Vector3 end, float width, string color)
        {
            var line = Art.Ball(root, "Detail", (start + end) * .5f,
                new Vector3(width, width, (end - start).magnitude * 1.09f), color);
            line.localRotation = Quaternion.LookRotation(end - start);
            return line;
        }

        void Face()
        {
            for (int i = 0; i < 2; i++)
            {
                float s = i == 0 ? -1 : 1;
                Ear(i, s);
                var eye = eyes[i] = Art.Node(head, "Eye", new Vector3(.142f * s, .011f, .26f));
                eye.localRotation = Quaternion.Euler(0, 21 * s, 0);
                Art.Ball(eye, "Iris", Vector3.zero, new Vector3(.094f, .125f, .039f), Ink);
                Art.Ball(eye, "Light", new Vector3(.012f, .026f, .018f), Vector3.one * .033f, "FFFFFF");
                Art.Ball(eye, "Glint", new Vector3(-.019f, -.018f, .016f), Vector3.one * .014f, "FFDB9D");
                var lid = lids[i] = Art.Node(head, "Sleeping", eye.localPosition);
                lid.localRotation = eye.localRotation;
                Stroke(lid, new Vector3(-.05f,.009f,.004f), new Vector3(0,-.01f,.011f), .014f, Ink);
                Stroke(lid, new Vector3(0,-.01f,.011f), new Vector3(.05f,.009f,.004f), .014f, Ink);
                lid.gameObject.SetActive(false);
                Art.Ball(head, "Muzzle", new Vector3(.056f * s, -.088f, .262f),
                    new Vector3(.149f, .116f, .094f), Cream);
                Art.Ball(head, "Blush", new Vector3(.197f * s, -.057f, .229f),
                    new Vector3(.081f, .034f, .021f), "F67B64").localRotation = eye.localRotation;
                for (int w = -1; w <= 1; w++)
                    Stroke(head, new Vector3(s * .123f, -.091f + w * .019f, .271f),
                        new Vector3(s * (.377f - .017f * Abs(w)), -.091f + .071f * w, .245f), .008f, "733B34");
                Stroke(head, new Vector3(0, -.092f, .303f), new Vector3(.043f * s, -.109f, .307f), .011f, Ink);
                Stroke(head, new Vector3(.043f * s, -.109f, .307f), new Vector3(.069f * s, -.099f, .308f), .011f, Ink);
            }
            Art.Ball(head, "Nose", new Vector3(0, -.058f, .31f), new Vector3(.072f, .042f, .039f), "A34242");
            Art.Ball(head, "Nose glint", new Vector3(.009f, -.05f, .33f), new Vector3(.024f,.009f,.004f), "FFCCC1");
        }

        void Ribbon()
        {
            collar = Art.Node(chest, "Collar", new Vector3(0, .145f, .175f));
            Art.Cylinder(collar, "Velvet", Vector3.zero, new Vector3(.49f, .082f, .557f), Coral);
            Art.Cylinder(collar, "Trim", Vector3.down * .031f, new Vector3(.492f, .013f, .559f), "AB2532");
            // A knot at the nape stays visible in the chase camera.
            for (int s = -1; s <= 1; s += 2)
                Art.Ball(collar, "Bow", new Vector3(s * .084f, -.012f, -.287f),
                    new Vector3(.164f, .108f, .079f), Coral).localRotation = Quaternion.Euler(0, 0, s * 17);
            Art.Ball(collar, "Knot", Vector3.back * .301f, Vector3.one * .094f, "FF6453");
            bell = Art.Node(collar, "Bell", new Vector3(0, -.034f, .279f));
            Art.Ball(bell, "Brass", new Vector3(0, -.05f, .018f), Vector3.one * .112f, Gold);
            Art.Ball(bell, "Slot", new Vector3(0, -.055f, .072f), Vector3.one * .026f, "804527");
        }

        void Feet()
        {
            for (int i = 0; i < 4; i++)
            {
                var leg = legs[i] = Art.Node(chest, i < 2 ? "Foreleg" : "Hindleg", Vector3.zero);
                Art.Ball(leg, "Upper", new Vector3(0, -.045f, 0),
                    i < 2 ? new Vector3(.157f, .34f, .164f) : new Vector3(.217f, .365f, .251f), Ginger);
                Art.Ball(leg, "Sock", new Vector3(0, -.214f, 0), new Vector3(.139f, .205f, .15f), Cream);
                paws[i] = Art.Ball(leg, "Paw", Vector3.zero, new Vector3(.17f, .143f, .202f), Cream);
                Art.Ball(leg, "Bean", new Vector3(0, -.366f, .04f), new Vector3(.083f, .018f, .074f), "FFAC9E");
            }
        }

        void BuildTail()
        {
            var faces = Panels(3);
            for (int i = 0; i < Links; i++)
            {
                int color = i >= 18 ? 1 : i == 4 || i == 5 || i == 10 || i == 11 || i == 16 || i == 17 ? 2 : 0;
                for (int j = 0; j < Sides; j++)
                {
                    int a = i * Sides + j, b = i * Sides + (j + 1) % Sides;
                    Quad(faces[color], a, b, b + Sides, a + Sides);
                }
            }
            tail = Surface(chest, "Ringed tail", tailPoints, tailNormals, faces, Ginger, Cream, Stripe);
            tail.MarkDynamic();
        }

        // Parallel-transport the cross section along the changing spine of the tail.
        void Curl(float time)
        {
            Vector3 center = new Vector3(0, .034f, -.421f);
            Vector3 right = Vector3.right;
            for (int i = 0; i <= Links; i++)
            {
                float t = Min(i, 21) / 21f;
                float bend = .07f + 1.36f * Sin(PI * t * .87f) - 1.26f * Pow(t, 6);
                bend -= .72f * pace + .39f * flight;
                float swing = .47f * Sin(time * 2.75f - 1.7f * t) + .29f * pace * Sin(stride);
                float yaw = .11f + 1.35f * t + swing;
                var forward = new Vector3(-Sin(yaw) * Cos(bend), Sin(bend), -Cos(yaw) * Cos(bend));
                var curled = new Vector3(-Cos(t * 2.5f), -.18f, Sin(t * 2.5f));
                forward = Vector3.Lerp(forward, curled, sleep).normalized;
                if (i > 0) center += forward * (i <= 21 ? .039f : .021f);
                right = Vector3.ProjectOnPlane(right, forward).normalized;
                Vector3 up = Vector3.Cross(forward, right);
                float cap = Max(0, i - 21) / 3f;
                for (int j = 0; j < Sides; j++)
                {
                    float a = 2 * PI * j / Sides;
                    int n = i * Sides + j;
                    var normal = right * Cos(a) + up * Sin(a);
                    tailPoints[n] = center + normal * ((.057f + .01f * t) * Sqrt(1 - cap * cap));
                    tailNormals[n] = Vector3.Lerp(normal, forward, cap).normalized;
                }
            }
            tail.vertices = tailPoints;
            tail.normals = tailNormals;
            tail.RecalculateBounds();
        }

        public void Pose(float speed01, bool grounded, float verticalVelocity, float swipe01, bool asleep, bool powered)
        {
            float dt = Time.deltaTime;
            clock += dt;
            pace = MoveTowards(pace, asleep ? 0 : Clamp01(speed01), 7 * dt);
            sleep = MoveTowards(sleep, asleep ? 1 : 0, 3 * dt);
            flight = MoveTowards(flight, !grounded && !asleep ? 1 : 0, 12 * dt);
            stride = Repeat(stride + dt * (10 + 11 * pace), PI * 2);
            float run = pace * (1 - flight);
            float strike = Sin(PI * Clamp01(swipe01));
            float sweep = strike * Cos(PI * swipe01);
            float hop = .024f * run * (1 - Cos(2 * stride));
            float breath = .008f * Sin(clock * 3.7f);
            float bob = hop + breath - .145f * sleep + .038f * strike;
            chest.localPosition = Vector3.up * (.414f + bob);
            chest.localRotation = Quaternion.Euler(-2 * run - flight * Clamp(verticalVelocity * 2, -18, 17),
                3 * run * Sin(stride) - 31 * sweep, 2 * run * Cos(stride) + 7 * strike);
            head.localPosition = new Vector3(0, .28f - .157f * sleep, .31f + .08f * sleep);
            head.localRotation = Quaternion.Euler(-5 + 3 * run * Sin(2 * stride) + 4 * sleep,
                (1 - pace) * 9 * Sin(clock * 1.2f) + 24 * sweep + 25 * sleep,
                -5 * strike + 3 * Sin(clock * 1.85f) - 10 * sleep);
            collar.localRotation = Quaternion.Euler(46 + 20 * sleep, 0, 0);
            bell.localRotation = Quaternion.Euler(11 * run * Sin(2 * stride), 0, 22 * run * Sin(stride));
            bell.localScale = Vector3.one * (powered ? 1.4f : 1);
            float blink = Clamp01(Abs(Repeat(clock + 1, 3.9f) - 2) * 13);
            for (int i = 0; i < 2; i++)
            {
                float twitch = Pow(Max(0, Cos(clock * 3 + .6f * i)), 36) * 12;
                ears[i].localRotation = Quaternion.Euler(4 - 19 * run - 8 * flight, 0,
                    (i == 0 ? 1 : -1) * (4 + twitch + 26 * sleep - (powered ? 5 : 0)));
                eyes[i].localScale = new Vector3(1, Lerp(.075f, 1, blink * (1 - sleep)), 1);
                bool closed = sleep > .72f;
                if (lids[i].gameObject.activeSelf != closed)
                {
                    lids[i].gameObject.SetActive(closed);
                    eyes[i].gameObject.SetActive(!closed);
                }
            }
            for (int i = 0; i < 4; i++)
            {
                bool front = i < 2;
                float phase = stride + (i == 0 || i == 3 ? PI : 0) + (front ? 0 : .37f);
                float swing = 36 * run * Sin(phase) + (front ? -47 : 39) * flight;
                swing = Lerp(swing, front ? -57 : -53, sleep);
                if (i == 1) swing = Lerp(swing, -116, strike);
                float lift = .057f * run * Max(0, Cos(phase));
                var leg = legs[i];
                leg.localPosition = new Vector3((i % 2 == 0 ? -1 : 1) * (front ? .137f : .151f),
                    -.041f + lift - breath - hop * .65f, front ? .221f : -.309f);
                leg.localRotation = Quaternion.Euler(swing, i == 1 ? -59 * sweep : 0, i == 1 ? 16 * strike : 0);
                paws[i].localPosition = new Vector3(0, -.3f, .028f);
            }
            Curl(clock);
        }
    }
}
