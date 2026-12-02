using UnityEngine;

// CONTROLADOR: al pasar por aquí, este se vuelve el punto de reaparición.
public class CheckpointController : MonoBehaviour
{
    public Renderer marca;

    void OnTriggerEnter(Collider otro)
    {
        PlayerController jugador = otro.GetComponent<PlayerController>();
        if (jugador == null) return;

        jugador.SetCheckpoint(transform.position + Vector3.up * 1.1f);
        if (marca != null) marca.material.color = new Color(1f, 0.9f, 0.2f); // se pone amarillo
    }
}
