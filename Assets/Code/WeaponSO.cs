using UnityEngine;

namespace Code
{
    public enum WeaponType
    {
        Melee,
        Ranged,
    }
    
    [CreateAssetMenu(fileName = "WeaponSO", menuName = "Scriptable Objects/WeaponSO")]
    public class WeaponSO : ScriptableObject
    {
        [Header("Weapon Info")] 
        public string Name;
        public WeaponType Type;
        
        [Header("Stats")]
        public float Damage;
        public float Range;
        public float Speed;
        public float CriticalChance;
        public float CriticalDamage;

        public float AddRandomStat(float min, float max)
        {
            return Mathf.Clamp(Random.Range(min, max), 0, 100);
        }

        public float SubtractRandomStat(float min, float max)
        {
            return Mathf.Clamp(Random.Range(min, max), 0, 100);
        }
    }
}
