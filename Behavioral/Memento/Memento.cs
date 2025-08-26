namespace Memento
{
    public class Memento : ICaretaker, IOriginator
    {
        private int primeiroNumero;
        private int segundoNumero;

        public Memento(int primeiroNumero, int segundoNumero)
        {
            this.primeiroNumero = primeiroNumero;
            this.segundoNumero = segundoNumero;
        }

        public int GetPrimeiroNumero()
        {
            return this.primeiroNumero;
        }

        public int GetSegundoNumero()
        {
            return this.segundoNumero;
        }
    }
}