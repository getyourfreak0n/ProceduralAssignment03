using System;
using UnityEngine;

namespace Code.Managers
{
    public class EventManager : MonoBehaviour
    {
        //singleton
        public static EventManager Instance;
        
        // Events
        public event Func<float,Vector2, float> AddRandom; 
        public event Func<float,Vector2, float> SubtractRandom;
       
        
        // singleton safety check
        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        
        // Invocation methods
        public float TriggerAddRandom(float data, Vector2 range)
        {
            return AddRandom?.Invoke(data, range) ?? data;
        }

        public float TriggerSubtractRandom(float data, Vector2 range)
        {
            return SubtractRandom?.Invoke(data, range) ?? data;
        }
    }
}
