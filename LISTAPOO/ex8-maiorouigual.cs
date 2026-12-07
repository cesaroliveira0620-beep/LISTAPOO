internal class MaiorOuIgual
{
    public double valor1;
    public double valor2;

    public bool SaoIguais()
    {
        return valor1 == valor2;
    }

    public double MaiorValor()
    {
        if (valor1 > valor2)
            return valor1;
        else
            return valor2;
    }
}

