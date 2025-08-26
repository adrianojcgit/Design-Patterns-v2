using decorator.Component;

namespace decorator.Decorator
{
    //Decorator
    public  class PizzaDecorator : IPizza
    {
        private readonly IPizza _pizza;

        public PizzaDecorator(IPizza pizza)
        {
            this._pizza = pizza;
        }
        public virtual string Opcionais()
        {
            var pizza = _pizza.Opcionais();
            return pizza;
        }

        public virtual decimal Preco()
        {
            var preco = _pizza.Preco();
            return preco;
        }
    }
}