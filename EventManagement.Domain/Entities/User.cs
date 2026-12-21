
namespace EventManagement.Domain.Entities
{
    /// <summary>
    /// Сущность пользователя
    /// </summary>
    public class User
    {
        private User() { }
        /// <summary>
        /// Идентификатор пользователя
        /// </summary>
        public Guid Id { get; private set; }
        /// <summary>
        /// Логин
        /// </summary>
        public string Login { get; private set; } = null!;
        /// <summary>
        /// Хеш пароля
        /// </summary>
        public string PasswordHash { get; private set; } = null!;
        /// <summary>
        /// Роль пользователя
        /// </summary>
        public UserRole Role { get; private set; }
        /// <summary>
        /// Бронирования
        /// </summary>
        public virtual List<Booking>? Bookings { get; private set; }

        /// <summary>
        /// Конструктор с параметрами
        /// </summary>
        /// <param name="login">Логин</param>
        /// <param name="passwordHash">Хеш пароля</param>
        /// <param name="role">Роль</param>
        /// <exception cref="ArgumentNullException"></exception>
        public User(string login, string passwordHash, UserRole role)
        {
            if (string.IsNullOrEmpty(login)) throw new ArgumentNullException(nameof(login));
            if (string.IsNullOrEmpty(passwordHash)) throw new ArgumentNullException(nameof(passwordHash));
            Login = login;
            PasswordHash = passwordHash;
            Role = role;

            Id = Guid.NewGuid();
        }
        /// <summary>
        /// Конструктор для тестов
        /// </summary>
        /// <param name="id">Идентификатор создаваемого пользователя</param>
        /// <param name="login">Логин</param>
        /// <param name="passwordHash">Хеш пароля</param>
        /// <param name="role">Роль</param>
        public User(Guid id, string login, string passwordHash, UserRole role) : this( login, passwordHash, role)
        {

            Id = id;
        }
    }

    /// <summary>
    /// Роли пользователя
    /// </summary>
    public enum UserRole
    {
        /// <summary>
        /// Пользователь
        /// </summary>
        User,
        /// <summary>
        /// Администратор
        /// </summary>
        Admin,
    }
}
