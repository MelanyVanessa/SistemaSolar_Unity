// MODELO: qué planetas tiene cada nivel y su información.
public class LevelInfo
{
    public string nombre;
    public PlanetInfo[] planetas;
}

public static class LevelData
{
    public static readonly LevelInfo[] Niveles =
    {
        new LevelInfo
        {
            nombre = "Nivel 1: Planetas rocosos",
            planetas = new[]
            {
                P("Mercurio", "Planeta rocoso", "Es el más cercano al Sol y el más pequeño. Un año allí dura solo 88 días."),
                P("Venus", "Planeta rocoso", "Es el planeta más caliente (unos 465 °C) porque sus nubes atrapan el calor."),
                P("Tierra", "Planeta rocoso", "Es nuestro hogar y el único planeta conocido con vida. ¡El 71 % es agua!"),
                P("Marte", "Planeta rocoso", "Lo llaman el planeta rojo por el óxido de hierro. Tiene el volcán más alto: el monte Olimpo."),
            }
        },
        new LevelInfo
        {
            nombre = "Nivel 2: Gigantes gaseosos",
            planetas = new[]
            {
                P("Júpiter", "Gigante gaseoso", "Es el planeta más grande. Su Gran Mancha Roja es una tormenta más grande que la Tierra."),
                P("Saturno", "Gigante gaseoso", "Es famoso por sus anillos de hielo y roca. Es tan ligero que flotaría en el agua."),
            }
        },
        new LevelInfo
        {
            nombre = "Nivel 3: Gigantes helados",
            planetas = new[]
            {
                P("Urano", "Gigante helado", "Gira \"acostado\", de lado. Es azul verdoso por el gas metano."),
                P("Neptuno", "Gigante helado", "Es el más lejano del Sol y tiene los vientos más fuertes del sistema solar."),
            }
        },
    };

    static PlanetInfo P(string nombre, string tipo, string dato)
    {
        return new PlanetInfo { nombre = nombre, tipo = tipo, dato = dato };
    }
}
