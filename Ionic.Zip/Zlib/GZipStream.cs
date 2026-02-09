using System;
using System.IO;
using System.Text;

namespace Ionic.Zlib
{
	// Token: 0x02000040 RID: 64
	public class GZipStream : Stream
	{
		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000371 RID: 881 RVA: 0x00013F28 File Offset: 0x00012128
		// (set) Token: 0x06000372 RID: 882 RVA: 0x00013F48 File Offset: 0x00012148
		public string Comment
		{
			get
			{
				return this._Comment;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("GZipStream");
				}
				this._Comment = value;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000373 RID: 883 RVA: 0x00013F7C File Offset: 0x0001217C
		// (set) Token: 0x06000374 RID: 884 RVA: 0x00013F9C File Offset: 0x0001219C
		public string FileName
		{
			get
			{
				return this._FileName;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("GZipStream");
				}
				this._FileName = value;
				if (this._FileName != null)
				{
					if (this._FileName.IndexOf("/") != -1)
					{
						this._FileName = this._FileName.Replace("/", "\\");
					}
					if (this._FileName.EndsWith("\\"))
					{
						throw new Exception("Illegal filename");
					}
					if (this._FileName.IndexOf("\\") != -1)
					{
						this._FileName = Path.GetFileName(this._FileName);
					}
				}
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000375 RID: 885 RVA: 0x00014074 File Offset: 0x00012274
		public int Crc32
		{
			get
			{
				return this._Crc32;
			}
		}

		// Token: 0x06000376 RID: 886 RVA: 0x00014094 File Offset: 0x00012294
		public GZipStream(Stream stream, CompressionMode mode) : this(stream, mode, CompressionLevel.Default, false)
		{
		}

		// Token: 0x06000377 RID: 887 RVA: 0x000140A4 File Offset: 0x000122A4
		public GZipStream(Stream stream, CompressionMode mode, CompressionLevel level) : this(stream, mode, level, false)
		{
		}

		// Token: 0x06000378 RID: 888 RVA: 0x000140B4 File Offset: 0x000122B4
		public GZipStream(Stream stream, CompressionMode mode, bool leaveOpen) : this(stream, mode, CompressionLevel.Default, leaveOpen)
		{
		}

		// Token: 0x06000379 RID: 889 RVA: 0x000140C4 File Offset: 0x000122C4
		public GZipStream(Stream stream, CompressionMode mode, CompressionLevel level, bool leaveOpen)
		{
			this._baseStream = new ZlibBaseStream(stream, mode, level, ZlibStreamFlavor.GZIP, leaveOpen);
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x0600037A RID: 890 RVA: 0x000140E4 File Offset: 0x000122E4
		// (set) Token: 0x0600037B RID: 891 RVA: 0x00014108 File Offset: 0x00012308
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
					throw new ObjectDisposedException("GZipStream");
				}
				this._baseStream._flushMode = value;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x0600037C RID: 892 RVA: 0x00014144 File Offset: 0x00012344
		// (set) Token: 0x0600037D RID: 893 RVA: 0x00014168 File Offset: 0x00012368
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
					throw new ObjectDisposedException("GZipStream");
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

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600037E RID: 894 RVA: 0x000141F4 File Offset: 0x000123F4
		public virtual long TotalIn
		{
			get
			{
				return this._baseStream._z.TotalBytesIn;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600037F RID: 895 RVA: 0x00014220 File Offset: 0x00012420
		public virtual long TotalOut
		{
			get
			{
				return this._baseStream._z.TotalBytesOut;
			}
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0001424C File Offset: 0x0001244C
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (!this._disposed)
				{
					if (disposing && this._baseStream != null)
					{
						this._baseStream.Close();
						this._Crc32 = this._baseStream.Crc32;
					}
					this._disposed = true;
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000381 RID: 897 RVA: 0x000142D0 File Offset: 0x000124D0
		public override bool CanRead
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("GZipStream");
				}
				return this._baseStream._stream.CanRead;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000382 RID: 898 RVA: 0x00014314 File Offset: 0x00012514
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000383 RID: 899 RVA: 0x00014330 File Offset: 0x00012530
		public override bool CanWrite
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("GZipStream");
				}
				return this._baseStream._stream.CanWrite;
			}
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00014374 File Offset: 0x00012574
		public override void Flush()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("GZipStream");
			}
			this._baseStream.Flush();
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000385 RID: 901 RVA: 0x000143B0 File Offset: 0x000125B0
		public override long Length
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000386 RID: 902 RVA: 0x000143B8 File Offset: 0x000125B8
		// (set) Token: 0x06000387 RID: 903 RVA: 0x00014444 File Offset: 0x00012644
		public override long Position
		{
			get
			{
				long result;
				if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Writer)
				{
					result = this._baseStream._z.TotalBytesOut + (long)this._headerByteCount;
				}
				else if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Reader)
				{
					result = this._baseStream._z.TotalBytesIn + (long)this._baseStream._gzipHeaderByteCount;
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

		// Token: 0x06000388 RID: 904 RVA: 0x0001444C File Offset: 0x0001264C
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("GZipStream");
			}
			int result = this._baseStream.Read(buffer, offset, count);
			if (!this._firstReadDone)
			{
				this._firstReadDone = true;
				this.FileName = this._baseStream._GzipFileName;
				this.Comment = this._baseStream._GzipComment;
			}
			return result;
		}

		// Token: 0x06000389 RID: 905 RVA: 0x000144CC File Offset: 0x000126CC
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600038A RID: 906 RVA: 0x000144D4 File Offset: 0x000126D4
		public override void SetLength(long value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600038B RID: 907 RVA: 0x000144DC File Offset: 0x000126DC
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("GZipStream");
			}
			if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Undefined)
			{
				if (!this._baseStream._wantCompress)
				{
					throw new InvalidOperationException();
				}
				this._headerByteCount = this.EmitHeader();
			}
			this._baseStream.Write(buffer, offset, count);
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00014564 File Offset: 0x00012764
		private int EmitHeader()
		{
			byte[] array = (this.Comment == null) ? null : GZipStream.iso8859dash1.GetBytes(this.Comment);
			byte[] array2 = (this.FileName == null) ? null : GZipStream.iso8859dash1.GetBytes(this.FileName);
			int num = (this.Comment == null) ? 0 : (array.Length + 1);
			int num2 = (this.FileName == null) ? 0 : (array2.Length + 1);
			int num3 = 10 + num + num2;
			byte[] array3 = new byte[num3];
			int num4 = 0;
			array3[num4++] = 31;
			array3[num4++] = 139;
			array3[num4++] = 8;
			byte b = 0;
			if (this.Comment != null)
			{
				b ^= 16;
			}
			if (this.FileName != null)
			{
				b ^= 8;
			}
			array3[num4++] = b;
			if (this.LastModified == null)
			{
				this.LastModified = new DateTime?(DateTime.Now);
			}
			int value = (int)(this.LastModified.Value - GZipStream._unixEpoch).TotalSeconds;
			Array.Copy(BitConverter.GetBytes(value), 0, array3, num4, 4);
			num4 += 4;
			array3[num4++] = 0;
			array3[num4++] = byte.MaxValue;
			if (num2 != 0)
			{
				Array.Copy(array2, 0, array3, num4, num2 - 1);
				num4 += num2 - 1;
				array3[num4++] = 0;
			}
			if (num != 0)
			{
				Array.Copy(array, 0, array3, num4, num - 1);
				num4 += num - 1;
				array3[num4++] = 0;
			}
			this._baseStream._stream.Write(array3, 0, array3.Length);
			return array3.Length;
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00014764 File Offset: 0x00012964
		public static byte[] CompressString(string s)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream compressor = new GZipStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressString(s, compressor);
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x0600038E RID: 910 RVA: 0x000147BC File Offset: 0x000129BC
		public static byte[] CompressBuffer(byte[] b)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream compressor = new GZipStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressBuffer(b, compressor);
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00014814 File Offset: 0x00012A14
		public static string UncompressString(byte[] compressed)
		{
			string result;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream decompressor = new GZipStream(memoryStream, CompressionMode.Decompress);
				result = ZlibBaseStream.UncompressString(compressed, decompressor);
			}
			return result;
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00014864 File Offset: 0x00012A64
		public static byte[] UncompressBuffer(byte[] compressed)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream decompressor = new GZipStream(memoryStream, CompressionMode.Decompress);
				result = ZlibBaseStream.UncompressBuffer(compressed, decompressor);
			}
			return result;
		}

		// Token: 0x040001A8 RID: 424
		public DateTime? LastModified;

		// Token: 0x040001A9 RID: 425
		private int _headerByteCount;

		// Token: 0x040001AA RID: 426
		internal ZlibBaseStream _baseStream;

		// Token: 0x040001AB RID: 427
		private bool _disposed;

		// Token: 0x040001AC RID: 428
		private bool _firstReadDone;

		// Token: 0x040001AD RID: 429
		private string _FileName;

		// Token: 0x040001AE RID: 430
		private string _Comment;

		// Token: 0x040001AF RID: 431
		private int _Crc32;

		// Token: 0x040001B0 RID: 432
		internal static readonly DateTime _unixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

		// Token: 0x040001B1 RID: 433
		internal static readonly Encoding iso8859dash1 = Encoding.GetEncoding("iso-8859-1");
	}
}
