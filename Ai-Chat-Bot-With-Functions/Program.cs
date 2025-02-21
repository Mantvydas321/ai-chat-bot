using System.ComponentModel;
using Microsoft.Extensions.AI;
using YR.Client;
using YR.Client.Model;

IChatClient chatClient =
    new ChatClientBuilder(x => new OllamaChatClient(new Uri("http://localhost:11434/"), "llama3.2:3b"))
        .UseFunctionInvocation()
        .Build();

var chatOptions = new ChatOptions
{
    Tools = [AIFunctionFactory.Create(GetWeather)]
};

List<ChatMessage> chatHistory =
[
    new(ChatRole.System, "You are an helpful assisstant, use function calling when necessary")
];

while (true)
{
    // Get user prompt and add to chat history
    Console.WriteLine("Your prompt:");
    var userPrompt = Console.ReadLine();
    chatHistory.Add(new ChatMessage(ChatRole.User, userPrompt));

    // Stream the AI response and add to chat history
    Console.WriteLine("AI Response:");
    var response = "";
    await foreach (var item in chatClient.GetStreamingResponseAsync(chatHistory, chatOptions))
    {
        Console.Write(item.Text);
        response += item.Text;
    }

    chatHistory.Add(new ChatMessage(ChatRole.Assistant, response));
    Console.WriteLine();
}


[Description("Get the current weather for a city using latitude and longitude")]
async Task<WeatherDetails> GetWeather(
    [Description("The latitude")] string latitude,
    [Description("The longitude")] string longitude
)
{
    using var yrClient = new YrClient();

    var weatherDetails = await yrClient.GetWeatherForecast(latitude, longitude);
    
    return weatherDetails;
}