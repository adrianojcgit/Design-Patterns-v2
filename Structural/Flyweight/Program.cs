using flyweight;

Console.WriteLine("\n### Círculos Amarelos");
for (int i = 0; i < 3; i++)
{
    var circulo = (Circulo)formaFactory.GetForma("circulo");
    circulo.SetCor("Amarelo");
    circulo.Desenhar();
}

Console.WriteLine("\n### Círculos Verdes");
for (int i = 0; i < 3; i++)
{
    var circulo = (Circulo)formaFactory.GetForma("circulo");
    circulo.SetCor("Verde");
    circulo.Desenhar();
}

Console.WriteLine("\n### Círculos Azuis");
for (int i = 0; i < 3; i++)
{
    var circulo = (Circulo)formaFactory.GetForma("circulo");
    circulo.SetCor("Azul");
    circulo.Desenhar();
}

Console.WriteLine("\n### Círculos Vermelhos");
for (int i = 0; i < 3; i++)
{
    var circulo = (Circulo)formaFactory.GetForma("circulo");
    circulo.SetCor("Vermelho");
    circulo.Desenhar();
}

Console.ReadKey();