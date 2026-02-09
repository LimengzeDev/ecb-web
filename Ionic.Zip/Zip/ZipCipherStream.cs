using System;
using System.IO;

namespace Ionic.Zip
{
	// Token: 0x02000025 RID: 37
	internal class ZipCipherStream : Stream
	{
		// Token: 0x0600012A RID: 298 RVA: 0x00006B50 File Offset: 0x00004D50
		public ZipCipherStream(Stream s, ZipCrypto cipher, CryptoMode mode)
		{
			this._cipher = cipher;
			this._s = s;
			this._mode = mode;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00006B70 File Offset: 0x00004D70
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._mode == CryptoMode.Encrypt)
			{
				throw new NotImplementedException();
			}
			byte[] array = new byte[count];
			int num = this._s.Read(array, 0, count);
			byte[] array2 = this._cipher.DecryptMessage(array, num);
			for (int i = 0; i < num; i++)
			{
				buffer[offset + i] = array2[i];
			}
			return num;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00006BD0 File Offset: 0x00004DD0
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this._mode == CryptoMode.Decrypt)
			{
				throw new NotImplementedException();
			}
			if (count == 0)
			{
				return;
			}
			byte[] array;
			if (offset != 0)
			{
				array = new byte[count];
				for (int i = 0; i < count; i++)
				{
					array[i] = buffer[offset + i];
				}
			}
			else
			{
				array = buffer;
			}
			byte[] array2 = this._cipher.EncryptMessage(array, count);
			this._s.Write(array2, 0, array2.Length);
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00006C48 File Offset: 0x00004E48
		public override bool CanRead
		{
			get
			{
				return this._mode == CryptoMode.Decrypt;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00006C54 File Offset: 0x00004E54
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00006C58 File Offset: 0x00004E58
		public override bool CanWrite
		{
			get
			{
				return this._mode == CryptoMode.Encrypt;
			}
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00006C64 File Offset: 0x00004E64
		public override void Flush()
		{
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00006C68 File Offset: 0x00004E68
		public override long Length
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00006C70 File Offset: 0x00004E70
		// (set) Token: 0x06000133 RID: 307 RVA: 0x00006C78 File Offset: 0x00004E78
		public override long Position
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00006C80 File Offset: 0x00004E80
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00006C88 File Offset: 0x00004E88
		public override void SetLength(long value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x040000AB RID: 171
		private ZipCrypto _cipher;

		// Token: 0x040000AC RID: 172
		private Stream _s;

		// Token: 0x040000AD RID: 173
		private CryptoMode _mode;
	}
}
