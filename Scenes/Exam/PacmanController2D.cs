using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class PacmanController2D : MonoBehaviour
{
    [Header("Input")]
    [Tooltip("Arrastra aquí el InputActionReference (MoveWASD o MoveArrows)")]
    public InputActionReference moveActionRef;

    [Header("Movement")]
    public float speed = 5f;


    private Rigidbody2D rb;
    private SpriteRenderer sr;

    public Vector2 LastMoveDir { get; private set; } = Vector2.right;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        moveActionRef.action.Enable();
    }

    private void OnDisable()
    {
        moveActionRef.action.Disable();
    }
    private void Update()
    {

        Vector2 input = moveActionRef.action.ReadValue<Vector2>();


        if (input.sqrMagnitude > 0.0001f)
        {
            Vector2 axisDir;
            if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
            {
                axisDir = (input.x > 0f) ? Vector2.right : Vector2.left;


                sr.flipX = axisDir.x < 0f;
                sr.flipY = false;
                transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            }
            else
            {
                axisDir = (input.y > 0f) ? Vector2.up : Vector2.down;


                sr.flipX = false;
                sr.flipY = false;
                float z = (axisDir.y > 0f) ? 90f : -90f;
                transform.rotation = Quaternion.Euler(0f, 0f, z);
            }


            LastMoveDir = axisDir;
        }

    }


    private void FixedUpdate()
    {
        Vector2 input = moveActionRef.action.ReadValue<Vector2>();
        rb.linearVelocity = LastMoveDir * speed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        var other = collision.gameObject.GetComponent<PacmanController2D>();
        if (other == null) return;

        Vector2 toThis = (Vector2)transform.position - (Vector2)other.transform.position;

        Vector2 otherMove = other.LastMoveDir.sqrMagnitude > 0 ? other.LastMoveDir.normalized : Vector2.zero;
        Vector2 thisMove = LastMoveDir.sqrMagnitude > 0 ? LastMoveDir.normalized : Vector2.zero;
        Vector2 dirToThis = toThis.sqrMagnitude > 0 ? toThis.normalized : Vector2.zero;

        bool attackerMovingTowardsMe = Vector2.Dot(otherMove, dirToThis) > 0.7f;
        bool sameForward = (otherMove != Vector2.zero && thisMove != Vector2.zero) &&
                           Vector2.Dot(otherMove, thisMove) > 0.7f;

        if (attackerMovingTowardsMe && sameForward)
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
    }
}
