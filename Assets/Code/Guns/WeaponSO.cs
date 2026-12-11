using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Code.Guns
{
    public enum WeaponType
    {
        Melee,
        Ranged,
    }
    
    [Serializable] public struct RandomRanges
    {
        public Vector2 DamageRandom;
        public Vector2 AttackRangeRandom;
        public Vector2 AttackSpeedRandom;
        public Vector2 ChanceRandom;
        public Vector2 MultiplierRandom;

        public static RandomRanges Default => new RandomRanges
        {
            DamageRandom = new Vector2(1,100),
            AttackRangeRandom =  new Vector2(1,250),
            AttackSpeedRandom =  new Vector2(1,20),
            ChanceRandom =  new Vector2(1,100),
            MultiplierRandom =  new Vector2(1,2)
        };
    }
    
    [CreateAssetMenu(fileName = "WeaponSO", menuName = "Scriptable Objects/WeaponSO")]
    public class WeaponSO : ScriptableObject
    {
        [Header("Weapon Info")] 
        public string Name;
        public WeaponType Type;

        [Header("Stats")]
        public float Damage;
        public float AttackSpeed;
        public float AttackRange;
        [Space]
        [Range(0,100)] public float CriticalChance;
        [Range(1f,2f)] public float CriticalMultiplier;
        
        [Header("Random Stats")] 
        [Tooltip("Recommended ranges for each stats. Don't touch them unless it's necessary.")]
        public RandomRanges RandomRange = RandomRanges.Default;  
        [Space]
        [Tooltip("Pick a minimum value for your random range. Make sure it is within the recommended ranges")]
        public float RandomMin;
        [Tooltip("Pick a maximum value for your random range. Make sure it is within the recommended ranges")]
        public float RandomMax;
        
        public float AddRandomStat(float stat, Vector2 statRange)
        {
            var min = RandomMin;
            var max = RandomMax;
            
            if (min == 0 && max == 0)
            {
                min = statRange.x;
                max = statRange.y;
            }
            return Mathf.Clamp(stat + Random.Range(min,max), statRange.x, statRange.y);
        }

        public float SubtractRandomStat(float stat, Vector2 statRange)
        {
            var min = RandomMin;
            var max = RandomMax;
            
            if (min == 0 && max == 0)
            {
                min = statRange.x;
                max = statRange.y;
            }
            return Mathf.Clamp(stat - Random.Range(min, max), statRange.x, statRange.y);
        }
    }
}
