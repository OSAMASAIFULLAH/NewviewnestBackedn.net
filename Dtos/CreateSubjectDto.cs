using System.ComponentModel.DataAnnotations;

namespace StudentManagementWiev.Dtos
{
    public class CreateSubjectDto
    {
        [Required] 
        public string SubjectName { get; set; }
        [Required]
        public string SubjectCode { get; set; }
        [Required]
        [Range(1,int.MaxValue)]
        public int CreditHours { get; set; }
    }
}
