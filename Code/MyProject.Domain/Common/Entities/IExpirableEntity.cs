namespace MyProject.Domain.Common.Entities;

public interface IExpirableEntity
{
    DateTimeOffset? ExpirationDateUtc { get; }
}

