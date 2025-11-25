namespace Week5
{
    public class Teacher
    {
        public string Name { get; set; }

        // Virtual method (can be overridden)
        public virtual void Teaching()
        {
            Console.WriteLine("Teacher teaches in English");
        }

        // Sealed method - cannot be overridden
        public void SalaryInfo()
        {
            Console.WriteLine("Salary information is confidential.");
        }
    }
}
