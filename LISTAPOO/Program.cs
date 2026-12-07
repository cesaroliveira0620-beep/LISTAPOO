int opcao;

do
{
    Console.WriteLine();
    Console.WriteLine("LISTA DE EXERCICIOS POO");
    Console.WriteLine("1 - Area do retangulo");
    Console.WriteLine("2 - Area do quadrado (aresta)");
    Console.WriteLine("3 - Area do quadrado (diagonal)");
    Console.WriteLine("4 - Area do triangulo");
    Console.WriteLine("5 - Milhas maritimas para km");
    Console.WriteLine("6 - Dolar para real");
    Console.WriteLine("7 - Maior de dois valores distintos");
    Console.WriteLine("8 - Maior de dois valores ou iguais");
    Console.WriteLine("9 - Terreno grande ou pequeno");
    Console.WriteLine("10 - Peso ideal");
    Console.WriteLine("11 - Verificar e classificar triangulo");
    Console.WriteLine("12 - Verificar triangulo retangulo");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha uma opcao: ");
    opcao = int.Parse(Console.ReadLine()!);

    switch (opcao)
    {
        case 1:
            Retangulo ex1 = new Retangulo();
            Console.Write("Base: ");
            ex1.baseRet = double.Parse(Console.ReadLine()!);
            Console.Write("Altura: ");
            ex1.altura = double.Parse(Console.ReadLine()!);
            Console.WriteLine("Area = " + ex1.CalcularArea().ToString("0.00"));
            break;

        case 2:
            QuadAresta ex2 = new QuadAresta();
            Console.Write("Aresta: ");
            ex2.aresta = double.Parse(Console.ReadLine()!);
            Console.WriteLine("Area = " + ex2.CalcularArea().ToString("0.00"));
            break;

        case 3:
            QuadDiag ex3 = new QuadDiag();
            Console.Write("Diagonal: ");
            ex3.diagonal = double.Parse(Console.ReadLine()!);
            Console.WriteLine("Area = " + ex3.CalcularArea().ToString("0.00"));
            break;

        case 4:
            Triangulo ex4 = new Triangulo();
            Console.Write("Base: ");
            ex4.baseTri = double.Parse(Console.ReadLine()!);
            Console.Write("Altura: ");
            ex4.altura = double.Parse(Console.ReadLine()!);
            Console.WriteLine("Area = " + ex4.CalcularArea().ToString("0.00"));
            break;

        case 5:
            Milhas ex5 = new Milhas();
            Console.Write("Milhas maritimas: ");
            ex5.milhas = double.Parse(Console.ReadLine()!);
            Console.WriteLine("Quilometros = " + ex5.ConverterParaKm().ToString("0.000"));
            break;

        case 6:
            Cambio ex6 = new Cambio();
            Console.Write("Cotacao do dolar: ");
            ex6.cotacao = double.Parse(Console.ReadLine()!);
            Console.Write("Quantidade de dolares: ");
            ex6.dolares = double.Parse(Console.ReadLine()!);
            Console.WriteLine("Valor em reais: R$ " + ex6.ConverterParaReais().ToString("0.00"));
            break;

        case 7:
            MaiorDe2 ex7 = new MaiorDe2();
            Console.Write("Primeiro valor: ");
            ex7.valor1 = double.Parse(Console.ReadLine()!);
            Console.Write("Segundo valor: ");
            ex7.valor2 = double.Parse(Console.ReadLine()!);
            Console.WriteLine("Maior valor: " + ex7.MaiorValor());
            break;

        case 8:
            MaiorOuIgual ex8 = new MaiorOuIgual();
            Console.Write("Primeiro valor: ");
            ex8.valor1 = double.Parse(Console.ReadLine()!);
            Console.Write("Segundo valor: ");
            ex8.valor2 = double.Parse(Console.ReadLine()!);
            if (ex8.SaoIguais())
                Console.WriteLine("Os numeros sao identicos.");
            else
                Console.WriteLine("Maior valor: " + ex8.MaiorValor());
            break;

        case 9:
            AreaTerreno ex9 = new AreaTerreno();
            Console.Write("Base: ");
            ex9.baseRet = double.Parse(Console.ReadLine()!);
            Console.Write("Altura: ");
            ex9.altura = double.Parse(Console.ReadLine()!);
            Console.WriteLine("Area = " + ex9.CalcularArea().ToString("0.00"));
            Console.WriteLine(ex9.ClassificarTerreno());
            break;

        case 10:
            Imc ex10 = new Imc();
            Console.Write("Peso: ");
            ex10.peso = double.Parse(Console.ReadLine()!);
            Console.Write("Altura: ");
            ex10.altura = double.Parse(Console.ReadLine()!);
            Console.WriteLine("R = " + ex10.CalcularRelacao().ToString("0.00"));
            Console.WriteLine(ex10.VerificarSituacao());
            break;

        case 11:
            TrianguloLados ex11 = new TrianguloLados();
            Console.Write("Lado 1: ");
            ex11.lado1 = double.Parse(Console.ReadLine()!);
            Console.Write("Lado 2: ");
            ex11.lado2 = double.Parse(Console.ReadLine()!);
            Console.Write("Lado 3: ");
            ex11.lado3 = double.Parse(Console.ReadLine()!);
            if (ex11.FormaTriangulo())
                Console.WriteLine("Triangulo " + ex11.Classificar());
            else
                Console.WriteLine("Nao forma um triangulo.");
            break;

        case 12:
            TrianguloRet ex12 = new TrianguloRet();
            Console.Write("Lado A: ");
            ex12.a = double.Parse(Console.ReadLine()!);
            Console.Write("Lado B: ");
            ex12.b = double.Parse(Console.ReadLine()!);
            Console.Write("Lado C: ");
            ex12.c = double.Parse(Console.ReadLine()!);
            if (ex12.EhTrianguloRetangulo())
                Console.WriteLine("Forma um triangulo retangulo.");
            else
                Console.WriteLine("Nao forma um triangulo retangulo.");
            break;

        case 0:
            Console.WriteLine("Encerrando...");
            break;

        default:
            Console.WriteLine("Opcao invalida.");
            break;
    }

} while (opcao != 0);