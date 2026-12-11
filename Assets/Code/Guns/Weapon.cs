using Code.Player;
using UnityEngine;

namespace Code.Guns
{
    public class Weapon : MonoBehaviour
    {
        [SerializeField] WeaponSO _weaponData;

        public MeshRenderer MeshRenderer => _meshRenderer;
        public Material Material => _material;
        public WeaponSO WeaponData => _weaponData;

        MeshRenderer _meshRenderer;
        SphereCollider _collider;
        Material _material;

        void Awake()
        {
            _meshRenderer = GetComponent<MeshRenderer>();
            _collider = GetComponent<SphereCollider>();
            _material = _meshRenderer.material;
        }

        void OnEnable()
        {
            WeaponHandler.Pickup += OnPickUp;
        }

        void OnDisable()
        {
            WeaponHandler.Pickup -= OnPickUp;
        }

        void OnPickUp(Weapon pickedWeapon)
        {
            _meshRenderer.enabled = pickedWeapon != this;
            _collider.enabled = pickedWeapon != this;
        }
    }
}
