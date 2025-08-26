using bridge.ConcreteImplementor;
using bridge.Domain;
using bridge.RefinedAbstraction;

CalculaSalario calculaSalario = new CalculaSalario(new GeraXML());
Funcionario funcionario = new Funcionario
{
    Id = 101,
    Nome = "Camila",
    SalarioBase = 3000,
    Incentivo = 2000
};

calculaSalario.ProcessaSalarioFuncionario(funcionario);
funcionario.Incentivo = 2500;
calculaSalario = new CalculaSalario(new GeraJson());
calculaSalario.ProcessaSalarioFuncionario(funcionario);
Console.ReadKey();