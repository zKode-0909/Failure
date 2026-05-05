using Codice.CM.Common;
using UnityEngine;
using static Codice.Client.Commands.WkTree.WorkspaceTreeNode;

public class PlayerController : MonoBehaviour
{
    [SerializeField] InputReader input;
    [SerializeField] Rigidbody rb;
    [SerializeField] float moveSpeed = 7f;
    [SerializeField] float rotationSpeed = 10f;

    private void OnEnable()
    {
        input.MoveEvent += HandleMove;
    }

    private void OnDisable()
    {
        input.MoveEvent -= HandleMove;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb.freezeRotation = true;
        // or:
        rb.constraints = RigidbodyConstraints.FreezeRotationX |
                         RigidbodyConstraints.FreezeRotationZ;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void HandleMove(Vector2 movementDir) {
        if (movementDir == Vector2.zero)
        {
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            return;
        }

        Vector3 forward = transform.forward;
        Vector3 right = transform.right;
        forward.y = 0f; right.y = 0f;
        forward.Normalize(); right.Normalize();

        Vector3 dir = (forward * movementDir.y + right * movementDir.x).normalized;
        if (dir.sqrMagnitude < 0.0001f) return;
        dir.Normalize();

        // Speed is already units/sec (no dt factor!)
        //moveSpeed = speed;
        rb.linearVelocity = new Vector3(dir.x * moveSpeed, rb.linearVelocity.y, dir.z * moveSpeed);

        // Rotate via rigidbody
        Quaternion targetRot = Quaternion.LookRotation(dir);
        rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, targetRot, rotationSpeed * Time.fixedDeltaTime));
    }
}
