using System.Reflection.Metadata;

namespace KT_Inheritance.Interfaces
{
    internal class ParallelogramI : ITetragon
    {
        private float _a;
        private float _b;
        private float _angle;

        public float A => _a;
        public float B => _b;
        public float Angle => _angle;

        public ParallelogramI(float a, float b, float angle)
        {
            _a = a;
            _b = b;
            _angle = angle;
        }

        public float CountPerimeter(float a, float b)
        {
            return 2 * (a + b);
        }

        public float CountArea(float a, float b, float angle)
        {
            return a * b * (float)Math.Sin(angle * Math.PI / 180.0);
        }

        public override string ToString()
        {
            return $"   -----{GetType().Name}-----\n" +
                   $"   A - {A}; B - {B}; Angle - {Angle}\n" +
                   $"   Perimeter - {CountPerimeter(A, B)}; Area - {CountArea(A, B, Angle):F2}";
        }
    }
}
