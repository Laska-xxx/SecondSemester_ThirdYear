namespace KT_Inheritance.Inheritance
{
    internal class Square : Rectangle
    {
        public Square(float a) : base(a, a)
        {

        }

        public override float CountPerimeter(float a, float b)
        {
            return 4 * a;
        }

        public override float CountArea(float a, float b, float angle)
        {
            return a * a;
        }
    }
}
