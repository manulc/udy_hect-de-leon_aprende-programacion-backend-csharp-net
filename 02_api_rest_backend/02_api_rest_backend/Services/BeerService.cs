using _02_api_rest_backend.DTOs;
using _02_api_rest_backend.Models;
using _02_api_rest_backend.Repository;
using AutoMapper;

namespace _02_api_rest_backend.Services
{
    public class BeerService : ICommonService<BeerDTO, BeerRequestDTO>
    {
        private readonly ICommonRepository<Beer> _beerRepository;
        private readonly IMapper _mapper;

        // Inyección de Dependencias usando el constructor.
        public BeerService
        (
            [FromKeyedServices("beerRepository")] ICommonRepository<Beer> beerRepository,
            IMapper mapper
        )
        {
            _beerRepository = beerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BeerDTO>> GetAllAsync()
        {
            List<Beer> beers = await _beerRepository.GetAllAsync();

            // Se comenta poque ahora usamos AutoMapper.
            /*return beers.Select(beer => new BeerDTO()
            {
                Id = beer.BeerID,
                Name = beer.Name,
                Alcohol = beer.Alcohol,
                BrandId = beer.BrandID
            });*/

            return beers.Select(beer => _mapper.Map<BeerDTO>(beer));
        }

        public IEnumerable<BeerDTO> GetAll() =>
            _beerRepository.GetAll().Select(beer => _mapper.Map<BeerDTO>(beer));

        public async Task<BeerDTO?> GetByIdAsync(int id)
        {
            Beer? beer = await _beerRepository.GetByIdAsync(id);

            return beer != null ? _mapper.Map<BeerDTO>(beer) : null;
        }

        public BeerDTO? GetById(int id)
        {
            Beer? beer = _beerRepository.GetById(id);

            return beer != null ? _mapper.Map<BeerDTO>(beer) : null;
        }

        public async Task<BeerDTO> SaveAsync(BeerRequestDTO beerRequestDTO)
        {
            // Se comenta poque ahora usamos AutoMapper.
            /*var beer = new Beer()
            {
                Name = beerRequestDTO.Name,
                Alcohol = beerRequestDTO.Alcohol,
                BrandID = beerRequestDTO.BrandId
            };*/

            var beer = _mapper.Map<Beer>(beerRequestDTO);

            await _beerRepository.SaveAsync(beer);

            // Se comenta poque ahora usamos AutoMapper.
            /*return new BeerDTO
            {
                Id = beer.BeerID,
                Name = beerRequestDTO.Name,
                Alcohol = beerRequestDTO.Alcohol,
                BrandId = beerRequestDTO.BrandId
            };*/

            return _mapper.Map<BeerDTO>(beer);
        }

        public BeerDTO Save(BeerRequestDTO beerRequestDTO)
        {
            var beer = _mapper.Map<Beer>(beerRequestDTO);

            _beerRepository.Save(beer);

            return _mapper.Map<BeerDTO>(beer);
        }

        public async Task<BeerDTO?> UpdateByIdAsync(int id, BeerRequestDTO beerRequestDTO)
        {
            Beer? beer = await _beerRepository.GetByIdAsync(id);
            if (beer == null)
                return null;

            // Se comenta porque ahora usamos AutoMapper.
            /*beer.Name = beerRequestDTO.Name;
            beer.Alcohol = beerRequestDTO.Alcohol;
            beer.BrandID = beerRequestDTO.BrandId;*/

            // En este caso, se mapean las propiedades del objeto BeerRequestDTO al obtejo existente de tipo Beer, es
            // decir, en este caso AutoMapper no crea un nuevo objeto de tipo Beer.
            beer = _mapper.Map<BeerRequestDTO, Beer>(beerRequestDTO, beer);
            
            await _beerRepository.SaveAsync(beer);

            return _mapper.Map<BeerDTO>(beer);
        }

        public BeerDTO? UpdateById(int id, BeerRequestDTO beerRequestDTO)
        {
            Beer? beer = _beerRepository.GetById(id);
            if (beer == null)
                return null;

            // En este caso, se mapean las propiedades del objeto BeerRequestDTO al obtejo existente de tipo Beer, es
            // decir, en este caso AutoMapper no crea un nuevo objeto de tipo Beer.
            beer = _mapper.Map<BeerRequestDTO, Beer>(beerRequestDTO, beer);

            _beerRepository.Save(beer);

            return _mapper.Map<BeerDTO>(beer);
        }

        public async Task<bool> DeleteByIdAsync(int id)
        {
            Beer? beer = await _beerRepository.GetByIdAsync(id);
            if (beer != null)
            {
                await _beerRepository.DeleteAsync(beer);

                return true;
            }

            return false;
        }

        public bool DeleteById(int id)
        {
            Beer? beer = _beerRepository.GetById(id);
            if (beer != null)
            {
                _beerRepository.Delete(beer);

                return true;
            }

            return false;
        }

        public List<string> Validate(BeerRequestDTO beerRequestDTO, int id)
        {
            List<string> errorMessages = new List<string>();

            // Se trata de una nueva inserción en la base de datos.
            if (id == 0)
            {
                if (_beerRepository.Search(beer => beer.Name == beerRequestDTO.Name).Count() > 0)
                    errorMessages.Add("Ya existe una cerveza en el sistema con el mismo nombre");
            }
            // Se trata de una cerveza ya existente en la base de datos (actualización).
            else
            {
                if (_beerRepository.Search(beer => beer.BeerID != id && beer.Name == beerRequestDTO.Name).Count() > 0)
                    errorMessages.Add("Ya existe una cerveza en el sistema con el mismo nombre");
            }

            return errorMessages;
        }
    }
}
