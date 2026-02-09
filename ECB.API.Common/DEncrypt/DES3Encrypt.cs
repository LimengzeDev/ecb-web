using System;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace ECB.API.Common.DEncrypt
{
	// Token: 0x02000026 RID: 38
	public class DES3Encrypt
	{
		// Token: 0x060001A7 RID: 423 RVA: 0x0000DCA8 File Offset: 0x0000BEA8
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

		// Token: 0x060001A8 RID: 424 RVA: 0x0000DD28 File Offset: 0x0000BF28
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

		// Token: 0x060001A9 RID: 425 RVA: 0x0000DD98 File Offset: 0x0000BF98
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

		// Token: 0x060001AA RID: 426 RVA: 0x0000DE18 File Offset: 0x0000C018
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

		// Token: 0x060001AB RID: 427 RVA: 0x0000DE88 File Offset: 0x0000C088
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

		// Token: 0x060001AC RID: 428 RVA: 0x0000DEDC File Offset: 0x0000C0DC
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

		// Token: 0x060001AD RID: 429 RVA: 0x0000DF54 File Offset: 0x0000C154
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

		// Token: 0x060001AE RID: 430 RVA: 0x0000E008 File Offset: 0x0000C208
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
