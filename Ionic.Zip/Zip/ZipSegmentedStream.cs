using System;
using System.IO;

namespace Ionic.Zip
{
	// Token: 0x02000006 RID: 6
	internal class ZipSegmentedStream : Stream, IDisposable
	{
		// Token: 0x06000059 RID: 89 RVA: 0x00002D54 File Offset: 0x00000F54
		private ZipSegmentedStream()
		{
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00002D5C File Offset: 0x00000F5C
		public static ZipSegmentedStream ForReading(string name, uint initialDiskNumber, uint maxDiskNumber)
		{
			ZipSegmentedStream zipSegmentedStream = new ZipSegmentedStream
			{
				rw = 1,
				CurrentSegment = initialDiskNumber,
				_maxDiskNumber = maxDiskNumber,
				_baseName = name
			};
			zipSegmentedStream._SetReadStream();
			return zipSegmentedStream;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002D98 File Offset: 0x00000F98
		public static ZipSegmentedStream ForWriting(string name, int maxSegmentSize)
		{
			ZipSegmentedStream zipSegmentedStream = new ZipSegmentedStream
			{
				rw = 2,
				CurrentSegment = 0U,
				_baseName = name,
				_maxSegmentSize = maxSegmentSize,
				_baseDir = Path.GetDirectoryName(name)
			};
			if (zipSegmentedStream._baseDir == "")
			{
				zipSegmentedStream._baseDir = ".";
			}
			zipSegmentedStream._SetWriteStream(0U);
			return zipSegmentedStream;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00002E04 File Offset: 0x00001004
		public static ZipSegmentedStream ForUpdate(string name, uint diskNumber)
		{
			ZipSegmentedStream zipSegmentedStream = new ZipSegmentedStream
			{
				rw = 3,
				CurrentSegment = diskNumber,
				_baseName = name,
				_maxSegmentSize = int.MaxValue
			};
			zipSegmentedStream._SetUpdateStream();
			return zipSegmentedStream;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00002E44 File Offset: 0x00001044
		private void _SetUpdateStream()
		{
			this._innerStream = new FileStream(this.CurrentName, FileMode.Open);
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00002E58 File Offset: 0x00001058
		// (set) Token: 0x0600005F RID: 95 RVA: 0x00002E60 File Offset: 0x00001060
		public bool ContiguousWrite { get; set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00002E6C File Offset: 0x0000106C
		// (set) Token: 0x06000061 RID: 97 RVA: 0x00002E74 File Offset: 0x00001074
		public uint CurrentSegment
		{
			get
			{
				return this._currentDiskNumber;
			}
			private set
			{
				this._currentDiskNumber = value;
				this._currentName = null;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00002E84 File Offset: 0x00001084
		public string CurrentName
		{
			get
			{
				if (this._currentName == null)
				{
					this._currentName = this._NameForSegment(this.CurrentSegment);
				}
				return this._currentName;
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00002EAC File Offset: 0x000010AC
		private string _NameForSegment(uint diskNumber)
		{
			return string.Format("{0}.z{1:D2}", Path.Combine(Path.GetDirectoryName(this._baseName), Path.GetFileNameWithoutExtension(this._baseName)), diskNumber + 1U);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002EDC File Offset: 0x000010DC
		public uint ComputeSegment(int length)
		{
			if (this._innerStream.Position + (long)length > (long)this._maxSegmentSize)
			{
				return this.CurrentSegment + 1U;
			}
			return this.CurrentSegment;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002F08 File Offset: 0x00001108
		public override string ToString()
		{
			return string.Format("{0}[{1}][{2}], pos=0x{3:X})", new object[]
			{
				"ZipSegmentedStream",
				this.CurrentName,
				(this.rw == 1) ? "Read" : ((this.rw == 2) ? "Write" : ((this.rw == 3) ? "Update" : "???")),
				this.Position
			});
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002F94 File Offset: 0x00001194
		public void ResetWriter()
		{
			this.CurrentSegment = 0U;
			this._SetWriteStream(0U);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00002FA4 File Offset: 0x000011A4
		private void _SetReadStream()
		{
			if (this._innerStream != null)
			{
				this._innerStream.Close();
			}
			if (this.CurrentSegment + 1U == this._maxDiskNumber)
			{
				this._currentName = this._baseName;
			}
			this._innerStream = File.OpenRead(this.CurrentName);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00002FFC File Offset: 0x000011FC
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this.rw != 1)
			{
				throw new ZipException("Stream Error: Cannot Read.");
			}
			int num = this._innerStream.Read(buffer, offset, count);
			int num2 = num;
			while (num2 != count)
			{
				if (this._innerStream.Position != this._innerStream.Length)
				{
					throw new ZipException(string.Format("Read error in file {0}", this.CurrentName));
				}
				if (this.CurrentSegment + 1U == this._maxDiskNumber)
				{
					return num;
				}
				this.CurrentSegment += 1U;
				this._SetReadStream();
				offset += num2;
				count -= num2;
				num2 = this._innerStream.Read(buffer, offset, count);
				num += num2;
			}
			return num;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000030B8 File Offset: 0x000012B8
		private void _SetWriteStream(uint increment)
		{
			if (this._innerStream != null)
			{
				this._innerStream.Close();
				if (File.Exists(this.CurrentName))
				{
					File.Delete(this.CurrentName);
				}
				File.Move(this._currentTempName, this.CurrentName);
			}
			if (increment > 0U)
			{
				this.CurrentSegment += increment;
			}
			SharedUtilities.CreateAndOpenUniqueTempFile(this._baseDir, out this._innerStream, out this._currentTempName);
			if (this.CurrentSegment == 0U)
			{
				this._innerStream.Write(BitConverter.GetBytes(134695760), 0, 4);
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000315C File Offset: 0x0000135C
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this.rw == 2)
			{
				if (this.ContiguousWrite)
				{
					if (this._innerStream.Position + (long)count > (long)this._maxSegmentSize)
					{
						this._SetWriteStream(1U);
					}
				}
				else
				{
					while (this._innerStream.Position + (long)count > (long)this._maxSegmentSize)
					{
						int num = this._maxSegmentSize - (int)this._innerStream.Position;
						this._innerStream.Write(buffer, offset, num);
						this._SetWriteStream(1U);
						count -= num;
						offset += num;
					}
				}
				this._innerStream.Write(buffer, offset, count);
				return;
			}
			if (this.rw == 3)
			{
				this._innerStream.Write(buffer, offset, count);
				return;
			}
			throw new ZipException("Stream Error: Cannot Write.");
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003228 File Offset: 0x00001428
		public long TruncateBackward(uint diskNumber, long offset)
		{
			if (this.rw != 2)
			{
				throw new ZipException("bad state.");
			}
			if (diskNumber == this.CurrentSegment)
			{
				return this._innerStream.Seek(offset, SeekOrigin.Begin);
			}
			if (this._innerStream != null)
			{
				this._innerStream.Close();
				if (File.Exists(this._currentTempName))
				{
					File.Delete(this._currentTempName);
				}
			}
			for (uint num = this.CurrentSegment - 1U; num > diskNumber; num -= 1U)
			{
				string path = this._NameForSegment(num);
				if (File.Exists(path))
				{
					File.Delete(path);
				}
			}
			this.CurrentSegment = diskNumber;
			for (int i = 0; i < 3; i++)
			{
				try
				{
					this._currentTempName = SharedUtilities.InternalGetTempFileName();
					File.Move(this.CurrentName, this._currentTempName);
				}
				catch (IOException)
				{
					if (i == 2)
					{
						throw;
					}
				}
			}
			this._innerStream = new FileStream(this._currentTempName, FileMode.Open);
			return this._innerStream.Seek(offset, SeekOrigin.Begin);
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00003344 File Offset: 0x00001544
		public override bool CanRead
		{
			get
			{
				return this.rw == 1 && this._innerStream.CanRead;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00003360 File Offset: 0x00001560
		public override bool CanSeek
		{
			get
			{
				return this._innerStream.CanSeek;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00003370 File Offset: 0x00001570
		public override bool CanWrite
		{
			get
			{
				return this.rw == 2 && this._innerStream.CanWrite;
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x0000338C File Offset: 0x0000158C
		public override void Flush()
		{
			this._innerStream.Flush();
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000070 RID: 112 RVA: 0x0000339C File Offset: 0x0000159C
		public override long Length
		{
			get
			{
				return this._innerStream.Length;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000071 RID: 113 RVA: 0x000033AC File Offset: 0x000015AC
		// (set) Token: 0x06000072 RID: 114 RVA: 0x000033BC File Offset: 0x000015BC
		public override long Position
		{
			get
			{
				return this._innerStream.Position;
			}
			set
			{
				this._innerStream.Position = value;
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000033CC File Offset: 0x000015CC
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this._innerStream.Seek(offset, origin);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000033EC File Offset: 0x000015EC
		public override void SetLength(long value)
		{
			if (this.rw != 2)
			{
				throw new NotImplementedException();
			}
			this._innerStream.SetLength(value);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x0000340C File Offset: 0x0000160C
		void IDisposable.Dispose()
		{
			this.Close();
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00003414 File Offset: 0x00001614
		public override void Close()
		{
			if (this._innerStream != null)
			{
				this._innerStream.Close();
				this._innerStream = null;
				if (this.rw == 2)
				{
					if (File.Exists(this.CurrentName))
					{
						File.Delete(this.CurrentName);
					}
					if (File.Exists(this._currentTempName))
					{
						File.Move(this._currentTempName, this.CurrentName);
					}
				}
			}
			base.Close();
		}

		// Token: 0x04000037 RID: 55
		private int rw;

		// Token: 0x04000038 RID: 56
		private string _baseName;

		// Token: 0x04000039 RID: 57
		private string _baseDir;

		// Token: 0x0400003A RID: 58
		private string _currentName;

		// Token: 0x0400003B RID: 59
		private string _currentTempName;

		// Token: 0x0400003C RID: 60
		private uint _currentDiskNumber;

		// Token: 0x0400003D RID: 61
		private uint _maxDiskNumber;

		// Token: 0x0400003E RID: 62
		private int _maxSegmentSize;

		// Token: 0x0400003F RID: 63
		private Stream _innerStream;
	}
}
