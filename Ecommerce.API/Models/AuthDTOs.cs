namespace Ecommerce.API.Models
{
    // Node.js'e Giriş İçin Göndereceğimiz Paket
    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    // Node.js'e Kayıt İçin Göndereceğimiz Paket
    public class RegisterRequest
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }

    // Node.js'ten Bize Dönen Cevap (Token ve User Bilgisi)
    public class AuthResponse
    {
        public string Message { get; set; }
        public string Token { get; set; } // İşte altın değerindeki bilet!
        public UserDetail User { get; set; } // Kullanıcı detayları
    }

    public class UserDetail
    {
        public string Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}