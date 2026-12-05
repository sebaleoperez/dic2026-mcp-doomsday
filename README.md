# 🛡️ Avengers MCP: Centro de Mando Anti-Doom

Servidor MCP en .NET 11 de la charla **"Construyendo servidores MCP con .NET"**.

Doctor Doom está abriendo incursiones en todo el multiverso. Este servidor le da a un agente
(Copilot, Claude, o el que uses) las herramientas para **escanear el multiverso, consultar héroes,
armar escuadrones y desplegarlos**, pidiéndole autorización a Nick Fury (o sea, a ti) antes de actuar.

## Requisitos

- .NET 11 SDK (`dotnet --version` → 11.0.x)
- VS Code con GitHub Copilot, Visual Studio, Claude Desktop/Code, o cualquier cliente MCP

## El roster: los personajes del póster

Los héroes salen del póster de *Avengers: Doomsday*: **Avengers** (Thor, Capitán América, Ant-Man, Loki),
**Wakanda** (Black Panther), **Los 4 Fantásticos** (Mr. Fantástico, Mujer Invisible, Antorcha Humana, La Mole)
y **X-Men** (Cíclope, Bestia, Mística, Gambito, Magneto, Profesor X). Son 15: Ant-Man está recuperándose y
Gambito ya está en misión, así que quedan **13 disponibles**.

## Estructura

```
demo/
├── AvengersMcp/                 ← el servidor
│   ├── Program.cs               ← stdio o HTTP según el argumento
│   ├── Tools/                   ← [McpServerTool]: acciones que el modelo invoca
│   │   ├── HeroesTools.cs       ← listar_heroes, obtener_ficha_heroe (C# 15 union types)
│   │   ├── MultiversoTools.cs   ← escanear_multiverso ([McpHeader]), armar_escuadron
│   │   └── MisionTools.cs       ← desplegar_escuadron (elicitation vía MRTR)
│   ├── Resources/               ← [McpServerResource]: contexto de solo lectura
│   ├── Prompts/                 ← [McpServerPrompt]: plantillas reutilizables
│   ├── Datos/CuartelGeneral.cs  ← "la base de datos" (en memoria)
│   └── AvengersMcp.http         ← el protocolo a mano, request por request
├── AvengersMcp.Cliente/         ← un cliente MCP en .NET que recorre todo el servidor
└── .vscode/mcp.json             ← configuración para VS Code
```

## Cómo correrlo

```bash
# Servidor remoto (Streamable HTTP, stateless) en http://localhost:5000/mcp
dotnet run --project AvengersMcp

# Servidor local (stdio)
dotnet run --project AvengersMcp -- --stdio

# Cliente .NET contra el servidor HTTP (en otra terminal)
dotnet run --project AvengersMcp.Cliente

# Cliente .NET levantando el servidor por stdio
cd AvengersMcp.Cliente && dotnet run -- --stdio
```

Para inspeccionarlo con una UI: `npx @modelcontextprotocol/inspector` (requiere Node.js).

La configuración local `.mcp.json` está excluida de Git porque puede contener rutas específicas
de cada equipo. Mantén también las credenciales en variables de entorno o secretos locales.

## Guion de la demo (≈ 8 min)

1. **Template** (1 min): `dotnet new mcpserver -t remote` → mostrar que viene en el SDK de .NET 11.
2. **Tools** (2 min): abrir `HeroesTools.cs`. Mostrar `[McpServerTool]`, `[Description]`, DI por parámetro
   y el `switch` sobre el union type `ResultadoBusqueda`.
3. **En el agente** (2 min): abrir Copilot Chat (modo Agent) con `.vscode/mcp.json` y pedir:
   - *"¿Qué incursiones de Doom hay activas?"*
   - *"Arma el mejor escuadrón para la incursión más peligrosa"*
   - *"Despliégalo"* → aparece el formulario de autorización de Nick Fury (elicitation).
4. **Resources y prompts** (1 min): adjuntar `shield://protocolos/doomsday` y correr el prompt `/briefing_de_mision`.
5. **El protocolo por dentro** (2 min): `AvengersMcp.http`:
   - request 2: headers `Mcp-Method` / `Mcp-Name` / `Mcp-Param-Universo`
   - request 3: header que no coincide → error `-32020`
   - request 4: `resultType: "input_required"` (MRTR)

## Prompts para el agente

- "¿Qué incursiones de Doom hay activas en la Tierra-616?"
- "Muéstrame la ficha de Black Panther" / "Muéstrame la ficha de Iron Man" (spoiler: ya no está 😉)
- "Arma un escuadrón de 4 para la incursión inc-005 y explícame la elección"
- "Despliega a Reed, Sue y Loki contra la ruptura del Reino Cuántico"

## Notas técnicas que aparecen en la charla

- **SDK 2.x / protocolo 2026-07-28**: HTTP es *stateless* por defecto. No hay `initialize`:
  cada request lleva versión, `clientInfo` y `clientCapabilities` en `_meta`.
- **MRTR (Multi Round-Trip Requests)**: la tool lanza `InputRequiredException` con un
  `InputRequest.ForElicitation(...)`; el cliente le pregunta al usuario y **reintenta** la misma
  llamada con `InputResponses`. No hace falta mantener sesión ni conexión abierta.
- Las capabilities del cliente para *ese* request se leen de `context.JsonRpcRequest.Context.ClientCapabilities`.
- Los mensajes de error que ve el modelo salen de `McpException`. Otras excepciones se ocultan.
- **`[McpHeader("Universo")]`** replica el argumento en el header `Mcp-Param-Universo`, para que
  un gateway pueda rutear sin parsear JSON-RPC.
- **C# 15 union types** + `System.Text.Json`: `public union ResultadoBusqueda(Heroe, HeroeNoEncontrado);`

## Publicar como paquete NuGet (opcional)

El template local (`dotnet new mcpserver`) ya trae `<PackageType>McpServer</PackageType>` y
`.mcp/server.json`. Con `dotnet pack` + `dotnet nuget push` cualquiera lo puede usar con:

```json
{ "servers": { "avengers": { "type": "stdio", "command": "dnx", "args": ["TuPaquete", "--yes"] } } }
```

> Proyecto de fans con fines educativos. Los personajes pertenecen a sus dueños.
