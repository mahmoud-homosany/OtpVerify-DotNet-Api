using Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Service
{
    public interface IEmailService
    {
        Task SendEmailAsync(SendMail mail);
    }
}
