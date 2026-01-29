namespace GenericRepositoryExample.Application
{
    public abstract class BaseEntity<TPrimaryKey> 
    {
        public TPrimaryKey? Id { get; set; }
    }
}
