using System;
using System.IO;
using System.Security.Cryptography;
using ICSharpCode.SharpZipLib.Encryption;

namespace ICSharpCode.SharpZipLib.Zip.Compression.Streams
{
	// Token: 0x02000028 RID: 40
	public class DeflaterOutputStream : Stream
	{
		// Token: 0x06000121 RID: 289 RVA: 0x00008DCC File Offset: 0x00007DCC
		public DeflaterOutputStream(Stream baseOutputStream) : this(baseOutputStream, new Deflater(), 512)
		{
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00008DEC File Offset: 0x00007DEC
		public DeflaterOutputStream(Stream baseOutputStream, Deflater deflater) : this(baseOutputStream, deflater, 512)
		{
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00008E08 File Offset: 0x00007E08
		public DeflaterOutputStream(Stream baseOutputStream, Deflater deflater, int bufferSize)
		{
			if (baseOutputStream == null)
			{
				throw new ArgumentNullException("baseOutputStream");
			}
			if (!baseOutputStream.CanWrite)
			{
				throw new ArgumentException("Must support writing", "baseOutputStream");
			}
			if (deflater == null)
			{
				throw new ArgumentNullException("deflater");
			}
			if (bufferSize < 512)
			{
				throw new ArgumentOutOfRangeException("bufferSize");
			}
			this.baseOutputStream_ = baseOutputStream;
			this.buffer_ = new byte[bufferSize];
			this.deflater_ = deflater;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00008E84 File Offset: 0x00007E84
		public virtual void Finish()
		{
			this.deflater_.Finish();
			while (!this.deflater_.IsFinished)
			{
				int num = this.deflater_.Deflate(this.buffer_, 0, this.buffer_.Length);
				if (num <= 0)
				{
					break;
				}
				if (this.cryptoTransform_ != null)
				{
					this.EncryptBlock(this.buffer_, 0, num);
				}
				this.baseOutputStream_.Write(this.buffer_, 0, num);
			}
			if (!this.deflater_.IsFinished)
			{
				throw new SharpZipBaseException("Can't deflate all input?");
			}
			this.baseOutputStream_.Flush();
			if (this.cryptoTransform_ != null)
			{
				this.cryptoTransform_.Dispose();
				this.cryptoTransform_ = null;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00008F30 File Offset: 0x00007F30
		// (set) Token: 0x06000126 RID: 294 RVA: 0x00008F44 File Offset: 0x00007F44
		public bool IsStreamOwner
		{
			get
			{
				return this.isStreamOwner_;
			}
			set
			{
				this.isStreamOwner_ = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00008F58 File Offset: 0x00007F58
		public bool CanPatchEntries
		{
			get
			{
				return this.baseOutputStream_.CanSeek;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00008F70 File Offset: 0x00007F70
		// (set) Token: 0x06000129 RID: 297 RVA: 0x00008F84 File Offset: 0x00007F84
		public string Password
		{
			get
			{
				return this.password;
			}
			set
			{
				if (value != null && value.Length == 0)
				{
					this.password = null;
					return;
				}
				this.password = value;
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00008FAC File Offset: 0x00007FAC
		protected void EncryptBlock(byte[] buffer, int offset, int length)
		{
			this.cryptoTransform_.TransformBlock(buffer, 0, length, buffer, 0);
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00008FCC File Offset: 0x00007FCC
		protected void InitializePassword(string password)
		{
			PkzipClassicManaged pkzipClassicManaged = new PkzipClassicManaged();
			byte[] rgbKey = PkzipClassic.GenerateKeys(ZipConstants.ConvertToArray(password));
			this.cryptoTransform_ = pkzipClassicManaged.CreateEncryptor(rgbKey, null);
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00008FFC File Offset: 0x00007FFC
		protected void Deflate()
		{
			while (!this.deflater_.IsNeedingInput)
			{
				int num = this.deflater_.Deflate(this.buffer_, 0, this.buffer_.Length);
				if (num <= 0)
				{
					break;
				}
				if (this.cryptoTransform_ != null)
				{
					this.EncryptBlock(this.buffer_, 0, num);
				}
				this.baseOutputStream_.Write(this.buffer_, 0, num);
			}
			if (!this.deflater_.IsNeedingInput)
			{
				throw new SharpZipBaseException("DeflaterOutputStream can't deflate all input?");
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00009078 File Offset: 0x00008078
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00009088 File Offset: 0x00008088
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00009098 File Offset: 0x00008098
		public override bool CanWrite
		{
			get
			{
				return this.baseOutputStream_.CanWrite;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000130 RID: 304 RVA: 0x000090B0 File Offset: 0x000080B0
		public override long Length
		{
			get
			{
				return this.baseOutputStream_.Length;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000131 RID: 305 RVA: 0x000090C8 File Offset: 0x000080C8
		// (set) Token: 0x06000132 RID: 306 RVA: 0x000090E0 File Offset: 0x000080E0
		public override long Position
		{
			get
			{
				return this.baseOutputStream_.Position;
			}
			set
			{
				throw new NotSupportedException("Position property not supported");
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x000090F8 File Offset: 0x000080F8
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException("DeflaterOutputStream Seek not supported");
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00009110 File Offset: 0x00008110
		public override void SetLength(long value)
		{
			throw new NotSupportedException("DeflaterOutputStream SetLength not supported");
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00009128 File Offset: 0x00008128
		public override int ReadByte()
		{
			throw new NotSupportedException("DeflaterOutputStream ReadByte not supported");
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00009140 File Offset: 0x00008140
		public override int Read(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException("DeflaterOutputStream Read not supported");
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00009158 File Offset: 0x00008158
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			throw new NotSupportedException("DeflaterOutputStream BeginRead not currently supported");
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00009170 File Offset: 0x00008170
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			throw new NotSupportedException("BeginWrite is not supported");
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00009188 File Offset: 0x00008188
		public override void Flush()
		{
			this.deflater_.Flush();
			this.Deflate();
			this.baseOutputStream_.Flush();
		}

		// Token: 0x0600013A RID: 314 RVA: 0x000091B4 File Offset: 0x000081B4
		public override void Close()
		{
			if (!this.isClosed_)
			{
				this.isClosed_ = true;
				try
				{
					this.Finish();
					if (this.cryptoTransform_ != null)
					{
						this.GetAuthCodeIfAES();
						this.cryptoTransform_.Dispose();
						this.cryptoTransform_ = null;
					}
				}
				finally
				{
					if (this.isStreamOwner_)
					{
						this.baseOutputStream_.Close();
					}
				}
			}
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00009228 File Offset: 0x00008228
		private void GetAuthCodeIfAES()
		{
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00009238 File Offset: 0x00008238
		public override void WriteByte(byte value)
		{
			this.Write(new byte[]
			{
				value
			}, 0, 1);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x0000925C File Offset: 0x0000825C
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.deflater_.SetInput(buffer, offset, count);
			this.Deflate();
		}

		// Token: 0x04000099 RID: 153
		private string password;

		// Token: 0x0400009A RID: 154
		private ICryptoTransform cryptoTransform_;

		// Token: 0x0400009B RID: 155
		protected byte[] AESAuthCode;

		// Token: 0x0400009C RID: 156
		private byte[] buffer_;

		// Token: 0x0400009D RID: 157
		protected Deflater deflater_;

		// Token: 0x0400009E RID: 158
		protected Stream baseOutputStream_;

		// Token: 0x0400009F RID: 159
		private bool isClosed_;

		// Token: 0x040000A0 RID: 160
		private bool isStreamOwner_ = true;
	}
}
