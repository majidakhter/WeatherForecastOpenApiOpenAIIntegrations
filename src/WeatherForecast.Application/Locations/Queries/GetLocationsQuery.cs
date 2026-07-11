using AutoMapper;
using CleanCodePractice.Application.Abstractions.Queries;
using CleanCodePractice.Application.Abstractions.Repositories;
using CleanCodePractice.Application.Locations.Models;
using CleanCodePractice.Core.Locations.Entities;
using Microsoft.EntityFrameworkCore;

namespace CleanCodePractice.Application.Locations.Queries
{
    public sealed record GetLocationsQuery() : Query<List<LocationDto>>;

    public sealed class GetLocationsQueryHandler : QueryHandler<GetLocationsQuery, List<LocationDto>>
    {
        private readonly IRepository<Location> _repository;

        public GetLocationsQueryHandler(IMapper mapper,
            IRepository<Location> repository) : base(mapper)
        {
            _repository = repository;
        }

        protected override async Task<List<LocationDto>> HandleAsync(GetLocationsQuery request)
        {
            var locations = await _repository.GetAll()
                                                 .OrderBy(e => e.City)
                                                 .ToListAsync();
            return Mapper.Map<List<LocationDto>>(locations);
        }
    }
}
