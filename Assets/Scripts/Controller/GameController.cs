using System.Collections;
using UnityEngine;

// CONTROLADOR: coordina el Modelo (LevelState, GameProgress) y la Vista (GameView).
public class GameController : MonoBehaviour
{
    public static GameController Instance { get; private set; }

    private GameView vista;
    private CameraFollow camara;
    private LevelState nivel;
    private GameObject raizNivel;

    void Awake()
    {
        Instance = this;
        vista = gameObject.AddComponent<GameView>();
        vista.OnJugar += Jugar;
        vista.OnSalir += Salir;
        vista.OnMenu += IrAlMenu;
        vista.OnContinuar += Continuar;

        camara = LevelBuilder.PrepararEspacio();
        IrAlMenu();
    }

    void Update()
    {
        if (!Entrada.Pausa()) return;
        if (vista.pantalla == Pantalla.Jugando) Pausar();
        else if (vista.pantalla == Pantalla.Pausa) Continuar();
    }

    // ---------- Flujo del juego ----------

    void Jugar()
    {
        GameProgress.Reiniciar();
        CargarNivel(0);
    }

    void CargarNivel(int indice)
    {
        Limpiar();
        GameProgress.NivelActual = indice;
        LevelInfo datos = LevelData.Niveles[indice];

        raizNivel = new GameObject("Nivel " + (indice + 1));
        PlayerController jugador = LevelBuilder.Construir(indice, raizNivel.transform);
        jugador.OnPlayerFell += AlCaer;
        camara.objetivo = jugador.transform;

        nivel = new LevelState(datos.planetas.Length);
        nivel.OnPlanetCollected += AlRecolectar;
        nivel.OnLevelCompleted += AlCompletar;

        vista.MostrarNivel(datos.nombre);
        vista.MostrarContador(0, nivel.Total);
        vista.MostrarMensaje(indice == 0
            ? "WASD: caminar   Espacio: saltar   Ratón: cámara   Esc: pausa"
            : "¡Encuentra los planetas escondidos!", 6f);
        vista.pantalla = Pantalla.Jugando;
        BloquearCursor(true);
    }

    // Lo llama CollectController (puente entre Unity y el Modelo)
    public bool RecolectarPlaneta(PlanetInfo planeta)
    {
        return nivel != null && nivel.Recolectar(planeta);
    }

    void AlRecolectar(PlanetInfo planeta)
    {
        vista.MostrarContador(nivel.Recolectados, nivel.Total);
        vista.MostrarFicha(planeta);
    }

    void AlCaer()
    {
        vista.MostrarMensaje("¡Cuidado! Vuelves al último punto de control", 3f);
    }

    void AlCompletar()
    {
        StartCoroutine(PasarDeNivel());
    }

    IEnumerator PasarDeNivel()
    {
        vista.MostrarMensaje("¡Nivel completado!", 6f);
        yield return new WaitForSeconds(6f);

        int siguiente = GameProgress.NivelActual + 1;
        if (siguiente < LevelData.Niveles.Length) CargarNivel(siguiente);
        else MostrarFinal();
    }

    void MostrarFinal()
    {
        Limpiar();
        vista.MostrarFinal(GameProgress.Planetas);
        vista.pantalla = Pantalla.Final;
        BloquearCursor(false);
    }

    void IrAlMenu()
    {
        Limpiar();
        vista.pantalla = Pantalla.Menu;
        BloquearCursor(false);
    }

    void Pausar()
    {
        Time.timeScale = 0f;
        vista.pantalla = Pantalla.Pausa;
        BloquearCursor(false);
    }

    void Continuar()
    {
        Time.timeScale = 1f;
        vista.pantalla = Pantalla.Jugando;
        BloquearCursor(true);
    }

    void Salir()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ---------- Utilidades ----------

    void Limpiar()
    {
        StopAllCoroutines();
        Time.timeScale = 1f;
        if (raizNivel != null) Destroy(raizNivel);
        raizNivel = null;
        nivel = null;
        camara.objetivo = null;
        vista.OcultarFicha();
        vista.MostrarMensaje("", 0f);
    }

    void BloquearCursor(bool bloquear)
    {
        Cursor.lockState = bloquear ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !bloquear;
    }
}
