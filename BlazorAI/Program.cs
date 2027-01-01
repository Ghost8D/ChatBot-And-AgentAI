using AI.Core.Data;
using AI.Core.RAG.ChatBots;
using AI.Core.RAG.Servicios;
using AI.Core.Servicios.ChatBot;
using AI.Core.Servicios.Clima;
using AI.Core.Servicios.ConfigModelosAI;
using AI.Core.Servicios.ConsultasDb;
using AI.Core.Servicios.Emails;
using AI.Core.Utilidades;
using BlazorAI.Components;
using CommunityToolkit.VectorData.InMemory;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using OpenAI.Embeddings;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

//Servicios de Bd y Inicializaciones de proveedores del Chat..
builder.Services.AddDbContextFactory<ApplicationDbContext>(opciones => opciones.UseSqlite("Data Source=midb.db"));
builder.Services.AddTransient<IChatClientFactory, ChatClientFactory>();

//Servicios de Chat
builder.Services.AddKeyedScoped<IChatBot, ChatBotReal>("chat");
builder.Services.AddKeyedScoped<IChatBot, ChatBotRag>("chat-rag");

//Servicios RAG
builder.Services.AddSingleton<ServicioDocumentosEnMemoria>();
//builder.Services.AddSingleton<IServicioRag, ServicioRagMemoria>();
builder.Services.AddSingleton<IServicioRag, ServicioRAGAzureSearch>();
builder.Services.AddSingleton<InMemoryVectorStore>();

builder.Services.AddSingleton<ServicioIndiceRagAzureSearch>();
builder.Services.AddScoped<IVectorStore, VectorStoreClienteAzureSearch>();

builder.Services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var apikey = configuration["OPENIA_LLAVE"] ?? null;
    var modeloEmbeddings = configuration["MODELO_GENERA_EMBEDDINGS"] ?? null;

    var cliente = new EmbeddingClient(modeloEmbeddings, apikey);
    return cliente.AsIEmbeddingGenerator();
});

//Otros Servicios, APIS, BD, ETC...
builder.Services.AddTransient<IServicioClima, ServicioClimaOpenWeather>();
builder.Services.AddTransient<ServicioEvaluaCondiciones>();
builder.Services.AddTransient<ServicioObtenerCorreoFalso>();
builder.Services.AddTransient<EnviaCorreoFalso>();
builder.Services.AddScoped<IServicioPersonas, ServicioPersonas>();
builder.Services.AddHttpClient();

builder.Services.AddTransient<ChatOptions>(sp => new ChatOptions
{
    Tools = [.. Tools.GetTools(sp)],//Para acceder a las herramientas o funciones que se pueden ejecutar desde el modelo
    //Temperature = 0.7f, SOLO PARA MODELO GPT 5.6 O MAYORES YA NO SE PUEDE MODIFICAR,
    MaxOutputTokens = 2000,
    Reasoning = new ReasoningOptions { Effort = ReasoningEffort.None } //El modelo no hará razonamiento, solo responderá a la pregunta o ejecutará la herramienta.
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
