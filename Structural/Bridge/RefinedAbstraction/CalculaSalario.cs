using bridge.Abstraction;
using bridge.Domain;
using bridge.Implementor;

namespace bridge.RefinedAbstraction
{
    public class CalculaSalario : AbstractionGeraArquivo
    {
        public CalculaSalario(IGeraArquivo geraArquivo) : base(geraArquivo)
        { }

        public void ProcessaSalarioFuncionario(Funcionario funcionario)
        {
            funcionario.SalarioTotal = funcionario.SalarioBase + funcionario.Incentivo;
            Console.WriteLine($"Valor do salario total para o funcionario {funcionario.Nome} é no valor de {funcionario.SalarioTotal}");
            geraArquivo.GravaArquivo(funcionario);
        }
    }
}