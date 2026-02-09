using System;
using System.Runtime.InteropServices;

namespace Ionic.Zlib
{
	// Token: 0x02000057 RID: 87
	[Guid("ebc25cf6-9120-4283-b972-0e5520d0000D")]
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	public sealed class ZlibCodec
	{
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x0001DB88 File Offset: 0x0001BD88
		public int Adler32
		{
			get
			{
				return (int)this._Adler32;
			}
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0001DBA8 File Offset: 0x0001BDA8
		public ZlibCodec()
		{
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0001DBCC File Offset: 0x0001BDCC
		public ZlibCodec(CompressionMode mode)
		{
			if (mode == CompressionMode.Compress)
			{
				int num = this.InitializeDeflate();
				if (num != 0)
				{
					throw new ZlibException("Cannot initialize for deflate.");
				}
			}
			else
			{
				if (mode != CompressionMode.Decompress)
				{
					throw new ZlibException("Invalid ZlibStreamFlavor.");
				}
				int num = this.InitializeInflate();
				if (num != 0)
				{
					throw new ZlibException("Cannot initialize for inflate.");
				}
			}
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0001DC6C File Offset: 0x0001BE6C
		public int InitializeInflate()
		{
			return this.InitializeInflate(this.WindowBits);
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0001DC94 File Offset: 0x0001BE94
		public int InitializeInflate(bool expectRfc1950Header)
		{
			return this.InitializeInflate(this.WindowBits, expectRfc1950Header);
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0001DCBC File Offset: 0x0001BEBC
		public int InitializeInflate(int windowBits)
		{
			this.WindowBits = windowBits;
			return this.InitializeInflate(windowBits, true);
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0001DCE4 File Offset: 0x0001BEE4
		public int InitializeInflate(int windowBits, bool expectRfc1950Header)
		{
			this.WindowBits = windowBits;
			if (this.dstate != null)
			{
				throw new ZlibException("You may not call InitializeInflate() after calling InitializeDeflate().");
			}
			this.istate = new InflateManager(expectRfc1950Header);
			return this.istate.Initialize(this, windowBits);
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0001DD38 File Offset: 0x0001BF38
		public int Inflate(FlushType flush)
		{
			if (this.istate == null)
			{
				throw new ZlibException("No Inflate State!");
			}
			return this.istate.Inflate(flush);
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0001DD7C File Offset: 0x0001BF7C
		public int EndInflate()
		{
			if (this.istate == null)
			{
				throw new ZlibException("No Inflate State!");
			}
			int result = this.istate.End();
			this.istate = null;
			return result;
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0001DDC8 File Offset: 0x0001BFC8
		public int SyncInflate()
		{
			if (this.istate == null)
			{
				throw new ZlibException("No Inflate State!");
			}
			return this.istate.Sync();
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0001DE0C File Offset: 0x0001C00C
		public int InitializeDeflate()
		{
			return this._InternalInitializeDeflate(true);
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0001DE2C File Offset: 0x0001C02C
		public int InitializeDeflate(CompressionLevel level)
		{
			this.CompressLevel = level;
			return this._InternalInitializeDeflate(true);
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0001DE54 File Offset: 0x0001C054
		public int InitializeDeflate(CompressionLevel level, bool wantRfc1950Header)
		{
			this.CompressLevel = level;
			return this._InternalInitializeDeflate(wantRfc1950Header);
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0001DE7C File Offset: 0x0001C07C
		public int InitializeDeflate(CompressionLevel level, int bits)
		{
			this.CompressLevel = level;
			this.WindowBits = bits;
			return this._InternalInitializeDeflate(true);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0001DEAC File Offset: 0x0001C0AC
		public int InitializeDeflate(CompressionLevel level, int bits, bool wantRfc1950Header)
		{
			this.CompressLevel = level;
			this.WindowBits = bits;
			return this._InternalInitializeDeflate(wantRfc1950Header);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0001DEDC File Offset: 0x0001C0DC
		private int _InternalInitializeDeflate(bool wantRfc1950Header)
		{
			if (this.istate != null)
			{
				throw new ZlibException("You may not call InitializeDeflate() after calling InitializeInflate().");
			}
			this.dstate = new DeflateManager();
			this.dstate.WantRfc1950HeaderBytes = wantRfc1950Header;
			return this.dstate.Initialize(this, this.CompressLevel, this.WindowBits, this.Strategy);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0001DF48 File Offset: 0x0001C148
		public int Deflate(FlushType flush)
		{
			if (this.dstate == null)
			{
				throw new ZlibException("No Deflate State!");
			}
			return this.dstate.Deflate(flush);
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0001DF8C File Offset: 0x0001C18C
		public int EndDeflate()
		{
			if (this.dstate == null)
			{
				throw new ZlibException("No Deflate State!");
			}
			this.dstate = null;
			return 0;
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0001DFCC File Offset: 0x0001C1CC
		public void ResetDeflate()
		{
			if (this.dstate == null)
			{
				throw new ZlibException("No Deflate State!");
			}
			this.dstate.Reset();
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0001E008 File Offset: 0x0001C208
		public int SetDeflateParams(CompressionLevel level, CompressionStrategy strategy)
		{
			if (this.dstate == null)
			{
				throw new ZlibException("No Deflate State!");
			}
			return this.dstate.SetParams(level, strategy);
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0001E04C File Offset: 0x0001C24C
		public int SetDictionary(byte[] dictionary)
		{
			int result;
			if (this.istate != null)
			{
				result = this.istate.SetDictionary(dictionary);
			}
			else
			{
				if (this.dstate == null)
				{
					throw new ZlibException("No Inflate or Deflate state!");
				}
				result = this.dstate.SetDictionary(dictionary);
			}
			return result;
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0001E0B0 File Offset: 0x0001C2B0
		internal void flush_pending()
		{
			int num = this.dstate.pendingCount;
			if (num > this.AvailableBytesOut)
			{
				num = this.AvailableBytesOut;
			}
			if (num != 0)
			{
				if (this.dstate.pending.Length <= this.dstate.nextPending || this.OutputBuffer.Length <= this.NextOut || this.dstate.pending.Length < this.dstate.nextPending + num || this.OutputBuffer.Length < this.NextOut + num)
				{
					throw new ZlibException(string.Format("Invalid State. (pending.Length={0}, pendingCount={1})", this.dstate.pending.Length, this.dstate.pendingCount));
				}
				Array.Copy(this.dstate.pending, this.dstate.nextPending, this.OutputBuffer, this.NextOut, num);
				this.NextOut += num;
				this.dstate.nextPending += num;
				this.TotalBytesOut += (long)num;
				this.AvailableBytesOut -= num;
				this.dstate.pendingCount -= num;
				if (this.dstate.pendingCount == 0)
				{
					this.dstate.nextPending = 0;
				}
			}
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x0001E240 File Offset: 0x0001C440
		internal int read_buf(byte[] buf, int start, int size)
		{
			int num = this.AvailableBytesIn;
			if (num > size)
			{
				num = size;
			}
			int result;
			if (num == 0)
			{
				result = 0;
			}
			else
			{
				this.AvailableBytesIn -= num;
				if (this.dstate.WantRfc1950HeaderBytes)
				{
					this._Adler32 = Adler.Adler32(this._Adler32, this.InputBuffer, this.NextIn, num);
				}
				Array.Copy(this.InputBuffer, this.NextIn, buf, start, num);
				this.NextIn += num;
				this.TotalBytesIn += (long)num;
				result = num;
			}
			return result;
		}

		// Token: 0x040002BA RID: 698
		public byte[] InputBuffer;

		// Token: 0x040002BB RID: 699
		public int NextIn;

		// Token: 0x040002BC RID: 700
		public int AvailableBytesIn;

		// Token: 0x040002BD RID: 701
		public long TotalBytesIn;

		// Token: 0x040002BE RID: 702
		public byte[] OutputBuffer;

		// Token: 0x040002BF RID: 703
		public int NextOut;

		// Token: 0x040002C0 RID: 704
		public int AvailableBytesOut;

		// Token: 0x040002C1 RID: 705
		public long TotalBytesOut;

		// Token: 0x040002C2 RID: 706
		public string Message;

		// Token: 0x040002C3 RID: 707
		internal DeflateManager dstate;

		// Token: 0x040002C4 RID: 708
		internal InflateManager istate;

		// Token: 0x040002C5 RID: 709
		internal uint _Adler32;

		// Token: 0x040002C6 RID: 710
		public CompressionLevel CompressLevel = CompressionLevel.Default;

		// Token: 0x040002C7 RID: 711
		public int WindowBits = 15;

		// Token: 0x040002C8 RID: 712
		public CompressionStrategy Strategy = CompressionStrategy.Default;
	}
}
