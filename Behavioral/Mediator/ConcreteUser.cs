namespace Mediator
{
    //ConcreteColleage
    public class ConcreteUser : User
    {
        public ConcreteUser(IFacebookGroupMediator mediator, string name) : base(mediator, name)
        {}
        public override void Receive(string message)
        {
            Console.WriteLine($"{name}: recebida <= {message}");
        }

        public override void Send(string message)
        {
            Console.WriteLine($"{name}: enviada <= {message}\n");
            mediator.sendMessage(message, this);
        }
    }
}