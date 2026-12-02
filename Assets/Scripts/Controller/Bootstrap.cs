using UnityEngine;

// CONTROLADOR: arranca el juego solo al darle Play, en cualquier escena.
public static class Bootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Iniciar()
    {
        if (Object.FindAnyObjectByType<GameController>() != null) return;
        new GameObject("GameManager").AddComponent<GameController>();
    }
}
