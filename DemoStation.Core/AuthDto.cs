namespace DemoStation.Core
{
    // الكائن المرسل من المتصفح عند تسجيل الدخول
    public class LoginRequest
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    // الكائن العائد من السيرفر عند نجاح الدخول
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public UserDto? User { get; set; }
    }

    // معلومات المستخدم المختصرة التي تهم المتصفح
    public class UserDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}