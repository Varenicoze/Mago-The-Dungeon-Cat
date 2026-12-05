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
            if (slotIndex >= 0 && slotIndex < _slotIcons.Length)
            {
                _slotIcons[slotIndex].SetWeapon(data);
            }
        }
    }
}