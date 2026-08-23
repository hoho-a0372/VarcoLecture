using UnityEngine;

namespace VARCO_Workshop
{
    public class MovingPlatform : MonoBehaviour
    {
        public Transform a, b;
        public float speed = 1.2f;
        public bool carryCharacterControllers = true;

        float t;

        void Update()
        {
            if (!a || !b) return;
            t += speed * Time.deltaTime;
            var p = Mathf.PingPong(t, 1f);
            var previous = transform.position;
            transform.position = Vector3.Lerp(a.position, b.position, p);

            var delta = transform.position - previous;
            if (carryCharacterControllers && delta.sqrMagnitude > 0.000001f)
                CarryCharacters(delta);
        }

        void CarryCharacters(Vector3 delta)
        {
            var col = GetComponent<Collider>();
            if (!col) return;

            // Use the collider's actual world-space bounds so the ride-along check
            // matches the platform's real footprint regardless of mesh/scale,
            // instead of guessing a size from lossyScale (which broke badly on
            // non-cube meshes scaled up, e.g. the RemoteControl model at scale 10).
            var bounds = col.bounds;
            var half = new Vector3(bounds.extents.x, 0.5f, bounds.extents.z);
            var center = new Vector3(bounds.center.x, bounds.max.y + half.y, bounds.center.z);
            var hits = Physics.OverlapBox(center, half, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
            foreach (var hit in hits)
            {
                if (!hit.CompareTag("Player")) continue;
                var cc = hit.GetComponent<CharacterController>();
                if (cc && cc.enabled)
                    cc.Move(delta);
            }
        }
    }
}
