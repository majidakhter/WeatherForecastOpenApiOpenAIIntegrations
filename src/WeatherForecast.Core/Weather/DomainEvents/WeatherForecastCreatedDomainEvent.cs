using CleanCodePractice.Core.Abstractions.DomainEvents;

namespace CleanCodePractice.Core.Weather.DomainEvents
{
    public sealed record WeatherForecastCreatedDomainEvent(Guid Id, int Temperature, string Summary, DateTime Date) : DomainEvent;
}
