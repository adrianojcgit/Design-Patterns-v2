using Mediator;

IFacebookGroupMediator facebookMediator = new ConcreteFacebookGroupMediator();
User camila = new ConcreteUser(facebookMediator, "Camila");
User lucia = new ConcreteUser(facebookMediator, "Lucia");
User laura = new ConcreteUser(facebookMediator, "Laura");
User marta = new ConcreteUser(facebookMediator, "Marta");

facebookMediator.RegisterUser(camila);
facebookMediator.RegisterUser(lucia);
facebookMediator.RegisterUser(laura);
facebookMediator.RegisterUser(marta);

camila.Send("O canal padroes.com " +
"Esta apresentando uma serie sobre Padrões de Projetos");
marta.Send("Onde posso encontrar os vídeos ?");
camila.Send("Veja a playist 'Design Patterns'");

Console.Read();