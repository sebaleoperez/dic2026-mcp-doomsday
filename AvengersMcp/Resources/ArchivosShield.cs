using System.ComponentModel;
using System.Text.Json;
using AvengersMcp.Datos;
using AvengersMcp.Modelos;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace AvengersMcp.Resources;

/// <summary>
/// Resources = contexto de solo lectura que la aplicación (o el usuario) adjunta a la conversación.
/// </summary>
[McpServerResourceType]
public sealed class ArchivosShield
{
    [McpServerResource(UriTemplate = "shield://protocolos/doomsday", Name = "protocolo_doomsday",
                       Title = "Protocolo Doomsday", MimeType = "text/markdown")]
    [Description("Procedimiento oficial para enfrentar a Doctor Doom.")]
    public static string ProtocoloDoomsday() => """
        # Protocolo Doomsday — CLASIFICADO

        1. Nunca enfrentar a Doom con un solo equipo: combinar al menos dos.
        2. Priorizar especialistas en el tipo de amenaza (místico, tecnológico, cósmico, físico).
        3. Toda incursión de nivel 9 o superior requiere autorización explícita de Nick Fury.
        4. Doom siempre tiene un plan B. Asumir que la primera incursión es una distracción.
        """;

    // Resource template: un recurso por héroe, resuelto a partir de la URI.
    [McpServerResource(UriTemplate = "shield://heroes/{id}", Name = "expediente_heroe",
                       Title = "Expediente de héroe", MimeType = "application/json")]
    [Description("Expediente completo de un héroe en formato JSON.")]
    public static string Expediente(CuartelGeneral cuartel, string id) =>
        cuartel.Buscar(id) switch
        {
            Heroe h              => JsonSerializer.Serialize(h, JsonSerializerOptions.Web),
            HeroeNoEncontrado nf => throw new McpException($"No existe el expediente '{nf.Busqueda}'.")
        };
}
