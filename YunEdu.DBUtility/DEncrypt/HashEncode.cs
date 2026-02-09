using System;
using System.Security.Cryptography;
using System.Text;

namespace YunEdu.DBUtility.DEncrypt
{
	// Token: 0x02000005 RID: 5
	public class HashEncode
	{
		// Token: 0x0600003D RID: 61 RVA: 0x00004260 File Offset: 0x00003260
		public static string GetSecurity()
		{
			return HashEncode.HashEncoding(HashEncode.GetRandomValue());
		}

		// Token: 0x0600003E RID: 62 RVA: 0x0000427C File Offset: 0x0000327C
		public static string GetRandomValue()
		{
			Random random = new Random();
			return random.Next(1, int.MaxValue).ToString();
		}

		// Token: 0x0600003F RID: 63 RVA: 0x000042A8 File Offset: 0x000032A8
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
