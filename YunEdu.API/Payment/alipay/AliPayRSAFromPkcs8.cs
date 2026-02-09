using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace YunEdu.API.Payment.alipay
{
	// Token: 0x02000005 RID: 5
	public class AliPayRSAFromPkcs8
	{
		// Token: 0x0600002B RID: 43 RVA: 0x00002A24 File Offset: 0x00000C24
		public static string sign(string content, string privateKey, string input_charset)
		{
			return AliPayRSAFromPkcs8.RSASignCharSet(content, privateKey, input_charset);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002A40 File Offset: 0x00000C40
		public static string RSASignCharSet(string data, string privateKey, string charset)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = AliPayRSAFromPkcs8.LoadCertificateString(privateKey);
			byte[] bytes;
			if (string.IsNullOrEmpty(charset))
			{
				bytes = Encoding.UTF8.GetBytes(data);
			}
			else
			{
				bytes = Encoding.GetEncoding(charset).GetBytes(data);
			}
			byte[] inArray = rsacryptoServiceProvider.SignData(bytes, "SHA1");
			return Convert.ToBase64String(inArray);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002A9C File Offset: 0x00000C9C
		private static RSACryptoServiceProvider LoadCertificateString(string strKey)
		{
			byte[] privkey = Convert.FromBase64String(strKey);
			try
			{
				return AliPayRSAFromPkcs8.DecodeRSAPrivateKey(privkey);
			}
			catch (Exception ex)
			{
			}
			return null;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002ADC File Offset: 0x00000CDC
		private static RSACryptoServiceProvider LoadCertificateFile(string filename)
		{
			RSACryptoServiceProvider result;
			using (FileStream fileStream = File.OpenRead(filename))
			{
				byte[] array = new byte[fileStream.Length];
				byte[] privkey = null;
				fileStream.Read(array, 0, array.Length);
				if (array[0] != 48)
				{
					privkey = AliPayRSAFromPkcs8.GetPem("RSA PRIVATE KEY", array);
				}
				try
				{
					return AliPayRSAFromPkcs8.DecodeRSAPrivateKey(privkey);
				}
				catch (Exception ex)
				{
				}
				result = null;
			}
			return result;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002B74 File Offset: 0x00000D74
		private static byte[] GetPem(string type, byte[] data)
		{
			string @string = Encoding.UTF8.GetString(data);
			string text = string.Format("-----BEGIN {0}-----\\n", type);
			string value = string.Format("-----END {0}-----", type);
			int num = @string.IndexOf(text) + text.Length;
			int num2 = @string.IndexOf(value, num);
			string s = @string.Substring(num, num2 - num);
			return Convert.FromBase64String(s);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002BDC File Offset: 0x00000DDC
		public static bool verify(string content, string signedString, string publicKey, string input_charset)
		{
			Encoding encoding = Encoding.GetEncoding(input_charset);
			byte[] bytes = encoding.GetBytes(content);
			byte[] signature = Convert.FromBase64String(signedString);
			RSAParameters parameters = AliPayRSAFromPkcs8.ConvertFromPublicKey(publicKey);
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.ImportParameters(parameters);
			SHA1 halg = new SHA1CryptoServiceProvider();
			return rsacryptoServiceProvider.VerifyData(bytes, halg, signature);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002C38 File Offset: 0x00000E38
		public static string decryptData(string resData, string privateKey, string input_charset)
		{
			byte[] array = Convert.FromBase64String(resData);
			List<byte> list = new List<byte>();
			for (int i = 0; i < array.Length / 128; i++)
			{
				byte[] array2 = new byte[128];
				for (int j = 0; j < 128; j++)
				{
					array2[j] = array[j + 128 * i];
				}
				list.AddRange(AliPayRSAFromPkcs8.decrypt(array2, privateKey, input_charset));
			}
			byte[] array3 = list.ToArray();
			char[] array4 = new char[Encoding.GetEncoding(input_charset).GetCharCount(array3, 0, array3.Length)];
			Encoding.GetEncoding(input_charset).GetChars(array3, 0, array3.Length, array4, 0);
			return new string(array4);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002CFC File Offset: 0x00000EFC
		private static byte[] decrypt(byte[] data, string privateKey, string input_charset)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = AliPayRSAFromPkcs8.DecodePemPrivateKey(privateKey);
			SHA1 sha = new SHA1CryptoServiceProvider();
			return rsacryptoServiceProvider.Decrypt(data, false);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002D24 File Offset: 0x00000F24
		private static RSACryptoServiceProvider DecodePemPrivateKey(string pemstr)
		{
			byte[] array = Convert.FromBase64String(pemstr);
			RSACryptoServiceProvider result;
			if (array != null)
			{
				RSACryptoServiceProvider rsacryptoServiceProvider = AliPayRSAFromPkcs8.DecodePrivateKeyInfo(array);
				result = rsacryptoServiceProvider;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002D68 File Offset: 0x00000F68
		private static RSACryptoServiceProvider DecodePrivateKeyInfo(byte[] pkcs8)
		{
			byte[] b = new byte[]
			{
				48,
				13,
				6,
				9,
				42,
				134,
				72,
				134,
				247,
				13,
				1,
				1,
				1,
				5,
				0
			};
			byte[] a = new byte[15];
			MemoryStream memoryStream = new MemoryStream(pkcs8);
			int num = (int)memoryStream.Length;
			BinaryReader binaryReader = new BinaryReader(memoryStream);
			RSACryptoServiceProvider result;
			try
			{
				ushort num2 = binaryReader.ReadUInt16();
				if (num2 == 33072)
				{
					binaryReader.ReadByte();
				}
				else
				{
					if (num2 != 33328)
					{
						return null;
					}
					binaryReader.ReadInt16();
				}
				byte b2 = binaryReader.ReadByte();
				if (b2 != 2)
				{
					result = null;
				}
				else
				{
					num2 = binaryReader.ReadUInt16();
					if (num2 != 1)
					{
						result = null;
					}
					else
					{
						a = binaryReader.ReadBytes(15);
						if (!AliPayRSAFromPkcs8.CompareBytearrays(a, b))
						{
							result = null;
						}
						else
						{
							b2 = binaryReader.ReadByte();
							if (b2 != 4)
							{
								result = null;
							}
							else
							{
								b2 = binaryReader.ReadByte();
								if (b2 == 129)
								{
									binaryReader.ReadByte();
								}
								else if (b2 == 130)
								{
									binaryReader.ReadUInt16();
								}
								byte[] privkey = binaryReader.ReadBytes((int)((long)num - memoryStream.Position));
								RSACryptoServiceProvider rsacryptoServiceProvider = AliPayRSAFromPkcs8.DecodeRSAPrivateKey(privkey);
								result = rsacryptoServiceProvider;
							}
						}
					}
				}
			}
			catch (Exception)
			{
				result = null;
			}
			finally
			{
				binaryReader.Close();
			}
			return result;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002F14 File Offset: 0x00001114
		private static bool CompareBytearrays(byte[] a, byte[] b)
		{
			bool result;
			if (a.Length != b.Length)
			{
				result = false;
			}
			else
			{
				int num = 0;
				foreach (byte b2 in a)
				{
					if (b2 != b[num])
					{
						return false;
					}
					num++;
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002F70 File Offset: 0x00001170
		private static RSACryptoServiceProvider DecodeRSAPrivateKey(byte[] privkey)
		{
			MemoryStream input = new MemoryStream(privkey);
			BinaryReader binaryReader = new BinaryReader(input);
			RSACryptoServiceProvider result;
			try
			{
				ushort num = binaryReader.ReadUInt16();
				if (num == 33072)
				{
					binaryReader.ReadByte();
				}
				else
				{
					if (num != 33328)
					{
						return null;
					}
					binaryReader.ReadInt16();
				}
				num = binaryReader.ReadUInt16();
				if (num != 258)
				{
					result = null;
				}
				else
				{
					byte b = binaryReader.ReadByte();
					if (b != 0)
					{
						result = null;
					}
					else
					{
						int integerSize = AliPayRSAFromPkcs8.GetIntegerSize(binaryReader);
						byte[] modulus = binaryReader.ReadBytes(integerSize);
						integerSize = AliPayRSAFromPkcs8.GetIntegerSize(binaryReader);
						byte[] exponent = binaryReader.ReadBytes(integerSize);
						integerSize = AliPayRSAFromPkcs8.GetIntegerSize(binaryReader);
						byte[] d = binaryReader.ReadBytes(integerSize);
						integerSize = AliPayRSAFromPkcs8.GetIntegerSize(binaryReader);
						byte[] p = binaryReader.ReadBytes(integerSize);
						integerSize = AliPayRSAFromPkcs8.GetIntegerSize(binaryReader);
						byte[] q = binaryReader.ReadBytes(integerSize);
						integerSize = AliPayRSAFromPkcs8.GetIntegerSize(binaryReader);
						byte[] dp = binaryReader.ReadBytes(integerSize);
						integerSize = AliPayRSAFromPkcs8.GetIntegerSize(binaryReader);
						byte[] dq = binaryReader.ReadBytes(integerSize);
						integerSize = AliPayRSAFromPkcs8.GetIntegerSize(binaryReader);
						byte[] inverseQ = binaryReader.ReadBytes(integerSize);
						RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
						rsacryptoServiceProvider.ImportParameters(new RSAParameters
						{
							Modulus = modulus,
							Exponent = exponent,
							D = d,
							P = p,
							Q = q,
							DP = dp,
							DQ = dq,
							InverseQ = inverseQ
						});
						result = rsacryptoServiceProvider;
					}
				}
			}
			catch (Exception)
			{
				result = null;
			}
			finally
			{
				binaryReader.Close();
			}
			return result;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00003168 File Offset: 0x00001368
		private static int GetIntegerSize(BinaryReader binr)
		{
			byte b = binr.ReadByte();
			int result;
			if (b != 2)
			{
				result = 0;
			}
			else
			{
				b = binr.ReadByte();
				int num;
				if (b == 129)
				{
					num = (int)binr.ReadByte();
				}
				else if (b == 130)
				{
					byte b2 = binr.ReadByte();
					byte b3 = binr.ReadByte();
					byte[] array = new byte[4];
					array[0] = b3;
					array[1] = b2;
					byte[] value = array;
					num = BitConverter.ToInt32(value, 0);
				}
				else
				{
					num = (int)b;
				}
				while (binr.ReadByte() == 0)
				{
					num--;
				}
				binr.BaseStream.Seek(-1L, SeekOrigin.Current);
				result = num;
			}
			return result;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x0000322C File Offset: 0x0000142C
		private static RSAParameters ConvertFromPublicKey(string pemFileConent)
		{
			byte[] array = Convert.FromBase64String(pemFileConent);
			if (array.Length < 162)
			{
				throw new ArgumentException("pem file content is incorrect.");
			}
			byte[] array2 = new byte[128];
			byte[] array3 = new byte[3];
			Array.Copy(array, 29, array2, 0, 128);
			Array.Copy(array, 159, array3, 0, 3);
			return new RSAParameters
			{
				Modulus = array2,
				Exponent = array3
			};
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000032B0 File Offset: 0x000014B0
		private static RSAParameters ConvertFromPrivateKey(string pemFileConent)
		{
			byte[] array = Convert.FromBase64String(pemFileConent);
			if (array.Length < 609)
			{
				throw new ArgumentException("pem file content is incorrect.");
			}
			int num = 11;
			byte[] array2 = new byte[128];
			Array.Copy(array, num, array2, 0, 128);
			num += 128;
			num += 2;
			byte[] array3 = new byte[3];
			Array.Copy(array, num, array3, 0, 3);
			num += 3;
			num += 4;
			byte[] array4 = new byte[128];
			Array.Copy(array, num, array4, 0, 128);
			num += 128;
			num += ((array[num + 1] == 64) ? 2 : 3);
			byte[] array5 = new byte[64];
			Array.Copy(array, num, array5, 0, 64);
			num += 64;
			num += ((array[num + 1] == 64) ? 2 : 3);
			byte[] array6 = new byte[64];
			Array.Copy(array, num, array6, 0, 64);
			num += 64;
			num += ((array[num + 1] == 64) ? 2 : 3);
			byte[] array7 = new byte[64];
			Array.Copy(array, num, array7, 0, 64);
			num += 64;
			num += ((array[num + 1] == 64) ? 2 : 3);
			byte[] array8 = new byte[64];
			Array.Copy(array, num, array8, 0, 64);
			num += 64;
			num += ((array[num + 1] == 64) ? 2 : 3);
			byte[] array9 = new byte[64];
			Array.Copy(array, num, array9, 0, 64);
			return new RSAParameters
			{
				Modulus = array2,
				Exponent = array3,
				D = array4,
				P = array5,
				Q = array6,
				DP = array7,
				DQ = array8,
				InverseQ = array9
			};
		}
	}
}
