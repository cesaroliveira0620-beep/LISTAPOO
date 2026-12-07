internal class TrianguloLados
{
    public double lado1;
    public double lado2;
    public double lado3;

    public bool FormaTriangulo()
    {
        return (lado1 + lado2 > lado3) &&
               (lado1 + lado3 > lado2) &&
               (lado2 + lado3 > lado1);
    }

    public string Classificar()
    {
        if (lado1 == lado2 && lado2 == lado3)
            return "Equilátero";
        else if (lado1 == lado2 || lado1 == lado3 || lado2 == lado3)
            return "Isósceles";
        else
            return "Escaleno";
    }
}