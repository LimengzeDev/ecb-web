using System;
using System.Security.Cryptography;
using System.Text;

namespace XueYun.Common.DEncrypt
{
	// Token: 0x0200001F RID: 31
	public class HashEncode
	{
		// Token: 0x060000A5 RID: 165 RVA: 0x00006D94 File Offset: 0x00004F94
		public static string GetSecurity()
		{
			return HashEncode.HashEncoding(HashEncode.GetRandomValue());
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00006DB4 File Offset: 0x00004FB4
		public static string GetRandomValue()
		{
			Random random = new Random();
			return random.Next(1, int.MaxValue).ToString();
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00006DE4 File Offset: 0x00004FE4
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
