using UnityEngine;

public class CollectableItem : MonoBehaviour // этот предмет лежит на карте с Collider2D & Is Trigger
{
    [SerializeField] private WeaponData _weaponData;
    [SerializeField] private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        if (_spriteRenderer == null) _spriteRenderer = GetComponent<SpriteRenderer>();
        if (_weaponData != null) Initialize(_weaponData);
        /*if (_weaponData != null && _spriteRenderer != null)
        {
            _spriteRenderer.sprite = _weaponData.Icon;
        }*/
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
    {//проверяем, если у объекта инвентарь
        Debug.Log($"1. Object {collision.gameObject.name} is interactable");
        if (collision.TryGetComponent<WeaponInventory>(out var inventory))
        {
            inventory.AddWeapon(_weaponData); //росто вызываем добавление
            Debug.Log($"Deleting object on the floor");
            Destroy(gameObject);

            /*Debug.Log($"2. WeaponInventory is found");
            // пытаемся добавить предмет в слот. Есть место - уничтожаем предмет с земли
            if (inventory.AddWeapon(_weaponData))
            {
                Debug.Log($"3. Method AddWeapon returned true");
                Destroy(gameObject);//даляем объект с земли
            }
            else
            {
                Debug.Log($"4. Предмет не добавился");
            }
        }
        else
        {
            Debug.Log($"4. Не найден компонент WeaponInventory");
        }*/
        }
    }
}