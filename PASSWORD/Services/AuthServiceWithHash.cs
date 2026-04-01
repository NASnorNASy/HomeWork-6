using PASSWORD.DTOs;
using PASSWORD.Models;
using PASSWORD.Services.Interfaces;
using System.Security.Cryptography;
using System.Text;
using Konscious.Security.Cryptography;
namespace PASSWORD.Services
{
    public class AuthServiceWithHash : IAuthService
    {
        string chars = Resource.chars;

        List<User> user_list = new List<User> { 
        new User
        {
            Id = 1,
            Email="qweqwe@gmail.com",
            Password = null,
            PasswordHash="fda47f83e41b2637aef997c21bb7d88e1eda23deb79c6aecba9c769fabd13fe7",
            salt = "C6tGYHsjTtqd39CQ4TKTkWfry8j6UeEVuHfDhLGRQt" 
        }
        };
        int id = 1;
        public void Register(RegistrDto obj)
        {
            Random random = new Random();
            var salt = return_random_salt(random.Next(chars.Length));
            var user = new User
            {
                Id = id++,
                Email = obj.Email,
                Password = obj.Password,
                PasswordHash = return_hash_pbkdf2(obj.Password, salt),
                salt = salt
            };
            user_list.Add(user);
            id++;
        }

        public List<User> getallUser()
        {
            return user_list;
        }


        private string make_code_pass(string pass)
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(pass));
        }
        private string Return_hash_password(string pass)
        {
            using (SHA256 hasher = SHA256.Create())
            { 
                byte[] bytes = hasher.ComputeHash(System.Text.Encoding.UTF8.GetBytes(pass));
                StringBuilder builder = new StringBuilder();
                foreach(var elem in bytes)
                {
                    builder.Append(elem.ToString("x2"));
                }
                return builder.ToString();
            }
        }
        private string return_md5(string pass, string salt)
        {
            using var hasher = MD5.Create();
            byte[] bytes = hasher.ComputeHash(Encoding.UTF8.GetBytes(pass + salt));
            string hash = Convert.ToBase64String(bytes);
            return hash;
        }
        private string return_hash_argon2(string pass, string salt)
        {
            byte[] saltBytes = Encoding.UTF8.GetBytes(salt);
            byte[] passBytes = Encoding.UTF8.GetBytes(pass);

            var argon2 = new Argon2id(passBytes)
            {
                Salt = saltBytes,
                DegreeOfParallelism = 8,
                Iterations = 4,
                MemorySize = 1024 * 64
            };
            byte[] hash = argon2.GetBytes(32);
            return Convert.ToBase64String(hash);
        }
        private string return_hash_pbkdf2(string pass, string salt)
        {
            byte[]saltBytes = Encoding.UTF8.GetBytes(salt);
            byte[] passBytes = Encoding.UTF8.GetBytes(pass);

            using var hasher = new Rfc2898DeriveBytes(passBytes, saltBytes,1000,HashAlgorithmName.SHA256);
 
            byte[] hash = hasher.GetBytes(32);

            return Convert.ToBase64String(hash);
        }
        private string return_custom_hash(string pass, string salt, int num)
        {

            char[] secured_pass = new char[pass.Length];

            for (int i = 0; i < pass.Length; i++)

            {
                secured_pass[i] = (char)(pass[i] + num);

            }
            string modifiedPass = new string(secured_pass);

            modifiedPass = return_hash_argon2(pass, salt);

            modifiedPass = Return_hash_password(modifiedPass + salt);

            return modifiedPass;


        }
        private bool verify_password(string pass, string salt, string savedPass)
        {
            string tmp_hash = return_hash_pbkdf2(pass, salt);
            return tmp_hash == savedPass;
        }
        private bool verify_pass_sha256(string pass, string savedPass)
        {
            string tmp_hash = Return_hash_password(pass);
            return tmp_hash == savedPass;
        }
        private string return_random_salt(int count_of_nums)
        {
            var line = new StringBuilder();

            for (int i =0; i < count_of_nums;i++)
            {
                line.Append(chars[new Random().Next(chars.Length)]);
            }
            return line.ToString();
        }


        private string encoder_aes(string line)
        {
            using Aes aes = Aes.Create();
            aes.GenerateKey();
            aes.GenerateIV();

            byte[] encrypted;
            using var ms = new MemoryStream();
            using var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write);
            using (var sw = new StreamWriter(cs))
            {
                sw.Write(line);
                sw.Close();
                encrypted = ms.ToArray();
            };

            return Convert.ToBase64String(encrypted);
        }
        private string decoder_aes(string encryptedLine, byte[] key, byte[] iv)
        {
            using Aes aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            byte[] encryptedBytes = Convert.FromBase64String(encryptedLine);
            string decrypted;
            using var ms = new MemoryStream(encryptedBytes);
            using var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read);
            using (var sr = new StreamReader(cs))
            {
                decrypted = sr.ReadToEnd();
            }
            return decrypted;
        }
    }
}
