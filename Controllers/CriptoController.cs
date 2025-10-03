using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ParcialWebApi.Models;
using ParcialWebApi.Models.Dtos;
using ParcialWebApi.Services;

namespace ParcialWebApi.Controllers
{
    [ApiController]
    [Route("api/Cripto")]
    public class CriptoController : ControllerBase
    {
        private readonly ICritoServicecs _criptoService;

        public CriptoController(ICritoServicecs criptoService)
        {
            _criptoService = criptoService;
        }

        // GET: CriptoController/Details/5
        [HttpGet("{NombreCategoria}")]
        public async Task<ActionResult<IEnumerable<CategoriaCriptoDto>>> ConsularCriptoPorCategoria(string NombreCategoria)
        {
            try {
                if (string.IsNullOrWhiteSpace(NombreCategoria)) {
                    return BadRequest($"Parametro incorrecto");
                }

                return Ok( await _criptoService.OptenerCriptoPorCategoriaAsync(NombreCategoria));

            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
            
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CriptoDto>>> GetAllCripto() {
            return Ok( await _criptoService.ObtenerTodosCriptoAsync());
        }

        [HttpPut]
        public async Task<ActionResult<bool>> ActualizarValor(string simbolo, double nuevo_valor) {
            try
            {
                return Ok(await _criptoService.ActualizarValor(simbolo, nuevo_valor));
            }catch (Exception e)
            {
                return BadRequest($"Error en la llamada al endpoint {e}");
            }
            
        }

        [HttpDelete]
        public async Task<ActionResult<bool>> Borrar(int id)
        {
            try
            {
                return Ok(await _criptoService.BorradoFisico(id));
            }
            catch
            {
                return BadRequest($"Error al momento de borrar la cripto {id}");
            }

        }

 
        //// POST: CriptoController/Edit/5
        //[HttpPut]
        //public ActionResult Actualizar(int id, IFormCollection collection)
        //{
        //    try
        //    {
        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch
        //    {
        //        return View();
        //    }
        //}

        //// GET: CriptoController/Delete/5
        //public ActionResult Inhbilitar(int id)
        //{
        //    return View();
        //}

    }
}
