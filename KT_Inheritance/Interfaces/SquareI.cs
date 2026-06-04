using System.Reflection.Metadata;

namespace KT_Inheritance.Interfaces
{
    internal class SquareI : ITetragon
    {
        private float _a;

        public float A => _a;
        public float B => _a;
        public float Angle => 90f;

        public SquareI(float a)
        {
            _a = a;
        }

        public float CountPerimeter(float a, float b)
        {
            return 4 * _a;
        }

        public float CountArea(float a, float b, float angle)
        {
            return _a * _a;
        }

        public override string ToString()
        {
            return $"   -----{GetType().Name}-----\n" +
                   $"   A - {A}; B - {B}; Angle - {Angle}\n" +
                   $"   Perimeter - {CountPerimeter(A, B)}; Area - {CountArea(A, B, Angle):F2}";
        }
    }
}
