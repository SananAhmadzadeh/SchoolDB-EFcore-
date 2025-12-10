using DataBaseAndTableCreatedWithEF_Core_ConsolePoject.Interfaces;

namespace DataBaseAndTableCreatedWithEF_Core_ConsolePoject.Models
{
    public class Teacher : Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Age { get; set; }
        public List<Group> Groups { get; set; }
    }
}
