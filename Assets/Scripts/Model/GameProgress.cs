using System.Collections.Generic;

// MODELO: progreso de toda la partida (nivel actual y planetas recolectados).
public static class GameProgress
{
    public static int NivelActual;
    public static readonly List<PlanetInfo> Planetas = new List<PlanetInfo>();

    public static void Registrar(PlanetInfo planeta)
    {
        if (!Planetas.Exists(p => p.nombre == planeta.nombre)) Planetas.Add(planeta);
    }

    public static void Reiniciar()
    {
        NivelActual = 0;
        Planetas.Clear();
    }
}
