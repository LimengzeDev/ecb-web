using System;
using System.Security.Cryptography;
using System.Text;

namespace YunEdu.Common.DEncrypt
{
	// Token: 0x0200004E RID: 78
	public class DEncrypt
	{
		// Token: 0x060002BB RID: 699 RVA: 0x0001AECC File Offset: 0x00019ECC
		public static string Encrypt(string original)
		{
			return DEncrypt.Encrypt(original, "taozhi63");
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0001AEEC File Offset: 0x00019EEC
		public static string Decrypt(string original)
		{
			return DEncrypt.Decrypt(original, "taozhi63", Encoding.Default);
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0001AF10 File Offset: 0x00019F10
		public static string Encrypt(string original, string key)
		{
			byte[] bytes = Encoding.Default.GetBytes(original);
			byte[] bytes2 = Encoding.Default.GetBytes(key);
			return Convert.ToBase64String(DEncrypt.Encrypt(bytes, bytes2));
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0001AF48 File Offset: 0x00019F48
		public static string Decrypt(string original, string key)
		{
			return DEncrypt.Decrypt(original, key, Encoding.Default);
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0001AF68 File Offset: 0x00019F68
		public static string Decrypt(string encrypted, string key, Encoding encoding)
		{
			byte[] encrypted2 = Convert.FromBase64String(encrypted);
			byte[] bytes = Encoding.Default.GetBytes(key);
			return encoding.GetString(DEncrypt.Decrypt(encrypted2, bytes));
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0001AF9C File Offset: 0x00019F9C
		public static byte[] Decrypt(byte[] encrypted)
		{
			byte[] bytes = Encoding.Default.GetBytes("taozhi63");
			return DEncrypt.Decrypt(encrypted, bytes);
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0001AFC8 File Offset: 0x00019FC8
		public static byte[] Encrypt(byte[] original)
		{
			byte[] bytes = Encoding.Default.GetBytes("taozhi63");
			return DEncrypt.Encrypt(original, bytes);
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0001AFF4 File Offset: 0x00019FF4
		public static byte[] MakeMD5(byte[] original)
		{
			MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider();
			return md5CryptoServiceProvider.ComputeHash(original);
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0001B018 File Offset: 0x0001A018
		public static byte[] Encrypt(byte[] original, byte[] key)
		{
			return new TripleDESCryptoServiceProvider
			{
				Key = DEncrypt.MakeMD5(key),
				Mode = CipherMode.ECB
			}.CreateEncryptor().TransformFinalBlock(original, 0, original.Length);
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0001B058 File Offset: 0x0001A058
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
