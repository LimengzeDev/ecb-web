using System;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace YunEdu.Weixin.Tencent
{
	// Token: 0x02000050 RID: 80
	public class Cryptography
	{
		// Token: 0x060001CD RID: 461 RVA: 0x00006538 File Offset: 0x00004738
		public static uint HostToNetworkOrder(uint inval)
		{
			uint num = 0U;
			for (int i = 0; i < 4; i++)
			{
				num = (num << 8) + (inval >> i * 8 & 255U);
			}
			return num;
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00006568 File Offset: 0x00004768
		public static int HostToNetworkOrder(int inval)
		{
			int num = 0;
			for (int i = 0; i < 4; i++)
			{
				num = (num << 8) + (inval >> i * 8 & 255);
			}
			return num;
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00006598 File Offset: 0x00004798
		public static string AES_decrypt(string Input, string EncodingAESKey, ref string corpid)
		{
			byte[] array = Convert.FromBase64String(EncodingAESKey + "=");
			byte[] array2 = new byte[16];
			Array.Copy(array, array2, 16);
			byte[] array3 = Cryptography.AES_decrypt(Input, array2, array);
			int num = BitConverter.ToInt32(array3, 16);
			num = IPAddress.NetworkToHostOrder(num);
			byte[] array4 = new byte[num];
			byte[] array5 = new byte[array3.Length - 20 - num];
			Array.Copy(array3, 20, array4, 0, num);
			Array.Copy(array3, 20 + num, array5, 0, array3.Length - 20 - num);
			string @string = Encoding.UTF8.GetString(array4);
			corpid = Encoding.UTF8.GetString(array5);
			return @string;
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00006638 File Offset: 0x00004838
		public static string AES_encrypt(string Input, string EncodingAESKey, string corpid)
		{
			byte[] array = Convert.FromBase64String(EncodingAESKey + "=");
			byte[] array2 = new byte[16];
			Array.Copy(array, array2, 16);
			string s = Cryptography.CreateRandCode(16);
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			byte[] bytes2 = Encoding.UTF8.GetBytes(corpid);
			byte[] bytes3 = Encoding.UTF8.GetBytes(Input);
			byte[] bytes4 = BitConverter.GetBytes(Cryptography.HostToNetworkOrder(bytes3.Length));
			byte[] array3 = new byte[bytes.Length + bytes4.Length + bytes2.Length + bytes3.Length];
			Array.Copy(bytes, array3, bytes.Length);
			Array.Copy(bytes4, 0, array3, bytes.Length, bytes4.Length);
			Array.Copy(bytes3, 0, array3, bytes.Length + bytes4.Length, bytes3.Length);
			Array.Copy(bytes2, 0, array3, bytes.Length + bytes4.Length + bytes3.Length, bytes2.Length);
			return Cryptography.AES_encrypt(array3, array2, array);
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00006714 File Offset: 0x00004914
		private static string CreateRandCode(int codeLen)
		{
			string text = "2,3,4,5,6,7,a,c,d,e,f,h,i,j,k,m,n,p,r,s,t,A,C,D,E,F,G,H,J,K,M,N,P,Q,R,S,U,V,W,X,Y,Z";
			if (codeLen == 0)
			{
				codeLen = 16;
			}
			string[] array = text.Split(new char[]
			{
				','
			});
			string text2 = "";
			Random random = new Random((int)DateTime.Now.Ticks);
			for (int i = 0; i < codeLen; i++)
			{
				int num = random.Next(0, array.Length - 1);
				text2 += array[num];
			}
			return text2;
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000678C File Offset: 0x0000498C
		private static string AES_encrypt(string Input, byte[] Iv, byte[] Key)
		{
			RijndaelManaged rijndaelManaged = new RijndaelManaged();
			rijndaelManaged.KeySize = 256;
			rijndaelManaged.BlockSize = 128;
			rijndaelManaged.Padding = PaddingMode.PKCS7;
			rijndaelManaged.Mode = CipherMode.CBC;
			rijndaelManaged.Key = Key;
			rijndaelManaged.IV = Iv;
			ICryptoTransform transform = rijndaelManaged.CreateEncryptor(rijndaelManaged.Key, rijndaelManaged.IV);
			byte[] inArray = null;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write))
				{
					byte[] bytes = Encoding.UTF8.GetBytes(Input);
					cryptoStream.Write(bytes, 0, bytes.Length);
				}
				inArray = memoryStream.ToArray();
			}
			return Convert.ToBase64String(inArray);
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00006858 File Offset: 0x00004A58
		private static string AES_encrypt(byte[] Input, byte[] Iv, byte[] Key)
		{
			RijndaelManaged rijndaelManaged = new RijndaelManaged();
			rijndaelManaged.KeySize = 256;
			rijndaelManaged.BlockSize = 128;
			rijndaelManaged.Padding = PaddingMode.None;
			rijndaelManaged.Mode = CipherMode.CBC;
			rijndaelManaged.Key = Key;
			rijndaelManaged.IV = Iv;
			ICryptoTransform transform = rijndaelManaged.CreateEncryptor(rijndaelManaged.Key, rijndaelManaged.IV);
			byte[] inArray = null;
			byte[] array = new byte[Input.Length + 32 - Input.Length % 32];
			Array.Copy(Input, array, Input.Length);
			byte[] array2 = Cryptography.KCS7Encoder(Input.Length);
			Array.Copy(array2, 0, array, Input.Length, array2.Length);
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write))
				{
					cryptoStream.Write(array, 0, array.Length);
				}
				inArray = memoryStream.ToArray();
			}
			return Convert.ToBase64String(inArray);
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00006954 File Offset: 0x00004B54
		private static byte[] KCS7Encoder(int text_length)
		{
			int num = 32;
			int num2 = num - text_length % num;
			if (num2 == 0)
			{
				num2 = num;
			}
			char c = Cryptography.chr(num2);
			string text = "";
			for (int i = 0; i < num2; i++)
			{
				text += c;
			}
			return Encoding.UTF8.GetBytes(text);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x000069A4 File Offset: 0x00004BA4
		private static char chr(int a)
		{
			return (char)((byte)(a & 255));
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x000069BC File Offset: 0x00004BBC
		private static byte[] AES_decrypt(string Input, byte[] Iv, byte[] Key)
		{
			RijndaelManaged rijndaelManaged = new RijndaelManaged();
			rijndaelManaged.KeySize = 256;
			rijndaelManaged.BlockSize = 128;
			rijndaelManaged.Mode = CipherMode.CBC;
			rijndaelManaged.Padding = PaddingMode.None;
			rijndaelManaged.Key = Key;
			rijndaelManaged.IV = Iv;
			ICryptoTransform transform = rijndaelManaged.CreateDecryptor(rijndaelManaged.Key, rijndaelManaged.IV);
			byte[] result = null;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write))
				{
					byte[] array = Convert.FromBase64String(Input);
					byte[] destinationArray = new byte[array.Length + 32 - array.Length % 32];
					Array.Copy(array, destinationArray, array.Length);
					cryptoStream.Write(array, 0, array.Length);
				}
				result = Cryptography.decode2(memoryStream.ToArray());
			}
			return result;
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00006AA4 File Offset: 0x00004CA4
		private static byte[] decode2(byte[] decrypted)
		{
			int num = (int)decrypted[decrypted.Length - 1];
			if (num < 1 || num > 32)
			{
				num = 0;
			}
			byte[] array = new byte[decrypted.Length - num];
			Array.Copy(decrypted, 0, array, 0, decrypted.Length - num);
			return array;
		}
	}
}
