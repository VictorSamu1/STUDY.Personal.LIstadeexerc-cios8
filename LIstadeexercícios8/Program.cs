// See https://aka.ms/new-console-template for more information

Console.WriteLine("calculo da área de um triângulo");


double AREA, BASE, ALTURA;

Console.WriteLine("Digite o valor da base");
BASE = Double.Parse(Console.ReadLine());

Console.WriteLine("Digite o valor da altura");
ALTURA = Double.Parse(Console.ReadLine());

AREA = BASE * ALTURA / 2;

Console.WriteLine("O valor da área é de:" + AREA);