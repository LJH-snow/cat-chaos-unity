using UnityEngine;
using UnityEngine.Rendering;

namespace CatChaos
{
    public sealed class CatEffects
    {
        // A fixed pool keeps chain reactions from allocating a burst of GameObjects.
        sealed class Particle
        {
            public Transform art;
            public Vector3 velocity, size;
            public float life, duration;
        }
        readonly Particle[] pool = new Particle[108];
        readonly Transform[] slashes = new Transform[3];
        readonly Transform[] sparks = new Transform[6];
        readonly Transform sweep;
        float sweepTime;
        int cursor;

        public CatEffects(Transform world)
        {
            var t = Art.Node(world, "Particles", Vector3.zero);
            for (int i = 0; i < pool.Length; i++)
            {
                var shard = Art.Box(t,"Chip",Vector3.zero,Vector3.one,"FFF2C9");
                shard.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
                pool[i] = new Particle { art = shard };
            }
            sweep = Art.Node(t, "Swipe", Vector3.zero);
            for (int i = 0; i < 3; i++)
                slashes[i] = Art.Round(sweep,"Claw",Vector3.zero,new Vector3(.58f,.031f,.044f),"FFFBE6");
            for (int i = 0; i < sparks.Length; i++)
                sparks[i] = Art.Box(t,"Spark",Vector3.zero,Vector3.one,"FFD14C");
            Clear();
        }

        public void Clear()
        {
            foreach (var p in pool)
            {
                p.life = 0;
                p.art.gameObject.SetActive(false);
            }
            foreach (var s in sparks) s.gameObject.SetActive(false);
            sweep.gameObject.SetActive(false);
            sweepTime = 0;
        }

        void Throw(Vector3 origin, Vector3 velocity, Vector3 size, string color, float duration)
        {
            var p = pool[cursor++ % pool.Length];
            p.art.position = origin;
            p.art.rotation = Random.rotation;
            p.art.GetComponent<Renderer>().sharedMaterial = Art.Mat(color);
            p.art.localScale = p.size = size;
            p.art.gameObject.SetActive(true);
            p.velocity = velocity;
            p.life = p.duration = duration;
        }

        public void Dust(Vector3 origin)
        {
            for (int i = 0; i < 7; i++)
            {
                Vector3 dir = Quaternion.Euler(0, 51 * i, 0) * Vector3.forward;
                Throw(origin + dir * .27f, dir * 1.75f + Vector3.up * 1.45f,
                    new(.074f,.075f,.07f), "FFE4B7", .22f);
            }
        }

        public void Burst(Vector3 origin, bool power)
        {
            for (int i = 0; i < (power ? 25 : 12); i++)
            {
                var velocity = Random.insideUnitSphere * (power ? 4f : 2.8f) + Vector3.up * 2.2f;
                Throw(origin, velocity, new(.11f,.064f,.047f),
                    i%3 == 0 ? "FFB633" : power ? "6BFCF2" : "FFF5D6", Random.Range(.35f,.7f));
            }
        }

        public void Claws(Vector3 origin, Vector3 facing, bool power)
        {
            sweep.SetPositionAndRotation(origin, Quaternion.LookRotation(facing));
            sweep.localScale = Vector3.one * (power ? 1.56f : 1);
            sweep.gameObject.SetActive(true);
            sweepTime = .19f;
        }

        public void Animate(float dt, Vector3 player, bool power)
        {
            if (sweepTime > 0)
            {
                sweepTime -= dt;
                float t = Mathf.Clamp01(1 - sweepTime / .19f);
                sweep.gameObject.SetActive(sweepTime > 0);
                for (int i = 0; i < slashes.Length; i++)
                {
                    var slash = slashes[i];
                    float angle = Mathf.Lerp(52,-62,t) + 6 * i;
                    slash.localRotation = Quaternion.Euler(0, angle, 14);
                    slash.localPosition = Quaternion.Euler(0,angle,0) * Vector3.forward * 1.09f
                        + Vector3.up * (.14f * (i - 1) - t * .2f);
                    slash.localScale = new(.82f * Mathf.Sin(t * Mathf.PI),.04f,.05f);
                }
            }
            for (int i = 0; i < sparks.Length; i++)
            {
                if (sparks[i].gameObject.activeSelf != power) sparks[i].gameObject.SetActive(power);
                if (!power) continue;
                float angle = i * 60 + Time.time * 118;
                sparks[i].rotation = Quaternion.Euler(0, angle, 45);
                sparks[i].position = player + Vector3.up * (.22f + Mathf.Repeat(i*.34f + Time.time, 1.1f))
                    + Quaternion.Euler(0, angle, 0) * Vector3.forward * .67f;
                sparks[i].localScale = .081f * Vector3.one;
            }
            foreach (var p in pool)
            {
                if (p.life <= 0) continue;
                p.life -= dt;
                if (p.life <= 0) { p.art.gameObject.SetActive(false); continue; }
                p.velocity += Vector3.down * (13 * dt);
                p.art.position += p.velocity * dt;
                p.art.Rotate(380 * dt, 470 * dt, 140 * dt);
                p.art.localScale = p.size * Mathf.Min(1, p.life / p.duration * 2);
                if (p.art.position.y < .04f && p.velocity.y < 0)
                {
                    p.art.position = new(p.art.position.x,.04f,p.art.position.z);
                    p.velocity.y *= -.37f;
                }
            }
        }
    }
}
