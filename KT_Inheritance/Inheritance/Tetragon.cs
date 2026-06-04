namespace KT_Inheritance.Inheritance
{
    internal class Tetragon
    {
        protected float _a;
        protected float _b;
        protected float _angle;

        public Tetragon(float a, float b, float angle)
        {
            _a = a;
            _b = b;
            _angle = angle;
        }

        public float A => _a;
        public float B => _b;
        public float Angle => _angle;

        public virtual float CountPerimeter(float a, float b)
        {
            return 2 * (a + b);
        }

        public virtual float CountArea(float a, float b, float angle)
        {
            double radians = angle * Math.PI / 180.0;
            return a * b * (float)Math.Sin(radians);
        }

        public override string ToString()
        {
            return $"   -----{GetType().Name}-----\n" +
                   $"   A - {_a}; B - {_b}; Angle - {_angle}\n" +
                   $"   Perimeter - {CountPerimeter(_a, _b)}; Area - {CountArea(_a, _b, _angle):F2}";
        }
    }
}
