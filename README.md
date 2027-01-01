# ChatBot-And-AgentAI

Ejemplos de chatbot con IA construidos en .NET. El repositorio incluye una aplicación web con Blazor Server y una aplicación de consola, ambas basadas en Microsoft.Extensions.AI.

> **Estado del proyecto:** todavía estoy desarrollando este proyecto. Me baso en documentación técnica existente y aplico lo que voy aprendiendo y mis propios conocimientos para llevarlo a la práctica.

> **Propiedad:** este proyecto es mío. Lo he desarrollado a partir de documentación existente, aplicando mis conocimientos e implementando por mi cuenta lo aprendido.

## Características

- Chat interactivo con respuestas transmitidas en tiempo real.
- Compatibilidad con OpenAI y Anthropic Claude.
- Selección de modelo desde la interfaz web.
- Cancelación de respuestas en curso.
- Invocación de herramientas (function calling).
- Aprobación manual antes de ejecutar acciones sensibles.
- Chat RAG sobre documentos internos almacenados en memoria.
- Carga de documentos Markdown en Azure AI Search.
- Consultas RAG vectoriales sobre fragmentos almacenados en Azure AI Search.
- Base vectorial en memoria con SQLite para consultas de personas.
- Ejemplo independiente de aplicación de consola.

## Soluciones incluidas

| Proyecto | Tipo | Descripción |
| --- | --- | --- |
| `BlazorAI` | Blazor Server | Interfaz web con chat general y chat RAG |
| `AI.Core` | Biblioteca | Servicios compartidos, modelos, herramientas, RAG y persistencia |
| `PrimerChatBot` | Aplicación de consola | Ejemplo básico configurable por proveedor y modelo |

## Requisitos

- .NET SDK 11.0 para `BlazorAI` y `AI.Core`.
- Una cuenta y clave API de OpenAI o Anthropic.
- Una clave API de WeatherAPI para usar la herramienta de clima.
- Un recurso de Azure AI Search y una clave API para el modo RAG con Azure.

El proyecto también contiene `PrimerChatBot` con `net10.0`.

## Configuración

### Aplicación web

Desde la raíz del repositorio, configura los secretos con .NET User Secrets:

```bash
dotnet user-secrets set "OPENIA_LLAVE" "TU_CLAVE_OPENAI" --project BlazorAI/BlazorAI.csproj
dotnet user-secrets set "ANTHROPIC_LLAVE" "TU_CLAVE_ANTHROPIC" --project BlazorAI/BlazorAI.csproj
dotnet user-secrets set "CLIMA_API_KEY" "TU_CLAVE_WEATHERAPI" --project BlazorAI/BlazorAI.csproj
dotnet user-secrets set "MODELO_GENERA_EMBEDDINGS" "text-embedding-3-small" --project BlazorAI/BlazorAI.csproj
dotnet user-secrets set "AzureSearch:Endpoint" "https://TU_SERVICIO.search.windows.net" --project BlazorAI/BlazorAI.csproj
dotnet user-secrets set "AzureSearch:ApiKey" "TU_CLAVE_AZURE_AI_SEARCH" --project BlazorAI/BlazorAI.csproj
dotnet user-secrets set "AzureSearch:IndexName" "chatbot-documentos" --project BlazorAI/BlazorAI.csproj
```

También puedes proporcionar estas variables mediante variables de entorno o en un archivo de configuración local.

Variables utilizadas:

| Variable | Uso |
| --- | --- |
| `OPENIA_LLAVE` | Chat, embeddings RAG y aplicación de consola |
| `ANTHROPIC_LLAVE` | Chat con Anthropic Claude |
| `CLIMA_API_KEY` | Consulta del clima mediante WeatherAPI |
| `MODELO_GENERA_EMBEDDINGS` | Modelo usado para generar embeddings |
| `AzureSearch:Endpoint` | URL del servicio de Azure AI Search |
| `AzureSearch:ApiKey` | Clave administrativa o de consulta de Azure AI Search |
| `AzureSearch:IndexName` | Nombre del índice donde se almacenan los fragmentos |

### Aplicación de consola

Desde `PrimerChatBot`, crea un archivo `.env` con:

```env
OPENIA_LLAVE=TU_CLAVE_OPENAI
ANTHROPIC_LLAVE=TU_CLAVE_ANTHROPIC
CLIMA_API_KEY=TU_CLAVE_WEATHERAPI
```

El archivo `.env` debe estar disponible en el directorio desde el que se ejecuta la aplicación.

## Ejecución

### Aplicación web

```bash
dotnet restore PrimerChatBot.slnx
dotnet run --project BlazorAI/BlazorAI.csproj
```

Abre la URL que muestra .NET en la consola. La interfaz incluye:

- `/`: chat general.
- `/chat-rag`: preguntas sobre documentos internos.
- `/subir-archivos`: carga de archivos Markdown al índice de Azure AI Search.

### Aplicación de consola

OpenAI:

```bash
cd PrimerChatBot
dotnet run -- openai gpt-6-luna
```

Anthropic:

```bash
cd PrimerChatBot
dotnet run -- claude claude-haiku-4-5
```

Si no se indican argumentos, la aplicación utiliza OpenAI y `gpt-6-luna`.

## Modelos disponibles

La interfaz web ofrece los modelos definidos en `AI.Core/Utilidades/ModelosAI.cs`:

- `gpt-6-luna`
- `claude-haiku-4-5`

Los nombres de proveedor se resuelven automáticamente como `openai` o `claude`.

## Herramientas disponibles

El chat puede invocar las siguientes herramientas:

- Obtener el clima actual de una ciudad.
- Evaluar condiciones climáticas y recomendar una acción.
- Obtener un correo falso de ejemplo.
- Enviar un correo falso de ejemplo, con aprobación del usuario.
- Consultar personas almacenadas en SQLite.

Las acciones sensibles utilizan el mecanismo de aprobación antes de ejecutarse.

## Chat RAG

La aplicación incluye dos implementaciones de RAG:

- `ServicioRagMemoria`: utiliza documentos internos y un vector store en memoria.
- `ServicioRAGAzureSearch`: utiliza Azure AI Search para almacenar y recuperar documentos en la nube.

Por defecto, `BlazorAI` utiliza `ServicioRAGAzureSearch`. Para volver al modo en memoria, puedes registrar `ServicioRagMemoria` en `Program.cs`.

Los documentos de ejemplo utilizados por el servicio en memoria están definidos en `ServicioDocumentosEnMemoria`:

- Política de vacaciones.
- Trabajo remoto.
- Solicitud de equipos.
- Soporte técnico.

Al iniciar una búsqueda, el servicio genera embeddings con el modelo configurado en `MODELO_GENERA_EMBEDDINGS` y recupera los fragmentos más relevantes para incluirlos en el contexto de la conversación.

### Carga de documentos

Desde `/subir-archivos` puedes seleccionar uno o varios archivos `.md`. La carga admite hasta 10 MB por archivo, divide el contenido en fragmentos de hasta 1200 caracteres y crea los embeddings antes de subirlos a Azure AI Search.

El índice se crea automáticamente si todavía no existe. Cada fragmento conserva el título del documento y su posición dentro del archivo.

## Persistencia

La aplicación web configura SQLite con:

```text
Data Source=midb.db
```

La base de datos se encuentra en `BlazorAI/midb.db`.

## Compilación

```bash
dotnet build PrimerChatBot.slnx
```
