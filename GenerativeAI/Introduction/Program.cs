using Core.Configurations;
using Core.Engines;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OllamaSharp.Models.Exceptions;

IConfiguration configuration = new ConfigurationBuilder()
    .AddJsonFile("appsetting.json")
    .Build();

OllamaConfiguration ollamaConfig = configuration.GetSection("Ollama").Get<OllamaConfiguration>()??
    throw new OllamaException("Ollama configuration not found.");

var endpoint = $"http://{ollamaConfig.Host}:{ollamaConfig.Port}";
using var client=new HttpClient { BaseAddress = new Uri(endpoint),Timeout = TimeSpan.FromMinutes(2) };

using IChatClient chatClient = new OllamaSharp.OllamaApiClient(client, ollamaConfig.Model);

PromptEngine promptEngine = new PromptEngine()
    .AddPrompt("You are a helpful assistant.", "")
    .AddPrompt("Answer the following question:", "What is the capital of France?")
    .AddPrompt("Provide a brief explanation for your answer.", "");

using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(2));
var response = await chatClient.GetResponseAsync(promptEngine.Prompt, cancellationToken: timeout.Token);



if (string.IsNullOrWhiteSpace(response.Text))
{
    throw new InvalidOperationException("The model returned no text.");
}

Console.WriteLine(response.Text);
