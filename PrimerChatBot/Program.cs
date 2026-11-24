using OpenAI.Chat;
using PrimerChatBot.Business;
using PrimerChatBot.Utils;
using System.Text;

Utilidades.CargarVariablesEntorno();

await ChatBotOpenAI.Run();