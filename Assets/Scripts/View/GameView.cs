using System;
using System.Collections.Generic;
using UnityEngine;

public enum Pantalla { Menu, Jugando, Pausa, Final }

// VISTA: dibuja todas las pantallas (menú, HUD, ficha, pausa, final) y reproduce el sonido.
// No conoce las reglas del juego: solo muestra lo que el controlador le pide y avisa de los botones.
public class GameView : MonoBehaviour
{
    public event Action OnJugar;
    public event Action OnSalir;
    public event Action OnMenu;
    public event Action OnContinuar;

    public Pantalla pantalla = Pantalla.Menu;

    private string nombreNivel = "";
    private string contador = "";
    private string mensaje = "";
    private float mensajeHasta;
    private PlanetInfo ficha;
    private float fichaHasta;
    private string textoFinal = "";

    private AudioSource audioFuente;
    private AudioClip sonidoPlaneta;
    private GUIStyle titulo, texto, textoIzq, grande, grandeIzq, boton, caja, oscuro;

    void Awake()
    {
        audioFuente = gameObject.AddComponent<AudioSource>();
        sonidoPlaneta = CrearSonido();
    }

    // ---------- Lo que el controlador le pide mostrar ----------

    public void MostrarNivel(string nombre) { nombreNivel = nombre; }

    public void MostrarContador(int recolectados, int total) { contador = "Planetas: " + recolectados + "/" + total; }

    public void MostrarMensaje(string texto, float segundos)
    {
        mensaje = texto;
        mensajeHasta = Time.time + segundos;
    }

    public void MostrarFicha(PlanetInfo planeta)
    {
        ficha = planeta;
        fichaHasta = Time.time + 6f;
        audioFuente.PlayOneShot(sonidoPlaneta);
    }

    public void OcultarFicha() { ficha = null; }

    public void MostrarFinal(List<PlanetInfo> planetas)
    {
        textoFinal = "Encontraste " + planetas.Count + " planetas:\n\n";
        foreach (PlanetInfo p in planetas) textoFinal += p.nombre + "  -  " + p.tipo + "\n";
    }

    // ---------- Dibujo ----------

