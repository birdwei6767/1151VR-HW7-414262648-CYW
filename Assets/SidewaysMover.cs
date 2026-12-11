using UnityEngine;

[RequireComponent(typeof(Animator))]
public class SidewaysMover : MonoBehaviour
{
    [Header("Movement setting")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private bool faceMoveDirection = true;

    private Animator animator;
    private float moveX;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        moveX = Input.GetAxisRaw("Horizontal");

        Vector3 displacement = new Vector3(moveX, 0f, 0f) * (moveSpeed * Time.deltaTime);
        transform.position += displacement;

        if (faceMoveDirection && Mathf.Abs(moveX) > 0.01f)
        {
            float targetYRotation = moveX > 0f ? 90f : -90f;
            transform.rotation = Quaternion.Euler(0f, targetYRotation, 0f);
        }

        if (animator != null && HasParameter(animator, SpeedHash))
        {
            animator.SetFloat(SpeedHash, Mathf.Abs(moveX));
        }
    }

    private static bool HasParameter(Animator anim, int paramHash)
    {
        foreach (AnimatorControllerParameter param in anim.parameters)
        {
            if (param.nameHash == paramHash)
                return true;
        }
        return false;
    }
}