namespace ConsoleApp10
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //List<string> list = new List<string> { "Alice", "Bob", "Amaya", "Shahana", "Sinu" };
            //var len = list.All(n => n.Length > 3);
            //if (len == true)
            //{
            //    var len3 = list.Where(n => n.Length > 3);
            //    foreach (var i in len3)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}
            //else
            //{
            //    var more = list.Where(n => n.Length <= 3);
            //    foreach (var i in more)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}
            //int[] uni = { 1, 2, 3, 4, 2, 2, 4, 4, 1, 6, 9, 0 };
            //var unique = uni.Distinct();
            //foreach (var i in unique)
            //{
            //    Console.WriteLine(i);
            //}
            //var unique = uni.GroupBy(x => x).Where(n => n.Count() == 1).Select(n => n.Key);
            //foreach (var i in unique)
            //{
            //    Console.WriteLine(i);
            //}
            //var first = list.FirstOrDefault(n => n.Length > 4);
            //foreach (var i in first)
            //{
            //    Console.Write(i);
            //}
            //List<int> Even = new List<int> { 1, 3, 5, 8, 9, 6, 3, 7, 49, 35 };
            //var isdiv = Even.Any(x => x % 7 == 0);
            //if (isdiv == true)
            //{
            //    var div = Even.Where(x => x % 7 == 0);
            //    foreach (var i in div)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}


            //var evenSquare = Even.Where(n => n % 2 == 0).Select(n => n * n);
            //foreach (var i in evenSquare)
            //{
            //    Console.WriteLine(i);

            //}
            //var name = list.Where(n => n.StartsWith("A"));
            //foreach (var i in name)
            //{
            //    Console.WriteLine(i);
            //}
            //int[] arr1 = { 10, 5, 3, 90, 23 };
            //var sort = arr1.OrderByDescending(a => a);
            //foreach (var item in sort)
            //{
            //    Console.WriteLine(item);
            //}
            //List<int> num = new List<int> { 1, 4, 89, 345, 3 };
            //int count = num.Where(n => n > 5).Count();
            //Console.WriteLine(count);
            //int[] arr2 = { 2, 67, 89, 34, 2, 3 };
            //int count1 = arr2.Where(n => n > 5).Sum();
            //Console.WriteLine(count1);
            //int[] num = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //var even = num.Where(n => n % 2 == 0);
            //foreach (var i in even)
            //{
            //    Console.WriteLine(i);
            //}

            //Console.WriteLine("Enter username");
            //string name = Console.ReadLine();
            //Console.WriteLine("Enter password");
            //int password = Convert.ToInt32(Console.ReadLine());
            //List<Student> list = new List<Student>
            //    {
            //        new Student{username="Shahana",password=122345},
            //        new Student{username="gdshdghs",password=797889},
            //        new Student{username="sfdgfh",password=442345}

            //    };
            //List<Son> l1 = new List<Son>
            //{
            //    new Son{name="Shahana",age=20},
            //    new Son{name="ndfndfn",age=21},
            //    new Son{name="sfdgfh",age=22}

            //};
            //var result = list.Join(l1,
            //    s => s.username,
            //    o => o.name,
            //    (s, o) => new
            //    {
            //        studentName = s.username,
            //        Password = s.password,
            //        sonName = o.name,
            //        sonAge = o.age

            //    });
            //foreach (var r in result)
            //{
            //    Console.WriteLine($"{r.studentName} - {r.Password} - {r.sonName} - {r.sonAge}");
            //}
            //var mathced = list.Where(u => u.username == name && u.password == password).ToList();
            //if (mathced.Count() > 0)
            //{
            //    Console.WriteLine($"{name} logged successfully");

            //}
            //else
            //{
            //    Console.WriteLine("No user");



            //    List<int> numbers = new List<int> { 1, 5, 3, 82, 4, 90, 0, 8, 9, 4, 10 };
            //    var grtr = numbers.Where(x => x > 4).Take(3);
            //    foreach (var i in grtr)
            //    {
            //        Console.WriteLine(i);
            //    }
            //    Console.WriteLine("---------------------------------");
            //    var skip = numbers.Skip(2);
            //    foreach (var i in skip)
            //    {
            //        Console.WriteLine(i);
            //    }

            //    var grpevn = numbers.Where(x => x % 2 == 0);
            //    foreach (var g in grpevn)
            //    {
            //        Console.WriteLine(g);
            //    }
            //    var grpodd = numbers.Where(x => x % 2 != 0);
            //    foreach (var g in grpodd)
            //    {
            //        Console.WriteLine(g);
            //    }
            //    var grps = numbers.GroupBy(x => x % 2 == 0 ? "Even" : "Odd");
            //    foreach (var i in grps)
            //    {
            //        Console.WriteLine(i.Key);
            //        foreach (var j in i)
            //        {
            //            Console.WriteLine(j);
            //        }
            //    }
            //    var second = numbers.OrderByDescending(x => x).Skip(1).Take(1);
            //    foreach (var i in second)
            //    {
            //        Console.WriteLine(i);
            //    }
            //    List<Student> std = new List<Student>
            //{
            //    new Student{id=1,name="Shahana",grade="A"},
            //    new Student{id=4,name="gfgfh",grade="A"},
            //    new Student{id=2,name="sherin",grade="B"},

            //    new Student{id=5,name="gyhh",grade="B"},
            //    new Student{id=3,name="sinu",grade="C"}

            //};
            //    var grp = std.GroupBy(n => n.grade).OrderBy(n => n.Key).FirstOrDefault();
            //    foreach (var g in grp)
            //    {

            //        Console.WriteLine($"{g.name} -- {g.grade}");

            //    }
            //    string[] cities = { "Mumbai", "Delhi", "Kolkata", "Bengaluru", "Pune", "Chennai" };
            //    var filtered = cities.OrderBy(c => c.Length).ThenBy(c => c);
            //    foreach (var i in filtered)
            //    {

            //        Console.WriteLine(i);
            //    }
                List<Student> std = new List<Student>
            {
                new Student{id=1,name="knjk"},
                new Student{id=2,name="ggggggg"},
                new Student{id=3,name="jhde"}

            };
            List<Marks> mrk = new List<Marks>
            {
                new Marks { StudentId = 1, Score = 90 },
                new Marks { StudentId = 2, Score = 30 },
                new Marks { StudentId = 3, Score = 50 }
            };

            var join = std.Join(mrk,
                student=>student.id,
                mark=>mark.StudentId,
                (student, mark) => new
                {
                    student.name,
                    mark.Score
                });
            foreach(var i in join)
            {
                Console.WriteLine($"{ i.name}-{i.Score}");
            }
        }
        class Student
        {
            public int id { get; set; }
            public string name { get; set; }
            //public string grade { get; set; }
        }
        class Marks
        {
            public int StudentId { get; set; }
            public int Score { get; set; }
        }
        ////class Student
        //{
        //    public int password { get; set; }
        //    //public int age { get; set; }
        //    public string username { get; set; }
            
        //}
        //class Son
        //{
        //    public string name { get; set; }
        //    public int age { get; set; }
        //}
    }
}
