using System.Reflection.Metadata;

namespace KT_Inheritance.Interfaces
{
    internal class RectangleI : ITetragon
    {
        private float _a;
        private float _b;

        public float A => _a;
        public float B => _b;
        public float Angle => 90f;

        public RectangleI(float a, float b)
        {
            _a = a;
            _b = b;
        }

        public float CountPerimeter(float a, float b)
        {
            return 2 * (a + b);
        }

        public float CountArea(float a, float b, float angle = 90)
        {
            return a * b;
        }

        public override string ToString()
        {
            return $"   -----{GetType().Name}-----\n" +
                   $"   A - {A}; B - {B}; Angle - {Angle}\n" +
                   $"   Perimeter - {CountPerimeter(A, B)}; Area - {CountArea(A, B, Angle):F2}";
        }
    }
}
