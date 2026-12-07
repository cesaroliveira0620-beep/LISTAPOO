internal class Milhas
{
    public double milhas;

    public double ConverterParaKm()
    {
        double metros = milhas * 1852;
        return metros / 1000;
    }
}
