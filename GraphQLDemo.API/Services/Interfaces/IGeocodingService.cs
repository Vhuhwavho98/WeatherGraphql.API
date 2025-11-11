using GraphQLDemo.API.Models;

namespace GraphQLDemo.API.Services.Interfaces
{
    public interface IGeocodingService
    {
        Task<IEnumerable<CitySuggestion>> SearchAsync(string name, int count = 10);
    }
}
