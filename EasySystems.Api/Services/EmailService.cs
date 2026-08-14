using EasySystems.Domain.Entities;
using System.Net;
using System.Net.Mail;

namespace EasySystems.Api.Services;

public class EmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendAdminLeadEmail(ContactLead lead)
    {
        var html = BuildEmailHtml(
            title: "New Contact Lead",
            subtitle: "CRM Lead Notification",
            body: $@"
                <p style='margin:0 0 20px;'>
                    A new contact lead has been submitted from the EasySystems website.
                </p>

                <div class='info-box'>
                    <p><strong>Name:</strong> {lead.Name}</p>
                    <p><strong>Email:</strong> {lead.Email}</p>
                    <p><strong>Phone:</strong> {lead.Phone}</p>
                    <p><strong>Business:</strong> {lead.Business}</p>
                    <p><strong>Subject:</strong> {lead.Subject}</p>
                </div>

                <div class='message-box'>
                    <div class='message-label'>Customer message</div>
                    <p>{lead.Message}</p>
                </div>"
        );

        await SendEmail(
            "rentconnectab@gmail.com",
            "New EasySystems contact lead",
            html);
    }

    public async Task SendCustomEmail(
        string toEmail,
        string subject,
        string htmlBody)
    {
        var html = BuildEmailHtml(
            title: subject,
            subtitle: "EasySystems Notification",
            body: htmlBody);

        await SendEmail(
            toEmail,
            subject,
            html);
    }

    public async Task SendVerificationCode(
        string toEmail,
        string code)
    {
        var html = BuildEmailHtml(
            title: "Your Verification Code",
            subtitle: "Secure Account Access",
            body: $@"
                <p style='margin:0 0 10px;'>
                    Use the verification code below to securely continue to your EasySystems account.
                </p>

                <div class='code-wrapper'>
                    <div class='code-label'>Verification code</div>
                    <div class='code-box'>{code}</div>
                </div>

                <div class='notice-box'>
                    This code expires shortly. If you did not request this code,
                    you can safely ignore this email.
                </div>"
        );

        await SendEmail(
            toEmail,
            "Your EasySystems Verification Code",
            html);
    }

    public async Task SendProjectRequestConfirmationToClient(
        string toEmail,
        string clientName,
        string storeName,
        string packageName,
        string status)
    {
        var html = BuildEmailHtml(
            title: "We received your request",
            subtitle: "Project Request Confirmation",
            body: $@"
                <p style='margin:0 0 16px;'>
                    Hello <strong style='color:#0f172a;'>{clientName}</strong>,
                </p>

                <p style='margin:0 0 22px;'>
                    Thank you for submitting your online store request.
                    We received it successfully and our team will review it soon.
                </p>

                <div class='info-box'>
                    <div class='info-title'>Project summary</div>

                    <p>
                        <span>Project</span>
                        <strong>{storeName}</strong>
                    </p>

                    <p>
                        <span>Package</span>
                        <strong>{packageName}</strong>
                    </p>

                    <p>
                        <span>Status</span>
                        <strong class='status-value'>{status}</strong>
                    </p>
                </div>

                <p style='margin:22px 0 0;'>
                    We will contact you with the next step.
                </p>"
        );

        await SendEmail(
            toEmail,
            "We received your EasySystems request",
            html);
    }

    public async Task SendNewProjectRequestToAdmin(
        string adminEmail,
        string clientName,
        string clientEmail,
        string clientPhone,
        string storeName,
        string businessType,
        string packageName,
        string notes)
    {
        var html = BuildEmailHtml(
            title: "New project request",
            subtitle: "Admin Notification",
            body: $@"
                <p style='margin:0 0 20px;'>
                    A new online store request has been submitted through EasySystems.
                </p>

                <div class='info-box'>
                    <div class='info-title'>Customer & project details</div>

                    <p>
                        <span>Client</span>
                        <strong>{clientName}</strong>
                    </p>

                    <p>
                        <span>Email</span>
                        <strong>{clientEmail}</strong>
                    </p>

                    <p>
                        <span>Phone</span>
                        <strong>{clientPhone}</strong>
                    </p>

                    <p>
                        <span>Store</span>
                        <strong>{storeName}</strong>
                    </p>

                    <p>
                        <span>Business Type</span>
                        <strong>{businessType}</strong>
                    </p>

                    <p>
                        <span>Package</span>
                        <strong>{packageName}</strong>
                    </p>
                </div>

                <div class='message-box'>
                    <div class='message-label'>Client notes</div>
                    <p>{notes}</p>
                </div>"
        );

        await SendEmail(
            adminEmail,
            "New EasySystems project request",
            html);
    }

    public async Task SendProjectStatusUpdateToClient(
        string toEmail,
        string clientName,
        string storeName,
        string status)
    {
        var html = BuildEmailHtml(
            title: "Project status updated",
            subtitle: "EasySystems Project Update",
            body: $@"
                <p style='margin:0 0 16px;'>
                    Hello <strong style='color:#0f172a;'>{clientName}</strong>,
                </p>

                <p style='margin:0 0 22px;'>
                    There is a new update regarding your EasySystems project.
                </p>

                <div class='info-box'>
                    <div class='info-title'>Project update</div>

                    <p>
                        <span>Project</span>
                        <strong>{storeName}</strong>
                    </p>

                    <p>
                        <span>Current Status</span>
                        <strong class='status-value'>{status}</strong>
                    </p>
                </div>

                <p style='margin:22px 0 0;'>
                    You can log in to your dashboard to follow your project.
                </p>"
        );

        await SendEmail(
            toEmail,
            "Your EasySystems project status was updated",
            html);
    }

    private async Task SendEmail(
        string toEmail,
        string subject,
        string html)
    {
        var host =
            _configuration["EmailSettings:Host"];

        var port =
            int.Parse(
                _configuration["EmailSettings:Port"]!);

        var fromEmail =
            _configuration["EmailSettings:Email"];

        var password =
            _configuration["EmailSettings:Password"];

        var displayName =
            _configuration["EmailSettings:DisplayName"];

        using var client =
            new SmtpClient(host, port)
            {
                Credentials =
                    new NetworkCredential(
                        fromEmail,
                        password),

                EnableSsl = true
            };

        using var mail =
            new MailMessage
            {
                From =
                    new MailAddress(
                        fromEmail!,
                        displayName),

                Subject =
                    subject,

                Body =
                    html,

                IsBodyHtml =
                    true
            };

        mail.To.Add(toEmail);

        await client.SendMailAsync(mail);
    }

    private static string BuildEmailHtml(
        string title,
        string subtitle,
        string body)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>

