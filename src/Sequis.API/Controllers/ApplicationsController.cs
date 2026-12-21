using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sequis.Application.DTOs;
using Sequis.Domain.Entities;
using Sequis.Domain.Enums;
using Sequis.Infrastructure.Persistence;
namespace Sequis.API.Controllers;
[ApiController,Route("api/applications"),Authorize]
public class ApplicationsController(AppDbContext db):ControllerBase
{
 [HttpPost]
 public async Task<IActionResult> Create(CreateApplicationRequest r)
 {
  if(r.Premium<=0 || decimal.Round(r.Premium,2)!=r.Premium) return BadRequest(new ProblemDetails{Title="Premium must be positive with at most 2 decimal places",Status=400});
  if(await db.Applications.AnyAsync(x=>x.ApplicationNumber==r.ApplicationNumber)) return Conflict();
  var a=new InsuranceApplication{ApplicationNumber=r.ApplicationNumber,CustomerName=r.CustomerName,ProductCode=r.ProductCode,Premium=r.Premium}; db.Applications.Add(a); await db.SaveChangesAsync(); return CreatedAtAction(nameof(GetById),new{id=a.Id},Map(a));
 }
 [HttpGet]
 public async Task<IActionResult> List([FromQuery]int page=1,[FromQuery]int pageSize=10,[FromQuery]ApplicationStatus? status=null,[FromQuery]string sort="createdAt desc")
 {
  if(page<1||pageSize<1||pageSize>100||!new[]{"createdAt asc","createdAt desc"}.Contains(sort,StringComparer.OrdinalIgnoreCase)) return BadRequest();
  var q=db.Applications.AsNoTracking().AsQueryable(); if(status.HasValue) q=q.Where(x=>x.Status==status);
  q=sort.EndsWith("asc",StringComparison.OrdinalIgnoreCase)?q.OrderBy(x=>x.CreatedAt):q.OrderByDescending(x=>x.CreatedAt);
  var total=await q.CountAsync(); var data=await q.Skip((page-1)*pageSize).Take(pageSize).Select(x=>new ApplicationDto(x.Id,x.ApplicationNumber,x.CustomerName,x.ProductCode,x.Premium,x.Status,x.CreatedAt,x.UpdatedAt)).ToListAsync();
  return Ok(new PageResult<ApplicationDto>(data,page,pageSize,total,(int)Math.Ceiling(total/(double)pageSize)));
 }
 [HttpGet("{id:guid}")]
 public async Task<IActionResult> GetById(Guid id){var a=await db.Applications.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==id);return a is null?NotFound():Ok(Map(a));}
 [HttpPut("{id:guid}")]
 public async Task<IActionResult> Update(Guid id,UpdateApplicationRequest r)
 {
  var a=await db.Applications.SingleOrDefaultAsync(x=>x.Id==id);if(a is null)return NotFound();
  if(r.Premium<=0||decimal.Round(r.Premium,2)!=r.Premium)return BadRequest();
  if(await db.Applications.AnyAsync(x=>x.Id!=id&&x.ApplicationNumber==r.ApplicationNumber))return Conflict();
  if(r.Status.HasValue&&r.Status!=a.Status&&!InsuranceApplication.CanTransition(a.Status,r.Status.Value))return BadRequest(new ProblemDetails{Title="Invalid status transition",Status=400});
  a.ApplicationNumber=r.ApplicationNumber;a.CustomerName=r.CustomerName;a.ProductCode=r.ProductCode;a.Premium=r.Premium;if(r.Status.HasValue)a.Status=r.Status.Value;a.UpdatedAt=DateTime.UtcNow;await db.SaveChangesAsync();return Ok(Map(a));
 }
 [HttpDelete("{id:guid}")]
 public async Task<IActionResult> Delete(Guid id){var a=await db.Applications.FindAsync(id);if(a is null)return NotFound();db.Remove(a);await db.SaveChangesAsync();return NoContent();}
 internal static ApplicationDto Map(InsuranceApplication a)=>new(a.Id,a.ApplicationNumber,a.CustomerName,a.ProductCode,a.Premium,a.Status,a.CreatedAt,a.UpdatedAt);
}
