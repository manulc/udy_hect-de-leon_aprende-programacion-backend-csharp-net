using _02_api_rest_backend.DTOs;
using _02_api_rest_backend.Services;
using FluentValidation;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace _02_api_rest_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BeerController : ControllerBase
    {
        private readonly IValidator<BeerRequestDTO> _beerValidator;
        private readonly ICommonService<BeerDTO, BeerRequestDTO> _beerService;

        // Inyección de Dependencias usando el constructor.
        public BeerController
        (
            IValidator<BeerRequestDTO> beerValidator,
            [FromKeyedServices("beerService")] ICommonService<BeerDTO, BeerRequestDTO> beerService
        )
        {
            _beerValidator = beerValidator;
            _beerService = beerService;
        }

        [HttpGet("async")]
        public Task<IEnumerable<BeerDTO>> GetAllAsync() => _beerService.GetAllAsync();

        [HttpGet]
        public IEnumerable<BeerDTO> GetAll() => _beerService.GetAll();

        // Declaramos el método como "async" porque estamos usando "await".
        [HttpGet("{id}/async")]
        public async Task<ActionResult<BeerDTO>> GetByIdAsync(int id)
        {
            BeerDTO? beerDTO = await _beerService.GetByIdAsync(id);
            
            return beerDTO == null ? NotFound() : Ok(beerDTO);
        }

        [HttpGet("{id}")]
        public ActionResult<BeerDTO> GetById(int id)
        {
            BeerDTO? beerDTO = _beerService.GetById(id);

            return beerDTO == null ? NotFound() : Ok(beerDTO);
        }

        [HttpPost("async")]
        public async Task<ActionResult<BeerDTO>> SaveAsync(BeerRequestDTO beerRequestDTO)
        {
            // Valida los campos del DTO que nos llega.
            var validationResult = await _beerValidator.ValidateAsync(beerRequestDTO);
            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors); // Enviamos la lista de errores de validación en el cuerpo o body de la respuesta http.

            // Valida lógica de negocio.
            var errorMessages = _beerService.Validate(beerRequestDTO, 0);
            if (errorMessages.Count() > 0)
                return BadRequest(errorMessages);

            var beerDTO = await _beerService.SaveAsync(beerRequestDTO);

            return CreatedAtAction(nameof(GetById), new { id = beerDTO.Id }, beerDTO);
        }

        [HttpPost]
        public ActionResult<BeerDTO> Save(BeerRequestDTO beerRequestDTO)
        {
            // Valida los campos del DTO que nos llega.
            var validationResult = _beerValidator.Validate(beerRequestDTO);
            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors); // Enviamos la lista de errores de validación en el cuerpo o body de la respuesta http.

            // Valida lógica de negocio.
            var errorMessages = _beerService.Validate(beerRequestDTO, 0);
            if (errorMessages.Count() > 0)
                return BadRequest(errorMessages);

            var beerDTO = _beerService.Save(beerRequestDTO);

            return Created(new Uri(Request.GetEncodedUrl() + "/" + beerDTO.Id), beerDTO);
        }

        [HttpPut("{id}/async")]
        public async Task<ActionResult<BeerDTO>> UpdateByIdAsync(int id, BeerRequestDTO beerRequestDTO)
        {
            // Valida los campos del DTO que nos llega.
            var validationResult = _beerValidator.Validate(beerRequestDTO);
            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors); // Enviamos la lista de errores de validación en el cuerpo o body de la respuesta http.

            // Valida lógica de negocio.
            var errorMessages = _beerService.Validate(beerRequestDTO, id);
            if (errorMessages.Count() > 0)
                return BadRequest(errorMessages);

            BeerDTO? beerDTO = await _beerService.UpdateByIdAsync(id, beerRequestDTO);

            return beerDTO == null ? NotFound() : Ok(beerDTO);
        }

        [HttpPut("{id}")]
        public ActionResult<BeerDTO> UpdateById(int id, BeerRequestDTO beerRequestDTO)
        {
            // Valida los campos del DTO que nos llega.
            var validationResult = _beerValidator.Validate(beerRequestDTO);
            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors); // Enviamos la lista de errores de validación en el cuerpo o body de la respuesta http.

            // Valida lógica de negocio.
            var errorMessages = _beerService.Validate(beerRequestDTO, id);
            if (errorMessages.Count() > 0)
                return BadRequest(errorMessages);

            BeerDTO? beerDTO = _beerService.UpdateById(id, beerRequestDTO);

            return beerDTO == null ? NotFound() : Ok(beerDTO);
        }

        [HttpDelete("{id}/async")]
        public async Task<IActionResult> DeleteByIdAsync(int id)
        {
            bool deleteResult = await _beerService.DeleteByIdAsync(id);

            return deleteResult ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteById(int id)
        {
            bool deleteResult = _beerService.DeleteById(id);

            return deleteResult ? NoContent() : NotFound();
        }
    }
}