    void OnGUI()
    {
        CrearEstilos();
        float s = Screen.height / 720f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f));
        float w = Screen.width / s;
        const float h = 720f;

        if (pantalla == Pantalla.Menu)
        {
            GUI.Label(new Rect(0, 100, w, 80), "Sistema Solar: Misión Planetaria", titulo);
            GUI.Label(new Rect(w / 2 - 420, 200, 840, 200),
                "Eres un astronauta. Salta por las plataformas y encuentra\nlos 8 planetas escondidos en 3 niveles.\n\n" +
                "WASD: caminar     Espacio: saltar\nRatón: mover la cámara     Esc: pausa", texto);
            if (GUI.Button(new Rect(w / 2 - 150, 430, 300, 70), "JUGAR", boton) && OnJugar != null) OnJugar();
            if (GUI.Button(new Rect(w / 2 - 150, 515, 300, 70), "SALIR", boton) && OnSalir != null) OnSalir();
            return;
        }

        if (pantalla == Pantalla.Final)
        {
            GUI.Box(new Rect(0, 0, w, h), GUIContent.none, oscuro);
            GUI.Label(new Rect(0, 60, w, 80), "¡Misión cumplida!", titulo);
            GUI.Label(new Rect(w / 2 - 300, 170, 600, 380), textoFinal, texto);
            if (GUI.Button(new Rect(w / 2 - 170, 580, 340, 70), "VOLVER AL MENÚ", boton) && OnMenu != null) OnMenu();
            return;
        }

        // HUD (jugando o en pausa)
        GUI.Box(new Rect(10, 10, 420, 100), GUIContent.none, caja);
        GUI.Label(new Rect(25, 15, 400, 40), nombreNivel, textoIzq);
        GUI.Label(new Rect(25, 52, 400, 50), contador, grandeIzq);

        if (mensaje != "" && Time.time < mensajeHasta)
        {
            GUI.Box(new Rect(w / 2 - 450, h - 110, 900, 70), GUIContent.none, caja);
            GUI.Label(new Rect(w / 2 - 450, h - 110, 900, 70), mensaje, grande);
        }

        if (ficha != null && Time.time < fichaHasta)
        {
            GUI.Box(new Rect(w - 480, 10, 470, 320), GUIContent.none, caja);
            GUI.Label(new Rect(w - 460, 20, 430, 60), "¡" + ficha.nombre + "!", titulo);
            GUI.Label(new Rect(w - 460, 90, 430, 40), ficha.tipo, grandeIzq);
            GUI.Label(new Rect(w - 460, 140, 430, 180), ficha.dato, textoIzq);
        }

        if (pantalla == Pantalla.Pausa)
        {
            GUI.Box(new Rect(0, 0, w, h), GUIContent.none, oscuro);
            GUI.Label(new Rect(0, 160, w, 80), "PAUSA", titulo);
            if (GUI.Button(new Rect(w / 2 - 170, 300, 340, 70), "CONTINUAR", boton) && OnContinuar != null) OnContinuar();
            if (GUI.Button(new Rect(w / 2 - 170, 385, 340, 70), "MENÚ PRINCIPAL", boton) && OnMenu != null) OnMenu();
        }
    }

    void CrearEstilos()
    {
        if (titulo != null) return;

        titulo = Estilo(GUI.skin.label, 48, TextAnchor.MiddleCenter, new Color(1f, 0.9f, 0.3f));
        titulo.fontStyle = FontStyle.Bold;
        texto = Estilo(GUI.skin.label, 28, TextAnchor.UpperCenter, Color.white);
        textoIzq = Estilo(GUI.skin.label, 26, TextAnchor.UpperLeft, Color.white);
        grande = Estilo(GUI.skin.label, 32, TextAnchor.MiddleCenter, new Color(1f, 0.9f, 0.3f));
        grandeIzq = Estilo(GUI.skin.label, 34, TextAnchor.UpperLeft, new Color(0.5f, 0.9f, 1f));
        grandeIzq.fontStyle = FontStyle.Bold;
        boton = Estilo(GUI.skin.button, 32, TextAnchor.MiddleCenter, Color.white);
        boton.fontStyle = FontStyle.Bold;

        caja = new GUIStyle(GUI.skin.box);
        caja.normal.background = Fondo(new Color(0.05f, 0.05f, 0.15f, 0.85f));
        oscuro = new GUIStyle(GUI.skin.box);
        oscuro.normal.background = Fondo(new Color(0f, 0f, 0.05f, 0.75f));
    }

    static GUIStyle Estilo(GUIStyle baseEstilo, int tam, TextAnchor alineacion, Color color)
    {
        GUIStyle e = new GUIStyle(baseEstilo);
        e.fontSize = tam;
        e.alignment = alineacion;
        e.wordWrap = true;
        e.normal.textColor = color;
        e.hover.textColor = color;
        return e;
    }

    static Texture2D Fondo(Color color)
    {
        Texture2D t = new Texture2D(1, 1);
        t.SetPixel(0, 0, color);
        t.Apply();
        return t;
    }

    // Sonido "brillante" generado por código (no hace falta ningún archivo de audio)
    static AudioClip CrearSonido()
    {
        const int frecuencia = 44100;
        int muestras = frecuencia * 4 / 10;
        float[] datos = new float[muestras];
        float fase = 0f;
        for (int i = 0; i < muestras; i++)
        {
            float t = (float)i / muestras;
            fase += 2f * Mathf.PI * Mathf.Lerp(600f, 1400f, t) / frecuencia;
            datos[i] = Mathf.Sin(fase) * (1f - t) * 0.4f;
        }
        AudioClip clip = AudioClip.Create("Planeta", muestras, 1, frecuencia, false);
        clip.SetData(datos, 0);
        return clip;
    }
}
