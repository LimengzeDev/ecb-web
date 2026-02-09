using System;
using System.Security.Cryptography;
using System.Text;

namespace ECB.API.Common.DEncrypt
{
	// Token: 0x0200001C RID: 28
	public class HashEncode
	{
		// Token: 0x0600008C RID: 140 RVA: 0x00006308 File Offset: 0x00004508
		public static string GetSecurity()
		{
			return HashEncode.HashEncoding(HashEncode.GetRandomValue());
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00006328 File Offset: 0x00004528
		public static string GetRandomValue()
		{
			Random random = new Random();
			return random.Next(1, int.MaxValue).ToString();
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00006358 File Offset: 0x00004558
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
