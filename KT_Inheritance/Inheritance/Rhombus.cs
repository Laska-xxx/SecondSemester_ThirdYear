namespace KT_Inheritance.Inheritance
{
    internal class Rhombus : Parallelogram
    {
        public Rhombus(float a, float angle) : base(a, a, angle)
        {

        }

        public override float CountPerimeter(float a, float b)
        {
            return 4 * a;
        }

        public override float CountArea(float a, float b, float angle)
        {
            return base.CountArea(a, a, angle);
        }
    }
}
