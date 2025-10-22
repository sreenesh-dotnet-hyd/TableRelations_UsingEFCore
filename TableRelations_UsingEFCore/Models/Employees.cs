namespace TableRelations_UsingEFCore.Models
{
    public class Employees
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public ICollection<Projects> Projects { get; set; }
    }
}
