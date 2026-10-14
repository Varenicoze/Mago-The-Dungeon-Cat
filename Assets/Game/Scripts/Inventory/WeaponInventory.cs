using UnityEngine;
using System.Collections.Generic;
using Game.Scripts.Input;

public class WeaponInventory : MonoBehaviour
{
    [SerializeField] private Transform _weaponSlot; // точка крепления оружия в руках перса
    [SerializeField] private int _maxSlots = 2; // максимальное кол-во слотов
    
    //private List<WeaponData> _unlockedWeapons = new List<WeaponData>();
    private WeaponData[] _weaponSlots;
    private int _currentIndex = -1;
    private Weapon _currentActiveWeapon;
    private IInputReader _inputReader;

    public System.Action<int, WeaponData> OnSlotUpdated;
    
    private void Awake()
    {
        _inputReader = GetComponent<IInputReader>();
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

                if (_currentIndex == -1)// && _weaponSlots != null)
                {
                    EquipWeapon(i);
                }

                return true; //предмет подобран
            }
        }
        
        return false; // подбор не удался,инвентарь заполнен
    }

    private void Update()
    {
        if (_inputReader == null || GetWeaponCount() <= 1) return;
        //переключение оружия, листаем вперед
        if (_inputReader.IsNextRequested)
        {
            SwitchWeapon(1);
            if (_inputReader is InputReader uniqueReader) uniqueReader.ResetNextRequest();
        }
        //листаем назад
        if (_inputReader.IsPreviousRequested)
        {
            SwitchWeapon(-1);
            if (_inputReader is InputReader uniqueReader) uniqueReader.ResetPreviousRequest();
        }
        //Attack
        if (_inputReader.IsAttackRequested && _currentActiveWeapon != null)
        {
            _currentActiveWeapon.Attack();
        }
    }

    private void SwitchWeapon(int direction)
    {
        int attempts = 0;
        int nextIndex = _currentIndex;
        //ищем следующий не пустой слот в массиве
        while (attempts < _maxSlots)
        {
            nextIndex = (nextIndex + direction + _maxSlots) % _maxSlots;
            if (_weaponSlots[nextIndex] != null)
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

        if (_currentActiveWeapon != null)
        {
            Destroy(_currentActiveWeapon.gameObject);
        }
        
        WeaponData data = _weaponSlots[_currentIndex];
        if (data == null) return;

        if (_weaponSlot == null || _weaponSlots.Length <= _currentIndex || _weaponSlot == null)
        {
            Debug.LogWarning($"Инвентарь: не настроена точка оружия для слота");
            return;
        }
        
        // павним префаб нового оружия в руки
        GameObject weaponObj = Instantiate(data.Prefab, _weaponSlot.position, _weaponSlot.rotation, _weaponSlot);
        _currentActiveWeapon = weaponObj.GetComponent<Weapon>();
    }

    private int GetWeaponCount()
    {
        int count = 0;
        foreach (var slot in _weaponSlots)
        {
            if (slot != null) count++;
        }
        return count;
    }
}