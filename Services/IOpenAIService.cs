using System.Threading.Tasks;

namespace QuanLy.Services
{
    public interface IOpenAIService
    {
        Task<string> AskAsync(string question, string context);
    }
}
