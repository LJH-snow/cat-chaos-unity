using UnityEngine;

namespace CatChaos
{
    // An item earns points only once, even if the cat bats it across the room again.
    public sealed class HouseholdItem : MonoBehaviour
    {
        Rigidbody body;
        CatGame game;
        Vector3 origin;
        Quaternion orientation;
        bool fragile, moved, scored;
        int value;
        float lastPush;
        public Vector3 Center => body.worldCenterOfMass;

        public void Setup(CatGame owner, Vector3 size, int points, bool ceramic)
        {
            game = owner;
            value = points;
            fragile = ceramic;
            origin = transform.position;
            orientation = transform.rotation;
            Art.Solid(transform, Vector3.up * (size.y * .5f), size);
            body = gameObject.AddComponent<Rigidbody>();
            body.mass = Mathf.Clamp(size.x * size.y * size.z * 3.2f, .24f, 1.45f);
            body.angularDamping = .52f;
            body.linearDamping = .16f;
            body.maxAngularVelocity = 15;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            ResetItem(false);
        }

        public void ResetItem(bool playable)
        {
            gameObject.SetActive(true);
            body.isKinematic = true;
            transform.SetPositionAndRotation(origin, orientation);
            body.position = origin;
            body.rotation = orientation;
            moved = scored = false;
            lastPush = -1;
            if (playable)
            {
                body.isKinematic = false;
                body.linearVelocity = body.angularVelocity = Vector3.zero;
                body.Sleep();
            }
        }

        public void Strike(Vector3 direction, bool strong, bool walking = false)
        {
            if (body.isKinematic || (walking && Time.time - lastPush < .24f)) return;
            moved = true;
            lastPush = Time.time;
            float speed = walking ? 2.35f : strong ? 9.7f : 6.5f;
            Vector3 velocity = direction * speed + Vector3.up * (walking ? .9f : strong ? 4.9f : 3.2f);
            body.AddForce((velocity - body.linearVelocity * .56f) * body.mass, ForceMode.Impulse);
            Vector3 spin = Vector3.Cross(Vector3.up, direction) + Random.insideUnitSphere * .6f;
            body.AddTorque(spin * (walking ? 3 : 10), ForceMode.VelocityChange);
        }

        void OnCollisionEnter(Collision hit)
        {
            if (!game.Playing || !gameObject.activeSelf || hit.contactCount == 0) return;
            float speed = hit.relativeVelocity.magnitude;
            if (hit.rigidbody && speed > 1.55f) moved = true;
            if (!moved) return;
            if (fragile && speed > 2.2f)
            {
                Award(true);
                gameObject.SetActive(false);
            }
            else if (speed > 1.7f && (body.position - origin).sqrMagnitude > .09f)
                Award(false);
        }

        void FixedUpdate()
        {
            if (scored || !game.Playing || body.IsSleeping()) return;
            // Displaced toys and dominoes can come to rest without a second impact.
            bool toppled = Vector3.Dot(transform.up, Vector3.up) < .55f;
            if (toppled || body.position.y < origin.y - .35f) moved = true;
            if (moved && (toppled || (body.position - origin).sqrMagnitude > .34f)
                && (!fragile || body.linearVelocity.sqrMagnitude < 1.5f))
                Award(false);
        }

        void Award(bool shattered)
        {
            if (shattered) game.Shatter(Center);
            if (scored) return;
            scored = true;
            game.ScoreItem(name, value, Center, shattered);
        }
    }
}
