using UnityEngine;

namespace Race
{

    public class PlayerMovement : MonoBehaviour
    {
        bool comecou;
        bool acabou;
        [SerializeField] private GameManager gameManager;
        Rigidbody2D rb;
        Vector2 force = new Vector2(0, 350f);

        [Header("Ground Check")]
        [SerializeField] private Transform groundCheck;
        [SerializeField] private float groundCheckRadius = 0.2f;
        [SerializeField] private LayerMask groundLayer;

        private bool isGrounded;

        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        void Update()
        {
            CheckGround();
            if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            {

                if (!comecou)
                {
                    comecou = true;
                    rb.isKinematic = false;
                }

                rb.linearVelocity = new Vector2(0, 0);
                rb.AddForce(force);
                isGrounded = false;
            }

        }
        private void CheckGround()
        {
            isGrounded = Physics2D.OverlapCircle(
                groundCheck.position,
                groundCheckRadius,
                groundLayer
            );
        }

        private void OnDrawGizmosSelected()
        {
            if (groundCheck == null)
                return;

            Gizmos.color = Color.green;

            Gizmos.DrawWireSphere(
                groundCheck.position,
                groundCheckRadius
            );
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.tag == "Enemy" || other.gameObject.tag == "Baloon")
            {
                gameManager.GameOver();
            }
            else if (other.gameObject.tag == "Score")
            {
                gameManager.PointUP();
            }
        }
    }

}