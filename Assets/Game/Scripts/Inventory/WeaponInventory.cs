using UnityEngine;
using Game.Scripts.Input;

public class WeaponInventory : MonoBehaviour
{
    [SerializeField] private Transform _weaponSlot; // точка крепления оружия в руках перса
    [SerializeField] private int _maxSlots = 2; // максимальное кол-во слотов
    [SerializeField] private LayerMask _wallsLayer;
    private WeaponData[] _weaponSlots;
    private int _currentIndex = -1;
    private Weapon _currentActiveWeapon;
    public Weapon CurrentActiveWeapon => _currentActiveWeapon;
    private InputReader _inputReader;

    public System.Action<int, WeaponData> OnSlotUpdated;
    
    private void Awake()
    {
        _inputReader = FindFirstObjectByType<InputReader>();
        _weaponSlots = new WeaponData[_maxSlots]; //инициализация массива слотов
    }
    
    public bool AddWeapon(WeaponData newWeapon)
    {
        if (newWeapon == null) return false;

        for (int i = 0; i < _weaponSlots.Length; i++) //проверяем,нет ли уже такого оружия в инвентаре
        {
            if (_weaponSlots[i] == newWeapon) return false;
        }

        for (int i = 0; i < _weaponSlots.Length; i++) //ищем свободный слот для добавления
        {
            if (_weaponSlots[i] == null)
            {
                _weaponSlots[i] = newWeapon;
                OnSlotUpdated?.Invoke(i, newWeapon);// отправляем сигнал в UI интерфейс

                if (_currentIndex == -1)
                {
                    EquipWeapon(i);
                }
                //Debug.Log("предмет подобран");
                return true; //предмет подобран
            }
        }
        //свободных слотов нет? - заменяем активное оружие
        if (_currentIndex != -1)
        {
            DropWeapon(_currentIndex);//выбрасываем старое оружие на землю
            
            _weaponSlots[_currentIndex] = newWeapon;
            OnSlotUpdated?.Invoke(_currentIndex, newWeapon);//обновляем UI
            EquipWeapon(_currentIndex);//берем новое оружие в руки
            
            return true;//подобрали предмет
        }
        
        //Debug.Log("предмет not подобран");
        return false; // подбор не удался,инвентарь заполнен
    }

    public void SwitchWeapon(int direction)
    {
        int attempts = 0;
        int nextIndex = _currentIndex;
        //ищем следующий не пустой слот в массиве
        while (attempts < _maxSlots)
        {
            nextIndex = (nextIndex + direction + _maxSlots) % _maxSlots;
            if (_weaponSlots[nextIndex] is not null)
            {
                EquipWeapon(nextIndex);
                return;
            }
            attempts++;
        }
    }
    
    private void EquipWeapon(int index)
    {
        _currentIndex = index;

        if (_currentActiveWeapon is not null)
        {
            Destroy(_currentActiveWeapon.gameObject);
        }
        
        WeaponData data = _weaponSlots[_currentIndex];
        if (data is null) return;
        
        // павним префаб нового оружия в руки
        GameObject weaponObj = Instantiate(data.Prefab, _weaponSlot.position, _weaponSlot.rotation, _weaponSlot);
        _currentActiveWeapon = weaponObj.GetComponent<Weapon>();
        //Debug.Log("предмет in hands");
    }

    private int GetWeaponCount()
    {
        int count = 0;
        foreach (var slot in _weaponSlots)
        {
            if (slot is not null) count++;
        }
        return count;
    }

    private void DropWeapon(int slotIndex)
    {
        WeaponData weaponToDrop = _weaponSlots[slotIndex];
        if (weaponToDrop == null || weaponToDrop.Prefab is null) return;
        
        GameObject droppedObj = Instantiate(weaponToDrop.Prefab, transform.position, Quaternion.identity);

        Vector2 dropDirection;
        float checkWallRadius = 1f;
        
        Collider2D nearWall = Physics2D.OverlapCircle(transform.position, checkWallRadius, _wallsLayer);
        if (nearWall != null)
        {
            Vector2 closestWallPoint = nearWall.ClosestPoint(transform.position);
            Vector2 awayFromWall = ((Vector2)transform.position - closestWallPoint).normalized;
            
            if (awayFromWall ==  Vector2.zero) awayFromWall = Vector2.down;
            
            float randomAngle = Random.Range(-30f, 30f);
            dropDirection = Quaternion.Euler(0,0, randomAngle) * awayFromWall;
        }
        else
        {
            dropDirection = Random.insideUnitCircle.normalized;
            if (dropDirection == Vector2.zero) dropDirection = Vector2.down;
        }

        float dropDistance = 1f;
        float itemRadius = 0.35f;//примерный радиус подбираемого предмета
        //страховка если узкий проход
        RaycastHit2D hit = Physics2D.CircleCast(transform.position, itemRadius, dropDirection, dropDistance, _wallsLayer);
        if (hit.collider != null)
        {//стена близко? - останавливаем предмет на 0.3 юнита от нее
            dropDistance = Mathf.Max(0f, hit.distance - 0.2f);
        }
        
        Vector3 targetPosition = transform.position + (Vector3)(dropDirection * dropDistance);
        
        StartCoroutine(MoveDroppedItem(droppedObj.transform, targetPosition, 0.15f));
    }

    private System.Collections.IEnumerator MoveDroppedItem(Transform itemTransform, Vector3 targetPos, float duration)
    {
        Vector3 startPos = itemTransform.position;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (itemTransform == null) yield break;
            
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            t = 1f - Mathf.Pow(1f - t, 3f);
            
            float arc = Mathf.Sin(t * Mathf.PI) * 0.5f;
            
            Vector3 currentPos = Vector3.Lerp(startPos, targetPos, t);
            currentPos.y += arc;
            
            itemTransform.position = currentPos;
            yield return null;
        }
        
        if (itemTransform != null) itemTransform.position = targetPos;
    }
}