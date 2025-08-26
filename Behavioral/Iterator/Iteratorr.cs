namespace Iterator
{
    //ConcreteIterator
    public class Iteratorr : IAbstractIterator
    {
        private int current = 0;
        private int step = 1;
        private ConcreteCollection collection;

        public Iteratorr(ConcreteCollection concreteCollection)
        {
            this.collection = concreteCollection;
        }
        public Cliente First()
        {
            current = 0;
            return collection.GetCliente(current);
        }

        public Cliente Next()
        {
            current += step;
            if (!IsDone)
                return collection.GetCliente(current);
            else
                return null;
        }
        public bool IsDone
        {
            get { return current >= collection.Count; }
        }
    }
}