using System.ComponentModel.DataAnnotations;

namespace StudentManagementWiev.Dtos
{
    public class UpdateSubjectDto
    {
        public string SubjectName { get; set; }
        public string SubjectCode { get; set; }

        [Range(1, int.MaxValue)]
        public int CreditHours { get; set; }
    }
}
