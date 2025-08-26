namespace Mediator
{
    //Mediator
    public interface IFacebookGroupMediator
    {
        void sendMessage(string msg, User user);
        void RegisterUser(User user);
    }
}