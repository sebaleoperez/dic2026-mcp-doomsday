using System.Collections.Concurrent;
using AvengersMcp.Modelos;

namespace AvengersMcp.Datos;

/// <summary>
/// "Base de datos" en memoria del cuartel general. En la vida real esto sería
/// tu API, tu base de datos o tu sistema legacy: lo que quieras exponerle a un agente.
/// </summary>
public sealed class CuartelGeneral
{
    // Roster = los personajes que aparecen en el póster de la película.
    private readonly ConcurrentDictionary<string, Heroe> _heroes = new(
        new Heroe[]
        {
            // Avengers
            new("thor",     "Thor Odinson",      "Thor",                  Equipo.Avengers,      "Tierra-616",     95, [TipoAmenaza.Cosmica, TipoAmenaza.Fisica],      EstadoHeroe.Disponible,    "¡Traigan a Doom!"),
            new("sam",      "Sam Wilson",        "Capitán América",       Equipo.Avengers,      "Tierra-616",     78, [TipoAmenaza.Fisica, TipoAmenaza.Tecnologica],  EstadoHeroe.Disponible,    "El escudo ahora es mío."),
            new("ant-man",  "Scott Lang",        "Ant-Man",               Equipo.Avengers,      "Tierra-616",     74, [TipoAmenaza.Tecnologica, TipoAmenaza.Cosmica], EstadoHeroe.Recuperandose, "Volví del Reino Cuántico. Otra vez."),
            new("loki",     "Loki Laufeyson",    "Dios de las Historias", Equipo.Avengers,      "Fin del Tiempo", 97, [TipoAmenaza.Mistica, TipoAmenaza.Cosmica],     EstadoHeroe.Disponible,    "Glorioso propósito."),
            // Wakanda
            new("shuri",    "Shuri",             "Black Panther",         Equipo.Wakanda,       "Tierra-616",     84, [TipoAmenaza.Tecnologica, TipoAmenaza.Mistica], EstadoHeroe.Disponible,    "Wakanda por siempre."),
            // Los 4 Fantásticos
            new("reed",     "Reed Richards",     "Mr. Fantástico",        Equipo.FantasticFour, "Tierra-828",     86, [TipoAmenaza.Tecnologica, TipoAmenaza.Cosmica], EstadoHeroe.Disponible,    "Tengo una teoría."),
            new("sue",      "Sue Storm",         "Mujer Invisible",       Equipo.FantasticFour, "Tierra-828",     88, [TipoAmenaza.Cosmica, TipoAmenaza.Fisica],      EstadoHeroe.Disponible,    "No me vas a ver venir."),
            new("johnny",   "Johnny Storm",      "Antorcha Humana",       Equipo.FantasticFour, "Tierra-828",     80, [TipoAmenaza.Cosmica],                          EstadoHeroe.Disponible,    "¡Llamas a mí!"),
            new("ben",      "Ben Grimm",         "La Mole",               Equipo.FantasticFour, "Tierra-828",     84, [TipoAmenaza.Fisica],                           EstadoHeroe.Disponible,    "¡Es hora de golpear!"),
            // X-Men
            new("cyclops",  "Scott Summers",     "Cíclope",               Equipo.XMen,          "Tierra-10005",   88, [TipoAmenaza.Fisica, TipoAmenaza.Cosmica],      EstadoHeroe.Disponible,    "X-Men, a mí."),
            new("beast",    "Hank McCoy",        "Bestia",                Equipo.XMen,          "Tierra-10005",   82, [TipoAmenaza.Tecnologica, TipoAmenaza.Fisica],  EstadoHeroe.Disponible,    "Cielos, qué situación."),
            new("mystique", "Raven Darkhölme",   "Mística",               Equipo.XMen,          "Tierra-10005",   76, [TipoAmenaza.Fisica],                           EstadoHeroe.Disponible,    "Nadie es quien parece."),
            new("gambit",   "Remy LeBeau",       "Gambito",               Equipo.XMen,          "Tierra-10005",   78, [TipoAmenaza.Fisica],                           EstadoHeroe.EnMision,      "Ten fe, mon ami."),
            new("magneto",  "Erik Lehnsherr",    "Magneto",               Equipo.XMen,          "Tierra-10005",   93, [TipoAmenaza.Tecnologica, TipoAmenaza.Fisica],  EstadoHeroe.Disponible,    "Doom está hecho de metal."),
            new("xavier",   "Charles Xavier",    "Profesor X",            Equipo.XMen,          "Tierra-10005",   90, [TipoAmenaza.Mistica],                          EstadoHeroe.Disponible,    "La mente es el arma más poderosa."),
        }.ToDictionary(h => h.Id));

