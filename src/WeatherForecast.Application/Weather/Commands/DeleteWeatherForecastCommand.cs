using CleanCodePractice.Application.Abstractions.Commands;
using CleanCodePractice.Application.Abstractions.Repositories;
using CleanCodePractice.Core.Weather.Entities;
using CleanCodePractice.Core.Abstractions.Guards;

namespace CleanCodePractice.Application.Weather.Commands
{
    public sealed record DeleteWeatherForecastCommand(Guid Id) : Command;

    public sealed class DeleteWeatherForecastCommandHandler : CommandHandler<DeleteWeatherForecastCommand>
    {
        private readonly IRepository<WeatherForecast> _repository;

        public DeleteWeatherForecastCommandHandler(IRepository<WeatherForecast> repository,
            IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _repository = repository;
        }

        protected override async Task HandleAsync(DeleteWeatherForecastCommand request)
        {
            var forecast = await _repository.GetByIdAsync(request.Id);
            forecast = Guard.Against.NotFound(forecast);
            _repository.Delete(forecast);
            await UnitOfWork.CommitAsync();
        }
    }
}
