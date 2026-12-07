internal class AreaTerreno
{
    public double baseRet;
    public double altura;

    public double CalcularArea()
    {
        return baseRet * altura;
    }

    public string ClassificarTerreno()
    {
        if (CalcularArea() > 100)
            return "Terreno grande";
        else
            return "Terreno pequeno";
    }
}