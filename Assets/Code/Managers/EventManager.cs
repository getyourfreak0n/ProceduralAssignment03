using System;
using UnityEngine;

namespace Code
{
    public class EventManager : MonoBehaviour
    {
        //singleton
        public static EventManager Instance;
        
        // Events
        public event Action<float,Vector2> AddRandom; 
        public event Action<float,Vector2> SubtractRandom;
       
        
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
        public void TriggerAddRandom(float data, Vector2 range)
        {
            AddRandom?.Invoke(data, range);
        }
        public void TriggerSubtractRandom(float data, Vector2 range)
        {
            SubtractRandom?.Invoke(data, range);
        }
    }
}
