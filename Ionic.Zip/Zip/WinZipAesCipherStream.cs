using System;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Threading;

namespace Ionic.Zip
{
	// Token: 0x02000019 RID: 25
	internal class WinZipAesCipherStream : Stream
	{
		// Token: 0x060000D1 RID: 209 RVA: 0x00005460 File Offset: 0x00003660
		internal WinZipAesCipherStream(Stream s, WinZipAesCrypto cryptoParams, long length, CryptoMode mode) : this(s, cryptoParams, mode)
		{
			this._length = length;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00005474 File Offset: 0x00003674
		internal WinZipAesCipherStream(Stream s, WinZipAesCrypto cryptoParams, CryptoMode mode)
		{
			this._params = cryptoParams;
			this._s = s;
			this._mode = mode;
			this._nonce = 1;
			if (this._params == null)
			{
				throw new BadPasswordException("Supply a password to use AES encryption.");
			}
			int num = this._params.KeyBytes.Length * 8;
			if (num != 256 && num != 128 && num != 192)
			{
				throw new ArgumentException("keysize");
			}
			this._mac = new HMACSHA1(this._params.MacIv);
			this._aesCipher = new RijndaelManaged();
			this._aesCipher.BlockSize = 128;
			this._aesCipher.KeySize = num;
			this._aesCipher.Mode = CipherMode.ECB;
			this._aesCipher.Padding = PaddingMode.None;
			byte[] rgbIV = new byte[16];
			this._xform = this._aesCipher.CreateEncryptor(this._params.KeyBytes, rgbIV);
			if (this._mode == CryptoMode.Encrypt)
			{
				this._PendingWriteBuffer = new byte[16];
			}
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x000055B0 File Offset: 0x000037B0
		private int ProcessOneBlockWriting(byte[] buffer, int offset, int last)
		{
			if (this._finalBlock)
			{
				throw new InvalidOperationException("The final block has already been transformed.");
			}
			int num = last - offset;
			int num2 = (num > 16) ? 16 : num;
			Array.Copy(BitConverter.GetBytes(this._nonce++), 0, this.counter, 0, 4);
			if (num2 == last - offset)
			{
				if (this._NextXformWillBeFinal)
				{
					this.counterOut = this._xform.TransformFinalBlock(this.counter, 0, 16);
					this._finalBlock = true;
				}
				else if (buffer != this._PendingWriteBuffer || num2 != 16)
				{
					Array.Copy(buffer, offset, this._PendingWriteBuffer, this._pendingCount, num2);
					this._pendingCount += num2;
					this._nonce--;
					return num2;
				}
			}
			if (!this._finalBlock)
			{
				this._xform.TransformBlock(this.counter, 0, 16, this.counterOut, 0);
			}
			for (int i = 0; i < num2; i++)
			{
				buffer[offset + i] = (this.counterOut[i] ^ buffer[offset + i]);
			}
			if (this._finalBlock)
			{
				this._mac.TransformFinalBlock(buffer, offset, num2);
			}
			else
			{
				this._mac.TransformBlock(buffer, offset, num2, null, 0);
			}
			return num2;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0000570C File Offset: 0x0000390C
		private int ProcessOneBlockReading(byte[] buffer, int offset, int count)
		{
			if (this._finalBlock)
			{
				throw new NotSupportedException();
			}
			int num = count - offset;
			int num2 = (num > 16) ? 16 : num;
			if (this._length > 0L && this._totalBytesXferred + (long)count == this._length && num2 == num)
			{
				this._NextXformWillBeFinal = true;
			}
			Array.Copy(BitConverter.GetBytes(this._nonce++), 0, this.counter, 0, 4);
			if (this._NextXformWillBeFinal && num2 == count - offset)
			{
				this._mac.TransformFinalBlock(buffer, offset, num2);
				this.counterOut = this._xform.TransformFinalBlock(this.counter, 0, 16);
				this._finalBlock = true;
			}
			else
			{
				this._mac.TransformBlock(buffer, offset, num2, null, 0);
				this._xform.TransformBlock(this.counter, 0, 16, this.counterOut, 0);
			}
			for (int i = 0; i < num2; i++)
			{
				buffer[offset + i] = (this.counterOut[i] ^ buffer[offset + i]);
			}
			return num2;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00005830 File Offset: 0x00003A30
		private void TransformInPlace(byte[] buffer, int offset, int count)
		{
			int num = offset;
			int num2 = count + offset;
			WinZipAesCipherStream.ProcessOneBlock processOneBlock = (this._mode == CryptoMode.Encrypt) ? new WinZipAesCipherStream.ProcessOneBlock(this.ProcessOneBlockWriting) : new WinZipAesCipherStream.ProcessOneBlock(this.ProcessOneBlockReading);
			while (num < buffer.Length && num < num2)
			{
				int num3 = processOneBlock(buffer, num, num2);
				num += num3;
			}
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00005890 File Offset: 0x00003A90
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._mode == CryptoMode.Encrypt)
			{
				throw new NotSupportedException();
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0 || count < 0)
			{
				throw new ArgumentException("Invalid parameters");
			}
			if (buffer.Length < offset + count)
			{
				throw new ArgumentException("The buffer is too small");
			}
			int count2 = count;
			if (this._totalBytesXferred >= this._length)
			{
				return 0;
			}
			long num = this._length - this._totalBytesXferred;
			if (num < (long)count)
			{
				count2 = (int)num;
			}
			int num2 = this._s.Read(buffer, offset, count2);
			this.TransformInPlace(buffer, offset, count2);
			this._totalBytesXferred += (long)num2;
			return num2;
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00005948 File Offset: 0x00003B48
		public byte[] FinalAuthentication
		{
			get
			{
				if (!this._finalBlock)
				{
					if (this._totalBytesXferred != 0L)
					{
						throw new BadStateException("The final hash has not been computed.");
					}
					byte[] buffer = new byte[0];
					this._mac.ComputeHash(buffer);
				}
				byte[] array = new byte[10];
				Array.Copy(this._mac.Hash, 0, array, 0, 10);
				return array;
			}
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x000059B0 File Offset: 0x00003BB0
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this._mode == CryptoMode.Decrypt)
			{
				throw new NotSupportedException();
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0 || count < 0)
			{
				throw new ArgumentException("Invalid parameters");
			}
			if (buffer.Length < offset + count)
			{
				throw new ArgumentException("The offset and count are too large");
			}
			if (count == 0)
			{
				return;
			}
			if (this._pendingCount != 0)
			{
				if (count + this._pendingCount <= 16)
				{
					Array.Copy(buffer, offset, this._PendingWriteBuffer, this._pendingCount, count);
					this._pendingCount += count;
					return;
				}
				int num = 16 - this._pendingCount;
				Array.Copy(buffer, offset, this._PendingWriteBuffer, this._pendingCount, num);
				this._pendingCount = 0;
				offset += num;
				count -= num;
				this.ProcessOneBlockWriting(this._PendingWriteBuffer, 0, 16);
				this._s.Write(this._PendingWriteBuffer, 0, 16);
				this._totalBytesXferred += 16L;
			}
			this.TransformInPlace(buffer, offset, count);
			this._s.Write(buffer, offset, count - this._pendingCount);
			this._totalBytesXferred += (long)(count - this._pendingCount);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00005AF0 File Offset: 0x00003CF0
		public override void Close()
		{
			if (this._pendingCount != 0)
			{
				this._NextXformWillBeFinal = true;
				this.ProcessOneBlockWriting(this._PendingWriteBuffer, 0, this._pendingCount);
				this._s.Write(this._PendingWriteBuffer, 0, this._pendingCount);
				this._totalBytesXferred += (long)this._pendingCount;
			}
			this._s.Close();
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00005B60 File Offset: 0x00003D60
		public override bool CanRead
		{
			get
			{
				return this._mode == CryptoMode.Decrypt;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00005B74 File Offset: 0x00003D74
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00005B78 File Offset: 0x00003D78
		public override bool CanWrite
		{
			get
			{
				return this._mode == CryptoMode.Encrypt;
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00005B84 File Offset: 0x00003D84
		public override void Flush()
		{
			this._s.Flush();
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00005B94 File Offset: 0x00003D94
		public override long Length
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00005B9C File Offset: 0x00003D9C
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x00005BA4 File Offset: 0x00003DA4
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

		// Token: 0x060000E1 RID: 225 RVA: 0x00005BAC File Offset: 0x00003DAC
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00005BB4 File Offset: 0x00003DB4
		public override void SetLength(long value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00005BBC File Offset: 0x00003DBC
		[Conditional("Trace")]
		private void TraceOutput(string format, params object[] varParams)
		{
			lock (this._outputLock)
			{
				int hashCode = Thread.CurrentThread.GetHashCode();
				Console.ForegroundColor = hashCode % 8 + ConsoleColor.DarkGray;
				Console.Write("{0:000} WZACS ", hashCode);
				Console.WriteLine(format, varParams);
				Console.ResetColor();
			}
		}

		// Token: 0x04000082 RID: 130
		private const int BLOCK_SIZE_IN_BYTES = 16;

		// Token: 0x04000083 RID: 131
		private WinZipAesCrypto _params;

		// Token: 0x04000084 RID: 132
		private Stream _s;

		// Token: 0x04000085 RID: 133
		private CryptoMode _mode;

		// Token: 0x04000086 RID: 134
		private int _nonce;

		// Token: 0x04000087 RID: 135
		private bool _finalBlock;

		// Token: 0x04000088 RID: 136
		private bool _NextXformWillBeFinal;

		// Token: 0x04000089 RID: 137
		internal HMACSHA1 _mac;

		// Token: 0x0400008A RID: 138
		internal RijndaelManaged _aesCipher;

		// Token: 0x0400008B RID: 139
		internal ICryptoTransform _xform;

		// Token: 0x0400008C RID: 140
		private byte[] counter = new byte[16];

		// Token: 0x0400008D RID: 141
		private byte[] counterOut = new byte[16];

		// Token: 0x0400008E RID: 142
		private long _length;

		// Token: 0x0400008F RID: 143
		private long _totalBytesXferred;

		// Token: 0x04000090 RID: 144
		private byte[] _PendingWriteBuffer;

		// Token: 0x04000091 RID: 145
		private int _pendingCount;

		// Token: 0x04000092 RID: 146
		private object _outputLock = new object();

		// Token: 0x0200005A RID: 90
		// (Invoke) Token: 0x0600043A RID: 1082
		private delegate int ProcessOneBlock(byte[] b, int p, int l);
	}
}
