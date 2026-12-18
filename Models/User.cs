// Модель пользователя
namespace InternetMagazinElektroniki.Models
{
    // учётная запись пользователя
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string? Phone { get; set; }
        public string Login { get; set; } = "";
        // роль: Покупатель, Менеджер или Администратор
        public string Role { get; set; } = "";
    }
}
