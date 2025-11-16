using Microsoft.AspNetCore.Mvc;
using MeuEcommerce.Application.DTOs;
using MeuEcommerce.Application.Services;
using System.Threading.Tasks;

namespace MeuEcommerce.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {
        private readonly IProdutoService _service;
        public ProdutoController(IProdutoService s)=>_service=s;

        [HttpGet] public async Task<IActionResult> Get()=>Ok(await _service.GetAllAsync());
        [HttpGet("{id}")] public async Task<IActionResult> Get(int id){
            var p=await _service.GetByIdAsync(id);
            return p==null?NotFound():Ok(p);
        }
        [HttpPost] public async Task<IActionResult> Post(ProdutoDto dto){
            var c=await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(Get), new {id=c.Id}, c);
        }
        [HttpPut("{id}")] public async Task<IActionResult> Put(int id, ProdutoDto dto){
            return await _service.UpdateAsync(id,dto)?NoContent():NotFound();
        }
        [HttpDelete("{id}")] public async Task<IActionResult> Del(int id){
            return await _service.DeleteAsync(id)?NoContent():NotFound();
        }
    }
}
