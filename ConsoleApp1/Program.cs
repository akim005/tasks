
public class Student
{
    private static int _idCounter = 0; 
    public int Id { get; } 

    public string Name { get; set; }
    public string Surname { get; set; }
    public int Age { get; set; }
    public double Point { get; set; }

    public Student(string name, string surname, int age, double point)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(surname))
            throw new ArgumentException("bos ola bilmez");
        if (point < 0)
            throw new ArgumentException("bos ola bilmez");

        _idCounter++;
        Id = _idCounter;
        Name = name;
        Surname = surname;
        Age = age;
        Point = point;
    }
    public string ShowInfo()
    {
        return $"ID: {Id}\nName: {Name}\nSurname: {Surname}\nAge: {Age}\nPoint: {Point}";
    }
    public static bool operator >(Student a, Student b)
    {
        return a.Point > b.Point;
    }
    public static bool operator <(Student a, Student b)
    {
        return a.Point < b.Point;
    }
}


namespace Academy
{
    public class Group
    {
        private static int _groupCounter = 100; 
        private Student[] _students;
        public string GroupNo { get; } 

        public Group()
        {
            _groupCounter++;
            GroupNo = $"AP{_groupCounter}";
            _students = new Student[0]; 
        }

        public void AddStudent(Student student)
        {
            if (student == null) return;

            Array.Resize(ref _students, _students.Length + 1);
            _students[_students.Length - 1] = student;
        }

        public Student[] GetAllStudents()
        {
            return _students;
        }

        public Student[] Sort()
        {
            Student[] sortedCopy = new Student[_students.Length];
            Array.Copy(_students, sortedCopy, _students.Length);

            Array.Sort(sortedCopy, (x, y) => x.Point.CompareTo(y.Point));

            return sortedCopy;
        }
    }
}

namespace GroupStudent
{
    class Student
    {
        public string Name { get; set; }
        public double Point { get; set; }

        public Student(string name, double point)
        {
            Name = name;
            Point = point;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Name: {Name}, Point: {Point}");
        }
    }

    class Group
    {
        private static int _groupNoCounter = 100; 
        public int GroupNo { get; private set; }
        private List<Student> _students;

        public Group()
        {
            _groupNoCounter++;
            GroupNo = _groupNoCounter;
            _students = new List<Student>();
        }
        public void AddStudent(Student student)
        {
            _students.Add(student);
        }

        public List<Student> GetAllStudents()
        {
            return _students;
        }

        public List<Student> Sort()
        {
            return _students.OrderBy(s => s.Point).ToList();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
           
            Student a = new Student("Akim", 85);
            Student b = new Student("Murad", 92);
            Student c = new Student("Elvin", 70);
            Student d = new Student("Nizami", 88);

            Group group1 = new Group();
            group1.AddStudent(a);
            group1.AddStudent(b);
            group1.AddStudent(c);
            group1.AddStudent(d);

            Console.WriteLine($"Group No: {group1.GroupNo}");
            Console.WriteLine("All Students:");
            foreach (var student in group1.GetAllStudents())
            {
                student.ShowInfo();
            }

            Console.WriteLine("Sorted Students (by Point):");
            foreach (var student in group1.Sort())
            {
                student.ShowInfo();
            }

            Group group2 = new Group();
            Console.WriteLine($"Second Group created. Group No: {group2.GroupNo}");
        }
    }
}
