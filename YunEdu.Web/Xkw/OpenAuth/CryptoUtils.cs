using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Xkw.OpenAuth
{
	// Token: 0x0200023A RID: 570
	internal class CryptoUtils
	{
		// Token: 0x060010AD RID: 4269 RVA: 0x0015299C File Offset: 0x00150B9C
		public static string EncryptMD5(string encryptString)
		{
			byte[] bytes = Encoding.Default.GetBytes(encryptString);
			MD5 md = new MD5CryptoServiceProvider();
			byte[] value = md.ComputeHash(bytes);
			return BitConverter.ToString(value).Replace("-", "");
		}

		// Token: 0x060010AE RID: 4270 RVA: 0x001529DC File Offset: 0x00150BDC
		public static string EncryptAES(string str, string key)
		{
			try
			{
				AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider();
				byte[] bytes = Encoding.UTF8.GetBytes(str);
				aesCryptoServiceProvider.Key = Encoding.UTF8.GetBytes(key);
				aesCryptoServiceProvider.Mode = CipherMode.ECB;
				aesCryptoServiceProvider.Padding = PaddingMode.PKCS7;
				byte[] inArray = null;
				using (MemoryStream memoryStream = new MemoryStream())
				{
					using (CryptoStream cryptoStream = new CryptoStream(memoryStream, aesCryptoServiceProvider.CreateEncryptor(), CryptoStreamMode.Write))
					{
						cryptoStream.Write(bytes, 0, bytes.Length);
						cryptoStream.FlushFinalBlock();
						inArray = memoryStream.ToArray();
						cryptoStream.Close();
						memoryStream.Close();
					}
				}
				return Convert.ToBase64String(inArray);
			}
			catch
			{
			}
			return str;
		}

		// Token: 0x060010AF RID: 4271 RVA: 0x00152AAC File Offset: 0x00150CAC
		public static string DecryptAES(string str, string key)
		{
			try
			{
				byte[] array = Convert.FromBase64String(str);
				AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider();
				aesCryptoServiceProvider.Key = Encoding.UTF8.GetBytes(key);
				aesCryptoServiceProvider.Mode = CipherMode.ECB;
				aesCryptoServiceProvider.Padding = PaddingMode.PKCS7;
				byte[] array2 = new byte[array.Length];
				using (MemoryStream memoryStream = new MemoryStream(array))
				{
					using (CryptoStream cryptoStream = new CryptoStream(memoryStream, aesCryptoServiceProvider.CreateDecryptor(), CryptoStreamMode.Read))
					{
						cryptoStream.Read(array2, 0, array2.Length);
						cryptoStream.Close();
						memoryStream.Close();
					}
				}
				return Encoding.UTF8.GetString(array2).Replace("\0", "");
			}
			catch
			{
			}
			return str;
		}
	}
}
