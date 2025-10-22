using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TableRelations_UsingEFCore.Models
{
    public class EmployeesInProject
    {
        [Key]
        public int Sno { get; set; }
        public int EmployeeId { get; set; }
        public int ProjectId { get; set; }

        [ForeignKey("EmployeeId")]
        public Employees Employees { get; set; }
        [ForeignKey("ProjectId")]
        public Projects Projects { get; set; }  
    }
}
