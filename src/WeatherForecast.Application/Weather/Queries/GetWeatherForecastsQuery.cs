using AutoMapper;
using CleanCodePractice.Application.Abstractions.Queries;
using CleanCodePractice.Application.Weather.Models;
using CleanCodePractice.Application.Abstractions.Repositories;
using CleanCodePractice.Core.Weather.Entities;
using Microsoft.EntityFrameworkCore;

namespace CleanCodePractice.Application.Weather.Queries
{
    public sealed record GetWeatherForecastsQuery(Guid? LocationId) : Query<List<WeatherForecastDto>>;

    public sealed class GetWeatherForecastsQueryHandler : QueryHandler<GetWeatherForecastsQuery, List<WeatherForecastDto>>
    {
        private readonly IRepository<WeatherForecast> _repository;

        public GetWeatherForecastsQueryHandler(IMapper mapper,
            IRepository<WeatherForecast> repository) : base(mapper)
        {
            _repository = repository;
        }

        protected override async Task<List<WeatherForecastDto>> HandleAsync(GetWeatherForecastsQuery request)
        {
            var forecastsQuery = _repository.GetAll();

            if (request.LocationId.HasValue)
            {
                forecastsQuery = forecastsQuery.Where(e => e.LocationId == request.LocationId.Value);
            }

            var forecasts = await forecastsQuery.OrderBy(e => e.Date)
                                                .ToListAsync();

            return Mapper.Map<List<WeatherForecastDto>>(forecasts);
        }
    }
}
