using UnityEngine;

// CONTROLADOR: plataforma que se mueve en círculo, como una órbita.
[DefaultExecutionOrder(-10)] // se mueve antes que el jugador
public class OrbitPlatform : MonoBehaviour
{
    public Vector3 Delta { get; private set; } // cuánto se movió este frame

    private Vector3 centro;
    private float radio;
    private float velocidad; // grados por segundo
    private float angulo;

    public void Configurar(Vector3 centro, float radio, float velocidad)
    {
        this.centro = centro;
        this.radio = radio;
        this.velocidad = velocidad;
    }

    void Update()
    {
        angulo += velocidad * Time.deltaTime;
        float r = angulo * Mathf.Deg2Rad;
        Vector3 nueva = centro + new Vector3(Mathf.Cos(r), 0f, Mathf.Sin(r)) * radio;
        Delta = nueva - transform.position;
        transform.position = nueva;
    }
}
