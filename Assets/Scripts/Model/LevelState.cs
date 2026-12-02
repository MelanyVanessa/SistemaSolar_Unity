using System;
using System.Collections.Generic;

// MODELO: estado del nivel y sus reglas.
// Regla 1: un planeta solo se recolecta una vez.
// Regla 2: el nivel termina cuando se recolectan todos sus planetas.
public class LevelState
{
    public event Action<PlanetInfo> OnPlanetCollected;
    public event Action OnLevelCompleted;

    private readonly HashSet<string> recolectados = new HashSet<string>();

    public int Total { get; private set; }
    public int Recolectados { get { return recolectados.Count; } }

    public LevelState(int total)
    {
        Total = total;
    }

    public bool Recolectar(PlanetInfo planeta)
    {
        if (!recolectados.Add(planeta.nombre)) return false; // ya estaba recolectado

        GameProgress.Registrar(planeta);
        if (OnPlanetCollected != null) OnPlanetCollected(planeta);
        if (Recolectados >= Total && OnLevelCompleted != null) OnLevelCompleted();
        return true;
    }
}
