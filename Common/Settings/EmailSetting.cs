namespace exam_system.Common.Settings
{
    public class EmailSetting
    {
        public string SenderEmail { get; set; } = string.Empty;
        public string SenderName { get; set; } = string.Empty;
        public string SmtpServer { get; set; } = string.Empty;
        public int Port { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string AppPassword { get; set; } = string.Empty;
    }
}
