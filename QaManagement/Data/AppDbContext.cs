using Microsoft.EntityFrameworkCore;

namespace QaManagement.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Question> Questions { get; set; }
        public DbSet<Answer> Answers { get; set; }
    }

    public class Question
    {
        public int Id { get; set; }
        public string SubmitterName { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public List<Answer> Answers { get; set; }
    }

    public class Answer
    {
        public int Id { get; set; }
        public int QuestionId { get; set; }
        public string StaffName { get; set; }
        public string AnswerText { get; set; }
        public DateTime CreatedAt { get; set; }
        public Question Question { get; set; }
    }
}
