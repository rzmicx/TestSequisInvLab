using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sequis.Application.DTOs;
using Sequis.Domain.Entities;
using Sequis.Infrastructure.Persistence;
namespace Sequis.API.Controllers;
[ApiController,Authorize]
public class ImagesController(AppDbContext db):ControllerBase
{
 private const long MaxBytes=5*1024*1024;
 [HttpPost("api/applications/{id:guid}/images")]
 [RequestSizeLimit(MaxBytes+1024)]
 public async Task<IActionResult> Upload(Guid id,IFormFile file)
 {
  if(!await db.Applications.AnyAsync(x=>x.Id==id))return NotFound();
  if(file is null||file.Length==0)return BadRequest(new ProblemDetails{Title="File is required",Status=400});
  if(file.Length>MaxBytes)return StatusCode(413);
  await using var ms=new MemoryStream();await file.CopyToAsync(ms);var bytes=ms.ToArray();
  var (type,valid)=Detect(bytes);if(!valid)return BadRequest(new ProblemDetails{Title="Only valid JPG/JPEG/PNG images are supported",Status=400});
  var image=new ApplicationImage{ApplicationId=id,FileName=Path.GetFileName(file.FileName),ContentType=type,FileSize=bytes.Length,ImageData=bytes};db.Images.Add(image);await db.SaveChangesAsync();
  return Created($"/api/images/{image.Id}",new ImageDto(image.Id,image.FileName,image.ContentType,image.FileSize,image.CreatedAt,$"/api/images/{image.Id}"));
 }
 [HttpGet("api/applications/{id:guid}/images")]
 public async Task<IActionResult> List(Guid id){if(!await db.Applications.AnyAsync(x=>x.Id==id))return NotFound();var data=await db.Images.AsNoTracking().Where(x=>x.ApplicationId==id).Select(x=>new ImageDto(x.Id,x.FileName,x.ContentType,x.FileSize,x.CreatedAt,$"/api/images/{x.Id}")).ToListAsync();return Ok(new{data});}
 [HttpGet("api/images/{imageId:guid}")]
 public async Task<IActionResult> Get(Guid imageId){var x=await db.Images.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==imageId);return x is null?NotFound():File(x.ImageData,x.ContentType,x.FileName);}
 [HttpDelete("api/images/{imageId:guid}")]
 public async Task<IActionResult> Delete(Guid imageId){var x=await db.Images.FindAsync(imageId);if(x is null)return NotFound();db.Images.Remove(x);await db.SaveChangesAsync();return NoContent();}
 private static (string,bool) Detect(byte[] b)
 {
  if(b.Length>=3&&b[0]==0xFF&&b[1]==0xD8&&b[2]==0xFF)return("image/jpeg",true);
  if(b.Length>=8&&b[0]==0x89&&b[1]==0x50&&b[2]==0x4E&&b[3]==0x47&&b[4]==0x0D&&b[5]==0x0A&&b[6]==0x1A&&b[7]==0x0A)return("image/png",true);
  return("",false);
 }
}
