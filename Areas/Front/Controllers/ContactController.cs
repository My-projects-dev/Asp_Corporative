using Asp_Corporative.Data;
using Asp_Corporative.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Mail;


namespace Asp_Corporative.Areas.Front.Controllers
{
    [Area("Front")]
    public class ContactController : Controller
    {

        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;

        public ContactController(ApplicationDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(Comment comment)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Comments.Add(comment);
                    _context.SaveChanges();

                    SendEmail(comment);

                    TempData["Success"] = "Your message has been sent successfully!";
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "An error occurred while sending the message. Please try again.";
                }
            }

            return View(comment);
        }

        private void SendEmail(Comment comment)
        {
            string toEmail = "anar@div.edu.az";
            string fromEmail = comment.Email;
            string password = _config["EmailSettings:Password"];
            string smtpHost = _config["EmailSettings:Host"];
            int smtpPort = Convert.ToInt32(_config["EmailSettings:Port"]);
            string UserName = _config["EmailSettings:UserName"];
            bool enableSsl = Convert.ToBoolean(_config["EmailSettings:EnableSsl"]);

            var client = new SmtpClient(smtpHost, smtpPort)
            {
                EnableSsl = enableSsl,
                Credentials = new NetworkCredential(UserName, password)
            };

            string body = $@"
                A new message arrived:
                Name: {comment.Name}
                Email: {comment.Email}
                Phone: {comment.Phone}
                Message: {comment.CommentText}
            ";

            var mailMessage = new MailMessage(fromEmail, toEmail, "New message from the site", body);
            client.Send(mailMessage);
        }
    }
}