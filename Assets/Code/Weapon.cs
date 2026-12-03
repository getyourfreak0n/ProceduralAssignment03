using UnityEngine;

namespace Code
{
    public class Weapon : MonoBehaviour
    {
        [SerializeField] WeaponSO weaponData;

        string _name;
        WeaponType  _type;
        
        float _damage;
        float _range;
        float _speed;
        float _criticalChance;
        float _criticalDamage;

        void Awake()
        {
            WeaponInitializer();
        }

        void WeaponInitializer()
        {
            _damage =  weaponData.Damage;
            _criticalChance = weaponData.CriticalChance;
            _criticalDamage = weaponData.CriticalDamage;
            _speed = weaponData.Speed;
        }

        void UpdateWeapon(WeaponSO newWeapon)
        {
            _damage =  newWeapon.Damage;
            _criticalChance = newWeapon.CriticalChance;
            _criticalDamage = newWeapon.CriticalDamage;
            _speed = newWeapon.Speed;
        }
    }
}
