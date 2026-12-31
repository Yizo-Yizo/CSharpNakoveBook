namespace C_
{
    public class StudentLINQ
    {
        public string? Name { get; set; }
        public string? LastName { get; set; }
        public int Age { get; set; }

        public StudentLINQ(string? name, string? lastName, int age)
        {
            Name = name;
            LastName = lastName;
            Age = age;
        }
    }

}