    private readonly IReadOnlyList<Incursion> _incursiones =
    [
        new("inc-001", "Asedio de Doombots en Nueva York", "Tierra-616",   TipoAmenaza.Fisica,      6, "Cientos de Doombots toman Manhattan. Es una distracción."),
        new("inc-002", "Ruptura del Reino Cuántico",        "Tierra-828",   TipoAmenaza.Cosmica,     8, "Doom abre una grieta cuántica que devora la Tierra-828."),
        new("inc-003", "Kamar-Taj invertido",               "Tierra-10005", TipoAmenaza.Mistica,     7, "Doom corrompe los hechizos de los hechiceros supremos."),
        new("inc-004", "Latveria Prime",                    "Tierra-616",   TipoAmenaza.Tecnologica, 9, "La armadura de Doom se integra con toda la red de Latveria."),
        new("inc-005", "El Trono del Mundo de Batalla",     "Multiverso",   TipoAmenaza.Mistica,    10, "Doom intenta fusionar todos los universos en uno solo, bajo su mando."),
    ];

    public IEnumerable<Heroe> Heroes => _heroes.Values.OrderByDescending(h => h.NivelDePoder);

    public IReadOnlyList<Incursion> Incursiones => _incursiones;

    public Incursion? ObtenerIncursion(string id) =>
        _incursiones.FirstOrDefault(i => i.Id.Equals(id, StringComparison.OrdinalIgnoreCase));

    /// <summary>Busca por id, nombre o alias. Devuelve un union type de C# 15.</summary>
    public ResultadoBusqueda Buscar(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            return new HeroeNoEncontrado(texto, []);

        var heroe = _heroes.Values.FirstOrDefault(h =>
            h.Id.Equals(texto, StringComparison.OrdinalIgnoreCase) ||
            h.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
            h.Alias.Contains(texto, StringComparison.OrdinalIgnoreCase));

        if (heroe is not null)
            return heroe;

        var sugerencias = _heroes.Values
            .Where(h => h.Alias.StartsWith(texto[..1], StringComparison.OrdinalIgnoreCase))
            .Select(h => h.Alias)
            .ToArray();

        return new HeroeNoEncontrado(texto, sugerencias);
    }

    public Escuadron ArmarEscuadron(Incursion incursion, int tamanio)
    {
        var miembros = _heroes.Values
            .Where(h => h.Estado == EstadoHeroe.Disponible)
            .Select(h =>
            {
                var especialista = h.Especialidades.Contains(incursion.Tipo);
                return new MiembroEscuadron(h.Id, h.Alias, h.NivelDePoder + (especialista ? 25 : 0), especialista);
            })
            .OrderByDescending(m => m.Puntaje)
            .Take(tamanio)
            .ToArray();

        var poder = miembros.Sum(m => m.Puntaje);
        var probabilidad = Math.Clamp(poder * 100 / (incursion.Nivel * 60), 5, 99);

        var recomendacion = probabilidad switch
        {
            >= 85 => "Victoria probable. Desplegar de inmediato.",
            >= 60 => "Pelea pareja. Considerar sumar un especialista más.",
            _     => "Doom tiene ventaja. Activar el Protocolo Doomsday."
        };

        return new Escuadron(incursion.Id, incursion.Nombre, miembros, probabilidad, recomendacion);
    }

    public bool Existe(string id) => _heroes.ContainsKey(id);

    public void MarcarEnMision(IEnumerable<string> ids)
    {
        foreach (var id in ids)
            _heroes.AddOrUpdate(id, _ => throw new KeyNotFoundException(id),
                                (_, h) => h with { Estado = EstadoHeroe.EnMision });
    }
}
