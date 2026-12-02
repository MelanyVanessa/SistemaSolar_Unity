using System;
using UnityEngine;

// CONTROLADOR: mueve al astronauta (WASD + Espacio) y lo hace reaparecer si cae.
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public event Action OnPlayerFell;

    public float velocidad = 6f;
    public float fuerzaSalto = 9f;
    public float gravedad = 20f;
    public float alturaCaida = -15f;

    private CharacterController cc;
    private Transform camara;
    private float velY;
    private Vector3 puntoReaparicion;
    private OrbitPlatform plataforma;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        camara = Camera.main.transform;
        puntoReaparicion = transform.position;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        // Caminar en la dirección hacia donde mira la cámara
        Vector2 entrada = Entrada.Mover();
        Vector3 adelante = Vector3.ProjectOnPlane(camara.forward, Vector3.up).normalized;
        Vector3 derecha = Vector3.ProjectOnPlane(camara.right, Vector3.up).normalized;
        Vector3 mov = Vector3.ClampMagnitude(adelante * entrada.y + derecha * entrada.x, 1f) * velocidad;
        if (mov.sqrMagnitude > 0.01f) transform.forward = mov.normalized;

        // Saltar y gravedad
        if (cc.isGrounded)
        {
            velY = -1f;
            if (Entrada.Saltar()) velY = fuerzaSalto;
        }
        velY -= gravedad * Time.deltaTime;

        Vector3 total = (mov + Vector3.up * velY) * Time.deltaTime;
        if (plataforma != null) total += plataforma.Delta; // la plataforma móvil nos lleva
        plataforma = null;
        cc.Move(total);

        if (transform.position.y < alturaCaida) Reaparecer();
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.normal.y > 0.5f) plataforma = hit.collider.GetComponent<OrbitPlatform>();
    }

    public void SetCheckpoint(Vector3 punto)
    {
        puntoReaparicion = punto;
    }

    void Reaparecer()
    {
        cc.enabled = false;
        transform.position = puntoReaparicion;
        cc.enabled = true;
        velY = 0f;
        if (OnPlayerFell != null) OnPlayerFell();
    }
}
