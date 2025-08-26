using composite.Component;

namespace composite.Leaf
{
    //Leaf
    public class Funcionario : HoraTrabalhada
    {
        public int Id { get; set; }
        public int Horas { get; set; }
        public override int GetHoraTrabalhada()
        {
            Console.WriteLine($"O Funcionario {Id} - {Nome} registrou {Horas} trabalhadas");
            return Horas;
        }
    }
}