using System.ComponentModel.DataAnnotations;

namespace PracticeGenericsApiProject.ModelFolder
{
    public class StudentModel
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Phonenumber { get; set; }
    }
}
