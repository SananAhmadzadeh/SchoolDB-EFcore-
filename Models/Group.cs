namespace DataBaseAndTableCreatedWithEF_Core_ConsolePoject.Models
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; }
        public List<Student> Students { get; set; } 
    }
}
