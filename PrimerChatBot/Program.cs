using Anthropic;
using Microsoft.Extensions.AI;
using PrimerChatBot.Business;
using PrimerChatBot.Utils;

Utilidades.CargarVariablesEntorno();

var modeloOpenAI = "gpt-6-luna";
var llaveOpenAI = Environment.GetEnvironmentVariable("OPENIA_LLAVE");
var client = new OpenAI.Chat.ChatClient(modeloOpenAI, llaveOpenAI).AsIChatClient();

var modeloAnt = "claude-haiku-4-5";
var llaveAnt = Environment.GetEnvironmentVariable("Anthropic_Key");
IChatClient clientAnthropic = new AnthropicClient()
{
    ApiKey = llaveAnt
}.AsIChatClient().AsBuilder().ConfigureOptions(c => c.ModelId = modeloAnt).Build();

await ChatBot.Run(client);
