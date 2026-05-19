using System.ComponentModel.DataAnnotations;

namespace Blazor_Lab3.Models
{
    public class Student
    {
        public int St_Id { get; set; }

        
        public string st_Fname { get; set; }

      
        public string st_Lname { get; set; }

       
        
        public int st_Age { get; set; }

        public string st_Address { get; set; } 
        
      public int dept_Id { get; set; }
    }
}