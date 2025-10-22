using Contraacts;
using System.Linq.Expressions;

namespace Repository.Extensions
{
    public class SingleSpecification<T> : ISpecificationDesignPattern<T>
    {
        public Expression<Func<T, bool>> Expression { get; }

        protected SingleSpecification(Expression<Func<T, bool>> expression)
        {
            Expression = expression;
        }

        public bool IsSatisfiedBy(T entity)
        {
            //var result = Expression.Compile()(entity);//at one line
            var ExpressionCompilationResult = Expression.Compile();//when expression compile we get what inside it, here it is Func<T, bool>
            var result = ExpressionCompilationResult(entity);//then we want invoke the Func delegate,how this? simply as u learned as any method call or invocation
            return result;
        }
    }

    public class NotSpecification<T> : ISpecificationDesignPattern<T>
    {
        private readonly ISpecificationDesignPattern<T> _specification;

        public NotSpecification(ISpecificationDesignPattern<T> specification)
        {
            _specification = specification;
        }

        public bool IsSatisfiedBy(T entity)
        {
            return !_specification.IsSatisfiedBy(entity);
        }
    }

    public class AndSpecification<T> : ISpecificationDesignPattern<T>
    {
        private readonly ISpecificationDesignPattern<T> _left;
        private readonly ISpecificationDesignPattern<T> _right;

        public AndSpecification(ISpecificationDesignPattern<T> left, ISpecificationDesignPattern<T> right)
        {
            _left = left;
            _right = right;
        }

        public bool IsSatisfiedBy(T entity)
        {
            return _left.IsSatisfiedBy(entity) && _right.IsSatisfiedBy(entity);
        }
    }

    public class OrSpecification<T> : ISpecificationDesignPattern<T>
    {
        private readonly ISpecificationDesignPattern<T> _left;
        private readonly ISpecificationDesignPattern<T> _right;

        public OrSpecification(ISpecificationDesignPattern<T> left, ISpecificationDesignPattern<T> right)
        {
            _left = left;
            _right = right;
        }

        public bool IsSatisfiedBy(T entity)
        {
            return _left.IsSatisfiedBy(entity) || _right.IsSatisfiedBy(entity);
        }
    }

    //note thhat you may be ask why we add the 3 method as extensions the interface where we can added to it directly
    //bc extesions mustnot be implmented like regulrar method, and if the 3 was regurlar this mean each class shoud implment the 3 and we don't want that
    public static class SpecificationExtensions
    {
        public static ISpecificationDesignPattern<T> AndSpecification<T>(this ISpecificationDesignPattern<T> left, ISpecificationDesignPattern<T> right)
        {
            return new AndSpecification<T>(left, right);
        }

        public static ISpecificationDesignPattern<T> OrSpecification<T>(this ISpecificationDesignPattern<T> left, ISpecificationDesignPattern<T> right)
        {
            return new OrSpecification<T>(left, right);
        }

        public static ISpecificationDesignPattern<T> NotSpecification<T>(this ISpecificationDesignPattern<T> specification)
        {
            return new NotSpecification<T>(specification);
        }
    }
}