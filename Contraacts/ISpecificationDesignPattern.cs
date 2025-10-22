namespace Contraacts
{
    public interface ISpecificationDesignPattern<T>
    {
        public bool IsSatisfiedBy(T entity);
    }
}