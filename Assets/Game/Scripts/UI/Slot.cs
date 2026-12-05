using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI
{
    public class Slot : MonoBehaviour
    {
        public WeaponData currentWeaponData; // хранит оружие в этом слоте
        public Image iconImage;

        public void SetWeapon(WeaponData data)
        {
            currentWeaponData = data;

            if (iconImage != null)
            {
                iconImage.sprite = data.Icon;
                iconImage.color = Color.white;// убираем прозрачность
                iconImage.enabled = true;
                iconImage.gameObject.SetActive(true);//включаем объект с картинкой
            }
        }
    }
}