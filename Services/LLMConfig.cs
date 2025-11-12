namespace PharmacyApp.Services
{
 
    public sealed class LLMConfig
    {
        private static readonly LLMConfig _instance = new LLMConfig();
        public static LLMConfig Instance => _instance;

        private LLMConfig()
        {
            Endpoint = "http://localhost:5005/api/llm";
            TimeoutSeconds = 30;
        }

        public string Endpoint { get; set; }
        public int TimeoutSeconds { get; set; }
    }
}
