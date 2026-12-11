using System;
using Code.Guns;
using Code.Managers;
using UnityEngine;

namespace Code.Player
{
    public class WeaponHandler : MonoBehaviour
    {
        public static event Action<Weapon> Pickup;
        
        [SerializeField] WeaponSO initWeapon;
        
        public WeaponType Type { get; private set;}
        public RandomRanges Ranges { get; private set; }
        public float Damage { get; private set; }
        public float Range { get; private set; }
        public float Speed { get; private set; }
        public float CriticalChance { get; private set; }
        public float CriticalMultiplier { get; private set; }
        
        MeshRenderer _meshRenderer;
        WeaponSO _currentWeapon;
        EventManager _event;
        
        void Awake()
        {
            _event = EventManager.Instance;
            _meshRenderer = GetComponent<MeshRenderer>();
            Ranges = RandomRanges.Default;
            _currentWeapon = initWeapon;
        }

        void OnEnable()
        {
            _event.AddRandom += OnAddRandom;
            _event.SubtractRandom += OnSubtractRandom;
        }

        void OnDisable()
        {
            _event.AddRandom -= OnAddRandom;
            _event.SubtractRandom -= OnSubtractRandom;
        }

        void Start()
        {
            WeaponInitializer();
        }

        void OnTriggerEnter(Collider collision)
        {
            if (collision.gameObject.TryGetComponent(out Weapon weapon))
            {
                UpdateWeapon(weapon.WeaponData, weapon.Material);
                _currentWeapon = weapon.WeaponData;
                Pickup?.Invoke(weapon);
                Damage = _event.TriggerAddRandom(Damage, Ranges.DamageRandom);
            }
        }
        
        public void WeaponInitializer()
        {
            Type = _currentWeapon.Type;
            
            Damage =  _currentWeapon.Damage;
            Range = _currentWeapon.AttackRange;
            Speed = _currentWeapon.AttackSpeed;
            CriticalChance = _currentWeapon.CriticalChance;
            CriticalMultiplier = _currentWeapon.CriticalMultiplier;
            
            Debug.Log($"WeaponType:{Type},Damage:{Damage}, AttackRange:{Range}, AttackSpeed:{Speed}," +
                      $" CriticalChance:{CriticalChance}, CriticalMultiplier:{CriticalMultiplier}");
        }

        void UpdateWeapon(WeaponSO newWeapon, Material newMaterial)
        {
            _currentWeapon = newWeapon;
            _meshRenderer.material = newMaterial;
            
            Type = newWeapon.Type;
            
            Damage =  newWeapon.Damage;
            Range = newWeapon.AttackRange;
            Speed = newWeapon.AttackSpeed;
            CriticalChance = newWeapon.CriticalChance;
            CriticalMultiplier = newWeapon.CriticalMultiplier;
            
            Debug.Log($"WeaponType:{Type},Damage:{Damage}, AttackRange:{Range}, AttackSpeed:{Speed}," +
                      $" CriticalChance:{CriticalChance}, CriticalMultiplier:{CriticalMultiplier}");
        }

        float OnAddRandom(float data, Vector2 range)
        { 
            var newData =_currentWeapon.AddRandomStat(data, range);
            Debug.Log(newData);
            return newData;
        }

        float OnSubtractRandom(float data, Vector2 range)
        {
            var newData = _currentWeapon.SubtractRandomStat(data, range);
            Debug.Log(newData);
            return newData;
        }
        
        int CriticalDamage()
        {
            return (int)(Damage * CriticalMultiplier);
        }
    }
}
