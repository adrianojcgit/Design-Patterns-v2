namespace Iterator
{
    //IAbstractIterator
    public interface IAbstractIterator
    {
        Cliente First();
        Cliente Next();
        bool IsDone { get;  }
    }
}