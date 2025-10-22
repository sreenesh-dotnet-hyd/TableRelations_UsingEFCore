using System.ComponentModel.DataAnnotations.Schema;

namespace TableRelations_UsingEFCore.Models
{
    public class Books
    {
        public int Id { get; set; }
        [ForeignKey("Author")]
        public int AuthorId { get; set; }
        public string Title { get; set; }
    
        public Authors Author { get; set; }
    }
}
