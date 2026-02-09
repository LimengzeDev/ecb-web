using System;
using System.Security.Cryptography;
using System.Text;

namespace OA.Common.DEncrypt
{
	// Token: 0x0200001D RID: 29
	public class DEncrypt
	{
		// Token: 0x06000083 RID: 131 RVA: 0x0000476B File Offset: 0x0000296B
		public static string Encrypt(string original)
		{
			return DEncrypt.Encrypt(original, "JXMOOC520");
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00004778 File Offset: 0x00002978
		public static string Decrypt(string original)
		{
			return DEncrypt.Decrypt(original, "JXMOOC520", Encoding.Default);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x0000478C File Offset: 0x0000298C
		public static string Encrypt(string original, string key)
		{
			byte[] bytes = Encoding.Default.GetBytes(original);
			byte[] bytes2 = Encoding.Default.GetBytes(key);
			return Convert.ToBase64String(DEncrypt.Encrypt(bytes, bytes2));
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000047BD File Offset: 0x000029BD
		public static string Decrypt(string original, string key)
		{
			return DEncrypt.Decrypt(original, key, Encoding.Default);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000047CC File Offset: 0x000029CC
		public static string Decrypt(string encrypted, string key, Encoding encoding)
		{
			byte[] encrypted2 = Convert.FromBase64String(encrypted);
			byte[] bytes = Encoding.Default.GetBytes(key);
			return encoding.GetString(DEncrypt.Decrypt(encrypted2, bytes));
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000047FC File Offset: 0x000029FC
		public static byte[] Decrypt(byte[] encrypted)
		{
			byte[] bytes = Encoding.Default.GetBytes("JXMOOC520");
			return DEncrypt.Decrypt(encrypted, bytes);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00004820 File Offset: 0x00002A20
		public static byte[] Encrypt(byte[] original)
		{
			byte[] bytes = Encoding.Default.GetBytes("JXMOOC520");
			return DEncrypt.Encrypt(original, bytes);
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00004844 File Offset: 0x00002A44
		public static byte[] MakeMD5(byte[] original)
		{
			MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider();
			return md5CryptoServiceProvider.ComputeHash(original);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00004864 File Offset: 0x00002A64
		public static byte[] Encrypt(byte[] original, byte[] key)
		{
			return new TripleDESCryptoServiceProvider
			{
				Key = DEncrypt.MakeMD5(key),
				Mode = CipherMode.ECB
			}.CreateEncryptor().TransformFinalBlock(original, 0, original.Length);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0000489C File Offset: 0x00002A9C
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
