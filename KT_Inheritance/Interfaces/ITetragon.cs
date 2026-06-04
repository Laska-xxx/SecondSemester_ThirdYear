namespace KT_Inheritance.Interfaces
{
    internal interface ITetragon
    {
        float A { get; }
        float B { get; }
        float Angle { get; }

        float CountPerimeter(float a, float b);
        float CountArea(float a, float b, float angle);
    }
}
