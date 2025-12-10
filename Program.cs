using DataBaseAndTableCreatedWithEF_Core_ConsolePoject.DAL;
using DataBaseAndTableCreatedWithEF_Core_ConsolePoject.Models;
using System.Threading.Tasks.Dataflow;
public class Program
{
    public static void Main(string[] args)
    {
        #region CREATE
        //using (var context = new AppDbContext())
        //{
        //    Teacher newTeacher = new Teacher
        //    {
        //        Name = "Musa",
        //        Surname = "Musayev",
        //        Age = 45,
        //        Groups = new List<Group>()
        //    };

        //    Group newGroup = new Group
        //    {
        //        Name = "History H01",
        //        Teacher = newTeacher,
        //        Students = new List<Student>()
        //    };

        //    Student newStudent = new Student
        //    {
        //        Name = "Mehriban",
        //        Surname = "Huseynova",
        //        Age = 19,
        //        Group = newGroup
        //    };

        //    newTeacher.Groups.Add(newGroup);
        //    newGroup.Students.Add(newStudent);

        //    context.Teachers.Add(newTeacher);
        //    context.SaveChanges();

        //    Console.WriteLine("All records added successfully.");
        //}
        #endregion

        #region Read
        //using (AppDbContext context = new AppDbContext())
        //{
        //    Console.WriteLine("Students:");
        //    var students = context.Students.ToList();
        //    foreach (var student in students)
        //    {
        //        Console.WriteLine($"ID: {student.Id}, Name: {student.Name}, Surname: {student.Surname}, Age: {student.Age}, GroupID: {student.GroupId}");
        //    }
        //    Console.WriteLine("--------------------------------------------------------\n");

        //    Console.WriteLine("Teachers:");
        //    var teachers = context.Teachers.ToList();
        //    foreach (var teacher in teachers)
        //    {
        //        Console.WriteLine($"ID: {teacher.Id}, Name: {teacher.Name}, Surname: {teacher.Surname}, Age: {teacher.Age}");
        //    }

        //    Console.WriteLine("--------------------------------------------------------\n");

        //    Console.WriteLine("Groups:");
        //    var groups = context.Groups.ToList();
        //    foreach (var group in groups)
        //    {
        //        Console.WriteLine($"ID: {group.Id}, Name: {group.Name}, TeacherID: {group.TeacherId}");
        //    }
        //    Console.WriteLine("--------------------------------------------------------\n");
        //}

        #endregion

        #region Delete
        //using (AppDbContext context = new AppDbContext())
        //{
        //    var studentToDelete = context.Students.FirstOrDefault(context => context.Id == 1);
        //    if (studentToDelete != null)
        //    {
        //        context.Students.Remove(studentToDelete);
        //        context.SaveChanges();
        //        Console.WriteLine("Student deleted successfully.");
        //    }
        //    else
        //    {
        //        Console.WriteLine("Student not found.");
        //    }

        //    var teacherToDelete = context.Teachers.FirstOrDefault(context => context.Id == 1);
        //    if (teacherToDelete != null)
        //    {
        //        context.Teachers.Remove(teacherToDelete);
        //        context.SaveChanges();
        //        Console.WriteLine("Teacher deleted successfully.");
        //    }
        //    else
        //    {
        //        Console.WriteLine("Teacher not found.");
        //    }

        //    var groupToDelete = context.Groups.FirstOrDefault(context => context.Id == 1);
        //    if (groupToDelete != null)
        //    {
        //        context.Groups.Remove(groupToDelete);
        //        context.SaveChanges();
        //        Console.WriteLine("Group deleted successfully.");
        //    }
        //    else
        //    {
        //        Console.WriteLine("Group not found.");
        //    }
        //}
        #endregion

        #region Update
        using (AppDbContext context = new AppDbContext())
        {
            var teacherToUpdate = context.Teachers.FirstOrDefault(t => t.Id == 2);

            if (teacherToUpdate != null)
            {
                teacherToUpdate.Name = "Updated Teacher Name";
                teacherToUpdate.Surname = "Updated Teacher Surname";
                teacherToUpdate.Age = 40;

                context.SaveChanges();
                Console.WriteLine("Teacher updated successfully.");
            }
            else
            {
                Console.WriteLine("Teacher not found.");
            }


            var groupToUpdate = context.Groups.FirstOrDefault(g => g.Id == 2);

            if (groupToUpdate != null)
            {
                groupToUpdate.Name = "Updated Group Name";
                groupToUpdate.TeacherId = 2;       // qrupun müəllimini dəyişmək

                context.SaveChanges();
                Console.WriteLine("Group updated successfully.");
            }
            else
            {
                Console.WriteLine("Group not found.");
            }

            var studentToUpdate = context.Students.FirstOrDefault(s => s.Id == 2);

            if (studentToUpdate != null)
            {
                studentToUpdate.Name = "Updated Student Name";
                studentToUpdate.Surname = "Updated Student Surname";
                studentToUpdate.Age = 22;
                studentToUpdate.GroupId = 2;         // başqa qrupa keçirdə bilərsən

                context.SaveChanges();
                Console.WriteLine("Student updated successfully.");
            }
            else
            {
                Console.WriteLine("Student not found.");
            }
        }



        #endregion
    }
}
