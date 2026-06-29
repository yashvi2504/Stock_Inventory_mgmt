using Microsoft.AspNetCore.Mvc;
using Inventory_mgmt_system.Models;
using System.Linq;
using MailKit.Net.Smtp;
using MimeKit;
namespace Inventory_mgmt_system.Controllers
{ public class AccountController : Controller 
    {
        private readonly ElectronicsInventoryDbContext _context;
        public AccountController(ElectronicsInventoryDbContext context) 
        { _context = context; } 
        public IActionResult Login() 
        { return View(); }
        [HttpPost] 
        public IActionResult Login(string email, string password)
        { var user = _context.Users.FirstOrDefault(x => x.Email == email && x.PasswordHash == password); 
            if (user != null) { HttpContext.Session.SetInt32("UserId", user.UserId);
                HttpContext.Session.SetString("UserName", user.FullName);
                HttpContext.Session.SetString("Email", user.Email);
                HttpContext.Session.SetString("Role", user.Role); // ✅ ADD THIS

                return RedirectToAction("SelectCompany", "Company"); 
            } ViewBag.Error = "Invalid Login"; return View(); 
        }
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            var user = _context.Users
                .FirstOrDefault(x => x.Email == email);

            if (user == null)
            {
                ViewBag.Error = "Email not found";
                return View();
            }

            Random r = new Random();

            string otp =
                r.Next(100000, 999999).ToString();

            HttpContext.Session.SetString("OTP", otp);
            HttpContext.Session.SetString("ResetEmail", email);

            await SendOtpEmail(email, otp);

            return RedirectToAction("VerifyOtp");
        }
        private async Task SendOtpEmail(
    string email,
    string otp)
        {
            var message = new MimeMessage();

            message.From.Add(
                new MailboxAddress(
                    "Inventory System",
                    "yshigandhi2504@gmail.com"));

            message.To.Add(
                MailboxAddress.Parse(email));

            message.Subject = "Password Reset OTP";

            message.Body = new TextPart("plain")
            {
                Text = "Your OTP is : " + otp
            };

            using var client = new SmtpClient();

            await client.ConnectAsync(
                "smtp.gmail.com",
                587,
                MailKit.Security.SecureSocketOptions.StartTls);

            await client.AuthenticateAsync(
                "yshigandhi2504@gmail.com",
                "kbfx ysma kklq aaei");

            await client.SendAsync(message);

            await client.DisconnectAsync(true);
        }
        public IActionResult VerifyOtp()
        {
            return View();
        }

        [HttpPost]
        public IActionResult VerifyOtp(string otp)
        {
            string savedOtp =
                HttpContext.Session.GetString("OTP");

            if (savedOtp != otp)
            {
                ViewBag.Error = "Invalid OTP";
                return View();
            }

            return RedirectToAction("ResetPassword");
        }
        public IActionResult ResetPassword()
        {
            return View();
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }

        [HttpPost]
        public IActionResult ResetPassword(
            string newPassword,
            string confirmPassword)
        {
            if (newPassword != confirmPassword)
            {
                ViewBag.Error =
                    "Passwords do not match";

                return View();
            }

            string email =
                HttpContext.Session.GetString("ResetEmail");

            var user = _context.Users
                .FirstOrDefault(x => x.Email == email);

            if (user == null)
                return RedirectToAction("Login");

            user.PasswordHash = newPassword;

            _context.SaveChanges();

            TempData["Success"] =
                "Password Changed Successfully";

            return RedirectToAction("Login");
        }
    }
}