using UnityEngine;

namespace Solaria.World
{
    public sealed class Firefly : MonoBehaviour
    {
        private Vector3 origin;
        private float phase;
        private float drift;

        private void Start()
        {
            origin = transform.position;
            phase = Random.Range(0f, 6.28f);
            drift = Random.Range(.25f, .8f);
        }

        private void Update()
        {
            float t = Time.time * drift + phase;
            transform.position = origin + new Vector3(Mathf.Sin(t) * .45f, Mathf.Sin(t * 1.7f) * .35f, Mathf.Cos(t * .8f) * .4f);
            transform.Rotate(Vector3.up, 35f * Time.deltaTime, Space.World);
        }
    }
}
