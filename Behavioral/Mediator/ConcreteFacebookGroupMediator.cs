namespace Mediator
{
    //ConcreteMediator
    public class ConcreteFacebookGroupMediator : IFacebookGroupMediator
    {
        private List<User> userList = new List<User>();
        public void RegisterUser(User user)
        {
            userList.Add(user);
        }

        public void sendMessage(string message, User user)
        {
            foreach (var u in userList)
            {
                if (u != user)
                    u.Receive(message);
            }
        }
    }
}