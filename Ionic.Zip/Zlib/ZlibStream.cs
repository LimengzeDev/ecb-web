using System;
using System.IO;

namespace Ionic.Zlib
{
	// Token: 0x02000054 RID: 84
	public class ZlibStream : Stream
	{
		// Token: 0x060003EF RID: 1007 RVA: 0x0001C424 File Offset: 0x0001A624
		public ZlibStream(Stream stream, CompressionMode mode) : this(stream, mode, CompressionLevel.Default, false)
		{
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0001C434 File Offset: 0x0001A634
		public ZlibStream(Stream stream, CompressionMode mode, CompressionLevel level) : this(stream, mode, level, false)
		{
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0001C444 File Offset: 0x0001A644
		public ZlibStream(Stream stream, CompressionMode mode, bool leaveOpen) : this(stream, mode, CompressionLevel.Default, leaveOpen)
		{
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0001C454 File Offset: 0x0001A654
		public ZlibStream(Stream stream, CompressionMode mode, CompressionLevel level, bool leaveOpen)
		{
			this._baseStream = new ZlibBaseStream(stream, mode, level, ZlibStreamFlavor.ZLIB, leaveOpen);
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x0001C474 File Offset: 0x0001A674
		// (set) Token: 0x060003F4 RID: 1012 RVA: 0x0001C498 File Offset: 0x0001A698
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
					throw new ObjectDisposedException("ZlibStream");
				}
				this._baseStream._flushMode = value;
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x0001C4D4 File Offset: 0x0001A6D4
		// (set) Token: 0x060003F6 RID: 1014 RVA: 0x0001C4F8 File Offset: 0x0001A6F8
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
					throw new ObjectDisposedException("ZlibStream");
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

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x0001C584 File Offset: 0x0001A784
		public virtual long TotalIn
		{
			get
			{
				return this._baseStream._z.TotalBytesIn;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x0001C5B0 File Offset: 0x0001A7B0
		public virtual long TotalOut
		{
			get
			{
				return this._baseStream._z.TotalBytesOut;
			}
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0001C5DC File Offset: 0x0001A7DC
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

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x0001C64C File Offset: 0x0001A84C
		public override bool CanRead
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("ZlibStream");
				}
				return this._baseStream._stream.CanRead;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x0001C690 File Offset: 0x0001A890
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x0001C6AC File Offset: 0x0001A8AC
		public override bool CanWrite
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("ZlibStream");
				}
				return this._baseStream._stream.CanWrite;
			}
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0001C6F0 File Offset: 0x0001A8F0
		public override void Flush()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("ZlibStream");
			}
			this._baseStream.Flush();
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x0001C72C File Offset: 0x0001A92C
		public override long Length
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x0001C734 File Offset: 0x0001A934
		// (set) Token: 0x06000400 RID: 1024 RVA: 0x0001C7AC File Offset: 0x0001A9AC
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

		// Token: 0x06000401 RID: 1025 RVA: 0x0001C7B4 File Offset: 0x0001A9B4
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("ZlibStream");
			}
			return this._baseStream.Read(buffer, offset, count);
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x0001C7F8 File Offset: 0x0001A9F8
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x0001C800 File Offset: 0x0001AA00
		public override void SetLength(long value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0001C808 File Offset: 0x0001AA08
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("ZlibStream");
			}
			this._baseStream.Write(buffer, offset, count);
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0001C844 File Offset: 0x0001AA44
		public static byte[] CompressString(string s)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream compressor = new ZlibStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressString(s, compressor);
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x0001C89C File Offset: 0x0001AA9C
		public static byte[] CompressBuffer(byte[] b)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream compressor = new ZlibStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressBuffer(b, compressor);
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x0001C8F4 File Offset: 0x0001AAF4
		public static string UncompressString(byte[] compressed)
		{
			string result;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream decompressor = new ZlibStream(memoryStream, CompressionMode.Decompress);
				result = ZlibBaseStream.UncompressString(compressed, decompressor);
			}
			return result;
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x0001C944 File Offset: 0x0001AB44
		public static byte[] UncompressBuffer(byte[] compressed)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream decompressor = new ZlibStream(memoryStream, CompressionMode.Decompress);
				result = ZlibBaseStream.UncompressBuffer(compressed, decompressor);
			}
			return result;
		}

		// Token: 0x040002A2 RID: 674
		internal ZlibBaseStream _baseStream;

		// Token: 0x040002A3 RID: 675
		private bool _disposed;
	}
}
