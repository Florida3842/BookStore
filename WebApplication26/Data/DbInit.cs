using Microsoft.EntityFrameworkCore;
using WebApplication26.Models;

namespace WebApplication26.Data
{
    public class DbInit
    {
        public static async Task InitializeContextAsync(ApplicationContext context)
        {
            if(!await context.Books.AnyAsync())
            {
                context.Books.AddRange
                    (
                        new Book { Title = "1984", Genre = "Антиутопия", Author = "Джордж Оруэлл", Price = 14.20m },
                        new Book { Title = "Три товарища", Genre = "Роман", Author = "Эрих Мария Ремарк", Price = 16.30m },
                        new Book { Title = "Маленький принц", Genre = "Сказка", Author = "Антуан де Сент-Экзюпери", Price = 9.99m },
                        new Book { Title = "Дюна", Genre = "Научная фантастика", Author = "Фрэнк Герберт", Price = 21.50m },
                        new Book { Title = "Искусство войны", Genre = "Философия", Author = "Сунь-Цзы", Price = 12.99m }
                    );
                await context.SaveChangesAsync();
            }
        }
    }
}
