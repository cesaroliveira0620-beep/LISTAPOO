internal class Cambio
{
    public double cotacao;
    public double dolares;

    public double ConverterParaReais()
    {
        return cotacao * dolares;
    }
}
