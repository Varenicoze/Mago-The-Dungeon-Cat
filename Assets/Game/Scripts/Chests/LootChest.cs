using UnityEngine;

public class LootChest : MonoBehaviour
{
    [SerializeField] private LootTable _lootTable;
    [SerializeField] private GameObject _collectablePrefab; // базовый префаб с collectable prefab
    [SerializeField] private Sprite _openedChestSprite;
    [SerializeField] private bool _disableColliderOnBreak = true;
    [SerializeField] private Collider2D _collider;
    
    private SpriteRenderer _spriteRenderer;
    private bool _isOpened = false;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {// сундук открывается, если игрок подошел и сундук закрыт
        if (collision.CompareTag("Player") && !_isOpened)
        {
            OpenChest();
        }
    }

    private void OpenChest()
    {
        _isOpened = true;
        if (_openedChestSprite != null) _spriteRenderer.sprite = _openedChestSprite;
        if (_disableColliderOnBreak && _collider is not null)
            _collider.enabled = false;
        
        WeaponData randomWeapon =  _lootTable.GetRandomItem();

        if (randomWeapon != null)
        {
            Vector3 spawnPosition = transform.position + new Vector3(0,0.2f,0);
            GameObject spawnedItem = Instantiate(_collectablePrefab, spawnPosition, Quaternion.identity);

            if (spawnedItem.TryGetComponent<CollectableItem>(out var collectable))
            {
                collectable.Initialize(randomWeapon);
            }
            
            /*Collider2D chestCollider = GetComponent<Collider2D>();
            Collider2D itemCollider = spawnedItem.GetComponent<Collider2D>();*/

            if (_collider != null && _collider.enabled && spawnedItem.TryGetComponent(out Collider2D itemCollider))
            {
                Physics2D.IgnoreCollision(_collider, itemCollider);
            }

            if (spawnedItem.TryGetComponent<Rigidbody2D>(out var rb))
            {
                float randomX = Random.Range(-1.5f, 1.5f);
                Vector2 launchForce = new Vector2(randomX, 5f);
                rb.AddForce(launchForce, ForceMode2D.Impulse);
            }
        }
    }
}