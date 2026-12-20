using System;
using UnityEngine;

namespace CatChaos
{
    /// <summary>The owner hears a crash, investigates the room and returns through the door.</summary>
    public sealed class OwnerAI : MonoBehaviour
    {
        enum Mode { Away, Warning, Inspect, Look, Chase, Leave }
        static readonly Vector3 Door = new(1.5f, 0, -5.54f);
        static readonly Vector3[] Rounds =
        {
            new(1.6f,0,-.8f), new(-3.35f,0,1.9f), new(2.45f,0,3.6f), new(-2.65f,0,-2.8f)
        };
        const float Range = 4.9f, HalfAngle = 50, Tall = 1f;
        readonly FloorMap floor = new();
        readonly RaycastHit[] hits = new RaycastHit[32];
        Mode mode;
        OwnerVisual model;
        Vector3 sound, target, lastSeen;
        float nextRound, timer, visit, timeSinceNoise, cooldown, lost, repath, scanYaw, elapsed;
        int roundIndex;

        public event Action Caught;
        public float Alert { get; private set; }
        public float Suspicion { get; private set; }
        public bool Present => mode is Mode.Inspect or Mode.Look or Mode.Chase or Mode.Leave;
        public bool Warning => mode == Mode.Warning;
        public bool AtDoor => (Warning && timer < .82f) ||
            (Present && (transform.position-Door).sqrMagnitude < 1.44f);
        public bool Chasing => mode == Mode.Chase;
        public string Status => mode switch
        {
            Mode.Warning => "主人要来了",
            Mode.Inspect when Suspicion > 0 => "主人起疑",
            Mode.Look when Suspicion > 0 => "主人起疑",
            Mode.Inspect => "循声调查",
            Mode.Look => "四处查看",
            Mode.Chase => "快躲起来",
            Mode.Leave => "主人离开了",
            _ => "噪音"
        };

        public void Setup()
        {
            Physics.SyncTransforms();
            floor.Bake();
            model = new OwnerVisual(transform, HalfAngle, Range);
            ResetVisit();
        }

        public void ResetVisit()
        {
            mode = Mode.Away;
            model.Show(false);
            transform.SetPositionAndRotation(Door, Quaternion.identity);
            Suspicion = Alert = timer = visit = timeSinceNoise = cooldown = elapsed = 0;
            roundIndex = 0;
            nextRound = 35;
            sound = Rounds[0];
        }

        void Announce()
        {
            mode = Mode.Warning;
            timer = 2;
            Alert = 1;
        }

        public void Noise(Vector3 source, float strength)
        {
            if (mode == Mode.Leave || cooldown > 0) return;
            sound = source;
            sound.y = 0;
            timeSinceNoise = 0;
            if (mode == Mode.Away)
            {
                Alert = Mathf.Clamp01(Alert + strength);
                if (Alert >= 1) Announce();
            }
            else if (mode is Mode.Inspect or Mode.Look)
            {
                // One chain of impacts should change the destination, not extend the visit forever.
                Seek(sound);
            }
        }

        void Seek(Vector3 point)
        {
            mode = Mode.Inspect;
            target = point;
            floor.Route(transform.position, target);
        }

        void Observe()
        {
            mode = Mode.Look;
            timer = 2.85f;
            var toTarget = target - transform.position;
            scanYaw = toTarget.sqrMagnitude > .04f
                ? Quaternion.LookRotation(toTarget).eulerAngles.y
                : transform.eulerAngles.y;
        }

        void Leave()
        {
            mode = Mode.Leave;
            Alert = Suspicion = 0;
            floor.Route(transform.position, Door);
        }

