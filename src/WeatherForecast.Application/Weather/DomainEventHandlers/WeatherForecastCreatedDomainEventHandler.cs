using CleanCodePractice.Application.Abstractions.DomainEventHandlers;
using CleanCodePractice.Application.Weather.IntegrationEvents;
using CleanCodePractice.Core.Weather.DomainEvents;
using Microsoft.Extensions.Logging;
using MiniTransit;

namespace CleanCodePractice.Application.Weather.DomainEventHandlers
{
    public sealed class WeatherForecastCreatedDomainEventHandler : DomainEventHandler<WeatherForecastCreatedDomainEvent>
    {
        private readonly IBus _eventBus;

        public WeatherForecastCreatedDomainEventHandler(ILogger<DomainEventHandler<WeatherForecastCreatedDomainEvent>> logger,
            IBus eventBus) : base(logger)
        {
            _eventBus = eventBus;
        }

        protected override async Task OnHandleAsync(WeatherForecastCreatedDomainEvent @event)
        {
            await _eventBus.PublishAsync(new WeatherForecastCreatedEvent(@event.Id, @event.Temperature, @event.Summary, @event.Date, CorrelationId));
        }
    }
}
