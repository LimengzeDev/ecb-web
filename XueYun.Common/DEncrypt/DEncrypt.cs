using System;
using System.Security.Cryptography;
using System.Text;

namespace XueYun.Common.DEncrypt
{
	// Token: 0x0200001C RID: 28
	public class DEncrypt
	{
		// Token: 0x0600008C RID: 140 RVA: 0x0000654C File Offset: 0x0000474C
		public static string Encrypt(string original)
		{
			return DEncrypt.Encrypt(original, "taozhi63");
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000656C File Offset: 0x0000476C
		public static string Decrypt(string original)
		{
			return DEncrypt.Decrypt(original, "taozhi63", Encoding.Default);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00006590 File Offset: 0x00004790
		public static string Encrypt(string original, string key)
		{
			byte[] bytes = Encoding.Default.GetBytes(original);
			byte[] bytes2 = Encoding.Default.GetBytes(key);
			return Convert.ToBase64String(DEncrypt.Encrypt(bytes, bytes2));
		}

		// Token: 0x0600008F RID: 143 RVA: 0x000065C8 File Offset: 0x000047C8
		public static string Decrypt(string original, string key)
		{
			return DEncrypt.Decrypt(original, key, Encoding.Default);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x000065E8 File Offset: 0x000047E8
		public static string Decrypt(string encrypted, string key, Encoding encoding)
		{
			byte[] encrypted2 = Convert.FromBase64String(encrypted);
			byte[] bytes = Encoding.Default.GetBytes(key);
			return encoding.GetString(DEncrypt.Decrypt(encrypted2, bytes));
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000661C File Offset: 0x0000481C
		public static byte[] Decrypt(byte[] encrypted)
		{
			byte[] bytes = Encoding.Default.GetBytes("taozhi63");
			return DEncrypt.Decrypt(encrypted, bytes);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00006648 File Offset: 0x00004848
		public static byte[] Encrypt(byte[] original)
		{
			byte[] bytes = Encoding.Default.GetBytes("taozhi63");
			return DEncrypt.Encrypt(original, bytes);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00006674 File Offset: 0x00004874
		public static byte[] MakeMD5(byte[] original)
		{
			MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider();
			return md5CryptoServiceProvider.ComputeHash(original);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00006698 File Offset: 0x00004898
		public static byte[] Encrypt(byte[] original, byte[] key)
		{
			return new TripleDESCryptoServiceProvider
			{
				Key = DEncrypt.MakeMD5(key),
				Mode = CipherMode.ECB
			}.CreateEncryptor().TransformFinalBlock(original, 0, original.Length);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x000066D8 File Offset: 0x000048D8
		public static byte[] Decrypt(byte[] encrypted, byte[] key)
		{
			return new TripleDESCryptoServiceProvider
			{
				Key = DEncrypt.MakeMD5(key),
				Mode = CipherMode.ECB
			}.CreateDecryptor().TransformFinalBlock(encrypted, 0, encrypted.Length);
		}
	}
}
