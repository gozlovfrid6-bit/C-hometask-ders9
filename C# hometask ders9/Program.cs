namespace C__hometask_ders9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //task1
            Kettle k1 = new Kettle("kettle", "k44", 34, 200, 100);
            k1.Desc();
            k1.Show();
            k1.Sound();
            Console.WriteLine("_______________________________");
            Console.WriteLine();

            //task2
            Shape[] shapes =
            {
                new Rectangle(4, 5),
                new Circle(3),
                new RightTriangle(6, 4),
            };

            foreach (Shape shape in shapes)
            {
                Console.WriteLine($"{shape.GetType().Name} sahesi: {shape.GetArea()}");
            }

        }
    }
}
