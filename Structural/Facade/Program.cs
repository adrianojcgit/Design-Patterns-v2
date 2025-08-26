using facade.PatternFacade;
using facade.SubSystem;

Myfacade concedeCreditoFace = new Myfacade();
Cliente cliente = new Cliente("Marcelo");
bool resultado = concedeCreditoFace.ConcederEmprestimo(cliente, 199000.00);
Console.WriteLine($"O emprestimo solicidado pelo cliente {cliente.Nome} foi " + (resultado ? "Aceito" : "Negado") );
Console.ReadKey();