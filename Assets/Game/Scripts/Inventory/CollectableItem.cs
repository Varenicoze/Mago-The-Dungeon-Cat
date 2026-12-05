using UnityEngine;

public class CollectableItem : MonoBehaviour // этот предмет лежит на карте с Collider2D & Is Trigger
{
    [SerializeField] private WeaponData _weaponData;
    [SerializeField] private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        if (_spriteRenderer == null) _spriteRenderer = GetComponent<SpriteRenderer>();
        if (_weaponData != null) Initialize(_weaponData);
            //_spriteRenderer.sprite = _weaponData.Icon;
        
    }
    
    public void Initialize(WeaponData data)
    {
        _weaponData =  data;
        if (_spriteRenderer != null && data != null)
        {
            _spriteRenderer.sprite = data.Icon;
            
            _spriteRenderer.sortingLayerName = "Player";
            _spriteRenderer.sortingOrder = 1;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<WeaponInventory>(out var inventory))
        {
            inventory.AddWeapon(_weaponData); //росто вызываем добавление
            //Debug.Log($"Deleting object on the floor");
            Destroy(gameObject);
        }
    }
}