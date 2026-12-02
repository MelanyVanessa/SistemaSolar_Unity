using System.Collections.Generic;
using UnityEngine;

// CONTROLADOR: construye por código el espacio, los 3 niveles y el astronauta.
// (Así no hay que armar nada a mano en el editor de Unity.)
public static class LevelBuilder
{
    static readonly Color colorPlataforma = new Color(0.45f, 0.45f, 0.75f);
    static readonly Color colorEscalera = new Color(0.6f, 0.45f, 0.85f);
    static readonly Color colorOrbita = new Color(1f, 0.6f, 0.2f);
    static readonly Color colorSecreto = new Color(0.22f, 0.22f, 0.32f);
    static readonly Color colorAsteroide = new Color(0.45f, 0.38f, 0.32f);

    static readonly Dictionary<string, Color> coloresPlaneta = new Dictionary<string, Color>
    {
        { "Mercurio", new Color(0.65f, 0.62f, 0.6f) },
        { "Venus",    new Color(0.95f, 0.78f, 0.4f) },
        { "Tierra",   new Color(0.2f, 0.5f, 1f) },
        { "Marte",    new Color(0.9f, 0.3f, 0.12f) },
        { "Júpiter",  new Color(0.88f, 0.68f, 0.48f) },
        { "Saturno",  new Color(0.95f, 0.86f, 0.55f) },
        { "Urano",    new Color(0.5f, 0.92f, 0.92f) },
        { "Neptuno",  new Color(0.2f, 0.35f, 1f) },
    };

    static Transform raiz;
    static Material materialBase;

    // ---------- Espacio (cámara, luz, estrellas) ----------

