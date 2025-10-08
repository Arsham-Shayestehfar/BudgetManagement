using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SazmanYar.Application.Contracts.Setting.Request;
using SazmanYar.Application.Dto.Setting.Payment;
using SazmanYar.Application.Dto.Setting.Request;

namespace SazmanYar.Api.Controllers.Setting.Request
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequestController : ControllerBase
    {
        private readonly IRequestTypeService _service;

        public RequestController(IRequestTypeService service)
        {
            _service = service;
        }

        /// <summary>
        /// دریافت  درخواست 
        /// </summary>
        /// <param name="id">  ردیف   درخواست</param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var department = await _service.GetByIdAsync(id);
            if (department == null) return NotFound();
            return Ok(department);
        }

        /// <summary>
        /// دریافت همه درخواست ها  
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAll() =>
         Ok(await _service.GetAllAsync());


        /// <summary>
        /// ایجاد درخواست  جدید
        /// </summary>
        /// <param name="dto">اطلاعات پرداخت</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create(CreateRequestTypeDto dto)
        {
            if (!ModelState.IsValid)

                return BadRequest(ModelState);

            

            await _service.AddAsync(dto);
            return StatusCode(201);

        }

        /// <summary>
        /// ویرایش درخواست 
        /// </summary>
        /// <param name="dto">اطلاعات درخواست</param>
        /// <param name="id"> ردیف</param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, UpdateRequestTypeDto dto)
        {
            


            await _service.UpdateAsync(dto,id);
            return NoContent();
        }

        /// <summary>
        /// حذف درخوات 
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
