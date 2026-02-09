using System;
using System.Security.Cryptography;
using System.Text;

namespace YunEdu.DBUtility.DEncrypt
{
	// Token: 0x02000003 RID: 3
	public class DEncrypt
	{
		// Token: 0x0600002D RID: 45 RVA: 0x00003F38 File Offset: 0x00002F38
		public static string Encrypt(string original)
		{
			return DEncrypt.Encrypt(original, "taozhi63");
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00003F45 File Offset: 0x00002F45
		public static string Decrypt(string original)
		{
			return DEncrypt.Decrypt(original, "taozhi63", Encoding.Default);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00003F58 File Offset: 0x00002F58
		public static string Encrypt(string original, string key)
		{
			byte[] bytes = Encoding.Default.GetBytes(original);
			byte[] bytes2 = Encoding.Default.GetBytes(key);
			return Convert.ToBase64String(DEncrypt.Encrypt(bytes, bytes2));
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00003F89 File Offset: 0x00002F89
		public static string Decrypt(string original, string key)
		{
			return DEncrypt.Decrypt(original, key, Encoding.Default);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00003F98 File Offset: 0x00002F98
		public static string Decrypt(string encrypted, string key, Encoding encoding)
		{
			byte[] encrypted2 = Convert.FromBase64String(encrypted);
			byte[] bytes = Encoding.Default.GetBytes(key);
			return encoding.GetString(DEncrypt.Decrypt(encrypted2, bytes));
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00003FC8 File Offset: 0x00002FC8
		public static byte[] Decrypt(byte[] encrypted)
		{
			byte[] bytes = Encoding.Default.GetBytes("taozhi63");
			return DEncrypt.Decrypt(encrypted, bytes);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00003FEC File Offset: 0x00002FEC
		public static byte[] Encrypt(byte[] original)
		{
			byte[] bytes = Encoding.Default.GetBytes("taozhi63");
			return DEncrypt.Encrypt(original, bytes);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00004010 File Offset: 0x00003010
		public static byte[] MakeMD5(byte[] original)
		{
			MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider();
			return md5CryptoServiceProvider.ComputeHash(original);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00004030 File Offset: 0x00003030
		public static byte[] Encrypt(byte[] original, byte[] key)
		{
			return new TripleDESCryptoServiceProvider
			{
				Key = DEncrypt.MakeMD5(key),
				Mode = CipherMode.ECB
			}.CreateEncryptor().TransformFinalBlock(original, 0, original.Length);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00004068 File Offset: 0x00003068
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
