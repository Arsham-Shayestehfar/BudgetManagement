using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SazmanYar.Application.Contracts.Users;
using SazmanYar.Application.Dto.AccessGroup.CreateGroup;
using SazmanYar.Application.Dto.User;

namespace SazmanYar.Api.Controllers.User
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;

        public UserController(IUserService service)
        {
            _service = service;
        }



        /// <summary>
        /// ایجاد  کاربر   جدید
        /// </summary>
        /// <param name="dto">اطلاعات  کاربر</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] AddUserDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _service.AddAsync(dto);
            return StatusCode(201);
        }


        /// <summary>
        /// ویرایش  کاربر
        /// </summary>
        /// <param name="dto">اطلاعات کاربر</param>
        /// <param name="id">ردیف کاربر</param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromBody] AddUserDto dto, Guid id)
        {
            await _service.UpdateAsync(dto, id);
            return NoContent();

        }

        /// <summary>
        /// حذف کاربر
        /// </summary>
        /// <param name="id"> ردیف کاربر</param>
        /// <returns></returns>
        [HttpDelete]
        public async Task<IActionResult> Delete(long id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }


        /// <summary>
        /// دریافت یک   کاربر 
        /// </summary>
        /// <param name="id">  ردیف   کاربر</param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {

            var access = await _service.GetByIdAsync(id);
            if (access == null)
            {
                return NotFound();
            }
            return Ok(access);
        }


        /// <summary>
        /// دریافت    همه  کاربر  ها 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _service.GetAllAsync());
    }
}
