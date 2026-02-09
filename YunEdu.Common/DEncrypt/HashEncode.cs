using System;
using System.Security.Cryptography;
using System.Text;

namespace YunEdu.Common.DEncrypt
{
	// Token: 0x02000050 RID: 80
	public class HashEncode
	{
		// Token: 0x060002CB RID: 715 RVA: 0x0001B290 File Offset: 0x0001A290
		public static string GetSecurity()
		{
			return HashEncode.HashEncoding(HashEncode.GetRandomValue());
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0001B2B0 File Offset: 0x0001A2B0
		public static string GetRandomValue()
		{
			Random random = new Random();
			return random.Next(1, int.MaxValue).ToString();
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0001B2E0 File Offset: 0x0001A2E0
		public static string HashEncoding(string Security)
		{
			UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
			byte[] bytes = unicodeEncoding.GetBytes(Security);
			SHA512Managed sha512Managed = new SHA512Managed();
			byte[] array = sha512Managed.ComputeHash(bytes);
			Security = "";
			foreach (byte b in array)
			{
				string str = Security;
				int num = (int)b;
				Security = str + num.ToString() + "O";
			}
			return Security;
		}
	}
}
