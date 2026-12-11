using Code.Managers;
using Code.Player;
using UnityEngine;

namespace Code
{
    public class SomeScript : MonoBehaviour
    {
        EventManager _event;
        [SerializeField] WeaponHandler weaponHandler;

        void Start()
        {
            _event = EventManager.Instance;

            //broadcasting the event while passing the required arguments
            _event.TriggerAddRandom(weaponHandler.Damage, weaponHandler.Ranges.DamageRandom);   
        }
    }
}
