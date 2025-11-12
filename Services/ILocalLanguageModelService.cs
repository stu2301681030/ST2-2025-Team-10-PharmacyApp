using System.Threading.Tasks;

namespace PharmacyApp.Services
{
    public interface ILocalLanguageModelService
    {
        Task<string> AskAsync(string prompt);
    }
}
