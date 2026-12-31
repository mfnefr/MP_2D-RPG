using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] private Animator _animator;

    private void Awake()
    {
        if(_animator == null)
        {
            _animator = GetComponent<Animator>();
        }
    }

    public void UpdateAnimation(Vector2 moveDirection)
    {
        bool isMoving = moveDirection.sqrMagnitude > 0.01f;
        _animator.SetBool("IsMoving", isMoving);

        if (isMoving)
        {
            _animator.SetFloat("MoveX", moveDirection.x);
            _animator.SetFloat("MoveY", moveDirection.y);
        }
    }
}
