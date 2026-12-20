using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CatChaos
{
    // Keep the room's colliders in place while opening the walls facing the camera.
    public sealed class OrbitRig
    {
        readonly Camera view;
        readonly Cutaway front, back, left, right, door;
        readonly Transform hinge;
        float swing;
        readonly List<Cutaway> obstacles = new();
        readonly HashSet<Collider> cutawayColliders = new();
        readonly RaycastHit[] hits = new RaycastHit[24];
        float yaw, pitch, radius, desiredPitch, desiredRadius, lift;
        Vector3 follow;
        public Quaternion Heading => Quaternion.Euler(0,yaw,0);

        sealed class Cutaway
        {
            public readonly Bounds Area;
            readonly Renderer[] shapes;
            bool hidden;

            public readonly int wall;

            public Cutaway(Transform root, bool batch = true, int wall = -1)
            {
                this.wall = wall;
                if (batch) Art.BatchRoom(root);
                var list = new List<Renderer>();
                Bounds area = new();
                foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
                {
                    if (batch && !renderer.enabled) continue;
                    if (list.Count == 0) area = renderer.bounds;
                    else area.Encapsulate(renderer.bounds);
                    list.Add(renderer);
                }
                // Animated water and debris can have stale bounds when inactive.
                // Only the solid footprint may obscure the cat.
                if (!batch)
                {
                    var volumes = root.GetComponents<BoxCollider>();
                    area = volumes[0].bounds;
                    for (int i=1;i<volumes.Length;i++) area.Encapsulate(volumes[i].bounds);
                }
                Area = area;
                shapes = list.ToArray();
            }

            public void Hide(bool value)
            {
                if (value == hidden) return;
                hidden = value;
                foreach (var r in shapes) if (r) r.forceRenderingOff = hidden;
            }
        }

        public OrbitRig(Camera camera, Transform room, Mischief extras)
        {
            Physics.SyncTransforms();
            view = camera;
            void Obstacle(Transform t, int wall = -1)
            {
                obstacles.Add(new Cutaway(t,wall<0,wall));
                foreach (var c in t.GetComponentsInChildren<Collider>()) cutawayColliders.Add(c);
            }
            hinge = room.Find("Door hinge");
            door = new Cutaway(hinge);
            front = new Cutaway(room.Find("WallFront"));
            back = new Cutaway(room.Find("WallBack"));
            left = new Cutaway(room.Find("WallLeft"));
            right = new Cutaway(room.Find("WallRight"));
            foreach (Transform group in room.Find("Sunroom"))
            {
                switch (group.name)
                {
                    case "Paradise palm":
                    case "Reading lamp":
                    case "Wishbone chair":
                    case "Retro icebox": Obstacle(group); break;
                    default: Art.BatchRoom(group); break;
                }
            }
            Obstacle(extras.Television,0);
            Obstacle(extras.Aquarium,1);
        }

        public void Reset(Vector3 origin)
        {
            follow = origin;
            yaw = lift = swing = 0;
            hinge.localRotation = Quaternion.identity;
            pitch = desiredPitch = 33;
            radius = desiredRadius = 6.18f;
        }

        public void Controls(Keyboard k, Mouse mouse, float dt)
        {
            if (mouse != null)
            {
                if (mouse.rightButton.isPressed)
                {
                    Vector2 move = Vector2.ClampMagnitude(mouse.delta.ReadValue(), 230);
                    yaw += move.x * .235f;
                    desiredPitch -= move.y * .18f;
                }
                float wheel = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(wheel) > .01f)
                    desiredRadius -= Mathf.Clamp(wheel * .025f,-.65f,.65f);
            }
            if (k != null)
            {
                if (k.qKey.isPressed) yaw -= dt * 116;
                if (k.fKey.isPressed) yaw += dt * 116;
                if (k.cKey.wasPressedThisFrame)
                {
                    yaw = 0;
                    desiredPitch = 33;
                    desiredRadius = 6.18f;
                }
            }
            yaw = Mathf.Repeat(yaw,360);
            desiredPitch = Mathf.Clamp(desiredPitch,15,67);
            desiredRadius = Mathf.Clamp(desiredRadius,3.65f,8.7f);
        }

        // Read the position above the cat and detect a low table between it and the lens.
        // Walls and the tall objects handled by Cutaway should not jolt the camera.
        float Obstruction(Vector3 eye, Vector3 ray)
        {
            float extra = 0;
            int count = Physics.SphereCastNonAlloc(eye, .13f, ray.normalized, hits, ray.magnitude,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (int i=0; i<count; i++)
            {
                var h = hits[i];
                if (h.collider is CharacterController || h.distance < .01f ||
                    cutawayColliders.Contains(h.collider)) continue;
                var b = h.collider.bounds;
                if (b.size.y > 2.4f || b.min.y > eye.y + 1.15f || b.max.y < eye.y) continue;
                float angle = Mathf.Atan2(b.max.y - eye.y + .22f, Mathf.Max(.25f,h.distance)) * Mathf.Rad2Deg;
                extra = Mathf.Max(extra,angle + 10 - pitch);
            }
            return Mathf.Min(32,extra);
        }

        public void Follow(Vector3 feet, float dt, bool powered, float shake, float age)
        {
            float easing = 1 - Mathf.Exp(-13 * dt);
            follow = Vector3.Lerp(follow, feet, easing);
            pitch = Mathf.Lerp(pitch,desiredPitch,easing);
            radius = Mathf.Lerp(radius,desiredRadius,easing);
            Vector3 eye = feet + Vector3.up * .68f;
            Vector3 pivot = follow + Vector3.up * (.61f - .17f * follow.y);
            float r = radius * Mathf.Clamp(1.26f / view.aspect,1,1.35f);
            Vector3 offset = Heading * Quaternion.Euler(pitch,0,0) * Vector3.back * r;
            float raise = Obstruction(eye,offset);
            lift = Mathf.Lerp(lift,raise,1 - Mathf.Exp(-(raise > lift ? 12 : 5)*dt));
            float angle = Mathf.Min(72,pitch+lift);
            Vector3 destination = pivot + Heading * Quaternion.Euler(angle,0,0) * Vector3.back * r;
            Vector3 aim = pivot + Heading * Vector3.forward * (r * Mathf.Lerp(.2f,.078f,angle/72));
            var lens = view.transform;
            float blend = age < .46f ? 1 - Mathf.Exp(-12*dt) : 1;
            lens.position = Vector3.Lerp(lens.position, destination, blend) + Random.insideUnitSphere * shake;
            lens.rotation = Quaternion.Slerp(lens.rotation, Quaternion.LookRotation(aim-lens.position), blend);
            view.fieldOfView = Mathf.Lerp(view.fieldOfView, powered ? 55 : 50,easing);
        }

        public void Reveal(Vector3 feet, bool portrait, bool doorOpen = false)
        {
            swing = Mathf.MoveTowards(swing,doorOpen ? 1 : 0,Time.deltaTime*2.25f);
            hinge.localRotation = Quaternion.Euler(0,Mathf.SmoothStep(0,91,swing),0);
            Vector3 p = view.transform.position;
            bool hideFront = p.z < -5.58f || portrait;
            front.Hide(hideFront);
            door.Hide(hideFront);
            back.Hide(p.z > 5.44f);
            left.Hide(p.x < -6.37f);
            right.Hide(p.x > 6.37f);
            Vector3 target = feet + Vector3.up * .61f;
            var line = new Ray(p, target - p);
            float length = Vector3.Distance(target,p);
            foreach (var obstacle in obstacles)
            {
                var bounds = obstacle.Area;
                bool cutsThrough = bounds.IntersectRay(line, out float t) && t < length - .09f;
                bool behind = (obstacle.wall == 0 && p.z < -5.51f) ||
                              (obstacle.wall == 1 && p.x > 6.29f);
                obstacle.Hide(behind || cutsThrough || bounds.Contains(p));
            }
        }
    }
}
