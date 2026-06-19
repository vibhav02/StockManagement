namespace StockManagement.Models
{
    public class User
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }
}