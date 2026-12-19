using MailKit.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using Poktco.Core.Common;
using Poktco.Core.Models.Account;
using Poktco.Core.Models.Identity;
using Poktco.Core.Services;
using MailKit.Net.Smtp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Poktco.Repository.Data.Context;
using Poktco.Core.Models.Entites;
using Poktco.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Poktco.Core.DTOs.Address;
using Poktco.Core.DTOs.PhoneNumber;
using Microsoft.AspNetCore.Http;

namespace Poktco.Repository.Services
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly MailSettings _mailSettings;
        private readonly ITokenService _tokenService;
        private readonly IOtpService _otpService;
        private readonly IMemoryCache _cache;
        private readonly ILogger<AccountService> _logger;
        private readonly StoreContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public AccountService(
            UserManager<AppUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IOptions<MailSettings> mailOptions,
            ITokenService tokenService,
            IOtpService otpService,
            IMemoryCache cache,
            ILogger<AccountService> logger , 
            StoreContext storeContext,
            IHttpContextAccessor httpContextAccessor
            )
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _mailSettings = mailOptions.Value;
            _tokenService = tokenService;
            _otpService = otpService;
            _cache = cache;
            _logger = logger;
            _context = storeContext;
            _httpContextAccessor = httpContextAccessor;
        }


        public async Task<ApiResponse<string>> RegisterAsync(RegisterRequest request, Func<string, string, string> generateCallbackUrl)
        {
            var existingUser = await _userManager.FindByEmailAsync(request.Email);
            if (existingUser != null)
                return new ApiResponse<string>(400, "يوجد مستخدم بالفعل بهذا البريد الإلكتروني.");

            var newUser = new AppUser
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                UserName = request.Email.Split('@')[0],
                UserRole = UserRole.User, 
                EmailConfirmed = false
            };

            var result = await _userManager.CreateAsync(newUser, request.Password);
            if (!result.Succeeded)
                return new ApiResponse<string>(400, "حدث خطأ أثناء إنشاء الحساب. حاول مرة أخرى.");

            await _userManager.AddToRoleAsync(newUser, UserRole.User.ToString());

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(newUser);
            var url = generateCallbackUrl(token, newUser.Id);

            var emailBody = $@"
                 <!DOCTYPE html>
                 <html lang='ar'>
                 <head>
                     <meta charset='UTF-8'>
                     <style>
                         body {{
                             font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
                             background-color: #f4f4f4;
                             color: #333;
                             direction: rtl;
                             padding: 20px;
                         }}
                         .container {{
                             max-width: 600px;
                             margin: auto;
                             background-color: #fff;
                             border-radius: 12px;
                             box-shadow: 0 4px 10px rgba(0,0,0,0.05);
                             padding: 30px;
                             text-align: center;
                         }}
                         .header {{
                             color: #2E86C1;
                             font-size: 24px;
                             margin-bottom: 20px;
                         }}
                         .greeting {{
                             font-size: 18px;
                             margin-bottom: 10px;
                         }}
                         .message {{
                             font-size: 16px;
                             line-height: 1.8;
                             margin-bottom: 30px;
                         }}
                         .btn {{
                             display: inline-block;
                             padding: 12px 30px;
                             background-color: #2E86C1;
                             color: #fff;
                             text-decoration: none;
                             border-radius: 8px;
                             font-size: 16px;
                             transition: background-color 0.3s ease;
                         }}
                         .btn:hover {{
                             background-color: #1c5e8a;
                         }}
                         .footer {{
                             margin-top: 40px;
                             font-size: 14px;
                             color: #777;
                         }}
                     </style>
                 </head>
                 <body>
                     <div class='container'>
                         <div class='header'>مرحباً بك في Poktco 👋</div>
                         <div class='greeting'> Welcome <strong>{newUser.FirstName}</strong>،</div>
                         <div class='message'>
                             نورت عائلتنا! 🎉<br/>
                             يسعدنا انضمامك إلى منصّة <strong>Poktco</strong> للتسوق الذكي — وجهتك الأولى للحصول على منتجات مميزة بأسعار تنافسية وخدمة توصيل سريعة لكل مناطق المملكة 🇸🇦
                             <br/><br/>
                             قبل ما تبدأ رحلة التسوق معنا، تأكد من تفعيل بريدك الإلكتروني بالضغط على الزر التالي:
                         </div>
                         <a href='{url}' class='btn' style='color: #ffffff !important;'>تفعيل الحساب</a>
                         <div class='footer'>
                             لو ما كنت أنت اللي أنشأت الحساب، تجاهل الرسالة.<br/>
                             شكراً لثقتك ❤️ <br/>
                             <strong> Poktco team </strong>
                         </div>
                     </div>
                 </body>
                 </html>";
                 


            await SendEmailAsync(newUser.Email, "تأكيد حسابك على Poktco", emailBody);

            return new ApiResponse<string>(200, "تم التسجيل بنجاح، برجاء تأكيد البريد الإلكتروني.");
        }

        #region Login

        //public async Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequest request)
        //{
        //    AppUser? user;
        //    var input = request.EmailOrPhone.Trim();

        //    if (input.Contains("@"))
        //    {
        //        try
        //        {
        //            var addr = new System.Net.Mail.MailAddress(input);
        //            if (addr.Address != input)
        //                return new ApiResponse<LoginResponseDto>(400, "صيغة البريد الإلكتروني غير صحيحة.");
        //        }
        //        catch
        //        {
        //            return new ApiResponse<LoginResponseDto>(400, "صيغة البريد الإلكتروني غير صحيحة.");
        //        }

        //        user = await _userManager.Users
        //            .Include(u => u.PhoneNumbers)
        //            .Include(u => u.Addresses)
        //            .AsSplitQuery()
        //            .FirstOrDefaultAsync(u => u.Email == input);

        //        if (user == null)
        //            return new ApiResponse<LoginResponseDto>(404, "البريد الإلكتروني غير مسجل لدينا.");
        //    }
        //    else
        //    {
        //        if (!input.StartsWith("+966"))
        //            input = "+966" + input;

        //        user = await _userManager.Users
        //            .Include(u => u.PhoneNumbers)
        //            .Include(u => u.Addresses)
        //            .FirstOrDefaultAsync(u => u.PhoneNumbers
        //                .Any(p => (p.CountryCode + p.Number) == input));

        //        if (user == null)
        //            return new ApiResponse<LoginResponseDto>(404, "رقم الجوال غير مسجل لدينا.");
        //    }

        //    if (!await _userManager.CheckPasswordAsync(user, request.Password))
        //        return new ApiResponse<LoginResponseDto>(401, "كلمة المرور غير صحيحة.");

        //    if (!user.EmailConfirmed)
        //        return new ApiResponse<LoginResponseDto>(403, "يرجى تأكيد البريد الإلكتروني أولاً.");

        //    var token = await _tokenService.CreateTokenAsync(user);

        //    var dto = new LoginResponseDto
        //    {
        //        Token = token,
        //        Role = user.UserRole.ToString(),
        //        Email = user.Email ?? string.Empty,
        //        FirstName = user.FirstName ?? string.Empty,
        //        LastName = user.LastName ?? string.Empty,
        //        PhoneNumbers = user.PhoneNumbers.Select(p => new PhoneNumberDto
        //        {
        //            Number = p.Number,
        //            IsPrimary = p.IsPrimary
        //        }).ToList(),
        //        Addresses = user.Addresses.Select(a => new AddressDto
        //        {
        //            Street = a.Street,
        //            City = a.City,
        //            Country = a.Country,
        //            IsPrimary = a.IsPrimary
        //        }).ToList()
        //    };

        //    return new ApiResponse<LoginResponseDto>(200, "تم تسجيل الدخول بنجاح.", dto);
        //} 
        #endregion

        public async Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequest request, Func<string, string, string> generateCallbackUrl)
        {
            AppUser? user;
            var input = request.EmailOrPhone.Trim();

            if (input.Contains("@"))
            {
                try
                {
                    var addr = new System.Net.Mail.MailAddress(input);
                    if (addr.Address != input)
                        return new ApiResponse<LoginResponseDto>(400, "صيغة البريد الإلكتروني غير صحيحة.");
                }
                catch
                {
                    return new ApiResponse<LoginResponseDto>(400, "صيغة البريد الإلكتروني غير صحيحة.");
                }

                user = await _userManager.Users
                    .Include(u => u.PhoneNumbers)
                    .Include(u => u.Addresses)
                    .AsSplitQuery()
                    .FirstOrDefaultAsync(u => u.Email == input);

                if (user == null)
                    return new ApiResponse<LoginResponseDto>(404, "البريد الإلكتروني غير مسجل لدينا.");
            }
            else
            {
                if (!input.StartsWith("+966"))
                    input = "+966" + input;

                user = await _userManager.Users
                    .Include(u => u.PhoneNumbers)
                    .Include(u => u.Addresses)
                    .FirstOrDefaultAsync(u => u.PhoneNumbers
                        .Any(p => (p.CountryCode + p.Number) == input));

                if (user == null)
                    return new ApiResponse<LoginResponseDto>(404, "رقم الجوال غير مسجل لدينا.");
            }

            if (!await _userManager.CheckPasswordAsync(user, request.Password))
                return new ApiResponse<LoginResponseDto>(401, "كلمة المرور غير صحيحة.");

            if (!user.EmailConfirmed)
            {
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

                var url = $"{_httpContextAccessor.HttpContext!.Request.Scheme}://" +
                          $"{_httpContextAccessor.HttpContext.Request.Host}/api/account/confirm-email" +
                          $"?userId={Uri.EscapeDataString(user.Id)}&token={Uri.EscapeDataString(token)}";

                var templatePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "HTML", "ConfirmEmail.html");
                var emailBody = await File.ReadAllTextAsync(templatePath);

                emailBody = emailBody.Replace("{{UserName}}", user.FirstName ?? "عميلنا العزيز")
                                     .Replace("{{ConfirmUrl}}", url);

                await SendEmailAsync(user.Email!, "تأكيد حسابك على Poktco", emailBody);

                return new ApiResponse<LoginResponseDto>(403, "لم يتم تفعيل البريد الإلكتروني. تم إرسال رسالة تفعيل جديدة على بريدك الإلكتروني.");
            }

            var tokenValue = await _tokenService.CreateTokenAsync(user);

            var dto = new LoginResponseDto
            {
                Token = tokenValue,
                Role = user.UserRole.ToString(),
                Email = user.Email ?? string.Empty,
                FirstName = user.FirstName ?? string.Empty,
                LastName = user.LastName ?? string.Empty,
                PhoneNumbers = user.PhoneNumbers.Select(p => new PhoneNumberDto
                {
                    Number = p.Number,
                    IsPrimary = p.IsPrimary
                }).ToList(),
                Addresses = user.Addresses.Select(a => new AddressDto
                {
                    Street = a.Street,
                    City = a.City,
                    Country = a.Country,
                    IsPrimary = a.IsPrimary
                }).ToList()
            };

            return new ApiResponse<LoginResponseDto>(200, "تم تسجيل الدخول بنجاح.", dto);
        }


        public ApiResponse<string> VerifyOtp(VerifyOtpRequest request)
        {
            var result = _otpService.IsValidOtp(request.Email, request.Otp);
            return result ? new ApiResponse<string>(200, "OTP is valid.") : new ApiResponse<string>(400, "Invalid OTP.");
        }


        public async Task<ApiResponse<string>> SendEmailAsync(string to, string subject, string body, CancellationToken cancellation = default)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_mailSettings.DisplayedName, _mailSettings.Email));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;
            message.Body = new TextPart("html") { Text = body };

            using var client = new SmtpClient();
            await client.ConnectAsync(_mailSettings.SmtpServer, _mailSettings.Port, SecureSocketOptions.StartTls, cancellation);
            await client.AuthenticateAsync(_mailSettings.Email, _mailSettings.Password, cancellation);
            await client.SendAsync(message, cancellation);
            await client.DisconnectAsync(true, cancellation);

            return new ApiResponse<string>(200, "Email sent successfully.");
        }

        public async Task<ApiResponse<string>> ConfirmUserEmailAsync(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return new ApiResponse<string>(404, "User not found.");

            var result = await _userManager.ConfirmEmailAsync(user, token);
            return result.Succeeded
                ? new ApiResponse<string>(200, "Email confirmed successfully.")
                : new ApiResponse<string>(400, "Invalid or expired token.");
        }

        public async Task<ApiResponse<string>> UpdateUserInfoAsync(string userId, UpdateUserInfoDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return new ApiResponse<string>(404, "User not found.");

            bool isChanged = false;
            var changedFields = new List<string>();

            if (user.FirstName != dto.FirstName)
            {
                changedFields.Add($"الاسم الأول: {user.FirstName} → {dto.FirstName}");
                user.FirstName = dto.FirstName;
                isChanged = true;
            }

            if (user.LastName != dto.LastName)
            {
                changedFields.Add($"اسم العائلة: {user.LastName} → {dto.LastName}");
                user.LastName = dto.LastName;
                isChanged = true;
            }

            if (user.Email != dto.Email)
            {
                changedFields.Add($"البريد الإلكتروني: {user.Email} → {dto.Email}");
                user.Email = dto.Email;
                user.EmailConfirmed = false;
                isChanged = true;
            }

            if (!isChanged)
                return new ApiResponse<string>(200, "No changes detected.");

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return new ApiResponse<string>(500, "Failed to update user.");

            // ✉️ Send notification email
            var changeSummary = string.Join("<br/>", changedFields);
            var emailBody = $@"
                <!DOCTYPE html>
                <html lang='ar'>
                <head>
                    <meta charset='UTF-8'>
                    <style>
                        body {{
                            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
                            background-color: #f4f4f4;
                            color: #333;
                            direction: rtl;
                            padding: 20px;
                        }}
                        .container {{
                            max-width: 600px;
                            margin: auto;
                            background-color: #fff;
                            border-radius: 12px;
                            box-shadow: 0 4px 10px rgba(0,0,0,0.05);
                            padding: 30px;
                            text-align: center;
                        }}
                        .header {{
                            color: #3498db;
                            font-size: 24px;
                            margin-bottom: 20px;
                        }}
                        .message {{
                            font-size: 16px;
                            line-height: 1.8;
                            margin-bottom: 30px;
                        }}
                        .footer {{
                            margin-top: 40px;
                            font-size: 14px;
                            color: #777;
                        }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>🔔 تم تعديل بيانات حسابك</div>
                        <div class='message'>
                            Welcome <strong>{user.FirstName}</strong>،<br/>
                            نود إبلاغك بأنه تم تعديل بيانات حسابك في <strong><br>Poktco</strong>.<br/><br/>
                            التعديلات التي تمت:<br/>
                            {changeSummary}
                            <br/><br/>
                            إذا لم تكن أنت من قام بهذا الإجراء، يُرجى التواصل معنا فوراً للحفاظ على أمان حسابك.
                        </div>
                        <div class='footer'>
                            شكراً لثقتك ❤️<br/>
                            <strong>فريق Poktco</strong> 🛒
                        </div>
                    </div>
                </body>
                </html>";

            await SendEmailAsync(user.Email, "تم تعديل بيانات حسابك", emailBody);

            return new ApiResponse<string>(200, "User updated and notification sent.");
        }
        public async Task<ApiResponse<string>> ForgetPasswordAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return new ApiResponse<string>(404, "User not found.");

            var otp = _otpService.GenerateOtp(email);
            //var body = $"Hello {user.UserName},<br/> Use this OTP: <strong>{otp}</strong>";
            var body = $@"
              <!DOCTYPE html>
              <html lang='ar'>
              <head>
                  <meta charset='UTF-8'>
                  <style>
                      body {{
                          font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
                          background-color: #f4f4f4;
                          color: #333;
                          direction: rtl;
                          padding: 20px;
                      }}
                      .container {{
                          max-width: 600px;
                          margin: auto;
                          background-color: #fff;
                          border-radius: 12px;
                          box-shadow: 0 4px 10px rgba(0,0,0,0.05);
                          padding: 30px;
                          text-align: center;
                      }}
                      .header {{
                          color: #2E86C1;
                          font-size: 24px;
                          margin-bottom: 20px;
                      }}
                      .greeting {{
                          font-size: 18px;
                          margin-bottom: 10px;
                      }}
                      .message {{
                          font-size: 16px;
                          line-height: 1.8;
                          margin-bottom: 30px;
                      }}
                      .otp-box {{
                          display: inline-block;
                          padding: 16px 32px;
                          background-color: #E74C3C;
                          color: #fff;
                          font-size: 24px;
                          font-weight: bold;
                          border-radius: 8px;
                          margin-bottom: 30px;
                          letter-spacing: 4px;
                      }}
                      .footer {{
                          margin-top: 40px;
                          font-size: 14px;
                          color: #777;
                      }}
                  </style>
              </head>
              <body>
                  <div class='container'>
                      <div class='header'>رمز التحقق لإعادة تعيين كلمة المرور</div>
                      <div class='greeting'> Welcome <strong>{user.FirstName}</strong>،</div>
                      <div class='message'>
                          استلمنا طلب لإعادة تعيين كلمة المرور لحسابك في<br> <strong>Poktco</strong>.<br/>
                          استخدم رمز التحقق التالي خلال 10 دقائق فقط
                      </div>
                      <div class='otp-box'>{otp}</div>
                      <div class='message'>
                          إذا لم تطلب هذا، تجاهل هذه الرسالة تماماً.
                      </div>
                      <div class='footer'>
                          مع تحياتنا ❤️<br/>
                          <strong>فريق Poktco</strong> 🛒
                      </div>
                  </div>
              </body>
              </html>";
              


            await SendEmailAsync(email, "Reset Password OTP", body);

            return new ApiResponse<string>(200, "OTP sent to email.");
        }
        public async Task<ApiResponse<string>> ResetPasswordAsync(ResetPasswordRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
                return new ApiResponse<string>(404, "User not found.");

            if (!_cache.TryGetValue(request.Email, out bool validOtp) || !validOtp)
                return new ApiResponse<string>(403, "OTP not verified.");

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, request.Password);

            return result.Succeeded
                ? new ApiResponse<string>(200, "Password reset successful.")
                : new ApiResponse<string>(500, "Reset failed.");
        }

        public async Task<ApiResponse<string>> ChangePasswordAsync(string userId, ChangePasswordRequest request)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return new ApiResponse<string>(404, "المستخدم غير موجود.");

            if (request.NewPassword != request.ConfirmNewPassword)
                return new ApiResponse<string>(400, "كلمة المرور الجديدة وتأكيدها غير متطابقين.");

            var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
            if (!result.Succeeded)
                return new ApiResponse<string>(400, "كلمة المرور الحالية غير صحيحة .");

            if (string.IsNullOrWhiteSpace(user.Email))
                return new ApiResponse<string>(400, "لا يمكن إرسال إشعار بالبريد الإلكتروني لأن البريد غير متوفر.");

            var emailBody = $@"
             <!DOCTYPE html>
             <html lang='ar'>
             <head>
                 <meta charset='UTF-8'>
                 <style>
                     body {{
                         font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
                         background-color: #f4f4f4;
                         color: #333;
                         direction: rtl;
                         padding: 20px;
                     }}
                     .container {{
                         max-width: 600px;
                         margin: auto;
                         background-color: #fff;
                         border-radius: 12px;
                         box-shadow: 0 4px 10px rgba(0,0,0,0.05);
                         padding: 30px;
                         text-align: center;
                     }}
                     .header {{
                         color: #E67E22;
                         font-size: 24px;
                         margin-bottom: 20px;
                     }}
                     .message {{
                         font-size: 16px;
                         line-height: 1.8;
                         margin-bottom: 30px;
                     }}
                     .footer {{
                         margin-top: 40px;
                         font-size: 14px;
                         color: #777;
                     }}
                 </style>
             </head>
             <body>
                 <div class='container'>
                     <div class='header'>🔐 تم تغيير كلمة المرور بنجاح</div>
                     <div class='message'>
                         مرحباً <strong>{user.FirstName}</strong> 👋،<br/>
                         نود إعلامك أنه تم تغيير كلمة المرور لحسابك في <strong>Poktco</strong> بنجاح.<br/><br/>
                         إذا لم تكن أنت من قام بهذا الإجراء، يُرجى التواصل معنا فوراً للحفاظ على أمان حسابك.
                     </div>
                     <div class='footer'>
                         شكراً لثقتك ❤️<br/>
                         <strong>فريق Poktco</strong> 🛒
                     </div>
                 </div>
             </body>
             </html>";

            await SendEmailAsync(user.Email, "تم تغيير كلمة المرور", emailBody);

            return new ApiResponse<string>(200, "تم تغيير كلمة المرور بنجاح.");
        }



        public async Task<ApiResponse<UserInfoDto>> GetUserInfoAsync(string userId)
        {
            var user = await _userManager.Users
                .Include(u => u.PhoneNumbers)
                .Include(u => u.Addresses)
                .AsSplitQuery()
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return new ApiResponse<UserInfoDto>(404, "User not found.");

            var dto = new UserInfoDto
            {
                FirstName = user.FirstName ?? string.Empty,
                LastName = user.LastName ?? string.Empty,
                Email = user.Email ?? string.Empty,

                PhoneNumbers = user.PhoneNumbers.Select(p => new PhoneNumberDto
                {
                    Id = p.Id,
                    Number = p.Number,
                    IsPrimary = p.IsPrimary
                }).ToList(),

                Addresses = user.Addresses.Select(a => new AddressDto
                {
                    Id = a.Id,
                    Street = a.Street,
                    City = a.City,
                    Country = a.Country,
                    IsPrimary = a.IsPrimary,
                    PostalCode = a.PostalCode ?? string.Empty,
                    State = a.State ?? string.Empty
                }).ToList()
            };

            return new ApiResponse<UserInfoDto>(200, "User data retrieved successfully", dto);
        }

        public async Task<ApiResponse<string>> DeleteAccountAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return new ApiResponse<string>(404, "المستخدم غير موجود.");

            try
            {
                var userOrders = await _context.Orders
                    .Where(o => o.UserId == userId)
                    .ToListAsync();

                foreach (var order in userOrders)
                {
                    order.AddressId = null;
                    order.PhoneNumberId = null;
                }

                await _context.SaveChangesAsync();

                _context.Orders.RemoveRange(userOrders);


                var addresses = await _context.Addresses
                    .Where(a => a.UserId == userId)
                    .ToListAsync();
                _context.Addresses.RemoveRange(addresses);

                var phones = await _context.PhoneNumbers
                    .Where(p => p.UserId == userId)
                    .ToListAsync();
                _context.PhoneNumbers.RemoveRange(phones);

                await _context.SaveChangesAsync();


                var result = await _userManager.DeleteAsync(user);
                if (!result.Succeeded)
                    return new ApiResponse<string>(400, "فشل في حذف المستخدم.");

                return new ApiResponse<string>(200, "تم حذف الحساب بنجاح.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء حذف الحساب.");
                return new ApiResponse<string>(500, "حدث خطأ أثناء حذف الحساب.");
            }
        }




    }
}