<meta charset='UTF-8'>
<meta name='viewport' content='width=device-width, initial-scale=1.0'>

<style>

    body {{
        margin:0;
        padding:0;
        background:#f1f5f9;
        font-family:Arial,Helvetica,sans-serif;
    }}

    .email-container {{
        width:100%;
        max-width:640px;
        margin:0 auto;
        background:#ffffff;
        border-radius:24px;
        overflow:hidden;
        border:1px solid #e2e8f0;
        box-shadow:0 18px 50px rgba(15,23,42,.08);
    }}

    .email-header {{
        padding:34px 38px;
        background:#eff6ff;
        border-bottom:1px solid #dbeafe;
    }}

    .brand {{
        text-align:center;
    }}

    .brand-icon {{
        display:inline-block;
        width:48px;
        height:48px;
        line-height:48px;
        border-radius:14px;
        background:#2563eb;
        color:#ffffff;
        font-size:25px;
        font-weight:900;
        text-align:center;
        vertical-align:middle;
        margin-right:10px;
    }}

    .brand-name {{
        display:inline-block;
        color:#0f172a;
        font-size:30px;
        font-weight:900;
        vertical-align:middle;
        letter-spacing:-1px;
    }}

    .subtitle {{
        margin-top:14px;
        color:#2563eb;
        font-size:14px;
        font-weight:800;
        text-align:center;
        letter-spacing:.3px;
    }}

    .email-body {{
        padding:42px;
    }}

    .email-title {{
        margin:0 0 16px;
        color:#0f172a;
        font-size:28px;
        line-height:1.25;
        font-weight:900;
    }}

    .email-content {{
        color:#475569;
        font-size:16px;
        line-height:1.75;
    }}

    .email-content strong {{
        color:#0f172a;
    }}

    .info-box {{
        margin:24px 0;
        padding:20px;
        border:1px solid #dbeafe;
        border-radius:18px;
        background:#f8fbff;
    }}

    .info-title {{
        margin-bottom:14px;
        color:#2563eb;
        font-size:12px;
        font-weight:900;
        text-transform:uppercase;
        letter-spacing:.7px;
    }}

    .info-box p {{
        display:block;
        margin:0;
        padding:10px 0;
        border-bottom:1px solid #e2e8f0;
    }}

    .info-box p:last-child {{
        border-bottom:none;
    }}

    .info-box p span {{
        display:block;
        margin-bottom:3px;
        color:#94a3b8;
        font-size:11px;
        font-weight:800;
        text-transform:uppercase;
    }}

    .info-box p strong {{
        color:#0f172a;
        font-size:15px;
        font-weight:800;
    }}

    .status-value {{
        display:inline-block;
        padding:6px 10px;
        background:#dbeafe;
        color:#1d4ed8 !important;
        border-radius:999px;
        font-size:13px !important;
    }}

    .message-box {{
        margin:24px 0;
        padding:20px;
        background:#f8fafc;
        border:1px solid #e2e8f0;
        border-radius:18px;
    }}

    .message-label {{
        margin-bottom:8px;
        color:#64748b;
        font-size:12px;
        font-weight:900;
        text-transform:uppercase;
        letter-spacing:.5px;
    }}

    .message-box p {{
        margin:0;
        color:#334155;
        line-height:1.7;
    }}

    .code-wrapper {{
        margin:28px 0;
        text-align:center;
    }}

    .code-label {{
        margin-bottom:10px;
        color:#64748b;
        font-size:12px;
        font-weight:800;
        text-transform:uppercase;
        letter-spacing:.6px;
    }}

    .code-box {{
        display:inline-block;
        padding:18px 30px;
        background:#eff6ff;
        border:2px dashed #60a5fa;
        border-radius:16px;
        color:#1d4ed8;
        font-size:38px;
        font-weight:900;
        letter-spacing:8px;
    }}

    .notice-box {{
        padding:16px 18px;
        background:#fffbeb;
        border:1px solid #fde68a;
        border-radius:14px;
        color:#92400e;
        font-size:13px;
        line-height:1.6;
    }}

    .email-footer {{
        padding:26px 30px;
        background:#f8fafc;
        border-top:1px solid #e2e8f0;
        text-align:center;
    }}

    .footer-brand {{
        color:#0f172a;
        font-size:14px;
        font-weight:900;
    }}

    .footer-text {{
        margin-top:5px;
        color:#94a3b8;
        font-size:12px;
    }}

    @media only screen and (max-width:600px) {{

        .email-body {{
            padding:28px 22px;
        }}

        .email-header {{
            padding:28px 20px;
        }}

        .brand-name {{
            font-size:25px;
        }}

        .brand-icon {{
            width:42px;
            height:42px;
            line-height:42px;
            font-size:22px;
        }}

        .email-title {{
            font-size:24px;
        }}

        .code-box {{
            font-size:30px;
            letter-spacing:5px;
            padding:16px 20px;
        }}
    }}

</style>

</head>

<body>

<table width='100%'
       cellpadding='0'
       cellspacing='0'
       border='0'
       style='background:#f1f5f9;'>

<tr>

<td align='center'
    style='padding:40px 16px;'>

<table class='email-container'
       width='100%'
       cellpadding='0'
       cellspacing='0'
       border='0'>

<tr>

<td class='email-header'>

<div class='brand'>

<span class='brand-icon'>
E
</span>

<span class='brand-name'>
EasySystems
</span>

</div>

<div class='subtitle'>
{subtitle}
</div>

</td>

</tr>

<tr>

<td class='email-body'>

<h1 class='email-title'>
{title}
</h1>

<div class='email-content'>
{body}
</div>

</td>

</tr>

<tr>

<td class='email-footer'>

<div class='footer-brand'>
EasySystems
</div>

<div class='footer-text'>
Professional online stores for growing businesses
</div>

<div class='footer-text'
     style='margin-top:8px;'>
© EasySystems
</div>

</td>

</tr>

</table>

</td>

</tr>

</table>

</body>
</html>";
    }
}