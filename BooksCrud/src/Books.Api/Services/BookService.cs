/*
Talablar:
a) Ma'lumotlar "Data/Books.json" faylida saqlanadi. Fayl yo'li Directory.GetCurrentDirectory() va Path.Combine() yordamida hosil qilinsin.

b) Agar fayl mavjud bo'lmasa — u avtomatik yaratilsin (CheckFile() private metodi).

c) Konstruktorda fayldan barcha kitoblar o'qib olinib, List<Book> ichida saqlansin.

d) JSON bilan ishlash uchun System.Text.Json (JsonSerializer) ishlatilsin.

e) Fayl bo'sh bo'lsa, GetFromFile() bo'sh ro'yxat qaytarsin (xatolik bermasin).

f) Har bir o'zgarishdan keyin (Add, Update, Delete) ro'yxat faylga qayta yozilsin (Save() private metodi). 
*/


using Books.Api.Models;
using System.Text.Json;

namespace Books.Api.Services;

public class BookService : IBookService
{
    private readonly string filePath;
    private List<Book> Books;

    private void CheckFile()
    {
        // agar file path bomasa
        if (!File.Exists(filePath))
        {
            var file = File.Create(filePath);
            file.Close(); // File create bolgandan kegin uni yopish kere, create ozi avtomatik yopmidi, uning uchun alohi close qilish kerak
        }
    }

    private void Save()
    {
        // Serialize - json qib beradi
        // DeSerialize - jsonni parse qib beradi
        var json = JsonSerializer.Serialize(Books);
        File.WriteAllText(filePath, json);
    }

    private List<Book> GetFileInner()
    {
        var data = File.ReadAllText(filePath);
        
        if (string.IsNullOrWhiteSpace(data)) 
        { 
            return new List<Book>(); 
        }

        var books = JsonSerializer.Deserialize<List<Book>>(data);
        return books;
    }

    public BookService()
    {
        filePath = Directory.GetCurrentDirectory();
        filePath = Path.Combine(filePath, "Data", "Books.json");
        CheckFile();
        Books = GetFileInner();
    }

    public Guid Add(Book book)
    {
        book.BookId = Guid.NewGuid();
        book.CreateAt = DateTime.Now;
        book.UpdateAt = DateTime.Now;

        Books.Add(book);
        Save();
        return book.BookId;
    }

    public bool Delete(Guid id)
    {
        var book = Books.FirstOrDefault(book => book.BookId == id);
        if(book == null)
        {
            return false;
        }

        return true;
    }

    public List<Book> GetAll()
    {
        return GetFileInner();
    }

    public Book? GetById(Guid id)
    {
        var book = Books.FirstOrDefault(book => book.BookId == id);
        return book;
    }

    public bool Update(Guid id, Book book)
    {
        var oldBook = Books.FirstOrDefault(book => book.BookId == id);
        if(oldBook == null)
        {
            return false;
        }

        oldBook.Title = book.Title;
        oldBook.Author = book.Author;
        oldBook.Year = book.Year;
        oldBook.Price = book.Price;
        oldBook.UpdateAt = DateTime.Now;

        Save();
        return true;
    }
}
