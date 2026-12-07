internal class Imc
{
    public double peso;
    public double altura;

    public double CalcularRelacao()
    {
        return peso / (altura * altura);
    }

    public string VerificarSituacao()
    {
        double r = CalcularRelacao();

        if (r < 20)
            return "Abaixo do peso";
        else if (r < 25)
            return "Peso ideal";
        else
            return "Acima do peso";
    }
}
