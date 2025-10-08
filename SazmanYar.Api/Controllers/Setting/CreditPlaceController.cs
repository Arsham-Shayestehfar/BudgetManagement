using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SazmanYar.Application.Contracts.Setting.Credit;
using SazmanYar.Application.Dto.Setting.Credit;
using SazmanYar.Domain.Repository.Setting.Credits;
using System.Threading.Tasks;

namespace SazmanYar.Api.Controllers.Setting
{
    [Route("api/[controller]")]
    [ApiController]
    public class CreditPlaceController : ControllerBase
    {

        private readonly ICreditPlaceService _service;

        public CreditPlaceController(ICreditPlaceService servicr)
        {
            _service = servicr;
        }

        /// <summary>
        /// دریافت یک محل تامین اعتبار 
        /// </summary>
        /// <param name="id">  ردیف محل تامین اعتبار</param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var credit = await _service.GetByIdAsync(id);
            if (credit == null) return NotFound();
            return Ok(credit);
        }

        /// <summary>
        /// دریافت همه محل های تامین اعتبار 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAll() =>
         Ok(await _service.GetAllAsync());


        /// <summary>
        /// ایجاد محل تامین اعتبار جدید
        /// </summary>
        /// <param name="dto">اطلاعات محل تامین اعتبار</param>
        /// <returns></returns>
        [HttpPost]
        public async  Task<IActionResult> Create ([FromBody]CreateCreditPlaceDto dto)
        {
            if (!ModelState.IsValid)

                return BadRequest(ModelState);


            await _service.AddAsync(dto);
            return StatusCode(201);

        }

        /// <summary>
        /// ویرایش محل تامین اعتبار 
        /// </summary>
        /// <param name="dto">اطلاعات محل تامین اعتبار</param>
        /// <param name="id"> ردیف</param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id ,[FromBody] UpdateCreditPlaceDto dto)
        {
           //var credit = await _service.GetByIdAsync(id);
            

            await _service.UpdateAsync(dto,id);
            return NoContent();
        }

        /// <summary>
        /// حذف محل تامین اعتبار 
        /// </summary>
        /// <param name="id"> ردیف</param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {   
            var result = await _service.DeleteAsync(id);
            if (result.IsDeleteSuccess)
            {
                return NoContent();

            }
            return BadRequest(result);
        }
    }
}
