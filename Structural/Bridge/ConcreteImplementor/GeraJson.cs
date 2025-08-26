using System.Text.Json;
using bridge.Domain;
using bridge.Implementor;

namespace bridge.ConcreteImplementor
{
    public class GeraJson : IGeraArquivo
    {
        private string nomeArquivo = "SalarioFuncionario.json";
        public void GravaArquivo(Funcionario funcionario)
        {
            var funcionarioSerializado = JsonSerializer.Serialize(funcionario);
            File.WriteAllText(nomeArquivo, funcionarioSerializado);
            Console.WriteLine($"Salario para o Funcionario : { funcionario.Nome } gerado com sucesso em : { nomeArquivo }\n");
        }
    }
}