        bool CanSee(Vector3 feet, bool hidden)
        {
            if (hidden || feet.y >= Tall) return false;
            Vector3 offset = feet - transform.position;
            offset.y = 0;
            if (offset.sqrMagnitude > (Chasing ? 36 : Range * Range)) return false;
            if (!Chasing && offset.sqrMagnitude > .45f &&
                Vector3.Dot(transform.forward, offset.normalized) < Mathf.Cos(HalfAngle * Mathf.Deg2Rad))
                return false;
            // Cast to the cat's body, skipping rolling toys and the player capsule itself.
            Vector3 eye = transform.position + Vector3.up * 1.77f;
            var ray = feet + Vector3.up * .46f - eye;
            int count = Physics.RaycastNonAlloc(eye, ray.normalized, hits, ray.magnitude,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
                if (!hits[i].rigidbody && !(hits[i].collider is CharacterController)) return false;
            return true;
        }

        public void Tick(Vector3 catFeet, bool hidden, float dt)
        {
            if (dt <= 0) return;
            elapsed += dt;
            timeSinceNoise += dt;
            timer -= dt;
            if (mode == Mode.Away)
            {
                cooldown -= dt;
                nextRound -= dt;
                if (timeSinceNoise > 2) Alert = Mathf.Max(0, Alert - dt * .038f);
                if (nextRound <= 0)
                {
                    if (timeSinceNoise > 7) sound = Rounds[roundIndex++ % Rounds.Length];
                    Announce();
                }
                return;
            }

            if (Warning)
            {
                if (timer > 0) return;
                transform.SetPositionAndRotation(Door, Quaternion.identity);
                visit = Alert = 0;
                model.Show(true);
                Seek(sound);
            }

            visit += dt;
            bool visible = mode != Mode.Leave && visit > .55f && CanSee(catFeet, hidden);
            if (mode != Mode.Leave)
            {
                if (!Chasing)
                {
                    Suspicion = Mathf.MoveTowards(Suspicion, visible ? 1 : 0, dt * (visible ? .78f : 1.08f));
                    if (Suspicion >= 1)
                    {
                        mode = Mode.Chase;
                        lost = repath = 0;
                    }
                }

                if (Chasing)
                {
                    repath -= dt;
                    if (visible)
                    {
                        lost = 0;
                        lastSeen = new Vector3(catFeet.x, 0, catFeet.z);
                        if (repath <= 0)
                        {
                            floor.Route(transform.position, lastSeen);
                            repath = .13f;
                        }
                        if ((lastSeen - transform.position).sqrMagnitude < .86f * .86f)
                        {
                            Leave();
                            Caught?.Invoke();
                            return;
                        }
                    }
                    else if ((lost += dt) > 1.65f)
                    {
                        Suspicion = 0;
                        target = lastSeen;
                        Observe();
                    }
                }
                if (visit >= (Chasing ? 19 : 15)) Leave();
            }

            Vector3 before = transform.position;
            Vector3 towardCat = new(catFeet.x - before.x, 0, catFeet.z - before.z);
            // Stop short of the cat while recognising it instead of walking through it.
            if (visible && mode != Mode.Leave && !Chasing &&
                (towardCat.sqrMagnitude < .88f || mode == Mode.Look))
            {
                if (towardCat.sqrMagnitude > .001f)
                    transform.rotation = Quaternion.RotateTowards(transform.rotation,
                        Quaternion.LookRotation(towardCat), 165 * dt);
            }
            else if (mode == Mode.Look)
            {
                float angle = scanYaw + Mathf.Sin((2.85f - timer) * 2.2f) * 78;
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.Euler(0,angle,0), 160 * dt);
                if (timer <= 0) Seek(Rounds[roundIndex++ % Rounds.Length]);
            }
            else
            {
                float speed = Chasing ? 3.82f : mode == Mode.Leave ? 2.64f : 2.16f;
                Vector3 next = floor.Step(before, speed * dt);
                Vector3 facing = next - before;
                if (facing.sqrMagnitude < .000001f && Chasing) facing = lastSeen - before;
                if (facing.sqrMagnitude > .000001f)
                    transform.rotation = Quaternion.RotateTowards(transform.rotation,
                        Quaternion.LookRotation(facing), (Chasing ? 590 : 345) * dt);
                transform.position = next;
                if (floor.Arrived)
                {
                    if (mode == Mode.Leave)
                    {
                        transform.position = Door;
                        model.Show(false);
                        nextRound = 35;
                        cooldown = 5;
                        mode = Mode.Away;
                        return;
                    }
                    if (!Chasing) Observe();
                }
            }

            model.Pose(elapsed, (transform.position - before).magnitude / dt, mode == Mode.Look, Chasing,
                mode != Mode.Leave, Suspicion, dt);
        }

