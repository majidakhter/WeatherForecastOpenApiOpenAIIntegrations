using AutoMapper;
using CleanCodePractice.Application.Abstractions.Queries;
using CleanCodePractice.Application.Weather.Models;
using CleanCodePractice.Application.Abstractions.Repositories;
using CleanCodePractice.Core.Weather.Entities;
using CleanCodePractice.Core.Abstractions.Guards;

namespace CleanCodePractice.Application.Weather.Queries
{
    public sealed record GetWeatherForecastQuery(Guid Id) : Query<WeatherForecastDto>;

    public sealed class GetWeatherForecastQueryHandler : QueryHandler<GetWeatherForecastQuery, WeatherForecastDto>
    {
        private readonly IRepository<WeatherForecast> _repository;

        public GetWeatherForecastQueryHandler(IMapper mapper,
            IRepository<WeatherForecast> repository) : base(mapper)
        {
            _repository = repository;
        }

        protected override async Task<WeatherForecastDto> HandleAsync(GetWeatherForecastQuery request)
        {
            var forecast = await _repository.GetByIdAsync(request.Id);
            Guard.Against.NotFound(forecast);
            return Mapper.Map<WeatherForecastDto>(forecast);
        }
    }
}
