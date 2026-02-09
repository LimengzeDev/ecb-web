using System;
using System.IO;
using System.Text;
using Ionic.Zlib;

namespace Ionic.Zip
{
	// Token: 0x02000005 RID: 5
	public class ZipInputStream : Stream
	{
		// Token: 0x06000040 RID: 64 RVA: 0x000029D0 File Offset: 0x00000BD0
		public ZipInputStream(Stream stream) : this(stream, false)
		{
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000029DC File Offset: 0x00000BDC
		public ZipInputStream(string fileName)
		{
			Stream stream = File.Open(fileName, FileMode.Open, FileAccess.Read, FileShare.Read);
			this._Init(stream, false, fileName);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002A08 File Offset: 0x00000C08
		public ZipInputStream(Stream stream, bool leaveOpen)
		{
			this._Init(stream, leaveOpen, null);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002A1C File Offset: 0x00000C1C
		private void _Init(Stream stream, bool leaveOpen, string name)
		{
			this._inputStream = stream;
			if (!this._inputStream.CanRead)
			{
				throw new ZipException("The stream must be readable.");
			}
			this._container = new ZipContainer(this);
			this._provisionalAlternateEncoding = Encoding.GetEncoding("IBM437");
			this._leaveUnderlyingStreamOpen = leaveOpen;
			this._findRequired = true;
			this._name = (name ?? "(stream)");
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002A8C File Offset: 0x00000C8C
		public override string ToString()
		{
			return string.Format("ZipInputStream::{0}(leaveOpen({1})))", this._name, this._leaveUnderlyingStreamOpen);
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00002AAC File Offset: 0x00000CAC
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00002AB4 File Offset: 0x00000CB4
		public Encoding ProvisionalAlternateEncoding
		{
			get
			{
				return this._provisionalAlternateEncoding;
			}
			set
			{
				this._provisionalAlternateEncoding = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002AC0 File Offset: 0x00000CC0
		// (set) Token: 0x06000048 RID: 72 RVA: 0x00002AC8 File Offset: 0x00000CC8
		public int CodecBufferSize { get; set; }

		// Token: 0x17000024 RID: 36
		// (set) Token: 0x06000049 RID: 73 RVA: 0x00002AD4 File Offset: 0x00000CD4
		public string Password
		{
			set
			{
				if (this._closed)
				{
					this._exceptionPending = true;
					throw new InvalidOperationException("The stream has been closed.");
				}
				this._password = value;
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002AFC File Offset: 0x00000CFC
		private void _SetupStream()
		{
			this._crcStream = this._currentEntry.InternalOpenReader(this._password);
			this._LeftToRead = this._crcStream.Length;
			this._needSetup = false;
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00002B30 File Offset: 0x00000D30
		internal Stream ReadStream
		{
			get
			{
				return this._inputStream;
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002B38 File Offset: 0x00000D38
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._closed)
			{
				this._exceptionPending = true;
				throw new InvalidOperationException("The stream has been closed.");
			}
			if (this._needSetup)
			{
				this._SetupStream();
			}
			if (this._LeftToRead == 0L)
			{
				return 0;
			}
			int count2 = (this._LeftToRead > (long)count) ? count : ((int)this._LeftToRead);
			int num = this._crcStream.Read(buffer, offset, count2);
			this._LeftToRead -= (long)num;
			if (this._LeftToRead == 0L)
			{
				int crc = this._crcStream.Crc;
				this._currentEntry.VerifyCrcAfterExtract(crc);
				this._inputStream.Seek(this._endOfEntry, SeekOrigin.Begin);
			}
			return num;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002BF8 File Offset: 0x00000DF8
		public ZipEntry GetNextEntry()
		{
			if (this._findRequired)
			{
				long num = SharedUtilities.FindSignature(this._inputStream, 67324752);
				if (num == -1L)
				{
					return null;
				}
				this._inputStream.Seek(-4L, SeekOrigin.Current);
			}
			this._currentEntry = ZipEntry.ReadEntry(this._container, !this._firstEntry);
			this._endOfEntry = this._inputStream.Position;
			this._firstEntry = true;
			this._needSetup = true;
			this._findRequired = false;
			return this._currentEntry;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002C88 File Offset: 0x00000E88
		protected override void Dispose(bool notCalledFromFinalizer)
		{
			if (this._closed)
			{
				return;
			}
			if (notCalledFromFinalizer)
			{
				if (this._exceptionPending)
				{
					return;
				}
				if (!this._leaveUnderlyingStreamOpen)
				{
					this._inputStream.Dispose();
				}
			}
			this._closed = true;
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00002CC8 File Offset: 0x00000EC8
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00002CCC File Offset: 0x00000ECC
		public override bool CanSeek
		{
			get
			{
				return this._inputStream.CanSeek;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00002CDC File Offset: 0x00000EDC
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00002CE0 File Offset: 0x00000EE0
		public override long Length
		{
			get
			{
				return this._inputStream.Length;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00002CF0 File Offset: 0x00000EF0
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00002D00 File Offset: 0x00000F00
		public override long Position
		{
			get
			{
				return this._inputStream.Position;
			}
			set
			{
				this.Seek(value, SeekOrigin.Begin);
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002D0C File Offset: 0x00000F0C
		public override void Flush()
		{
			throw new NotSupportedException("Flush");
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002D18 File Offset: 0x00000F18
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException("Write");
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002D24 File Offset: 0x00000F24
		public override long Seek(long offset, SeekOrigin origin)
		{
			this._findRequired = true;
			return this._inputStream.Seek(offset, origin);
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002D4C File Offset: 0x00000F4C
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x04000027 RID: 39
		private Stream _inputStream;

		// Token: 0x04000028 RID: 40
		private Encoding _provisionalAlternateEncoding;

		// Token: 0x04000029 RID: 41
		private ZipEntry _currentEntry;

		// Token: 0x0400002A RID: 42
		private bool _firstEntry;

		// Token: 0x0400002B RID: 43
		private bool _needSetup;

		// Token: 0x0400002C RID: 44
		private ZipContainer _container;

		// Token: 0x0400002D RID: 45
		private CrcCalculatorStream _crcStream;

		// Token: 0x0400002E RID: 46
		private long _LeftToRead;

		// Token: 0x0400002F RID: 47
		private string _password;

		// Token: 0x04000030 RID: 48
		private long _endOfEntry;

		// Token: 0x04000031 RID: 49
		private string _name;

		// Token: 0x04000032 RID: 50
		private bool _leaveUnderlyingStreamOpen;

		// Token: 0x04000033 RID: 51
		private bool _closed;

		// Token: 0x04000034 RID: 52
		private bool _findRequired;

		// Token: 0x04000035 RID: 53
		private bool _exceptionPending;
	}
}
