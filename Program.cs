namespace _20260108_InterfacesDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PrintContainerInfo(null);    // This wi6ll throw an exception

            MyFirstContainer c1 = new MyFirstContainer();
            PrintContainerInfo(c1);

            double[] source = new double[] { 10.1, -20.2, -30.3 };

            Array.Sort(source);


            //PrintContainerInfo(source);

            MySecondContainer c2 = new MySecondContainer(source);
            PrintContainerInfo(c2);

            Student[] students = new Student[]
            {
                new Student("Charlie", 19),
                new Student("Bob", 22),
                new Student("Alice", 20)
            };

            for (int i = 0; i < students.Length; i++)
            {
                Console.WriteLine(students[i]);
            }

            // Array.Sort(students);
            Array.Sort(students, new StudentComparerByName());

            Console.ForegroundColor = ConsoleColor.Yellow;
            for (int i = 0; i < students.Length; i++)
            {
                Console.WriteLine(students[i]);
            }

            // Array.Sort(students);
            Array.Sort(students, new StudentComparerByAge());

            Console.ForegroundColor = ConsoleColor.Red;
            for (int i = 0; i < students.Length; i++)
            {
                Console.WriteLine(students[i]);
            }
        }

        // use of container 
        public static void PrintContainerInfo(IContainer container)
        {
            if (container == null)
            {
                Console.WriteLine("Container is empty");
                return;
            }

            Console.WriteLine($"Container has {container.Count} items.");
            for (int i = 0; i < container.Count; i++)
            {
                Console.WriteLine($"Item {i}: {container.GetItemByPosition(i)}");
            }
        }
    }
}
