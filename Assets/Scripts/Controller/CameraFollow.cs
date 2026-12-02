using UnityEngine;

// CONTROLADOR: cámara en tercera persona que se gira con el ratón.
// Sin objetivo (en los menús) da vueltas lentas por el espacio.
public class CameraFollow : MonoBehaviour
{
    public Transform objetivo;
    public float distancia = 8f;
    public float altura = 1.5f;
    public float sensibilidad = 3f;

    private float yaw;
    private float pitch = 20f;

    void LateUpdate()
    {
        if (objetivo == null)
        {
            yaw += 8f * Time.unscaledDeltaTime;
            Quaternion giro = Quaternion.Euler(15f, yaw, 0f);
            transform.position = new Vector3(0f, 8f, 15f) - giro * Vector3.forward * 35f;
            transform.rotation = giro;
            return;
        }

        if (Time.timeScale > 0f)
        {
            Vector2 raton = Entrada.Raton();
            yaw += raton.x * sensibilidad;
            pitch = Mathf.Clamp(pitch - raton.y * sensibilidad, -10f, 60f);
        }

        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 centro = objetivo.position + Vector3.up * altura;
        transform.position = centro - rot * Vector3.forward * distancia;
        transform.LookAt(centro);
    }
}
