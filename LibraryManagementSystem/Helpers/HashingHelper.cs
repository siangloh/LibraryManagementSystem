using System;
using System.Security;
using System.Security.Cryptography;
using System.Runtime.InteropServices;
using System.Text;

namespace LibraryManagementSystem.Helpers
{
    public static class HashingHelper
    {
        public static string HashPassword(SecureString password)
        {
            if (password == null)
                throw new ArgumentNullException(nameof(password));

            IntPtr ptr = IntPtr.Zero;
            try
            {
                ptr = Marshal.SecureStringToGlobalAllocUnicode(password);
                string plainText = Marshal.PtrToStringUni(ptr);

                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] bytes = Encoding.UTF8.GetBytes(plainText);
                    byte[] hash = sha256.ComputeHash(bytes);
                    return Convert.ToBase64String(hash);
                }
            }
            finally
            {
                // 释放临时 string 的内存
                if (ptr != IntPtr.Zero)
                    Marshal.ZeroFreeGlobalAllocUnicode(ptr);
            }
        }

        public static bool VerifyPassword(SecureString password, string hashedPassword)
        {
            return HashPassword(password) == hashedPassword;
        }
    }
}
