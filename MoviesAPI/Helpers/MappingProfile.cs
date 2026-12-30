namespace MoviesAPI.Helpers
{

    using AutoMapper;
    using global::MoviesAPI.Dtos;
    using global::MoviesAPI.Models;
   // using MoviesAPI.Dtos;
   // using MoviesAPI.Models;

    namespace MoviesAPI.Helpers
    {
        public class MappingProfile : Profile
        {
            public MappingProfile()
            {
                CreateMap<Movie, MovieDetailsDto>();

                CreateMap<MovieDto, Movie>()
                    .ForMember(src => src.Poster, opt => opt.Ignore());
            }
        }
    }

}
