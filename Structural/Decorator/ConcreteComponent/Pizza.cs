using decorator.Component;

namespace decorator.ConcreteComponent
{
    //ConcreteComponent
    public class Pizza : IPizza
    {
        public string Opcionais()
        {
            var pizza = "Pizza padrão ou normal";
            return pizza;
        }

        public decimal Preco()
        {
            var preco = 10.00M;
            return preco;
        }
    }
}