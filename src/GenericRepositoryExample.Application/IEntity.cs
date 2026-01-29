namespace GenericRepositoryExample.Application;

public interface IEntity<TId>
{
    TId Id { get; }
}
