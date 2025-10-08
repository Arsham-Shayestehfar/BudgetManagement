using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SazmanYar.Application.Contracts.GroupAccess;
using SazmanYar.Application.Dto.AccessGroup.CreateGroup;
using SazmanYar.Application.Dto.Assignment.BudgetActionsAssignment;
using SazmanYar.Application.Dto.Assignment.BudgetAssignment;

namespace SazmanYar.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccessGroupController : ControllerBase
    {
        private readonly IAccessGroupService _service;

        public AccessGroupController(IAccessGroupService service)
        {
            _service = service;
        }


        /// <summary>
        /// ایجاد  گروه دسترسی  جدید
        /// </summary>
        /// <param name="dto">اطلاعات گروه دسترسی</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] AddGroupAccessDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _service.AddAsync(dto);
            return StatusCode(201);
        }


        /// <summary>
        /// ویرایش  گروه دسترسی 
        /// </summary>
        /// <param name="dto">اطلاعات گروه دسترسی</param>
        /// <param name="id">ردیف گروه دسترسی</param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromBody] UpdateAccessGroupDto dto, long id)
        {
            await _service.UpdateAsync(dto, id);
            return NoContent();

        }

        /// <summary>
        /// حذف گروه دسترسی
        /// </summary>
        /// <param name="id"> ردیف گروه دسترسی</param>
        /// <returns></returns>
        [HttpDelete]
        public async Task<IActionResult> Delete(long id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }


        /// <summary>
        /// دریافت یک   گروه دسترسی 
        /// </summary>
        /// <param name="id">  ردیف   گروه دسترسی</param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAssignmentById(long id)
        {

            var access = await _service.GetByIdAsync(id);
            if (access == null)
            {
                return NotFound();
            }
            return Ok(access);
        }


        /// <summary>
        /// دریافت    همه  گروه دسترسی  ها 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _service.GetAllAsync());
    }
}
