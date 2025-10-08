using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SazmanYar.Application.Contracts.Payment;
using SazmanYar.Application.Dto.Payment;
using SazmanYar.Application.Dto.Request.BudgetReuest;

namespace SazmanYar.Api.Controllers.Payment
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {

        private readonly IPaymentService _service;

        public PaymentController(IPaymentService service)
        {
            _service = service;
        }



        [HttpPost] 
        public async Task<IActionResult> Create([FromBody] AddPaymentDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            await _service.AddAsync(dto);
             return Ok(dto);
        }


        /// <summary>
        /// ویرایش  پرداخت 
        /// </summary>
        /// <param name="dto">اطلاعات پرداخت</param>
        /// <param name="id">ردیف پرداخت</param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromBody] AddPaymentDto dto, long id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            await _service.UpdateAsync(dto, id);
            return NoContent();
        }





        /// <summary>
        /// حذف پرداخت
        /// </summary>
        /// <param name="id"> ردیف پرداخت</param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {

             await  _service.DeleteAsync(id);
            return Ok();

        }

        /// <summary>
        /// دریافت یک   پرداخت 
        /// </summary>
        /// <param name="id">  ردیف   پرداخت</param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var payment = await _service.GetByIdAsync(id);
            if (payment == null)
            {
                return NotFound();
            }
            return Ok(payment);
        }

        /// <summary>
        /// دریافت    همه پرداخت ها 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAll() =>
        Ok(await _service.GetAllAsync());



        /// <summary>
        ///  دریافت همه پرداخت ها یر اساس کاربر ثبت کننده
        /// </summary>
        /// <param name="userId"> ردیف کاربر  </param>
        /// <returns></returns>
        [HttpGet("{userId:Guid}")]
        public async Task<IActionResult> GetAllByUser(Guid userId) =>
        Ok(await _service.GetAllByUserAsync(userId));

    }
}
