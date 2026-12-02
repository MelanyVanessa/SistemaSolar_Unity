using UnityEngine;

// VISTA: chispas que salen volando cuando se recolecta un planeta.
public static class Efectos
{
    public static void Destello(Vector3 posicion, Color color)
    {
        for (int i = 0; i < 14; i++)
        {
            GameObject chispa = LevelBuilder.Crear(PrimitiveType.Sphere, posicion, Vector3.one * 0.3f, color, null, false);
            chispa.AddComponent<Chispa>().direccion = Random.onUnitSphere * Random.Range(3f, 6f);
        }
    }
}

public class Chispa : MonoBehaviour
{
    public Vector3 direccion;
    private float vida = 0.8f;

    void Update()
    {
        vida -= Time.deltaTime;
        transform.position += direccion * Time.deltaTime;
        transform.localScale = Vector3.one * 0.3f * Mathf.Max(vida / 0.8f, 0f);
        if (vida <= 0f) Destroy(gameObject);
    }
}
