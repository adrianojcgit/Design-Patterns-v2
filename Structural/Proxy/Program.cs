using proxy;

Console.WriteLine("### Exemplo de implementa ção do padrão Proxy ###\n");
Console.WriteLine("\nFuncionário com perfil 'Programador' acessando a pasta compartilhada proxy");
//Acesso Programador
Funcionario func1 = new Funcionario("Roberto", "123456", "Programador");
PastaCompartilhadaProxy pastaCompartilhadaProxy1 = new PastaCompartilhadaProxy(func1);
pastaCompartilhadaProxy1.OperacaoDeLeituraGravacao();
//Acesso Usuário
Console.WriteLine("\nFuncionário com perfil 'Usuario' acessando a pasta compartilhada proxy");
Funcionario func2 = new Funcionario("Juliana", "123456", "Usuario");
PastaCompartilhadaProxy pastaCompartilhadaProxy2 = new PastaCompartilhadaProxy(func2);
pastaCompartilhadaProxy2.OperacaoDeLeituraGravacao();
//Acesso CEO
Console.WriteLine("\nFuncionário com perfil 'CEO' acessando a pasta compartilhada proxy");
Funcionario func3 = new Funcionario("Julio", "123456", "CEO");
PastaCompartilhadaProxy pastaCompartilhadaProxy3 = new PastaCompartilhadaProxy(func3);
pastaCompartilhadaProxy3.OperacaoDeLeituraGravacao();

Console.Read();