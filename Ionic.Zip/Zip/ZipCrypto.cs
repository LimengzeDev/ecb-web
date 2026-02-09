using System;
using System.IO;
using Ionic.Zlib;

namespace Ionic.Zip
{
	// Token: 0x02000023 RID: 35
	internal class ZipCrypto
	{
		// Token: 0x06000122 RID: 290 RVA: 0x00006874 File Offset: 0x00004A74
		private ZipCrypto()
		{
		}

		// Token: 0x06000123 RID: 291 RVA: 0x000068A0 File Offset: 0x00004AA0
		public static ZipCrypto ForWrite(string password)
		{
			ZipCrypto zipCrypto = new ZipCrypto();
			if (password == null)
			{
				throw new BadPasswordException("This entry requires a password.");
			}
			zipCrypto.InitCipher(password);
			return zipCrypto;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000068D0 File Offset: 0x00004AD0
		public static ZipCrypto ForRead(string password, ZipEntry e)
		{
			Stream archiveStream = e._archiveStream;
			e._WeakEncryptionHeader = new byte[12];
			byte[] weakEncryptionHeader = e._WeakEncryptionHeader;
			ZipCrypto zipCrypto = new ZipCrypto();
			if (password == null)
			{
				throw new BadPasswordException("This entry requires a password.");
			}
			zipCrypto.InitCipher(password);
			ZipEntry.ReadWeakEncryptionHeader(archiveStream, weakEncryptionHeader);
			byte[] array = zipCrypto.DecryptMessage(weakEncryptionHeader, weakEncryptionHeader.Length);
			if (array[11] != (byte)(e._Crc32 >> 24 & 255))
			{
				if ((e._BitField & 8) != 8)
				{
					throw new BadPasswordException("The password did not match.");
				}
				if (array[11] != (byte)(e._TimeBlob >> 8 & 255))
				{
					throw new BadPasswordException("The password did not match.");
				}
			}
			return zipCrypto;
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00006984 File Offset: 0x00004B84
		private byte MagicByte
		{
			get
			{
				ushort num = (ushort)(this._Keys[2] & 65535U) | 2;
				return (byte)(num * (num ^ 1) >> 8);
			}
		}

		// Token: 0x06000126 RID: 294 RVA: 0x000069B0 File Offset: 0x00004BB0
		public byte[] DecryptMessage(byte[] cipherText, int length)
		{
			if (cipherText == null)
			{
				throw new ArgumentException("Bad length during Decryption: cipherText must be non-null.", "cipherText");
			}
			if (length > cipherText.Length)
			{
				throw new ArgumentException("Bad length during Decryption: the length parameter must be smaller than or equal to the size of the destination array.", "length");
			}
			byte[] array = new byte[length];
			for (int i = 0; i < length; i++)
			{
				byte b = cipherText[i] ^ this.MagicByte;
				this.UpdateKeys(b);
				array[i] = b;
			}
			return array;
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00006A20 File Offset: 0x00004C20
		public byte[] EncryptMessage(byte[] plaintext, int length)
		{
			if (plaintext == null)
			{
				throw new ArgumentException("Bad length during Encryption: the plainText must be non-null.", "plaintext");
			}
			if (length > plaintext.Length)
			{
				throw new ArgumentException("Bad length during Encryption: The length parameter must be smaller than or equal to the size of the destination array.", "length");
			}
			byte[] array = new byte[length];
			for (int i = 0; i < length; i++)
			{
				byte byteValue = plaintext[i];
				array[i] = (plaintext[i] ^ this.MagicByte);
				this.UpdateKeys(byteValue);
			}
			return array;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00006A90 File Offset: 0x00004C90
		public void InitCipher(string passphrase)
		{
			byte[] array = SharedUtilities.StringToByteArray(passphrase);
			for (int i = 0; i < passphrase.Length; i++)
			{
				this.UpdateKeys(array[i]);
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00006AC8 File Offset: 0x00004CC8
		private void UpdateKeys(byte byteValue)
		{
			this._Keys[0] = (uint)this.crc32.ComputeCrc32((int)this._Keys[0], byteValue);
			this._Keys[1] = this._Keys[1] + (uint)((byte)this._Keys[0]);
			this._Keys[1] = this._Keys[1] * 134775813U + 1U;
			this._Keys[2] = (uint)this.crc32.ComputeCrc32((int)this._Keys[2], (byte)(this._Keys[1] >> 24));
		}

		// Token: 0x040000A6 RID: 166
		private uint[] _Keys = new uint[]
		{
			305419896U,
			591751049U,
			878082192U
		};

		// Token: 0x040000A7 RID: 167
		private CRC32 crc32 = new CRC32();
	}
}
