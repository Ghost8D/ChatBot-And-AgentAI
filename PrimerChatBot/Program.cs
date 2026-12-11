using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PrimerChatBot;
using PrimerChatBot.Business;
using PrimerChatBot.Utils;

Utilidades.CargarVariablesEntorno();

//Ejemplos:// dotnet run -- openai gpt-6-luna
// dotnet run -- claude claude-haiku-4.5


var proveedor = args.Length > 0 ? args[0].ToLowerInvariant() : "openai";
var modeloxDefecto = proveedor == "openai" ? "gpt-6-luna" : "claude-haiku-4.5";
var modelo = args.Length > 0 ? args[1].ToLowerInvariant() : modeloxDefecto;

Console.WriteLine($"Proveedor: {proveedor}, Modelo: {modelo}");

var builder = Host.CreateApplicationBuilder(args);
StartUp.ConfigureServices(builder, proveedor, modelo);
var host = builder.Build();

var chatClient = host.Services.GetRequiredService<IChatClient>();

await ChatBot.Run(chatClient);
