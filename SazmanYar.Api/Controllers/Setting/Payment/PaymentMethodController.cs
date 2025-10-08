using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SazmanYar.Application.Contracts.Setting.Payment;
using SazmanYar.Application.Dto.Setting.Department;
using SazmanYar.Application.Dto.Setting.Payment;

namespace SazmanYar.Api.Controllers.Setting.Payment
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentMethodController : ControllerBase
    {
        private readonly IPaymentMethodService _service;

        public PaymentMethodController(IPaymentMethodService service)
        {
            _service = service;
        }

        /// <summary>
        /// دریافت نوع پرداخت 
        /// </summary>
        /// <param name="id">  ردیف   نوع پرداخت</param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var department = await _service.GetByIdAsync(id);
            if (department == null) return NotFound();
            return Ok(department);
        }

        /// <summary>
        /// دریافت همه پرداخت  ها  
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAll() =>
         Ok(await _service.GetAllAsync());


        /// <summary>
        /// ایجاد نوع پرداخت  جدید
        /// </summary>
        /// <param name="dto">اطلاعات پرداخت</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create(CretaePaymentMethodDto dto)
        {
            if (!ModelState.IsValid)

                return BadRequest(ModelState);


            await _service.AddAsync(dto);
            return StatusCode(201);

        }

        /// <summary>
        /// ویرایش نوع پرداخت 
        /// </summary>
        /// <param name="dto">اطلاعات پرداخت</param>
        /// <param name="id"> ردیف</param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, UpdatePaymentMethodDto dto)
        {
            
            

            await _service.UpdateAsync(dto, id);
            return NoContent();
        }

        /// <summary>
        /// حذف پرداخت 
        /// </summary>
        /// <param name="id"> ردیف</param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
