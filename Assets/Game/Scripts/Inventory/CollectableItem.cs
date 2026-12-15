using UnityEngine;

public class CollectableItem : MonoBehaviour // этот предмет лежит на карте с Collider2D & Is Trigger
{
    [SerializeField] private WeaponData _weaponData;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    private float _pickupDelay = 1f;
    private float _spawnTime;

    private void Awake()
    {
        _spawnTime = Time.time;
        
        if (_spriteRenderer == null) _spriteRenderer = GetComponent<SpriteRenderer>();
        if (_weaponData != null) Initialize(_weaponData);
        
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

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (Time.time < _spawnTime + _pickupDelay) return;
        
        if (collision.TryGetComponent<WeaponInventory>(out var inventory))
        {
            if (inventory.AddWeapon(_weaponData)) //just вызываем добавление
            {
                //Debug.Log($"Deleting object on the floor");
                Destroy(gameObject);
            }
        }
    }
}