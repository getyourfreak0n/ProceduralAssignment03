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
        [Range(0,100)] public float CriticalChance;
        [Range(0.1f,1f)]public float CriticalMultiplier;
        public float Damage;
        public float Range;
        public float Speed;

        public float AddRandomStat(float stat, float min, float max)
        {
            return stat + Mathf.Clamp(stat + Random.Range(min, max), 0, 100);
        }

        public float SubtractRandomStat(float stat, float min, float max)
        {
            return Mathf.Clamp(stat - Random.Range(min, max), 0, 100);
        }

        public void RandomizeStats(float min, float max)
        { 
            Damage = Mathf.Clamp(Random.Range(min, max), 0, 100);
            Range = Mathf.Clamp(Random.Range(min, max), 0, 100);
            Speed = Mathf.Clamp(Random.Range(min, max), 0, 100);
            CriticalChance = Mathf.Clamp(Random.Range(min, max), 0, 100);
            CriticalMultiplier = Mathf.Clamp(Random.Range(min, max), 0, 100);
        }
    }
}
