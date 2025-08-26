namespace Iterator
{
    //ConcreteCollection
    public class ConcreteCollection : IAbstractCollection
    {
        private List<Cliente> listaClientes = new List<Cliente>();

        public Iteratorr CreateIterator()
        {
            return new Iteratorr(this);
        }

        public int Count
        {
            get { return listaClientes.Count; }
        }

        public void AddCliente(Cliente cliente)
        {
            listaClientes.Add(cliente);
        }

        public Cliente GetCliente(int posicao)
        {
            return listaClientes[posicao];
        }
    }
}