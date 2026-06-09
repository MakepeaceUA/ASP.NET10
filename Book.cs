using System.ComponentModel.DataAnnotations;

namespace BooksApi.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название книги является обязательным полем.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Имя автора является обязательным полем.")]
        public string Author { get; set; } = string.Empty;

        [Range(1, 2100, ErrorMessage = "Год должен быть корректным значением.")]
        public int Year { get; set; }
    }
}

