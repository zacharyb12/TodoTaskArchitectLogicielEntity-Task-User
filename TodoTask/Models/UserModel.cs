namespace TodoTask.Models
{
    public class UserModel
    {
        public int Id { get; set; }

        public string Username { get; set; }

        public string Email { get; set; }

        public string PasswordHash { get; set; }

        public List<TodoTaskModel> Tasks { get; set; } = new List<TodoTaskModel>();
    }
}
