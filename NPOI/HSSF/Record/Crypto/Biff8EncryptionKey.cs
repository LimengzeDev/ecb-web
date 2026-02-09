using System;
using System.IO;
using System.Security.Cryptography;
using NPOI.Util;

namespace NPOI.HSSF.Record.Crypto
{
	// Token: 0x02000242 RID: 578
	public class Biff8EncryptionKey
	{
		// Token: 0x060014C7 RID: 5319 RVA: 0x0004C06B File Offset: 0x0004A26B
		public static Biff8EncryptionKey Create(byte[] docId)
		{
			return new Biff8EncryptionKey(Biff8EncryptionKey.CreateKeyDigest("VelvetSweatshop", docId));
		}

		// Token: 0x060014C8 RID: 5320 RVA: 0x0004C07D File Offset: 0x0004A27D
		public static Biff8EncryptionKey Create(string password, byte[] docIdData)
		{
			return new Biff8EncryptionKey(Biff8EncryptionKey.CreateKeyDigest(password, docIdData));
		}

		// Token: 0x060014C9 RID: 5321 RVA: 0x0004C08B File Offset: 0x0004A28B
		internal Biff8EncryptionKey(byte[] keyDigest)
		{
			if (keyDigest.Length != 5)
			{
				throw new ArgumentException("Expected 5 byte key digest, but got " + HexDump.ToHex(keyDigest));
			}
			this._keyDigest = keyDigest;
		}

		// Token: 0x060014CA RID: 5322 RVA: 0x0004C0B8 File Offset: 0x0004A2B8
		internal static byte[] CreateKeyDigest(string password, byte[] docIdData)
		{
			Biff8EncryptionKey.Check16Bytes(docIdData, "docId");
			int num = Math.Min(password.Length, 16);
			byte[] array = new byte[num * 2];
			for (int i = 0; i < num; i++)
			{
				char c = password[i];
				array[i * 2] = (byte)(c & 'ÿ');
				array[i * 2 + 1] = (byte)((int)c << 8 & 'ÿ');
			}
			byte[] result;
			using (MD5 md = new MD5CryptoServiceProvider())
			{
				byte[] sourceArray = md.ComputeHash(array);
				md.Initialize();
				byte[] array2 = new byte[80 + docIdData.Length * 16];
				int num2 = 0;
				for (int j = 0; j < 16; j++)
				{
					Array.Copy(sourceArray, 0, array2, num2, 5);
					num2 += 5;
					Array.Copy(docIdData, 0, array2, num2, docIdData.Length);
					num2 += docIdData.Length;
				}
				byte[] sourceArray2 = md.ComputeHash(array2);
				byte[] array3 = new byte[5];
				Array.Copy(sourceArray2, 0, array3, 0, 5);
				md.Clear();
				result = array3;
			}
			return result;
		}

		// Token: 0x060014CB RID: 5323 RVA: 0x0004C1C8 File Offset: 0x0004A3C8
		public bool Validate(byte[] saltData, byte[] saltHash)
		{
			Biff8EncryptionKey.Check16Bytes(saltData, "saltData");
			Biff8EncryptionKey.Check16Bytes(saltHash, "saltHash");
			RC4 rc = this.CreateRC4(0);
			byte[] array = new byte[saltData.Length];
			Array.Copy(saltData, array, saltData.Length);
			rc.Encrypt(array);
			byte[] array2 = new byte[saltHash.Length];
			Array.Copy(saltHash, array2, saltHash.Length);
			rc.Encrypt(array2);
			bool result;
			using (MD5 md = new MD5CryptoServiceProvider())
			{
				byte[] b = md.ComputeHash(array);
				result = Arrays.Equals(array2, b);
			}
			return result;
		}

		// Token: 0x060014CC RID: 5324 RVA: 0x0004C260 File Offset: 0x0004A460
		private static byte[] xor(byte[] a, byte[] b)
		{
			byte[] array = new byte[a.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (a[i] ^ b[i]);
			}
			return array;
		}

		// Token: 0x060014CD RID: 5325 RVA: 0x0004C290 File Offset: 0x0004A490
		private static void Check16Bytes(byte[] data, string argName)
		{
			if (data.Length != 16)
			{
				throw new ArgumentException("Expected 16 byte " + argName + ", but got " + HexDump.ToHex(data));
			}
		}

		// Token: 0x060014CE RID: 5326 RVA: 0x0004C2B8 File Offset: 0x0004A4B8
		internal RC4 CreateRC4(int keyBlockNo)
		{
			RC4 result;
			using (MD5 md = new MD5CryptoServiceProvider())
			{
				using (MemoryStream memoryStream = new MemoryStream(4))
				{
					new LittleEndianOutputStream(memoryStream).WriteInt(keyBlockNo);
					byte[] array = memoryStream.ToArray();
					byte[] array2 = new byte[array.Length + this._keyDigest.Length];
					Array.Copy(this._keyDigest, 0, array2, 0, this._keyDigest.Length);
					Array.Copy(array, 0, array2, this._keyDigest.Length, array.Length);
					byte[] key = md.ComputeHash(array2);
					result = new RC4(key);
				}
			}
			return result;
		}

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x060014CF RID: 5327 RVA: 0x0004C368 File Offset: 0x0004A568
		// (set) Token: 0x060014D0 RID: 5328 RVA: 0x0004C36F File Offset: 0x0004A56F
		public static string CurrentUserPassword
		{
			get
			{
				return Biff8EncryptionKey._userPasswordTLS;
			}
			set
			{
				Biff8EncryptionKey._userPasswordTLS = value;
			}
		}

		// Token: 0x04000BA5 RID: 2981
		private const int KEY_DIGEST_LENGTH = 5;

		// Token: 0x04000BA6 RID: 2982
		private const int PASSWORD_HASH_NUMBER_OF_BYTES_USED = 5;

		// Token: 0x04000BA7 RID: 2983
		private byte[] _keyDigest;

		// Token: 0x04000BA8 RID: 2984
		[ThreadStatic]
		private static string _userPasswordTLS;
	}
}
