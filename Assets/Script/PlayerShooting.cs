

using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    [Header("Proyectil")]
    [SerializeField] GameObject _rocketPrefab;
    [SerializeField] Transform _fireStartPos;
    [SerializeField] float _fireRate = 0.3f;

    [Header("Apuntado")]
    [SerializeField] LayerMask _clickableLayers;

    bool _isAttack;
    Vector2 _mousePos;
    Vector3 _lookAtPos;

    RaycastHit _hitMouse;
    float _nextFireTime;

    void Update()
    {
        if (_isAttack && Time.time >= _nextFireTime)
        {
            Fire();
            _nextFireTime = Time.time + _fireRate;
        }
    }

    // Recibe los eventos de la acción Attack
    public void OnAttack(InputValue value)
    {
        _isAttack = value.isPressed;
    }

    // Recibe la posición del ratón
    public void OnMouseMove(InputValue value)
    {
        _mousePos = value.Get<Vector2>();
        UpdateMousePosInWorld();
    }

    // Convierte la posición del ratón a coordenadas 3D
    private void UpdateMousePosInWorld()
    {
        Ray ray = Camera.main.ScreenPointToRay(_mousePos);

        if (Physics.Raycast(ray, out _hitMouse, 1000, _clickableLayers))
        {
            _lookAtPos = new Vector3(
                _hitMouse.point.x,
                transform.position.y,
                _hitMouse.point.z
            );
        }
    }

    // Crea el proyectil y lo orienta hacia el ratón
    private void Fire()
    {
        if (_rocketPrefab == null || _fireStartPos == null)
            return;

        GameObject newProjectile = Instantiate(
            _rocketPrefab,
            _fireStartPos.position,
            transform.rotation
        );

        newProjectile.transform.LookAt(_lookAtPos);
    }

    // Ayuda visual para desarrollar y depurar
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.aquamarine;

        if (_fireStartPos != null)
        {
            Gizmos.DrawLine(
                _fireStartPos.position,
                _lookAtPos
            );
        }

        Gizmos.DrawWireSphere(_lookAtPos, 0.10f);
    }
}


