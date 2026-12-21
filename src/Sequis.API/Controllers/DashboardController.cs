using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sequis.Application.DTOs;
using Sequis.Domain.Enums;
using Sequis.Infrastructure.Persistence;
namespace Sequis.API.Controllers;
[ApiController,Route("api/dashboard"),AllowAnonymous]
public class DashboardController(AppDbContext db):ControllerBase
{
 [HttpGet("summary")]
 public async Task<IActionResult> Summary(){var counts=await db.Applications.AsNoTracking().GroupBy(x=>x.Status).Select(g=>new{Status=g.Key,Count=g.Count()}).ToListAsync();int Get(ApplicationStatus s)=>counts.FirstOrDefault(x=>x.Status==s)?.Count??0;return Ok(new DashboardSummary(counts.Sum(x=>x.Count),Get(ApplicationStatus.Submitted),Get(ApplicationStatus.Underwriting),Get(ApplicationStatus.Approved),Get(ApplicationStatus.Rejected)));}
 [HttpGet("applications")]
 public async Task<IActionResult> Applications([FromQuery]int page=1,[FromQuery]int pageSize=10,[FromQuery]ApplicationStatus? status=null,[FromQuery]string sort="createdAt desc")
 {
  if(page<1||pageSize<1||pageSize>100||!new[]{"createdAt asc","createdAt desc"}.Contains(sort,StringComparer.OrdinalIgnoreCase))return BadRequest();
  var q=db.Applications.AsNoTracking().AsQueryable();if(status.HasValue)q=q.Where(x=>x.Status==status);q=sort.EndsWith("asc",StringComparison.OrdinalIgnoreCase)?q.OrderBy(x=>x.CreatedAt):q.OrderByDescending(x=>x.CreatedAt);
  var total=await q.CountAsync();var rows=await q.Skip((page-1)*pageSize).Take(pageSize).Select(x=>new{ x.Id,x.ApplicationNumber,x.CustomerName,x.ProductCode,x.Premium,x.Status,x.CreatedAt }).ToListAsync();return Ok(new{data=rows,page,pageSize,totalCount=total,totalPages=(int)Math.Ceiling(total/(double)pageSize)});
 }
}
