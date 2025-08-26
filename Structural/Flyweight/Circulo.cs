namespace flyweight
{
    //ConcreteFlyweight
    public class Circulo : IForma
    {
        public string? Cor { get; set; }
        private int x = 10;
        private int y = 20;
        private int raio = 30;

        public void SetCor(string cor)
        {
            this.Cor = cor;
        }
        public void Desenhar()
        {
            Console.WriteLine($"Circulo: Desenhar() [Cor: {Cor} x: {x}, y : {y}, raio: {raio}]");
        }
    }
}