using inye.Data;
using inye.Models;
using inye.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/email/[controller]/[action]")]
public class EmailController : ControllerBase
{
    private readonly IEmailSenderService _sender;
    private readonly IEmailReaderService _reader;
    private readonly ApiContext _context;


    public EmailController(IEmailSenderService sender, IEmailReaderService reader, ApiContext context)
    {
        _sender = sender;
        _reader = reader;
        _context = context;
    }

    [HttpGet]
    public IActionResult Send()
    {
        var email = _reader.ReadEmail();
        _sender.SendEmail(email);

        return Ok("Correo leído y enviado");
    }

    // crear o editar
    [HttpPost]
    public IActionResult CreateEdit([FromBody] Emails emailuser)
    {
        if (emailuser == null)
            return BadRequest();

       
        var emailuserInDb = _context.Email.Find(emailuser.EmailId);

        _context.SaveChanges();

        return Ok(emailuser);
    }
    //delete
    [HttpDelete]
    public JsonResult Delete(int EmailId)
    {
        var result = _context.Email.Find(EmailId);

        if (result == null)
            return new JsonResult(NotFound());

        _context.Email.Remove(result);
        _context.SaveChanges();
        return new JsonResult(NoContent());
    }

    [HttpGet()]
    public JsonResult GetAll()
    {
        var result = _context.Email.ToList();
        return new JsonResult(result);
    }
}