    public static CameraFollow PrepararEspacio()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            cam = go.AddComponent<Camera>();
            go.AddComponent<AudioListener>();
        }
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.01f, 0.01f, 0.05f);
        cam.farClipPlane = 500f;

        if (Object.FindAnyObjectByType<Light>() == null)
        {
            Light sol = new GameObject("Sol").AddComponent<Light>();
            sol.type = LightType.Directional;
            sol.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.4f, 0.4f, 0.5f);

        Transform estrellas = new GameObject("Estrellas").transform;
        for (int i = 0; i < 250; i++)
        {
            Vector3 pos = Random.onUnitSphere * Random.Range(120f, 200f);
            Crear(PrimitiveType.Sphere, pos, Vector3.one * Random.Range(0.4f, 1.1f), Color.white, estrellas, false);
        }

        CameraFollow seguir = cam.GetComponent<CameraFollow>();
        return seguir != null ? seguir : cam.gameObject.AddComponent<CameraFollow>();
    }

    // ---------- Niveles ----------

    public static PlayerController Construir(int nivel, Transform padre)
    {
        raiz = padre;
        PlanetInfo[] p = LevelData.Niveles[nivel].planetas;

        if (nivel == 0) Nivel1(p);
        else if (nivel == 1) Nivel2(p);
        else Nivel3(p);

        return CrearAstronauta(new Vector3(0f, 1.1f, 0f));
    }

    static void Nivel1(PlanetInfo[] p)
    {
        Plataforma(0, 0, 0, 8);
        Plataforma(0, 0, 8, 4);

        // Mercurio escondido detrás de un asteroide
        Plataforma(0, 0, 14, 6);
        Checkpoint(0, 0, 11.5f);
        Asteroide(0, 0, 13.5f, 2.5f);
        Planeta(p[0], 0, 0, 16f, 0.8f);

        // Venus en lo alto de una escalera flotante
        Escalera(6, 1.2f, 14, 1, 0, 4);
        Planeta(p[1], 18, 4.8f, 14, 1.1f);

        // Plataforma en órbita hacia la isla de la Tierra
        Orbita(0, 0, 21, 2.5f, 35);
        Plataforma(0, 0, 28, 6);
        Checkpoint(1.5f, 0, 26.5f);
        Planeta(p[2], 0, 0, 29.5f, 1.2f);

        // Marte en un camino secreto (oscuro) a la izquierda
        Plataforma(-6, 0.6f, 28, 2.5f, 2.5f, colorSecreto);
        Plataforma(-10, 1.2f, 31, 2.5f, 2.5f, colorSecreto);
        Plataforma(-13, 1.8f, 35, 2.5f, 2.5f, colorSecreto);
        Planeta(p[3], -13, 1.8f, 35, 1f);
    }

    static void Nivel2(PlanetInfo[] p)
    {
        Plataforma(0, 0, 0, 8);
        Escalera(0, 1.2f, 7, 0, 1, 3);
        Plataforma(0, 3.6f, 23, 8);
        Checkpoint(0, 3.6f, 21);

        // Júpiter en lo alto de una escalera
        Escalera(7, 4.8f, 23, 1, 0, 4);
        Planeta(p[0], 19, 8.4f, 23, 2.2f);

        // Saturno detrás de asteroides, al otro lado de una órbita
        Orbita(0, 3.6f, 32.5f, 2.5f, 40);
        Plataforma(0, 3.6f, 41, 6);
        Checkpoint(0, 3.6f, 38.8f);
        Asteroide(-1.2f, 3.6f, 39.8f, 1.6f);
        Asteroide(1.2f, 3.6f, 39.8f, 1.6f);
        Planeta(p[1], 0, 3.6f, 42.5f, 1.8f, true);
    }

    static void Nivel3(PlanetInfo[] p)
    {
        Plataforma(0, 0, 0, 8);

        // Urano detrás de un asteroide
        Orbita(0, 0, 8.5f, 2.5f, 35);
        Plataforma(0, 0, 16, 5);
        Checkpoint(-1.5f, 0, 14.5f);
        Asteroide(0, 0, 15.5f, 2.2f);
        Planeta(p[0], 0, 0, 17.6f, 1.3f);

        // Neptuno arriba de una escalera larga
        Orbita(0, 0, 23.5f, 2.5f, -35);
        Plataforma(0, 0, 31, 5);
        Checkpoint(0, 0, 30);
        Escalera(-5, 1.2f, 31, -1, 0, 3);
        Escalera(-13, 4.8f, 35, 0, 1, 2);
        Planeta(p[1], -13, 6f, 39, 1.3f);
    }

    // ---------- Piezas ----------

    // yArriba = altura de la superficie donde se camina
    static GameObject Plataforma(float x, float yArriba, float z, float ancho, float fondo = 0f, Color? color = null)
    {
        if (fondo <= 0f) fondo = ancho;
        return Crear(PrimitiveType.Cube, new Vector3(x, yArriba - 0.25f, z), new Vector3(ancho, 0.5f, fondo),
            color ?? colorPlataforma, raiz, true);
    }

    static void Escalera(float x, float y, float z, int dx, int dz, int escalones)
    {
        for (int k = 0; k < escalones; k++)
            Plataforma(x + dx * 4f * k, y + 1.2f * k, z + dz * 4f * k, 3f, 3f, colorEscalera);
    }

    static void Orbita(float cx, float yArriba, float cz, float radio, float velocidad)
    {
        GameObject go = Plataforma(cx + radio, yArriba, cz, 3f, 3f, colorOrbita);
        go.name = "Plataforma en órbita";
        go.AddComponent<OrbitPlatform>().Configurar(new Vector3(cx, yArriba - 0.25f, cz), radio, velocidad);
    }

    static void Asteroide(float x, float yArriba, float z, float tam)
    {
        GameObject go = Crear(PrimitiveType.Sphere, new Vector3(x, yArriba + tam * 0.42f, z),
            new Vector3(tam, tam * 0.85f, tam), colorAsteroide, raiz, true);
        go.name = "Asteroide";
        go.transform.rotation = Random.rotation;
    }

    static void Planeta(PlanetInfo info, float x, float yArriba, float z, float tam, bool anillo = false)
    {
        Color c = coloresPlaneta[info.nombre];
        GameObject go = Crear(PrimitiveType.Sphere, new Vector3(x, yArriba + 1.3f, z), Vector3.one * tam, c, raiz, true);
        go.name = info.nombre;
        go.GetComponent<Collider>().isTrigger = true;
        go.AddComponent<Rigidbody>().isKinematic = true;

        CollectController recolectable = go.AddComponent<CollectController>();
        recolectable.info = info;
        recolectable.color = c;

        Light brillo = new GameObject("Brillo").AddComponent<Light>();
        brillo.type = LightType.Point;
        brillo.color = c;
        brillo.range = 5f;
        brillo.intensity = 2f;
        brillo.transform.SetParent(go.transform, false);

        if (anillo)
        {
            GameObject a = Crear(PrimitiveType.Cylinder, Vector3.zero, new Vector3(2f, 0.02f, 2f),
                new Color(0.85f, 0.75f, 0.5f), go.transform, false);
            a.transform.localRotation = Quaternion.Euler(20f, 0f, 0f);
        }
    }

    static void Checkpoint(float x, float yArriba, float z)
    {
        GameObject go = new GameObject("Checkpoint");
        go.transform.SetParent(raiz, false);
        go.transform.localPosition = new Vector3(x, yArriba, z);

        BoxCollider zona = go.AddComponent<BoxCollider>();
        zona.isTrigger = true;
        zona.center = new Vector3(0f, 1.5f, 0f);
        zona.size = new Vector3(4f, 3f, 4f);
        go.AddComponent<Rigidbody>().isKinematic = true;

        GameObject marca = Crear(PrimitiveType.Cylinder, new Vector3(0f, 0.03f, 0f), new Vector3(1.6f, 0.03f, 1.6f),
            new Color(0.2f, 1f, 0.4f), go.transform, false);
        go.AddComponent<CheckpointController>().marca = marca.GetComponent<Renderer>();
    }

    static PlayerController CrearAstronauta(Vector3 pos)
    {
        GameObject go = Crear(PrimitiveType.Capsule, pos, Vector3.one, Color.white, raiz, false);
        go.name = "Astronauta";
        Crear(PrimitiveType.Cube, new Vector3(0f, 0.45f, 0.35f), new Vector3(0.6f, 0.3f, 0.4f), new Color(0.1f, 0.3f, 0.8f), go.transform, false); // visor
        Crear(PrimitiveType.Cube, new Vector3(0f, 0.15f, -0.45f), new Vector3(0.6f, 0.7f, 0.3f), new Color(0.7f, 0.7f, 0.75f), go.transform, false); // mochila
        go.AddComponent<CharacterController>();
        return go.AddComponent<PlayerController>();
    }

    // ---------- Ayudas ----------

    public static GameObject Crear(PrimitiveType tipo, Vector3 posLocal, Vector3 escala, Color color, Transform padre, bool conCollider)
    {
        GameObject go = GameObject.CreatePrimitive(tipo);
        go.transform.SetParent(padre, false);
        go.transform.localPosition = posLocal;
        go.transform.localScale = escala;
        if (!conCollider) Object.DestroyImmediate(go.GetComponent<Collider>());
        Pintar(go, color);
        return go;
    }

    public static void Pintar(GameObject go, Color color)
    {
        Renderer r = go.GetComponent<Renderer>();
        if (materialBase == null) materialBase = r.sharedMaterial;
        Material m = new Material(materialBase);
        m.color = color;
        r.sharedMaterial = m;
    }
}
