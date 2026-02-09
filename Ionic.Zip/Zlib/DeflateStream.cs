using System;
using System.IO;

namespace Ionic.Zlib
{
	// Token: 0x0200003F RID: 63
	public class DeflateStream : Stream
	{
		// Token: 0x06000355 RID: 853 RVA: 0x00013950 File Offset: 0x00011B50
		public DeflateStream(Stream stream, CompressionMode mode) : this(stream, mode, CompressionLevel.Default, false)
		{
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00013960 File Offset: 0x00011B60
		public DeflateStream(Stream stream, CompressionMode mode, CompressionLevel level) : this(stream, mode, level, false)
		{
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00013970 File Offset: 0x00011B70
		public DeflateStream(Stream stream, CompressionMode mode, bool leaveOpen) : this(stream, mode, CompressionLevel.Default, leaveOpen)
		{
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00013980 File Offset: 0x00011B80
		public DeflateStream(Stream stream, CompressionMode mode, CompressionLevel level, bool leaveOpen)
		{
			this._innerStream = stream;
			this._baseStream = new ZlibBaseStream(stream, mode, level, ZlibStreamFlavor.DEFLATE, leaveOpen);
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000359 RID: 857 RVA: 0x000139A8 File Offset: 0x00011BA8
		// (set) Token: 0x0600035A RID: 858 RVA: 0x000139CC File Offset: 0x00011BCC
		public virtual FlushType FlushMode
		{
			get
			{
				return this._baseStream._flushMode;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("DeflateStream");
				}
				this._baseStream._flushMode = value;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600035B RID: 859 RVA: 0x00013A08 File Offset: 0x00011C08
		// (set) Token: 0x0600035C RID: 860 RVA: 0x00013A2C File Offset: 0x00011C2C
		public int BufferSize
		{
			get
			{
				return this._baseStream._bufferSize;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("DeflateStream");
				}
				if (this._baseStream._workingBuffer != null)
				{
					throw new ZlibException("The working buffer is already set.");
				}
				if (value < 1024)
				{
					throw new ZlibException(string.Format("Don't be silly. {0} bytes?? Use a bigger buffer, at least {1}.", value, 1024));
				}
				this._baseStream._bufferSize = value;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600035D RID: 861 RVA: 0x00013AB8 File Offset: 0x00011CB8
		// (set) Token: 0x0600035E RID: 862 RVA: 0x00013ADC File Offset: 0x00011CDC
		public CompressionStrategy Strategy
		{
			get
			{
				return this._baseStream.Strategy;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("DeflateStream");
				}
				this._baseStream.Strategy = value;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600035F RID: 863 RVA: 0x00013B18 File Offset: 0x00011D18
		public virtual long TotalIn
		{
			get
			{
				return this._baseStream._z.TotalBytesIn;
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000360 RID: 864 RVA: 0x00013B44 File Offset: 0x00011D44
		public virtual long TotalOut
		{
			get
			{
				return this._baseStream._z.TotalBytesOut;
			}
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00013B70 File Offset: 0x00011D70
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (!this._disposed)
				{
					if (disposing && this._baseStream != null)
					{
						this._baseStream.Close();
					}
					this._disposed = true;
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000362 RID: 866 RVA: 0x00013BE0 File Offset: 0x00011DE0
		public override bool CanRead
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("DeflateStream");
				}
				return this._baseStream._stream.CanRead;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000363 RID: 867 RVA: 0x00013C24 File Offset: 0x00011E24
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000364 RID: 868 RVA: 0x00013C40 File Offset: 0x00011E40
		public override bool CanWrite
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("DeflateStream");
				}
				return this._baseStream._stream.CanWrite;
			}
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00013C84 File Offset: 0x00011E84
		public override void Flush()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("DeflateStream");
			}
			this._baseStream.Flush();
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000366 RID: 870 RVA: 0x00013CC0 File Offset: 0x00011EC0
		public override long Length
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000367 RID: 871 RVA: 0x00013CC8 File Offset: 0x00011EC8
		// (set) Token: 0x06000368 RID: 872 RVA: 0x00013D40 File Offset: 0x00011F40
		public override long Position
		{
			get
			{
				long result;
				if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Writer)
				{
					result = this._baseStream._z.TotalBytesOut;
				}
				else if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Reader)
				{
					result = this._baseStream._z.TotalBytesIn;
				}
				else
				{
					result = 0L;
				}
				return result;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00013D48 File Offset: 0x00011F48
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("DeflateStream");
			}
			return this._baseStream.Read(buffer, offset, count);
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00013D8C File Offset: 0x00011F8C
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600036B RID: 875 RVA: 0x00013D94 File Offset: 0x00011F94
		public override void SetLength(long value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600036C RID: 876 RVA: 0x00013D9C File Offset: 0x00011F9C
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("DeflateStream");
			}
			this._baseStream.Write(buffer, offset, count);
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00013DD8 File Offset: 0x00011FD8
		public static byte[] CompressString(string s)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream compressor = new DeflateStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressString(s, compressor);
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x0600036E RID: 878 RVA: 0x00013E30 File Offset: 0x00012030
		public static byte[] CompressBuffer(byte[] b)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream compressor = new DeflateStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressBuffer(b, compressor);
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x0600036F RID: 879 RVA: 0x00013E88 File Offset: 0x00012088
		public static string UncompressString(byte[] compressed)
		{
			string result;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream decompressor = new DeflateStream(memoryStream, CompressionMode.Decompress);
				result = ZlibBaseStream.UncompressString(compressed, decompressor);
			}
			return result;
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00013ED8 File Offset: 0x000120D8
		public static byte[] UncompressBuffer(byte[] compressed)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream decompressor = new DeflateStream(memoryStream, CompressionMode.Decompress);
				result = ZlibBaseStream.UncompressBuffer(compressed, decompressor);
			}
			return result;
		}

		// Token: 0x040001A5 RID: 421
		internal ZlibBaseStream _baseStream;

		// Token: 0x040001A6 RID: 422
		internal Stream _innerStream;

		// Token: 0x040001A7 RID: 423
		private bool _disposed;
	}
}
