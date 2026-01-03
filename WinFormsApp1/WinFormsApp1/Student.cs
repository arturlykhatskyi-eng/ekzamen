using System.Collections.Generic;

namespace StudentsLanguages
{
    // Клас Student представляє одного студента
    public class Student
    {
        public string FullName { get; set; }
        public string Group { get; set; }
        public List<string> Languages { get; set; }
    }
}
