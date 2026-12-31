using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Image _fill;
    [SerializeField] private Transform _unit;
    private int _maxHealth;

    private void Update()
    {
        SetPosition();
    }

    public void SetMaxHealth(int maxHealth)
    {
        _maxHealth = maxHealth;
        _fill.fillAmount = 1;
    }

    public void SetHealth(int health)
    {
        _fill.fillAmount = _maxHealth > 0 ? (float)health / _maxHealth : 0f;
    }

    private void SetPosition()
    {
        Vector3 offset = new Vector3(0, 1, 0);
        transform.position = _unit.position + offset;
    }

    public void Show() => gameObject.SetActive(true);
    public void Hide() => gameObject.SetActive(false);
}
