using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Newtonsoft.Json;
using SazmanYar.Application.Contracts.Request.BudgetRequest;
using SazmanYar.Application.Dto.Request.BudgetAction;
using SazmanYar.Application.Dto.Request.BudgetReuest;

namespace SazmanYar.Api.Controllers.Request.BudgetRequest
{
    [Route("api/[controller]")]
    [ApiController]
    public class BudgetRequestsController : ControllerBase
    {
        private readonly IBudgetRequestService _service;

        public BudgetRequestsController(IBudgetRequestService service)
        {
            _service = service;
        }


        /// <summary>
        /// ایجاد  درخواست جدید
        /// </summary>
        /// <param name="dto">اطلاعات درخواست</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBudgetRequestDto dto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
                await _service.AddAsync(dto);

           
          
            return StatusCode(201);
        }

        /// <summary>
        ///  ایجاد  درخواست جدید بر اساس دسترسی کاربر
        /// </summary>
        /// <param name="dto">اطلاعات درخواست</param>
        /// <returns></returns>
        [HttpPost("CreateByUserAccess")]
        public async Task<IActionResult> CreateByUserAccess([FromBody] CreateBudgetRequestDto dto ,Guid userId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _service.AddByUserAccessAsync(dto,userId);



            return StatusCode(201);
        }


    



        /// <summary>
        /// ویرایش  درخواست جدید
        /// </summary>
        /// <param name="dto">اطلاعات درخواست</param>
        /// <param name="id">ردیف درخواست</param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromBody] UpdateBudgetRequestDto dto ,long id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            await _service.UpdateAsync(dto.CreateBudgetRequestDto,id,dto.CreateBudgetRequestDto.BudgetActions);
            return NoContent();
        }



        /// <summary>
        /// ویرایش  درخواست براساس دسترسی کاربر 
        /// </summary>
        /// <param name="dto">اطلاعات درخواست</param>
        /// <param name="id">ردیف درخواست</param>
        /// <returns></returns>
        [HttpPut("UpdatebyUserAccess{id}")]
        public async Task<IActionResult> UpdateByUserAccess([FromBody] UpdateBudgetRequestDto dto, long id ,Guid userId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            await _service.UpdateByUserAccess(dto.CreateBudgetRequestDto, id, dto.CreateBudgetRequestDto.BudgetActions,userId);
            return NoContent();
        }

        /// <summary>
        /// حذف درخواست
        /// </summary>
        /// <param name="id"> ردیف درخواست</param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete( long id)
        {

            var result = await _service.DeleteAsync(id);
            if (result.IsDeleteSuccess)
            {
                return NoContent();

            }
            return BadRequest(result);


        }

        /// <summary>
        ///  حذف درخواست بر اساس دسترسی کاربر
        /// </summary>
        /// <param name="id"> ردیف درخواست</param>
        /// <returns></returns>
        [HttpDelete("DeleteByAccess/{id}")]
        public async Task<IActionResult> DeleteByUserAccess(long id , Guid userId)
        {

            var result = await _service.DeleteByUserAccessAsync( userId, id);
            if (result.IsDeleteSuccess)
            {
                return NoContent();

            }
            return BadRequest(result);


        }

        /// <summary>
        /// دریافت یک   درخواست 
        /// </summary>
        /// <param name="id">  ردیف   درخواست</param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var budget = await _service.GetByIdAsync(id);
             if (budget == null)
            {
                return NotFound();
            }
            return Ok(budget);
        }

        /// <summary>
        /// دریافت    همه درخواست ها 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAll() =>
        Ok(await _service.GetAllAsync());

        /// <summary>
        /// دریافت  هزینه کل هر درخواست  
        /// </summary>
        /// <returns></returns>
        [HttpGet("TotalCosts")]
        public async Task<IActionResult> GetTotalCosts()
        {
            var costs = await _service.GetTotalCost();
            return Ok(costs);
        }

        /// <summary>
        /// دریافت همه درخواست ها یر اساس کاربر ثبت کننده
        /// </summary>
        /// <param name="userId"> ردیف کاربر  </param>
        /// <returns></returns>
        [HttpGet("{userId:Guid}")]
        public async Task<IActionResult> GetAllByUser(Guid userId) =>
        Ok(await _service.GetAllByUserAsync(userId));

        /// <summary>
        /// دریافت همه درخواست ها یر اساس دسترسی کاربر  
        /// </summary>
        /// <param name="userId"> ردیف کاربر  </param>
        /// <returns></returns>
        [HttpGet("GetAllByUserAccess{userId:Guid}")]
        public async Task<IActionResult> GetAllByUserAcssess(Guid userId) =>
        Ok(await _service.GetAllByUserAccess(userId));



        /// <summary>
        /// دریافت همه نوع درخواست ها یر اساس کاربر دسترسی 
        /// </summary>
        /// <param name="userId"> ردیف کاربر  </param>
        /// <returns></returns>
        [HttpGet("GetRequestType/{userId:Guid}")]
        public async Task<IActionResult> GetAllRequestType(Guid userId) =>
        Ok(await _service.GetAllRequestTypeByUserAccess(userId));

        /// <summary>
        /// دریافت همه  محل تامین اعتبار ها یر اساس کاربر دسترسی 
        /// </summary>
        /// <param name="userId"> ردیف کاربر  </param>
        /// <returns></returns>
        [HttpGet("GetCreditPlaces/{userId:Guid}")]
        public async Task<IActionResult> GetAllCreditPlaces(Guid userId) =>
        Ok(await _service.GetAllCreditPlacesByUserAccess(userId));



        [HttpGet("IsDeletable")]
        public async Task<bool> IsDeletable (long requestId, Guid userId)
        {
            var check =  await _service.IsDeletable( userId , requestId);
            return check;
        }
    }
}
