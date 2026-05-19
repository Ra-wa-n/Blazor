using Blazor_Lab3.Models;
using Blazor_Lab3.Services;
using Microsoft.AspNetCore.Components;

namespace Blazor_Lab3.Pages.Students
{
    public partial class AllStudent
    {
        public List<Student> students {  get; set; }

        [Inject]
        public IService<Student> studentService { get; set; }
        protected override async Task OnInitializedAsync()
        {
            
          students= await studentService.GetAll();
           await  base.OnInitializedAsync();
        }


    }
}
