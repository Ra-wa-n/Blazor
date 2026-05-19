using Blazor_Lab3.Models;
using System.Net.Http.Json;

namespace Blazor_Lab3.Services
{
    public class StudentService : IService<Student>
    {
        HttpClient _httpClient;
        public StudentService(HttpClient httpClient) 
        { 
            _httpClient = httpClient;
        }
        public Task<Student> Get(int id)
        {
            return _httpClient.GetFromJsonAsync<Student>($"Student/{id}");
        }

        public Task<List<Student> > GetAll()
        {
          return  _httpClient.GetFromJsonAsync<List<Student>>("Student");
        }

        public Task Put(int id, Student entity)
        {
            return _httpClient.PutAsJsonAsync($"Student/{id}", entity);
        }
    }
}
