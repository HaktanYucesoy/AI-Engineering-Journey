
namespace Core.Engines
{
    public class PromptEngine
    {
        public string Prompt { get; set; } = "";
        public PromptEngine AddPrompt(string prompt,string userInput)
        {
            Prompt+=$"{prompt} {userInput}";
            return this;
        }
    }
}
