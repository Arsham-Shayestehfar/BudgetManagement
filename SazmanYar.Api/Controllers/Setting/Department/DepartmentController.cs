using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SazmanYar.Application.Contracts.Setting.Department;
using SazmanYar.Application.Dto.Setting.Credit;
using SazmanYar.Application.Dto.Setting.Department;

namespace SazmanYar.Api.Controllers.Setting.Department
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _service;

        public DepartmentController(IDepartmentService service)
        {
            _service = service;
        }

        /// <summary>
        /// دریافت یک   سازمان 
        /// </summary>
        /// <param name="id">  ردیف   سازمان</param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var department = await _service.GetByIdAsync(id);
            if (department == null) return NotFound();
            return Ok(department);
        }

        /// <summary>
        /// دریافت همه  سازمان ها  
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAll() =>
         Ok(await _service.GetAllAsync());


        /// <summary>
        /// ایجاد  سازمان جدید
        /// </summary>
        /// <param name="dto">اطلاعات سازمان</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create(CreateDepartmentDto dto)
        {
            if (!ModelState.IsValid)

                return BadRequest(ModelState);


            await _service.AddAsync(dto);
            return StatusCode(201);

        }

        /// <summary>
        /// ویرایش سازمان 
        /// </summary>
        /// <param name="dto">اطلاعات سازمان</param>
        /// <param name="id"> ردیف</param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, UpdateDepartmentDto dto)
        {
           
           
            await _service.UpdateAsync(dto,id);
            return NoContent();
        }

        /// <summary>
        /// حذف سازمان 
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
