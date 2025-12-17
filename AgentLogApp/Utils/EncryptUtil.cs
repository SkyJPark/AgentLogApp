using Serilog;
using System.Security.Cryptography;
using System.Text;

namespace AgentLogApp.Utils
{
    public static class EncryptUtil
    {
        private static readonly byte[] key = Encoding.ASCII.GetBytes("abcdefgh"); // 8-byte key for DES
        public static string Decrypt(string encryptedText)
        {
            try
            {
                // Create a buffer to hold the decrypted data.

                // DES-encrypted data will always be slightly bigger than the decrypted data.
                var encrypted = Convert.FromBase64String(encryptedText);
                byte[] decrypted = new byte[encrypted.Length];
                int offset = 0;
                // Create a new MemoryStream using the provided array of encrypted data.
                using (MemoryStream mStream = new MemoryStream(encrypted))
                {
                    // Create a new DES object.
                    using (DES des = DES.Create())
                    // Create a DES decryptor from the key and IV
                    using (ICryptoTransform decryptor = des.CreateDecryptor(key, key))
                    // Create a CryptoStream using the MemoryStream and decryptor
                    using (var cStream = new CryptoStream(mStream, decryptor, CryptoStreamMode.Read))
                    {
                        // Keep reading from the CryptoStream until it finishes (returns 0).
                        int read = 1;

                        while (read > 0)
                        {
                            read = cStream.Read(decrypted, offset, decrypted.Length - offset);
                            offset += read;
                        }
                        return Encoding.Unicode.GetString(decrypted, 0, decrypted.Length).TrimEnd('\0');                        
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }
    }
}