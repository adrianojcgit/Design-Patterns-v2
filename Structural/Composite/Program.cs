using composite.Composite;
using composite.Leaf;

Organizacao organizacao = new Organizacao { Nome = "Propaganda & Marketing S/A" };
//Departamento de TI
Organizacao departamentoTI = new Organizacao { Nome = " TI " };
departamentoTI.Add(new Funcionario { Id = 1001, Nome = "Camila", Horas = 8 });
departamentoTI.Add(new Funcionario { Id = 1002, Nome = "João", Horas = 6 });
departamentoTI.Add(new Funcionario { Id = 1005, Nome = "Amanda", Horas = 8 });
//Departamento de Contabilidade
Organizacao departamentoContabilidade = new Organizacao { Nome = " Contabilidade " };
departamentoContabilidade.Add(new Funcionario { Id = 1003, Nome = "Márcia", Horas = 7 });
departamentoContabilidade.Add(new Funcionario { Id = 1004, Nome = "Jeniffer", Horas = 5 });
//
organizacao.Add(departamentoTI);
organizacao.Add(departamentoContabilidade);
organizacao.GetHoraTrabalhada();
//
Console.ReadKey();