using Contraacts;
using Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Repository
{
    //RepositoryBase contain all common functionality of child repositorries
    public class RepositoryBase<T> : IRepositoryBase<T> where T : class
    {
        private readonly RepositoryContext _RepositoryContext;

        public RepositoryBase(RepositoryContext RepositoryContext)
        {
            _RepositoryContext = RepositoryContext;
        }

        //we trach change because we don't want manually call dbcontext.update()
        //Create
        public void Create(T entity) => _RepositoryContext.Set<T>().Add(entity);

        //Read
        //find all
        public IQueryable<T> FindAll(bool trackChanges) =>
            !trackChanges ? _RepositoryContext.Set<T>().AsNoTracking() : _RepositoryContext.Set<T>();

        //find by that
        public IQueryable<T> FindByConditionSingle(System.Linq.Expressions.Expression<Func<T, bool>> expression, bool trackChanges)
        =>
            !trackChanges ? _RepositoryContext.Set<T>().Where(expression).AsNoTracking()
            : _RepositoryContext.Set<T>().Where(expression);

        //find by NOT that
        public IQueryable<T> FindByConditionNot(bool trackChanges, Expression<Func<T, bool>> expression)
        {
            var combinedExpression = CombineExpressions("NOT", expression);

            return !trackChanges
             ? _RepositoryContext.Set<T>().Where(combinedExpression).AsNoTracking()
             : _RepositoryContext.Set<T>().Where(combinedExpression);
        }

        //find by All&& of thoese
        public IQueryable<T> FindByConditionsAND(bool trackChanges, params Expression<Func<T, bool>>[] expressions)
        {
            var combinedExpression = CombineExpressions("AND", expressions);

            return !trackChanges
             ? _RepositoryContext.Set<T>().Where(combinedExpression).AsNoTracking()
             : _RepositoryContext.Set<T>().Where(combinedExpression);
        }

        //find by OR|| of thoese
        public IQueryable<T> FindByConditionsOR(bool trackChanges, params Expression<Func<T, bool>>[] expressions)
        {
            var combinedExpression = CombineExpressions("OR", expressions);

            return !trackChanges
             ? _RepositoryContext.Set<T>().Where(combinedExpression).AsNoTracking()
             : _RepositoryContext.Set<T>().Where(combinedExpression);
        }

        private Expression<Func<T, bool>> CombineExpressions(string LogicalOperator, params Expression<Func<T, bool>>[] expressions)
        {
            var parameter = Expression.Parameter(typeof(T));
            Expression combinedBody;
            if (LogicalOperator.Equals("AND"))
            {
                combinedBody = expressions.Aggregate((Expression)null, (current, expression) =>
                current == null
             ? Expression.Invoke(expression, parameter)
             : Expression.AndAlso(current, Expression.Invoke(expression, parameter)));
                return Expression.Lambda<Func<T, bool>>(combinedBody, parameter);
            }
            else if (LogicalOperator.Equals("OR"))
            {
                combinedBody = expressions.Aggregate((Expression)null, (current, expression) =>
               current == null
              ? Expression.Invoke(expression, parameter)
              : Expression.OrElse(current, Expression.Invoke(expression, parameter)));
                return Expression.Lambda<Func<T, bool>>(combinedBody, parameter);
            }
            else if (LogicalOperator.Equals("NOT"))
            {
                var notExpression = Expression.Not(Expression.Invoke(expressions[0], parameter));

                return Expression.Lambda<Func<T, bool>>(notExpression, parameter);
            }
            return null;
        }

        //Update
        public void Update(T entity) => _RepositoryContext.Set<T>().Update(entity);

        //Delete
        public void Delete(T entity) => _RepositoryContext.Set<T>().Remove(entity);

        public void DeleteRange(Expression<Func<T, bool>> expression) =>
                _RepositoryContext.Set<T>().RemoveRange(_RepositoryContext.Set<T>().Where(expression));

        //Generic Include Method
        public IQueryable<T> IncludeRelatedEntities(params Expression<Func<T, object>>[] includes)
        {
            var query = _RepositoryContext.Set<T>().AsQueryable();

            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return query;
        }
    }
}

//Set<T> is a method in the DbContext class in Entity Framework that provides access to the entities of
//a particular type T in a database.

//When using Entity Framework, a DbContext instance represents a session with the database, and it can be
//used to query, insert, update, and delete data. The Set<T> method is one of the main entry points for
//performing these operations.

//Set<T> returns an IDbSet<T> instance, which is a collection of entities of the specified type T.
//The IDbSet<T> interface provides a set of methods for querying and modifying the entities in the collection.

//When Set<T> is called on a DbContext instance, Entity Framework will use reflection to generate a
//queryable representation of the database table or view that corresponds to the specified entity type T.
//This means that any LINQ expression that operates on the IDbSet<T> instance returned by Set<T> is
//translated by Entity Framework into an SQL query that is executed against the underlying database.

//In summary, Set<T> is a method in the DbContext class in Entity Framework that returns a collection
//of entities of the specified type T, and allows querying, inserting, updating, and deleting data using
//LINQ and other methods provided by IDbSet<T>.

//Queryable is a.NET framework interface in the System.Linq namespace that provides a set of
//extension methods for querying data from different data sources.
//The Queryable interface allows for constructing queries against various
//data sources(e.g., databases, in-memory collections, etc.) using a common syntax, which is similar
//to SQL-like syntax.The interface supports common operations such as filtering, sorting, grouping, and projection.

//Queryable is a powerful interface that enables LINQ(Language Integrated Query) technology, which
//allows developers to write queries in their programming languages(such as C# or VB.NET) rather than
//writing raw SQL statements. Queries constructed using Queryable are translated by the underlying
//data provider (e.g., Entity Framework) into optimized SQL statements, which are executed against
//the data source to retrieve the desired data.

//The IQueryable<T> interface is an extension of IEnumerable<T> and provides additional query
//capabilities.IQueryable<T> allows for the deferred execution of queries, meaning that the query
//is not executed until the data is actually enumerated or materialized, which helps to optimize
//performance by allowing the data provider to translate the query into the most efficient form.
//impornart feature about IQueryable: when you work with it you work with data in the database which mean data  not returned yet in memory until it converted to list or singleOrDefault
//this help in preformance when retrieve data from db