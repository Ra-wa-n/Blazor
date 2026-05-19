using Blazor_Lab3.Models;
using Blazor_Lab3.Services;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;

namespace Blazor_Lab3.Pages.Students
{
    public partial class EditStudent
    {
        public Student Student { get; set; }
        [Parameter]
        public int id { get; set; }
        public int catid { get; set; }
        [Inject]
        public IService<Student> Studentservice { get; set; }
        [Inject]
        public NavigationManager nav { get; set; }
        protected override async Task OnInitializedAsync()
        {
            Student = await Studentservice.Get(id);

            await base.OnInitializedAsync();
        }

        public async Task Edit()
        {
           // Student.studentId = id;

         await Studentservice.Put(id, Student);

           

            nav.NavigateTo("/Student");
        }

    }
}

