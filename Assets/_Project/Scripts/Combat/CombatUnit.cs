using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public abstract class CombatUnit : MonoBehaviour
{
    [Header("General")]
    private Vector3 _startPos;
    protected Rigidbody2D _rb;
    private UnitAnimator _unitAnimator;

    [Header("UI")]
    public HealthBar healthBar;

    [Header("Stats")]
    public UnitStats _stats;
    public int maxHealth => _stats.maxHealth;
    public int armor => _stats.armor;
    public float moveDistance => _stats.moveDistance;
    public int currentHealth;
    public List<Attack> attacks => _stats.attacks;

    protected virtual void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _unitAnimator = GetComponent<UnitAnimator>();
        _startPos = _rb.position;
        currentHealth = maxHealth;

        if(healthBar != null)
        {
            healthBar.SetMaxHealth(maxHealth);
            healthBar.Hide();
        }
    }

    public int RollInitiative() => DiceRoller.RollD20();
    public abstract int RollDamage();

    public void TakeDamage(int amount)
    {
        currentHealth = Mathf.Max(currentHealth - amount, 0);

        if(healthBar != null)
        {
            healthBar.SetHealth(currentHealth);
        }
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);

        if(healthBar != null)
        {
            healthBar.SetHealth(currentHealth);
        }
    }

    public IEnumerator AttackSequence(CombatUnit target, System.Action onSequenceComplete)
    {
        Vector2 targetPos = (Vector2)target.transform.position + ((_rb.position - (Vector2)target.transform.position).normalized * 1.5f);
        
        while(Vector2.Distance(_rb.position, targetPos) > 0.5f)
        {
            Vector2 direction = (targetPos - _rb.position).normalized;
            _unitAnimator?.UpdateAnimation(direction);

            Vector2 newPos = Vector2.MoveTowards(_rb.position, targetPos, moveDistance * Time.fixedDeltaTime);
            _rb.MovePosition(newPos);

            yield return new WaitForFixedUpdate();
        }

        _unitAnimator?.UpdateAnimation(Vector2.zero);

        int damage = RollDamage();
        target.TakeDamage(damage);
        Debug.Log($"{gameObject.name} attacked {target.gameObject.name} for {damage} damage!");
        Debug.Log($"{gameObject.name} current health: {currentHealth}");

        yield return new WaitForSeconds(0.5f);

        onSequenceComplete?.Invoke();
    }
}
