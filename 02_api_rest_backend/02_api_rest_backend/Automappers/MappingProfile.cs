using _02_api_rest_backend.DTOs;
using _02_api_rest_backend.Models;
using AutoMapper;

namespace _02_api_rest_backend.Automappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Por defecto, hace los mapeos automáticamente de aquellas propiedades que tienen el mismo nombre tanto en el origen como en el destino
            // ignorando mayúsculas y minúsculas (Por ejemplo, "BrandId" y "BrandID" son el mismo nombre).
            
            // Convierte un objeto de tipo BeerRequestDTO a un objeto de tipo Beer.
            CreateMap<BeerRequestDTO, Beer>();

            // Convierte un objeto de tipo Beer a un objeto de tipo BeerDTO.
            CreateMap<Beer, BeerDTO>()
                // Indicamos el mapeo para la propiedad origen "BeerID" y la propiedad destino "Id" ya que no se llaman iguales.
                .ForMember(dto => dto.Id, mapper => mapper.MapFrom(beer => beer.BeerID));
        }
    }
}
