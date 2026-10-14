using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI
{
    public class WeaponUI : MonoBehaviour
    {
        [SerializeField] private WeaponInventory _playerInventory;
        [SerializeField] private Slot[] _slotIcons;

        private void Awake()
        {
            if (_playerInventory == null)
            {
                _playerInventory = FindFirstObjectByType<WeaponInventory>();
            }

            if (_playerInventory != null)
            {
                _playerInventory.OnSlotUpdated += UpdateSlotVisual;
            }
            else
            {
                Debug.LogError("WeaponUI: no player inventory found");
            }
        }
        
        private void OnEnable()
        {
            if (_playerInventory != null)
            {
                _playerInventory.OnSlotUpdated += UpdateSlotVisual;
            }
            
            foreach (var slot in _slotIcons) slot.iconImage.enabled = false;
        }

        private void OnDisable()
        {
            if (_playerInventory != null)
            {
                _playerInventory.OnSlotUpdated -= UpdateSlotVisual;
            }
        }

        private void UpdateSlotVisual(int slotIndex, WeaponData data)
        {
            Debug.Log($"Getting signal! Slot: {slotIndex}");

            if (slotIndex >= 0 && slotIndex < _slotIcons.Length)
            {
                _slotIcons[slotIndex].SetWeapon(data);
            }
            /*if (slotIndex < 0 || slotIndex >= _slotIcons.Length) return;
            
            if (data != null)
            {
                //_slotIcons[slotIndex].SetWeapon(data);
                _slotIcons[slotIndex].iconImage.sprite = data.Icon;
                _slotIcons[slotIndex].iconImage.color = Color.white;
            }
            else
            {
                //_slotIcons[slotIndex].enabled = false; // прячем иконку
                _slotIcons[slotIndex].iconImage.sprite = null;
                _slotIcons[slotIndex].iconImage.color = new Color32(1, 1, 1, 10);
            }*/
        }
    }
}