using System;
using System.Security.Cryptography;

namespace ICSharpCode.SharpZipLib.Encryption
{
	// Token: 0x02000023 RID: 35
	public sealed class PkzipClassicManaged : PkzipClassic
	{
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00008394 File Offset: 0x00007394
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x000083A4 File Offset: 0x000073A4
		public override int BlockSize
		{
			get
			{
				return 8;
			}
			set
			{
				if (value != 8)
				{
					throw new CryptographicException("Block size is invalid");
				}
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x000083C0 File Offset: 0x000073C0
		public override KeySizes[] LegalKeySizes
		{
			get
			{
				return new KeySizes[]
				{
					new KeySizes(96, 96, 0)
				};
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x000083E4 File Offset: 0x000073E4
		public override void GenerateIV()
		{
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x000083F4 File Offset: 0x000073F4
		public override KeySizes[] LegalBlockSizes
		{
			get
			{
				return new KeySizes[]
				{
					new KeySizes(8, 8, 0)
				};
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000FA RID: 250 RVA: 0x00008414 File Offset: 0x00007414
		// (set) Token: 0x060000FB RID: 251 RVA: 0x00008440 File Offset: 0x00007440
		public override byte[] Key
		{
			get
			{
				if (this.key_ == null)
				{
					this.GenerateKey();
				}
				return (byte[])this.key_.Clone();
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.Length != 12)
				{
					throw new CryptographicException("Key size is illegal");
				}
				this.key_ = (byte[])value.Clone();
			}
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00008480 File Offset: 0x00007480
		public override void GenerateKey()
		{
			this.key_ = new byte[12];
			Random random = new Random();
			random.NextBytes(this.key_);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x000084AC File Offset: 0x000074AC
		public override ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] rgbIV)
		{
			this.key_ = rgbKey;
			return new PkzipClassicEncryptCryptoTransform(this.Key);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x000084CC File Offset: 0x000074CC
		public override ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] rgbIV)
		{
			this.key_ = rgbKey;
			return new PkzipClassicDecryptCryptoTransform(this.Key);
		}

		// Token: 0x0400008A RID: 138
		private byte[] key_;
	}
}
