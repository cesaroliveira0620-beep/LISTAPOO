internal class TrianguloRet
{
    public double a;
    public double b;
    public double c;

    public bool EhTrianguloRetangulo()
    {
        double a2 = Math.Round(a * a, 2);
        double b2 = Math.Round(b * b, 2);
        double c2 = Math.Round(c * c, 2);

        return (a2 == Math.Round(b2 + c2, 2)) ||
               (b2 == Math.Round(a2 + c2, 2)) ||
               (c2 == Math.Round(a2 + b2, 2));
    }
}