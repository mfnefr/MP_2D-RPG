using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private UnitAnimator _playerAnimator;

    private Rigidbody2D _rb;
    private Vector2 _targetPos;
    private bool _isMoving;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();

        if (_playerAnimator == null)
        {
            _playerAnimator = GetComponent<UnitAnimator>();
        }
    }

    private void Update()
    {
        if (CombatManager.Instance.isCombatActive ||
            InventoryManager.Instance.isInventoryOpen ||
            DialogueManager.Instance.isDialoguePlaying)
        {
            if (_isMoving)
            {
                StopMovement();
            }
            return;
        }

        HandleInput();
    }

    private void FixedUpdate()
    {
        if (!_isMoving) return;

        Move();
    }

    private void HandleInput()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, 10f));
            _targetPos = new Vector2(worldPos.x, worldPos.y);
            _isMoving = true;
        }
    }

    private void Move()
    {
        if (Vector2.Distance(_rb.position, _targetPos) < 0.1f)
        {
            StopMovement();
            return;
        }

        Vector2 direction = (_targetPos - _rb.position).normalized;
        _playerAnimator.UpdateAnimation(direction);

        Vector2 newPos = Vector2.MoveTowards(_rb.position, _targetPos, _moveSpeed * Time.fixedDeltaTime);
        _rb.MovePosition(newPos);
    }

    private void StopMovement()
    {
        _isMoving = false;
        _playerAnimator.UpdateAnimation(Vector2.zero); 
    }
}
