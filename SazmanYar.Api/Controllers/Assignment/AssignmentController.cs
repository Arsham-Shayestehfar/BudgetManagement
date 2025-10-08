using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SazmanYar.Application.Contracts.Assignment.BudgetAssignment;
using SazmanYar.Application.Contracts.Request.BudgetRequest;
using SazmanYar.Application.Dto.Assignment.BudgetActionsAssignment;
using SazmanYar.Application.Dto.Assignment.BudgetAssignment;
using SazmanYar.Domain.Repository.Request.BudgetRequest;

namespace SazmanYar.Api.Controllers.Assignment
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssignmentController : ControllerBase
    {
        private readonly IBudgetAssignmentService _Service;
        private readonly IBudgetRequestService _requestService;

        public AssignmentController(IBudgetAssignmentService service, IBudgetRequestService requestService)
        {
            _Service = service;
            _requestService = requestService;
        }
        /// <summary>
        /// ایجاد  تخصیص جدید
        /// </summary>
        /// <param name="dto">اطلاعات تخصیص</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult<BudgetAssignmentView>> Create([FromBody] CreateBudgetAssignmentDto dto, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _Service.AddAsync(dto,ct);
            return StatusCode(201);
        }
        /// <summary>
        /// ویرایش  تخصیص جدید
        /// </summary>
        /// <param name="dto">اطلاعات تخصیص</param>
        /// <param name="id">ردیف تخصیص</param>
        /// <returns></returns>
        [HttpPut("{id}")] 
        public async Task<IActionResult> Update([FromBody] CreateBudgetAssignmentDto dto,long id )
        {
            await _Service.UpdateAsync(dto,id);
            return NoContent();

        }

        /// <summary>
        /// حذف تخصیص
        /// </summary>
        /// <param name="id"> ردیف تخصیص</param>
        /// <returns></returns>
        [HttpDelete]
        public async Task<IActionResult> Delete( long id)
        {
            await _Service.DeleteAsync(id);
            return NoContent();
        }

        /// <summary>
        /// دریافت یک   تخصیص 
        /// </summary>
        /// <param name="id">  ردیف   تخصیص</param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAssignmentById(long id)
        {
           
            var budget = await _Service.GetAssignmentByIdAsync(id);
            if (budget == null)
            {
                return NotFound();
            }
            return Ok(budget);
        }



        /// <summary>
        /// دریافت    همه تخصیص  ها 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _Service.GetAllAsync());





   



        [HttpGet("{requestId:long}")]
        public async Task<IActionResult> GetActionsByRequestId(long requestId)
        {

            var budget = await _Service.GetByRequestActionsId(requestId);
            if (budget == null)
            {
                return NotFound();
            }
            return Ok(budget);
        }




        /// <summary>
        ///  دریافت  همه تخصیص  ها  بر اساس کاربر ثبت کننده
        /// </summary>
        /// <param name="userId">  ردیف کاربر</param>
        /// <returns></returns>
        [HttpGet("{userId:Guid}")]
        public async Task<IActionResult> GetAllByUserId (Guid userId)
        {
            var Assign = await _Service.GetAllByUserId(userId);
            if (Assign == null)
            {
                return NotFound();
            }
            return Ok(Assign);
        }

    }
}
