using System.ComponentModel;
using AvengersMcp.Datos;
using AvengersMcp.Modelos;
using ModelContextProtocol.Server;

namespace AvengersMcp.Tools;

/// <summary>
/// Tools = acciones que el modelo puede invocar.
/// El nombre, la descripción y el JSON Schema se generan a partir del método.
/// </summary>
public sealed class HeroesTools
{
    [McpServerTool(Name = "listar_heroes", Title = "Listar héroes", ReadOnly = true, UseStructuredContent = true)]
    [Description("Lista los héroes del roster, opcionalmente filtrados por equipo y disponibilidad.")]
    public static IEnumerable<Heroe> ListarHeroes(
        CuartelGeneral cuartel, // ← inyectado desde DI, no aparece en el schema
        [Description("Equipo a filtrar. Si se omite, devuelve todos.")] Equipo? equipo = null,
        [Description("Si es true, solo devuelve héroes disponibles para una misión.")] bool soloDisponibles = false)
    {
        return cuartel.Heroes
            .Where(h => equipo is null || h.Equipo == equipo)
            .Where(h => !soloDisponibles || h.Estado == EstadoHeroe.Disponible);
    }

    [McpServerTool(Name = "obtener_ficha_heroe", Title = "Ficha de héroe", ReadOnly = true)]
    [Description("Devuelve la ficha completa de un héroe buscando por nombre, alias o id.")]
    public static string ObtenerFicha(
        CuartelGeneral cuartel,
        [Description("Nombre, alias o id del héroe. Ej: 'Thor', 'Black Panther', 'reed'.")] string heroe)
    {
        // C# 15: switch exhaustivo sobre un union type → el compilador
        // garantiza que cubrimos todos los casos.
        return cuartel.Buscar(heroe) switch
        {
            Heroe h => $"""
                🦸 {h.Alias} — {h.Nombre}
                Equipo: {h.Equipo} · Universo: {h.Universo}
                Poder: {h.NivelDePoder}/100 · Estado: {h.Estado}
                Especialidades: {string.Join(", ", h.Especialidades)}
                "{h.Frase}"
                """,

            HeroeNoEncontrado nf when nf.Sugerencias.Length > 0 =>
                $"No hay registros de '{nf.Busqueda}'. ¿Quisiste decir: {string.Join(", ", nf.Sugerencias)}?",

            HeroeNoEncontrado nf =>
                $"No hay registros de '{nf.Busqueda}' en ningún universo conocido."
        };
    }
}
