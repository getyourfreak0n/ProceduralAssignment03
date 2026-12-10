using UnityEngine;

namespace Code
{
    public class SomeScript : MonoBehaviour
    {
        EventManager _event;
        WeaponHandler _weaponHandler;

        void Awake()
        {
            _event = EventManager.Instance;
            _weaponHandler = FindAnyObjectByType<WeaponHandler>();
        }

        void Start()
        {
            //broadcasting the event while passing the required arguments
            _event.TriggerAddRandom(_weaponHandler.Damage, _weaponHandler.Ranges.DamageRandom);   
        }
    }
}
