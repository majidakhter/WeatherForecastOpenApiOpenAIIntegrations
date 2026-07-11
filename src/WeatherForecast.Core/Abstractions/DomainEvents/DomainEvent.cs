using MediatR;

namespace CleanCodePractice.Core.Abstractions.DomainEvents
{
    public abstract record DomainEvent : INotification;
}
