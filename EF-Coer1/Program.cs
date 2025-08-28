using EF_Coer1;

class Program
{
    static void Main(string[] args)
    {
        using (var db = new ItiContext())
        {
           
            var student = new Students { Name = "Ali", Age = 22 };
            db.Students.Add(student);
            db.SaveChanges();

           
            var allStudents = db.Students.ToList();

           
            var first = db.Students.First();
            first.Age = 23;
            db.SaveChanges();

           
            db.Students.Remove(first);
            db.SaveChanges();
        }
    }
}

