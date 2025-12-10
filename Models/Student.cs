using DataBaseAndTableCreatedWithEF_Core_ConsolePoject.Interfaces;


namespace DataBaseAndTableCreatedWithEF_Core_ConsolePoject.Models
{
    public class Student : Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Age { get; set; }
        public int GroupId { get; set; } 
        public Group Group { get; set; }
    }
}
