using System;
using System.IO;
using System.Security.Cryptography;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Crypto
{
	// Token: 0x020002A7 RID: 679
	public class Biff8EncryptionKey
	{
		// Token: 0x06001849 RID: 6217 RVA: 0x00044149 File Offset: 0x00042349
		public static Biff8EncryptionKey Create(byte[] docId)
		{
			return new Biff8EncryptionKey(Biff8EncryptionKey.CreateKeyDigest("VelvetSweatshop", docId));
		}

		// Token: 0x0600184A RID: 6218 RVA: 0x0004415B File Offset: 0x0004235B
		public static Biff8EncryptionKey Create(string password, byte[] docIdData)
		{
			return new Biff8EncryptionKey(Biff8EncryptionKey.CreateKeyDigest(password, docIdData));
		}

		// Token: 0x0600184B RID: 6219 RVA: 0x00044169 File Offset: 0x00042369
		private Biff8EncryptionKey(byte[] keyDigest)
		{
			if (keyDigest.Length != Biff8EncryptionKey.KEY_DIGEST_LENGTH)
			{
				throw new ArgumentException("Expected 5 byte key digest, but got " + HexDump.ToHex(keyDigest));
			}
			this._keyDigest = keyDigest;
		}

		// Token: 0x0600184C RID: 6220 RVA: 0x00044198 File Offset: 0x00042398
		private static byte[] CreateKeyDigest(string password, byte[] docIdData)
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
			MD5 md = new MD5CryptoServiceProvider();
			byte[] array2 = md.ComputeHash(array);
			md.Clear();
			md.Initialize();
			byte[] array3 = new byte[array2.Length * 16 + docIdData.Length * 16];
			int num2 = 0;
			for (int j = 0; j < 16; j++)
			{
				Array.Copy(array2, 0, array3, num2, Biff8EncryptionKey.PASSWORD_HASH_NUMBER_OF_BYTES_USED);
				num2 += array2.Length;
				Array.Copy(docIdData, 0, array3, num2, docIdData.Length);
				num2 += docIdData.Length;
			}
			byte[] sourceArray = md.ComputeHash(array3);
			byte[] array4 = new byte[Biff8EncryptionKey.KEY_DIGEST_LENGTH];
			Array.Copy(sourceArray, 0, array4, 0, Biff8EncryptionKey.KEY_DIGEST_LENGTH);
			return array4;
		}

		// Token: 0x0600184D RID: 6221 RVA: 0x0004429C File Offset: 0x0004249C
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
			MD5 md = new MD5CryptoServiceProvider();
			byte[] b = md.ComputeHash(array);
			return Arrays.Equals(array2, b);
		}

		// Token: 0x0600184E RID: 6222 RVA: 0x00044314 File Offset: 0x00042514
		private static byte[] xor(byte[] a, byte[] b)
		{
			byte[] array = new byte[a.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (a[i] ^ b[i]);
			}
			return array;
		}

		// Token: 0x0600184F RID: 6223 RVA: 0x00044344 File Offset: 0x00042544
		private static void Check16Bytes(byte[] data, string argName)
		{
			if (data.Length != 16)
			{
				throw new ArgumentException("Expected 16 byte " + argName + ", but got " + HexDump.ToHex(data));
			}
		}

		// Token: 0x06001850 RID: 6224 RVA: 0x0004436C File Offset: 0x0004256C
		internal RC4 CreateRC4(int keyBlockNo)
		{
			MD5 md = new MD5CryptoServiceProvider();
			MemoryStream memoryStream = new MemoryStream(4);
			new LittleEndianOutputStream(memoryStream).WriteInt(keyBlockNo);
			byte[] array = memoryStream.ToArray();
			byte[] array2 = new byte[array.Length + this._keyDigest.Length];
			Array.Copy(this._keyDigest, 0, array2, 0, this._keyDigest.Length);
			Array.Copy(array, 0, array2, this._keyDigest.Length, array.Length);
			byte[] key = md.ComputeHash(array2);
			return new RC4(key);
		}

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x06001851 RID: 6225 RVA: 0x000443E4 File Offset: 0x000425E4
		// (set) Token: 0x06001852 RID: 6226 RVA: 0x000443EB File Offset: 0x000425EB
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

		// Token: 0x04000B98 RID: 2968
		private static int KEY_DIGEST_LENGTH = 5;

		// Token: 0x04000B99 RID: 2969
		private static int PASSWORD_HASH_NUMBER_OF_BYTES_USED = 5;

		// Token: 0x04000B9A RID: 2970
		private byte[] _keyDigest;

		// Token: 0x04000B9B RID: 2971
		[ThreadStatic]
		private static string _userPasswordTLS = "";
	}
}
