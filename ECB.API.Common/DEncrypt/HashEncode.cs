using System;
using System.Security.Cryptography;
using System.Text;

namespace ECB.API.Common.DEncrypt
{
	// Token: 0x02000028 RID: 40
	public class HashEncode
	{
		// Token: 0x060001B6 RID: 438 RVA: 0x0000E304 File Offset: 0x0000C504
		public static string GetSecurity()
		{
			return HashEncode.HashEncoding(HashEncode.GetRandomValue());
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000E324 File Offset: 0x0000C524
		public static string GetRandomValue()
		{
			Random random = new Random();
			return random.Next(1, int.MaxValue).ToString();
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000E354 File Offset: 0x0000C554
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
