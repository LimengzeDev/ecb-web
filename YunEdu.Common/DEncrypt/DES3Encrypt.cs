using System;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace YunEdu.Common.DEncrypt
{
	// Token: 0x0200004C RID: 76
	public class DES3Encrypt
	{
		// Token: 0x060002AE RID: 686 RVA: 0x0001AA24 File Offset: 0x00019A24
		public static byte[] Des3EncodeCBC(byte[] key, byte[] iv, byte[] data)
		{
			byte[] result;
			try
			{
				MemoryStream memoryStream = new MemoryStream();
				CryptoStream cryptoStream = new CryptoStream(memoryStream, new TripleDESCryptoServiceProvider
				{
					Mode = CipherMode.CBC,
					Padding = PaddingMode.PKCS7
				}.CreateEncryptor(key, iv), CryptoStreamMode.Write);
				cryptoStream.Write(data, 0, data.Length);
				cryptoStream.FlushFinalBlock();
				byte[] array = memoryStream.ToArray();
				cryptoStream.Close();
				memoryStream.Close();
				result = array;
			}
			catch (CryptographicException ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0001AAA4 File Offset: 0x00019AA4
		public static byte[] Des3DecodeCBC(byte[] key, byte[] iv, byte[] data)
		{
			byte[] result;
			try
			{
				MemoryStream stream = new MemoryStream(data);
				CryptoStream cryptoStream = new CryptoStream(stream, new TripleDESCryptoServiceProvider
				{
					Mode = CipherMode.CBC,
					Padding = PaddingMode.PKCS7
				}.CreateDecryptor(key, iv), CryptoStreamMode.Read);
				byte[] array = new byte[data.Length];
				cryptoStream.Read(array, 0, array.Length);
				result = array;
			}
			catch (CryptographicException ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0001AB14 File Offset: 0x00019B14
		public static byte[] Des3EncodeECB(byte[] key, byte[] iv, byte[] data)
		{
			byte[] result;
			try
			{
				MemoryStream memoryStream = new MemoryStream();
				CryptoStream cryptoStream = new CryptoStream(memoryStream, new TripleDESCryptoServiceProvider
				{
					Mode = CipherMode.ECB,
					Padding = PaddingMode.PKCS7
				}.CreateEncryptor(key, iv), CryptoStreamMode.Write);
				cryptoStream.Write(data, 0, data.Length);
				cryptoStream.FlushFinalBlock();
				byte[] array = memoryStream.ToArray();
				cryptoStream.Close();
				memoryStream.Close();
				result = array;
			}
			catch (CryptographicException ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0001AB94 File Offset: 0x00019B94
		public static byte[] Des3DecodeECB(byte[] key, byte[] iv, byte[] data)
		{
			byte[] result;
			try
			{
				MemoryStream stream = new MemoryStream(data);
				CryptoStream cryptoStream = new CryptoStream(stream, new TripleDESCryptoServiceProvider
				{
					Mode = CipherMode.ECB,
					Padding = PaddingMode.PKCS7
				}.CreateDecryptor(key, iv), CryptoStreamMode.Read);
				byte[] array = new byte[data.Length];
				cryptoStream.Read(array, 0, array.Length);
				result = array;
			}
			catch (CryptographicException ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0001AC04 File Offset: 0x00019C04
		public static string byteToHexStr(byte[] bytes)
		{
			string text = "";
			bool flag = bytes != null;
			if (flag)
			{
				for (int i = 0; i < bytes.Length; i++)
				{
					text += bytes[i].ToString("X2");
				}
			}
			return text;
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0001AC58 File Offset: 0x00019C58
		public static byte[] strToToHexByte(string hexString)
		{
			hexString = hexString.Replace(" ", "");
			bool flag = hexString.Length % 2 != 0;
			if (flag)
			{
				hexString += " ";
			}
			byte[] array = new byte[hexString.Length / 2];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Convert.ToByte(hexString.Substring(i * 2, 2), 16);
			}
			return array;
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0001ACD0 File Offset: 0x00019CD0
		public static string ToHex(string s, string charset, bool fenge)
		{
			bool flag = s.Length % 2 != 0;
			if (flag)
			{
				s += " ";
			}
			Encoding encoding = Encoding.GetEncoding(charset);
			byte[] bytes = encoding.GetBytes(s);
			string text = "";
			for (int i = 0; i < bytes.Length; i++)
			{
				text += string.Format("{0:X}", bytes[i]);
				bool flag2 = fenge && i != bytes.Length - 1;
				if (flag2)
				{
					text += string.Format("{0}", ",");
				}
			}
			return text.ToLower();
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0001AD84 File Offset: 0x00019D84
		public static string UnHex(string hex, string charset)
		{
			bool flag = hex == null;
			if (flag)
			{
				throw new ArgumentNullException("hex");
			}
			hex = hex.Replace(",", "");
			hex = hex.Replace("\n", "");
			hex = hex.Replace("\\", "");
			hex = hex.Replace(" ", "");
			bool flag2 = hex.Length % 2 != 0;
			if (flag2)
			{
				hex += "20";
			}
			byte[] array = new byte[hex.Length / 2];
			for (int i = 0; i < array.Length; i++)
			{
				try
				{
					array[i] = byte.Parse(hex.Substring(i * 2, 2), NumberStyles.HexNumber);
				}
				catch
				{
					throw new ArgumentException("hex is not a valid hex number!", "hex");
				}
			}
			Encoding encoding = Encoding.GetEncoding(charset);
			return encoding.GetString(array);
		}
	}
}
