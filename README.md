##
## AIHub — API Gateway for Generative AI
##

Open-source API Gateway that unifies access to multiple AI providers
(OpenAI, Gemini, Claude, Ollama, and more) behind a single ASP.NET Core API.

---

### Objective

Provide a clean, extensible gateway so applications can call different AI
models through one HTTP surface, without coupling controllers to a specific
vendor SDK.

---

### Architecture

The solution follows **Clean Architecture** and **DDD** principles:

| Layer | Project | Responsibility |
| --- | --- | --- |
| Presentation | `AIHub.Api` | HTTP endpoints, Swagger, composition root |
| Application | `AIHub.Application` | Use cases, provider resolution abstractions |
| Domain | `AIHub.Domain` | Core models and `IModelProvider` contract |
| Infrastructure | `AIHub.Infrastructure` | Provider implementations, Options, HttpClient |
| Shared | `AIHub.Shared` | Cross-cutting constants and shared helpers |

**Dependency rule:** outer layers depend inward. Controllers never reference
concrete providers — they resolve `IModelProvider` via `IModelProviderResolver`.
Future providers (`OpenAIProvider`, `GeminiProvider`, `ClaudeProvider`,
`OllamaProvider`) are registered in Infrastructure DI only.

**Key building blocks already in place:**

- ASP.NET Core Web API (.NET 10)
- Native Dependency Injection
- `IHttpClientFactory` (named clients per provider)
- Options Pattern (`AIHub` section in `appsettings.json`)
- Swagger / Swashbuckle

---

### Folder structure

```text
AIHub/
├── AIHub.sln
├── README.md
├── .gitignore
├── src/
│   ├── AIHub.Api/
│   │   ├── Controllers/
│   │   │   └── HealthController.cs
│   │   ├── Program.cs
│   │   ├── appsettings.json
│   │   └── appsettings.Development.json
│   ├── AIHub.Application/
│   │   ├── Interfaces/
│   │   │   └── IModelProviderResolver.cs
│   │   ├── Services/
│   │   │   └── ModelProviderResolver.cs
│   │   └── DependencyInjection.cs
│   ├── AIHub.Domain/
│   │   ├── Models/
│   │   │   ├── AIRequest.cs
│   │   │   └── AIResponse.cs
│   │   └── Providers/
│   │       └── IModelProvider.cs
│   ├── AIHub.Infrastructure/
│   │   ├── Options/
│   │   │   ├── AIHubOptions.cs
│   │   │   └── ProviderOptions.cs
│   │   ├── Providers/          # OpenAI, Gemini, Claude, Ollama (future)
│   │   └── DependencyInjection.cs
│   └── AIHub.Shared/
│       └── Constants/
│           └── ProjectConstants.cs
└── tests/
    ├── AIHub.UnitTests/
    └── AIHub.IntegrationTests/
```

---

### Getting started

**Prerequisites:** [.NET 10 SDK](https://dotnet.microsoft.com/download)

```bash
dotnet restore
dotnet build
dotnet run --project src/AIHub.Api
```

- Health: `GET http://localhost:5188/health`
- Swagger UI: `http://localhost:5188/swagger`

Expected health response:

```json
{
  "status": "ok",
  "project": "AIHub"
}
```

---

### Initial roadmap

1. **Foundation** (current) — solution layout, contracts, health endpoint, Options, HttpClientFactory
2. **OpenAIProvider** — first concrete `IModelProvider` implementation
3. **GeminiProvider / ClaudeProvider / OllamaProvider** — additional providers
4. **Chat / completion endpoints** — public API over the resolver (controllers stay provider-agnostic)
5. **Authentication & rate limiting**
6. **Persistence** (Entity Framework / database) for usage tracking and configs
7. **Docker** packaging and sample compose stack
8. **Observability** — structured logging, metrics, tracing

---

### License

This project is intended to be open source. A license file will be added in a
future contribution.
