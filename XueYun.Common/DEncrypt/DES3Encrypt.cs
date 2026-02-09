using System;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace XueYun.Common.DEncrypt
{
	// Token: 0x0200001D RID: 29
	public class DES3Encrypt
	{
		// Token: 0x06000096 RID: 150 RVA: 0x00006718 File Offset: 0x00004918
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

		// Token: 0x06000097 RID: 151 RVA: 0x0000679C File Offset: 0x0000499C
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

		// Token: 0x06000098 RID: 152 RVA: 0x0000680C File Offset: 0x00004A0C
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

		// Token: 0x06000099 RID: 153 RVA: 0x00006890 File Offset: 0x00004A90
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

		// Token: 0x0600009A RID: 154 RVA: 0x00006900 File Offset: 0x00004B00
		public static string byteToHexStr(byte[] bytes)
		{
			string text = "";
			if (bytes != null)
			{
				for (int i = 0; i < bytes.Length; i++)
				{
					text += bytes[i].ToString("X2");
				}
			}
			return text;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00006950 File Offset: 0x00004B50
		public static byte[] strToToHexByte(string hexString)
		{
			hexString = hexString.Replace(" ", "");
			if (hexString.Length % 2 != 0)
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

		// Token: 0x0600009C RID: 156 RVA: 0x000069C8 File Offset: 0x00004BC8
		public static string ToHex(string s, string charset, bool fenge)
		{
			if (s.Length % 2 != 0)
			{
				s += " ";
			}
			Encoding encoding = Encoding.GetEncoding(charset);
			byte[] bytes = encoding.GetBytes(s);
			string text = "";
			for (int i = 0; i < bytes.Length; i++)
			{
				text += string.Format("{0:X}", bytes[i]);
				if (fenge && i != bytes.Length - 1)
				{
					text += string.Format("{0}", ",");
				}
			}
			return text.ToLower();
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00006A74 File Offset: 0x00004C74
		public static string UnHex(string hex, string charset)
		{
			if (hex == null)
			{
				throw new ArgumentNullException("hex");
			}
			hex = hex.Replace(",", "");
			hex = hex.Replace("\n", "");
			hex = hex.Replace("\\", "");
			hex = hex.Replace(" ", "");
			if (hex.Length % 2 != 0)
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
