using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Ionic.Zlib
{
	// Token: 0x02000056 RID: 86
	internal class ZlibBaseStream : Stream
	{
		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x0001C994 File Offset: 0x0001AB94
		internal int Crc32
		{
			get
			{
				int result;
				if (this.crc == null)
				{
					result = 0;
				}
				else
				{
					result = this.crc.Crc32Result;
				}
				return result;
			}
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x0001C9D4 File Offset: 0x0001ABD4
		public ZlibBaseStream(Stream stream, CompressionMode compressionMode, CompressionLevel level, ZlibStreamFlavor flavor, bool leaveOpen)
		{
			this._flushMode = FlushType.None;
			this._stream = stream;
			this._leaveOpen = leaveOpen;
			this._compressionMode = compressionMode;
			this._flavor = flavor;
			this._level = level;
			if (flavor == ZlibStreamFlavor.GZIP)
			{
				this.crc = new CRC32();
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x0001CA70 File Offset: 0x0001AC70
		protected internal bool _wantCompress
		{
			get
			{
				return this._compressionMode == CompressionMode.Compress;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x0001CA94 File Offset: 0x0001AC94
		private ZlibCodec z
		{
			get
			{
				if (this._z == null)
				{
					bool flag = this._flavor == ZlibStreamFlavor.ZLIB;
					this._z = new ZlibCodec();
					if (this._compressionMode == CompressionMode.Decompress)
					{
						this._z.InitializeInflate(flag);
					}
					else
					{
						this._z.Strategy = this.Strategy;
						this._z.InitializeDeflate(this._level, flag);
					}
				}
				return this._z;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x0001CB30 File Offset: 0x0001AD30
		private byte[] workingBuffer
		{
			get
			{
				if (this._workingBuffer == null)
				{
					this._workingBuffer = new byte[this._bufferSize];
				}
				return this._workingBuffer;
			}
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x0001CB74 File Offset: 0x0001AD74
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this.crc != null)
			{
				this.crc.SlurpBlock(buffer, offset, count);
			}
			if (this._streamMode == ZlibBaseStream.StreamMode.Undefined)
			{
				this._streamMode = ZlibBaseStream.StreamMode.Writer;
			}
			else if (this._streamMode != ZlibBaseStream.StreamMode.Writer)
			{
				throw new ZlibException("Cannot Write after Reading.");
			}
			if (count != 0)
			{
				this.z.InputBuffer = buffer;
				this._z.NextIn = offset;
				this._z.AvailableBytesIn = count;
				for (;;)
				{
					this._z.OutputBuffer = this.workingBuffer;
					this._z.NextOut = 0;
					this._z.AvailableBytesOut = this._workingBuffer.Length;
					int num = this._wantCompress ? this._z.Deflate(this._flushMode) : this._z.Inflate(this._flushMode);
					if (num != 0 && num != 1)
					{
						break;
					}
					this._stream.Write(this._workingBuffer, 0, this._workingBuffer.Length - this._z.AvailableBytesOut);
					bool flag = this._z.AvailableBytesIn == 0 && this._z.AvailableBytesOut != 0;
					if (this._flavor == ZlibStreamFlavor.GZIP && !this._wantCompress)
					{
						flag = (this._z.AvailableBytesIn == 8 && this._z.AvailableBytesOut != 0);
					}
					if (flag)
					{
						return;
					}
				}
				throw new ZlibException((this._wantCompress ? "de" : "in") + "flating: " + this._z.Message);
			}
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x0001CD70 File Offset: 0x0001AF70
		private void finish()
		{
			if (this._z != null)
			{
				if (this._streamMode == ZlibBaseStream.StreamMode.Writer)
				{
					int num;
					for (;;)
					{
						this._z.OutputBuffer = this.workingBuffer;
						this._z.NextOut = 0;
						this._z.AvailableBytesOut = this._workingBuffer.Length;
						num = (this._wantCompress ? this._z.Deflate(FlushType.Finish) : this._z.Inflate(FlushType.Finish));
						if (num != 1 && num != 0)
						{
							break;
						}
						if (this._workingBuffer.Length - this._z.AvailableBytesOut > 0)
						{
							this._stream.Write(this._workingBuffer, 0, this._workingBuffer.Length - this._z.AvailableBytesOut);
						}
						bool flag = this._z.AvailableBytesIn == 0 && this._z.AvailableBytesOut != 0;
						if (this._flavor == ZlibStreamFlavor.GZIP && !this._wantCompress)
						{
							flag = (this._z.AvailableBytesIn == 8 && this._z.AvailableBytesOut != 0);
						}
						if (flag)
						{
							goto Block_12;
						}
					}
					string text = (this._wantCompress ? "de" : "in") + "flating";
					if (this._z.Message == null)
					{
						throw new ZlibException(string.Format("{0}: (rc = {1})", text, num));
					}
					throw new ZlibException(text + ": " + this._z.Message);
					Block_12:
					this.Flush();
					if (this._flavor == ZlibStreamFlavor.GZIP)
					{
						if (!this._wantCompress)
						{
							throw new ZlibException("Writing with decompression is not supported.");
						}
						int crc32Result = this.crc.Crc32Result;
						this._stream.Write(BitConverter.GetBytes(crc32Result), 0, 4);
						int value = (int)(this.crc.TotalBytesRead & (long)((ulong)-1));
						this._stream.Write(BitConverter.GetBytes(value), 0, 4);
					}
				}
				else if (this._streamMode == ZlibBaseStream.StreamMode.Reader)
				{
					if (this._flavor == ZlibStreamFlavor.GZIP)
					{
						if (this._wantCompress)
						{
							throw new ZlibException("Reading with compression is not supported.");
						}
						if (this._z.TotalBytesOut != 0L)
						{
							byte[] array = new byte[8];
							if (this._z.AvailableBytesIn != 8)
							{
								Array.Copy(this._z.InputBuffer, this._z.NextIn, array, 0, this._z.AvailableBytesIn);
								int num2 = 8 - this._z.AvailableBytesIn;
								int num3 = this._stream.Read(array, this._z.AvailableBytesIn, num2);
								if (num2 != num3)
								{
									throw new ZlibException(string.Format("Protocol error. AvailableBytesIn={0}, expected 8", this._z.AvailableBytesIn + num3));
								}
							}
							else
							{
								Array.Copy(this._z.InputBuffer, this._z.NextIn, array, 0, array.Length);
							}
							int num4 = BitConverter.ToInt32(array, 0);
							int crc32Result2 = this.crc.Crc32Result;
							int num5 = BitConverter.ToInt32(array, 4);
							int num6 = (int)(this._z.TotalBytesOut & (long)((ulong)-1));
							if (crc32Result2 != num4)
							{
								throw new ZlibException(string.Format("Bad CRC32 in GZIP stream. (actual({0:X8})!=expected({1:X8}))", crc32Result2, num4));
							}
							if (num6 != num5)
							{
								throw new ZlibException(string.Format("Bad size in GZIP stream. (actual({0})!=expected({1}))", num6, num5));
							}
						}
					}
				}
			}
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0001D1B4 File Offset: 0x0001B3B4
		private void end()
		{
			if (this.z != null)
			{
				if (this._wantCompress)
				{
					this._z.EndDeflate();
				}
				else
				{
					this._z.EndInflate();
				}
				this._z = null;
			}
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x0001D218 File Offset: 0x0001B418
		public override void Close()
		{
			if (this._stream != null)
			{
				try
				{
					this.finish();
				}
				finally
				{
					this.end();
					if (!this._leaveOpen)
					{
						this._stream.Close();
					}
					this._stream = null;
				}
			}
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0001D288 File Offset: 0x0001B488
		public override void Flush()
		{
			this._stream.Flush();
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0001D298 File Offset: 0x0001B498
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0001D2A0 File Offset: 0x0001B4A0
		public override void SetLength(long value)
		{
			this._stream.SetLength(value);
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x0001D2B0 File Offset: 0x0001B4B0
		private string ReadZeroTerminatedString()
		{
			List<byte> list = new List<byte>();
			bool flag = false;
			for (;;)
			{
				int num = this._stream.Read(this._buf1, 0, 1);
				if (num != 1)
				{
					break;
				}
				if (this._buf1[0] == 0)
				{
					flag = true;
				}
				else
				{
					list.Add(this._buf1[0]);
				}
				if (flag)
				{
					goto Block_3;
				}
			}
			throw new ZlibException("Unexpected EOF reading GZIP header.");
			Block_3:
			byte[] array = list.ToArray();
			return GZipStream.iso8859dash1.GetString(array, 0, array.Length);
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0001D350 File Offset: 0x0001B550
		private int _ReadAndValidateGzipHeader()
		{
			int num = 0;
			byte[] array = new byte[10];
			int num2 = this._stream.Read(array, 0, array.Length);
			int result;
			if (num2 == 0)
			{
				result = 0;
			}
			else
			{
				if (num2 != 10)
				{
					throw new ZlibException("Not a valid GZIP stream.");
				}
				if (array[0] != 31 || array[1] != 139 || array[2] != 8)
				{
					throw new ZlibException("Bad GZIP header.");
				}
				int num3 = BitConverter.ToInt32(array, 4);
				this._GzipMtime = GZipStream._unixEpoch.AddSeconds((double)num3);
				num += num2;
				if ((array[3] & 4) == 4)
				{
					num2 = this._stream.Read(array, 0, 2);
					num += num2;
					short num4 = (short)((int)array[0] + (int)array[1] * 256);
					byte[] array2 = new byte[(int)num4];
					num2 = this._stream.Read(array2, 0, array2.Length);
					if (num2 != (int)num4)
					{
						throw new ZlibException("Unexpected end-of-file reading GZIP header.");
					}
					num += num2;
				}
				if ((array[3] & 8) == 8)
				{
					this._GzipFileName = this.ReadZeroTerminatedString();
				}
				if ((array[3] & 16) == 16)
				{
					this._GzipComment = this.ReadZeroTerminatedString();
				}
				if ((array[3] & 2) == 2)
				{
					this.Read(this._buf1, 0, 1);
				}
				result = num;
			}
			return result;
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0001D4DC File Offset: 0x0001B6DC
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._streamMode == ZlibBaseStream.StreamMode.Undefined)
			{
				if (!this._stream.CanRead)
				{
					throw new ZlibException("The stream is not readable.");
				}
				this._streamMode = ZlibBaseStream.StreamMode.Reader;
				this.z.AvailableBytesIn = 0;
				if (this._flavor == ZlibStreamFlavor.GZIP)
				{
					this._gzipHeaderByteCount = this._ReadAndValidateGzipHeader();
					if (this._gzipHeaderByteCount == 0)
					{
						return 0;
					}
				}
			}
			if (this._streamMode != ZlibBaseStream.StreamMode.Reader)
			{
				throw new ZlibException("Cannot Read after Writing.");
			}
			int result;
			if (count == 0)
			{
				result = 0;
			}
			else if (this.nomoreinput && this._wantCompress)
			{
				result = 0;
			}
			else
			{
				if (buffer == null)
				{
					throw new ArgumentNullException("buffer");
				}
				if (count < 0)
				{
					throw new ArgumentOutOfRangeException("count");
				}
				if (offset < buffer.GetLowerBound(0))
				{
					throw new ArgumentOutOfRangeException("offset");
				}
				if (offset + count > buffer.GetLength(0))
				{
					throw new ArgumentOutOfRangeException("count");
				}
				this._z.OutputBuffer = buffer;
				this._z.NextOut = offset;
				this._z.AvailableBytesOut = count;
				this._z.InputBuffer = this.workingBuffer;
				int num;
				for (;;)
				{
					if (this._z.AvailableBytesIn == 0 && !this.nomoreinput)
					{
						this._z.NextIn = 0;
						this._z.AvailableBytesIn = this._stream.Read(this._workingBuffer, 0, this._workingBuffer.Length);
						if (this._z.AvailableBytesIn == 0)
						{
							this.nomoreinput = true;
						}
					}
					num = (this._wantCompress ? this._z.Deflate(this._flushMode) : this._z.Inflate(this._flushMode));
					if (this.nomoreinput && num == -5)
					{
						break;
					}
					if (num != 0 && num != 1)
					{
						goto Block_20;
					}
					if ((this.nomoreinput || num == 1) && this._z.AvailableBytesOut == count)
					{
						goto Block_23;
					}
					if (this._z.AvailableBytesOut <= 0 || this.nomoreinput || num != 0)
					{
						goto IL_30B;
					}
				}
				return 0;
				Block_20:
				throw new ZlibException(string.Format("{0}flating:  rc={1}  msg={2}", this._wantCompress ? "de" : "in", num, this._z.Message));
				Block_23:
				IL_30B:
				if (this._z.AvailableBytesOut > 0)
				{
					if (num == 0 && this._z.AvailableBytesIn == 0)
					{
					}
					if (this.nomoreinput)
					{
						if (this._wantCompress)
						{
							num = this._z.Deflate(FlushType.Finish);
							if (num != 0 && num != 1)
							{
								throw new ZlibException(string.Format("Deflating:  rc={0}  msg={1}", num, this._z.Message));
							}
						}
					}
				}
				num = count - this._z.AvailableBytesOut;
				if (this.crc != null)
				{
					this.crc.SlurpBlock(buffer, offset, num);
				}
				result = num;
			}
			return result;
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x0001D8D8 File Offset: 0x0001BAD8
		public override bool CanRead
		{
			get
			{
				return this._stream.CanRead;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x0001D8FC File Offset: 0x0001BAFC
		public override bool CanSeek
		{
			get
			{
				return this._stream.CanSeek;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x0001D920 File Offset: 0x0001BB20
		public override bool CanWrite
		{
			get
			{
				return this._stream.CanWrite;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x0001D944 File Offset: 0x0001BB44
		public override long Length
		{
			get
			{
				return this._stream.Length;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x0001D968 File Offset: 0x0001BB68
		// (set) Token: 0x0600041D RID: 1053 RVA: 0x0001D970 File Offset: 0x0001BB70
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

		// Token: 0x0600041E RID: 1054 RVA: 0x0001D978 File Offset: 0x0001BB78
		public static void CompressString(string s, Stream compressor)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			try
			{
				compressor.Write(bytes, 0, bytes.Length);
			}
			finally
			{
				if (compressor != null)
				{
					((IDisposable)compressor).Dispose();
				}
			}
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x0001D9CC File Offset: 0x0001BBCC
		public static void CompressBuffer(byte[] b, Stream compressor)
		{
			try
			{
				compressor.Write(b, 0, b.Length);
			}
			finally
			{
				if (compressor != null)
				{
					((IDisposable)compressor).Dispose();
				}
			}
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x0001DA14 File Offset: 0x0001BC14
		public static string UncompressString(byte[] compressed, Stream decompressor)
		{
			byte[] array = new byte[1024];
			Encoding utf = Encoding.UTF8;
			string result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				try
				{
					int count;
					while ((count = decompressor.Read(array, 0, array.Length)) != 0)
					{
						memoryStream.Write(array, 0, count);
					}
				}
				finally
				{
					if (decompressor != null)
					{
						((IDisposable)decompressor).Dispose();
					}
				}
				memoryStream.Seek(0L, SeekOrigin.Begin);
				StreamReader streamReader = new StreamReader(memoryStream, utf);
				result = streamReader.ReadToEnd();
			}
			return result;
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0001DADC File Offset: 0x0001BCDC
		public static byte[] UncompressBuffer(byte[] compressed, Stream decompressor)
		{
			byte[] array = new byte[1024];
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				try
				{
					int count;
					while ((count = decompressor.Read(array, 0, array.Length)) != 0)
					{
						memoryStream.Write(array, 0, count);
					}
				}
				finally
				{
					if (decompressor != null)
					{
						((IDisposable)decompressor).Dispose();
					}
				}
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x040002A8 RID: 680
		protected internal ZlibCodec _z = null;

		// Token: 0x040002A9 RID: 681
		protected internal ZlibBaseStream.StreamMode _streamMode = ZlibBaseStream.StreamMode.Undefined;

		// Token: 0x040002AA RID: 682
		protected internal FlushType _flushMode;

		// Token: 0x040002AB RID: 683
		protected internal ZlibStreamFlavor _flavor;

		// Token: 0x040002AC RID: 684
		protected internal CompressionMode _compressionMode;

		// Token: 0x040002AD RID: 685
		protected internal CompressionLevel _level;

		// Token: 0x040002AE RID: 686
		protected internal bool _leaveOpen;

		// Token: 0x040002AF RID: 687
		protected internal byte[] _workingBuffer;

		// Token: 0x040002B0 RID: 688
		protected internal int _bufferSize = 16384;

		// Token: 0x040002B1 RID: 689
		protected internal byte[] _buf1 = new byte[1];

		// Token: 0x040002B2 RID: 690
		protected internal Stream _stream;

		// Token: 0x040002B3 RID: 691
		protected internal CompressionStrategy Strategy = CompressionStrategy.Default;

		// Token: 0x040002B4 RID: 692
		private CRC32 crc;

		// Token: 0x040002B5 RID: 693
		protected internal string _GzipFileName;

		// Token: 0x040002B6 RID: 694
		protected internal string _GzipComment;

		// Token: 0x040002B7 RID: 695
		protected internal DateTime _GzipMtime;

		// Token: 0x040002B8 RID: 696
		protected internal int _gzipHeaderByteCount;

		// Token: 0x040002B9 RID: 697
		private bool nomoreinput = false;

		// Token: 0x02000065 RID: 101
		internal enum StreamMode
		{
			// Token: 0x04000321 RID: 801
			Writer,
			// Token: 0x04000322 RID: 802
			Reader,
			// Token: 0x04000323 RID: 803
			Undefined
		}
	}
}
