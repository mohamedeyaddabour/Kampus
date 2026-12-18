using System;

namespace Kampus
{
    // A registered student account. The password hash is never exposed outside the database layer.
    public class Student : IEntity
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string StudentNumber { get; set; } = "";
        public string Email { get; set; } = "";
        public string Department { get; set; } = "";
        public string Year { get; set; } = "";
        // True for administrators. Only the database can grant it (see AuthService.CreateInitialAdmin).
        public bool IsAdmin { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
