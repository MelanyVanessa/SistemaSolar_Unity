using UnityEngine;

// CONTROLADOR: va en cada planeta. Detecta cuando el astronauta lo toca.
public class CollectController : MonoBehaviour
{
    public PlanetInfo info;
    public Color color = Color.white;

    void Update()
    {
        transform.Rotate(0f, 30f * Time.deltaTime, 0f); // el planeta gira
    }

    void OnTriggerEnter(Collider otro)
    {
        if (otro.GetComponent<PlayerController>() == null) return;

        if (GameController.Instance.RecolectarPlaneta(info))
        {
            Efectos.Destello(transform.position, color);
            Destroy(gameObject);
        }
    }
}
