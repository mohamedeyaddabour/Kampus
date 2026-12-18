using System;
using System.Collections.Generic;

namespace Kampus
{
    // A question, discussion or help request in the community
    public class Post : IEntity
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Body { get; set; } = "";
        public string Category { get; set; } = "Question";
        public string Department { get; set; } = "All departments";
        public string Author { get; set; } = "";
        // The student who wrote the post. 0 = no account (sample data). Set by the repository.
        public int StudentId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public List<Reply> Replies { get; set; } = new List<Reply>();
    }

    public class Reply
    {
        // 0 = not saved yet
        public int Id { get; set; }
        // The student who wrote the reply. 0 = unknown. Set by the repository.
        public int StudentId { get; set; }
        public string Author { get; set; } = "";
        public string Body { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    // A problem that students often have, with its ready solution
    public class Problem : IEntity
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Solution { get; set; } = "";
        public string Category { get; set; } = "General";
    }
}
