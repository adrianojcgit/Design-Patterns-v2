using Iterator;

ConcreteCollection colecao = new ConcreteCollection();
colecao.AddCliente(new Cliente("Camila", 10));
colecao.AddCliente(new Cliente("Juliana", 11));
colecao.AddCliente(new Cliente("Flávio", 12));
colecao.AddCliente(new Cliente("Andréa", 13));
colecao.AddCliente(new Cliente("Laura", 14));

Iteratorr iterator = colecao.CreateIterator();
Console.WriteLine("### Usando o padrão Iterador ###\n");
Console.WriteLine("Pressione algo para iniciar");
Console.ReadKey();
     
Console.WriteLine("Iterando sobre a coleção de Clientes :\n ");
for (Cliente cliente = iterator.First(); !iterator.IsDone; cliente = iterator.Next())
    Console.WriteLine($"ID : {cliente.Id} & Nome : {cliente.Nome}");

Console.Read();