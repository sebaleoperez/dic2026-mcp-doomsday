using System.ComponentModel;
using System.Text.Json.Serialization;

namespace AvengersMcp.Modelos;

[JsonConverter(typeof(JsonStringEnumConverter<Equipo>))]
public enum Equipo { Avengers, FantasticFour, XMen, Wakanda }

[JsonConverter(typeof(JsonStringEnumConverter<TipoAmenaza>))]
public enum TipoAmenaza { Mistica, Tecnologica, Cosmica, Fisica }

[JsonConverter(typeof(JsonStringEnumConverter<EstadoHeroe>))]
public enum EstadoHeroe { Disponible, EnMision, Recuperandose }

public record Heroe(
    string Id,
    string Nombre,
    string Alias,
    Equipo Equipo,
    string Universo,
    [property: Description("Nivel de poder de 1 a 100")] int NivelDePoder,
    TipoAmenaza[] Especialidades,
    EstadoHeroe Estado,
    string Frase);

public record Incursion(
    string Id,
    string Nombre,
    string Universo,
    TipoAmenaza Tipo,
    [property: Description("Nivel de amenaza de 1 a 10")] int Nivel,
    string Descripcion);

public record MiembroEscuadron(string Id, string Alias, int Puntaje, bool EsEspecialista);

public record Escuadron(
    string IncursionId,
    string Amenaza,
    MiembroEscuadron[] Miembros,
    [property: Description("Probabilidad estimada de éxito, 0 a 100")] int ProbabilidadDeExito,
    string Recomendacion);

public record ReporteDeMision(
    string CodigoMision,
    string Incursion,
    string[] Desplegados,
    string NivelDeRespuesta,
    string Estado);

// ── C# 15: union types ─────────────────────────────────────────
// Un resultado de búsqueda es un Heroe *o* un HeroeNoEncontrado. Nada más.
public record HeroeNoEncontrado(string Busqueda, string[] Sugerencias);

public union ResultadoBusqueda(Heroe, HeroeNoEncontrado);
