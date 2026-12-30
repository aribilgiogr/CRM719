using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Models
{
    public class SmtpOptions
    {
        public const string SECTION_NAME = "SmtpOptions";

        public string Host { get; set; } = null!;
        public int Port { get; set; } = 587;
        public bool EnableSsl { get; set; } = true;
        public string UserName { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string SenderEmail { get; set; } = null!;
        public string SenderName { get; set; } = null!;
    }
}
