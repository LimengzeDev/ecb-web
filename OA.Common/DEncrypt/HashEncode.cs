using System;
using System.Security.Cryptography;
using System.Text;

namespace OA.Common.DEncrypt
{
	// Token: 0x0200001F RID: 31
	public class HashEncode
	{
		// Token: 0x06000093 RID: 147 RVA: 0x00004A94 File Offset: 0x00002C94
		public static string GetSecurity()
		{
			return HashEncode.HashEncoding(HashEncode.GetRandomValue());
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00004AB0 File Offset: 0x00002CB0
		public static string GetRandomValue()
		{
			Random random = new Random();
			return random.Next(1, int.MaxValue).ToString();
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00004ADC File Offset: 0x00002CDC
		public static string HashEncoding(string Security)
		{
			UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
			byte[] bytes = unicodeEncoding.GetBytes(Security);
			SHA512Managed sha512Managed = new SHA512Managed();
			byte[] array = sha512Managed.ComputeHash(bytes);
			Security = "";
			foreach (byte b in array)
			{
				Security = Security + (int)b + "O";
			}
			return Security;
		}
	}
}
