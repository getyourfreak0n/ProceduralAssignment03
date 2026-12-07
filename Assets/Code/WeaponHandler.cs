using System;
using UnityEngine;

namespace Code
{
    public class WeaponHandler : MonoBehaviour
    {
        public static event Action<Weapon> Pickup;
        
        [SerializeField] WeaponSO initWeapon;
        
        public WeaponType Type { get; private set;}
        public float Damage { get; private set; }
        public float Range { get; private set; }
        public float Speed { get; private set; }
        public float CriticalChance { get; private set; }
        public float CriticalDamage { get; private set; }
        
        MeshRenderer _meshRenderer;
        
        void Awake()
        {
            _meshRenderer = GetComponent<MeshRenderer>();
            
            WeaponInitializer();
        }
        
        void OnTriggerEnter(Collider collision)
        {
            if (collision.gameObject.TryGetComponent(out Weapon weapon))
            {
                if (weapon.WeaponData.Name == "BabyToy")
                {
                    Debug.Log("You got BabyToy!");
                }
                
                UpdateWeapon(weapon.WeaponData, weapon.Material);
                Pickup?.Invoke(weapon);
            }
        }

        void WeaponInitializer()
        {
            Type = initWeapon.Type;
            
            Damage =  initWeapon.Damage;
            Range = initWeapon.Range;
            Speed = initWeapon.Speed;
            CriticalChance = initWeapon.CriticalChance;
            CriticalDamage = initWeapon.CriticalMultiplier;
            
            Debug.Log($"{Type}, {Damage}, {Range}, {Speed}, {CriticalChance}, {CriticalDamage}");
        }

        void UpdateWeapon(WeaponSO newWeapon, Material newMaterial)
        {
            _meshRenderer.material = newMaterial;
            
            Type = newWeapon.Type;
            
            Damage =  newWeapon.Damage;
            Range = newWeapon.Range;
            Speed = newWeapon.Speed;
            CriticalChance = newWeapon.CriticalChance;
            CriticalDamage = newWeapon.CriticalMultiplier;
            
            Debug.Log($"{Type}, {Damage}, {Range}, {Speed}, {CriticalChance}, {CriticalDamage}");
        }
    }
}
