using System.Reflection.Metadata;

namespace KT_Inheritance.Interfaces
{
    internal class RhombusI : ITetragon
    {
        private float _a;
        private float _angle;

        public float A => _a;
        public float B => _a; 
        public float Angle => _angle;

        public RhombusI(float a, float angle)
        {
            _a = a;
            _angle = angle;
        }

        public float CountPerimeter(float a, float b)
        {
            return 4 * _a;
        }

        public float CountArea(float a, float b, float angle)
        {
            return _a * _a * (float)Math.Sin(angle * Math.PI / 180.0);
        }

        public override string ToString()
        {
            return $"   -----{GetType().Name}-----\n" +
                   $"   A - {A}; B - {B}; Angle - {Angle}\n" +
                   $"   Perimeter - {CountPerimeter(A, B)}; Area - {CountArea(A, B, Angle):F2}";
        }
    }
}
