using MediatR;

namespace CleanCodePractice.Application.Abstractions.Queries
{
    public abstract record Query<T> : IRequest<T>;
}
