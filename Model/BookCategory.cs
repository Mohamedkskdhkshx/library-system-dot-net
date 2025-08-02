
namespace Backend.Model
{
    public class BookCategory
    {
        public int Id { get; set; }
        public string Category { get; set; } = string.Empty;

        internal bool Any()
        {
            throw new NotImplementedException();
        }
    }
}
