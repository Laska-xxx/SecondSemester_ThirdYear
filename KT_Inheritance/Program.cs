using KT_Inheritance.Inheritance;
using KT_Inheritance.Interfaces;

namespace KT_Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Tetragon[] tetragons =
            [
                new Quadrilateral(6, 7, 69),
                new ConvexQuadrilateral(6, 8, 75),
                new Parallelogram(4, 6, 45),
                new Rectangle(5, 10),
                new Rhombus(6, 30),
                new Square(4)
            ];

            Console.WriteLine("----------Inheritance----------");

            for (int i = 0; i < tetragons.Length; i++)
            {
                Console.WriteLine(tetragons[i].ToString());

                Console.WriteLine();
            }

            ITetragon[] tetragons1 =
            [
                new QuadrilateralI(6, 7, 69),
                new ConvexQuadrilateralI(6, 8, 75),
                new ParallelogramI(4, 6, 45),
                new RectangleI(5, 10),
                new RhombusI(6, 30),
                new SquareI(4)
            ];

            Console.WriteLine("----------Interfaces----------");

            for (int i = 0; i < tetragons1.Length; i++)
            {
                Console.WriteLine(tetragons1[i].ToString());

                Console.WriteLine();
            }
        }
    }
}
