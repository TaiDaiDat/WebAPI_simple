using System.ComponentModel.DataAnnotations;

namespace WebAPI_simple.Models.Domain
{
    public class Book_Author
    {
        [Key]
        public int Id { get; set; }

        //navigation Properties - One book has many book_author
        public int BookID { get; set; }
        public int BookId { get; internal set; }
        public Book Book { get; set; }

        //navigation Properties - One author has many book_author
        public int AuthorID { get; set; }
        public int AuthorId { get; internal set; }
        public Author Author { get; set; }
    }
}
