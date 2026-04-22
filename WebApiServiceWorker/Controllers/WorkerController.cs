using Microsoft.AspNetCore.Mvc;
using WorkerService;

namespace WebApiServiceWorker.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class WorkerController(Worker _worker, ILogger<WorkerController> _logger) : Controller
    {
        [HttpPost]
        [Route("LigarWorker")]
        public IActionResult LigarWorker(CancellationToken cancellationToken)
        {
            try
            {
                return Ok(_worker.StartAsync(cancellationToken));
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogError(ex, "Requisição cancelada pelo Cliente");
                return BadRequest("Operação cancelada");
            }
            catch (ApplicationException ex)
            {
                _logger.LogError(ex, "Erro ao iniciar servico");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao iniciar servico");
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpPost]
        [Route("DesligarWorker")]
        public IActionResult DesligarWorker(CancellationToken cancellationToken)
        {
            try
            {
                return Ok(_worker.StopAsync(cancellationToken));
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogError(ex, "Requisição cancelada pelo Cliente");
                return BadRequest("Operação cancelada");
            }
            catch (ApplicationException ex)
            {
                _logger.LogError(ex, "Erro ao finalizar servico");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro interno ao finalizar servico");
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
