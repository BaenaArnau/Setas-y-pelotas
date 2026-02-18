using UnityEngine;


namespace REDACTED_PROJECT_NAME
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Ball : MonoBehaviour
    {
        [Header(" Pysics Settings ")]
        [SerializeField] private float bounceVelocity;
        private Rigidbody2D rig;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            rig = GetComponent<Rigidbody2D>();
        }


        // Update is called once per frame
        void Update()
        {

        }
        private void Bounce(Vector2 normal)
        {
            rig.linearVelocity = normal * bounceVelocity;
        }


        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.collider.TryGetComponent(out Player pc))
            {
                Bounce(collision.GetContact(0).normal);
            }
        }
    }

}


