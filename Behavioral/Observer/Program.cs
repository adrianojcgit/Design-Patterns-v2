using Observer;

ConcreteSubject IPhone11 = new ConcreteSubject("Phone 11 ", 4900, "Sem Estoque");
Console.WriteLine("Phone 11 - estado atual : " + IPhone11.GetDisponibilidade());
Console.WriteLine("\nObservers inscritos para receber notificações sobre o produto IPhone 11\n");
ConcreteObserver camila = new ConcreteObserver("Camila", IPhone11);
ConcreteObserver marcia = new ConcreteObserver("Marcia", IPhone11);
ConcreteObserver juliana = new ConcreteObserver("Juliana", IPhone11);
Console.WriteLine("\nPressione algo para alterar a disponibilidade e notificar os observers\n");
Console.ReadKey();
IPhone11.SetDisponibilidade("Disponível");

Console.Read();