        // The apartment is a small static layout. Rasterise the furniture footprint once and
        // flood from the owner's current cell to the nearest reachable side of an object.
        sealed class FloorMap
        {
            const int Width = 53, Depth = 47, Cells = Width * Depth;
            const float Cell = .25f, Margin = .36f;
            readonly bool[] walls = new bool[Cells];
            readonly int[] from = new int[Cells], queue = new int[Cells], route = new int[Cells];
            int length;
            public bool Arrived => length == 0;
            static Vector3 Point(int index) =>
                new((index % Width - Width/2)*Cell, 0, (index / Width - Depth/2)*Cell);

            public void Bake()
            {
                // Expand each obstacle by the walker's radius. Ignore movable props.
                foreach (Collider c in Physics.OverlapBox(Vector3.up, new Vector3(7, .96f, 6.2f),
                    Quaternion.identity, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                {
                    if (c.attachedRigidbody || c is CharacterController) continue;
                    Bounds area = c.bounds;
                    if (area.min.y > 2.06f || area.max.y <= .04f) continue;
                    area.Expand(new Vector3(Margin * 2, 0, Margin * 2));
                    for (int i=0; i<Cells; i++)
                    {
                        var p = Point(i);
                        p.y = area.center.y;
                        if (area.Contains(p)) walls[i] = true;
                    }
                }
                // A soft bed has no collider but people should walk around it.
                for (int i=0; i<Cells; i++)
                    if ((Point(i) - new Vector3(-4,0,-3.7f)).sqrMagnitude < 1.4f * 1.4f) walls[i] = true;
            }

            public void Route(Vector3 position, Vector3 goal)
            {
                int start = 0;
                float nearest = float.MaxValue;
                for (int i=0; i<Cells; i++)
                {
                    from[i] = -1;
                    if (walls[i]) continue;
                    float d = (Point(i) - position).sqrMagnitude;
                    if (d < nearest) { start = i; nearest = d; }
                }

                int head = 0, tail = 1, best = start;
                from[start] = start;
                queue[0] = start;
                nearest = float.MaxValue;
                while (head < tail)
                {
                    int cell = queue[head++];
                    float d = (Point(cell)-goal).sqrMagnitude;
                    if (d < nearest)
                    {
                        best = cell;
                        nearest = d;
                        if (d < Cell*Cell*.25f) break;
                    }
                    for (int z=-1; z<=1; z++)
                    for (int x=-1; x<=1; x++)
                    {
                        int nx = cell%Width+x, nz = cell/Width+z;
                        if (nx < 0 || nx >= Width || nz < 0 || nz >= Depth) continue;
                        int n = nz * Width + nx;
                        if (walls[n] || from[n] >= 0) continue;
                        if (x!=0 && z!=0 && (walls[cell+x] || walls[cell+z*Width])) continue;
                        queue[tail++] = n;
                        from[n] = cell;
                    }
                }
                length = 0;
                // Skip unobstructed intermediate waypoints, otherwise 8-way paths zigzag.
                while (best != start)
                {
                    route[length++] = best;
                    int previous = from[best];
                    while (previous != start && Clear(best, from[previous])) previous = from[previous];
                    best = previous;
                }
            }

            bool Clear(int a, int b)
            {
                int x0 = a%Width, z0 = a/Width, dx = b%Width - x0, dz = b/Width - z0;
                int steps = 2 * Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dz));
                int prev = a;
                for (int i=1; i<=steps; i++)
                {
                    int x = Mathf.RoundToInt(x0 + dx * (float)i/steps);
                    int z = Mathf.RoundToInt(z0 + dz * (float)i/steps);
                    if (walls[z*Width+x] || walls[prev/Width*Width+x] || walls[z*Width+prev%Width]) return false;
                    prev = z*Width+x;
                }
                return true;
            }

            public Vector3 Step(Vector3 position, float distance)
            {
                while (length > 0)
                {
                    Vector3 point = Point(route[length-1]);
                    float d = (point-position).magnitude;
                    if (d > distance) return Vector3.MoveTowards(position,point,distance);
                    distance -= d;
                    position = point;
                    length--;
                }
                return position;
            }
        }
    }
}
