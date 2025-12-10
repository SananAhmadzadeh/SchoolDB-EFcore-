using System;
using System.Collections.Generic;
using System.Text;

namespace DataBaseAndTableCreatedWithEF_Core_ConsolePoject.Interfaces
{
    public interface Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Age { get; set; }
    }
}
