using System.ComponentModel;
using AvengersMcp.Datos;
using AvengersMcp.Modelos;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace AvengersMcp.Tools;

public sealed class MultiversoTools
{
    [McpServerTool(Name = "escanear_multiverso", Title = "Escanear multiverso", ReadOnly = true, UseStructuredContent = true)]
    [Description("Detecta las incursiones activas de Doctor Doom en el multiverso, ordenadas por nivel de amenaza.")]
    public static IEnumerable<Incursion> EscanearMultiverso(
        CuartelGeneral cuartel,
        // MCP 2026-07-28: el valor se replica como header HTTP "Mcp-Param-Universo",
        // así un gateway o load balancer puede rutear sin parsear el JSON-RPC.
        [McpHeader("Universo")]
        [Description("Universo a escanear, ej: 'Tierra-616'. Si se omite, escanea todo el multiverso.")]
        string? universo = null)
    {
        return cuartel.Incursiones
            .Where(i => universo is null || i.Universo.Equals(universo, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(i => i.Nivel);
    }

    [McpServerTool(Name = "armar_escuadron", Title = "Armar escuadrón", ReadOnly = true, UseStructuredContent = true)]
    [Description("Arma el mejor escuadrón disponible para enfrentar una incursión, priorizando especialistas en el tipo de amenaza.")]
    public static Escuadron ArmarEscuadron(
        CuartelGeneral cuartel,
        [Description("Id de la incursión, ej: 'inc-002'.")] string incursionId,
        [Description("Cantidad de héroes del escuadrón (1 a 6).")] int tamanio = 4)
    {
        var incursion = cuartel.ObtenerIncursion(incursionId)
            ?? throw new McpException($"No existe la incursión '{incursionId}'. Usa escanear_multiverso primero.");

        return cuartel.ArmarEscuadron(incursion, Math.Clamp(tamanio, 1, 6));
    }
}
