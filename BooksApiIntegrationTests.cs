using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http;
using System.Threading.Tasks;
using System.Net;
using System.Text.Json;
using BooksApi.Models;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace BooksApi.Tests
{
    public class BooksApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;
        private readonly JsonSerializerOptions _jsonOptions;

        public BooksApiIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        [Fact]
        public async Task GetBooks_ReturnsSuccessStatusCodeAndListOfBooks()
        {
            var response = await _client.GetAsync("/api/books");

            response.EnsureSuccessStatusCode();
            var jsonText = await response.Content.ReadAsStringAsync();
            var books = JsonSerializer.Deserialize<List<Book>>(jsonText, _jsonOptions);

            Assert.NotNull(books);
            Assert.True(books.Count > 0);
        }

        private static readonly List<Book> _sampleBooks = new()
        {
            new Book { Id = 1, Title = "Первая книга", Author = "Автор 1", Year = 2026 },
            new Book { Id = 2, Title = "Вторая книга", Author = "Автор 2", Year = 2027 }
        };

        [Fact]
        public async Task GetBookById_ReturnsBook_WhenBookExists()
        {
            const int targetId = 1;

            var response = await _client.GetAsync($"/api/books/{targetId}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var jsonText = await response.Content.ReadAsStringAsync();
            var book = JsonSerializer.Deserialize<Book>(jsonText, _jsonOptions);

            Assert.NotNull(book);
            Assert.Equal(targetId, book!.Id);
        }

        [Fact]
        public async Task GetBookById_ReturnsNotFound_WhenBookDoesNotExist()
        {
            const int nonExistentId = 999;

            var response = await _client.GetAsync($"/api/books/{nonExistentId}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task CreateBook_ReturnsCreated_WithValidData()
        {
            var newBook = new { Title = "Новая тестовая книга", Author = "Тестовый Автор", Year = 2026 };
            var payload = new StringContent(JsonSerializer.Serialize(newBook), Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("/api/books", payload);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            Assert.NotNull(response.Headers.Location);

            var jsonText = await response.Content.ReadAsStringAsync();
            var createdBook = JsonSerializer.Deserialize<Book>(jsonText, _jsonOptions);

            Assert.NotNull(createdBook);
            Assert.Equal(newBook.Title, createdBook!.Title);
            Assert.True(createdBook.Id > 0);
        }

        [Fact]
        public async Task CreateBook_ReturnsBadRequest_WithInvalidData()
        {
            var invalidBook = new { Title = "Книга без автора", Year = 2026 };
            var payload = new StringContent(JsonSerializer.Serialize(invalidBook), Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("/api/books", payload);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task UpdateBook_ReturnsNoContent_WhenUpdateIsSuccessful()
        {
            const int updateId = 2;
            var updatedData = new { Id = updateId, Title = "Книга", Author = "Автор", Year = 2025 };
            var payload = new StringContent(JsonSerializer.Serialize(updatedData), Encoding.UTF8, "application/json");

            var response = await _client.PutAsync($"/api/books/{updateId}", payload);

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            var fetchResponse = await _client.GetAsync($"/api/books/{updateId}");
            var jsonText = await fetchResponse.Content.ReadAsStringAsync();
            var fetchedBook = JsonSerializer.Deserialize<Book>(jsonText, _jsonOptions);

            Assert.NotNull(fetchedBook);
            Assert.Equal("Книга", fetchedBook!.Title);
        }

        [Fact]
        public async Task UpdateBook_ReturnsNotFound_WhenBookDoesNotExist()
        {
            const int nonExistentId = 999;
            var updatedData = new { Id = nonExistentId, Title = "Несуществующая книга", Author = "Автор", Year = 2025 };
            var payload = new StringContent(JsonSerializer.Serialize(updatedData), Encoding.UTF8, "application/json");

            var response = await _client.PutAsync($"/api/books/{nonExistentId}", payload);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task DeleteBook_ReturnsNoContentAndRemovesBook()
        {
            var bookForDeletion = new { Title = "Книга для удаления", Author = "Автор", Year = 2026 };
            var payload = new StringContent(JsonSerializer.Serialize(bookForDeletion), Encoding.UTF8, "application/json");
            var createResponse = await _client.PostAsync("/api/books", payload);
            
            var jsonText = await createResponse.Content.ReadAsStringAsync();
            var createdBook = JsonSerializer.Deserialize<Book>(jsonText, _jsonOptions);

            Assert.NotNull(createdBook);

            var deleteResponse = await _client.DeleteAsync($"/api/books/{createdBook!.Id}");

            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

            var finalCheckResponse = await _client.GetAsync($"/api/books/{createdBook.Id}");
            Assert.Equal(HttpStatusCode.NotFound, finalCheckResponse.StatusCode);
        }
    }
}
