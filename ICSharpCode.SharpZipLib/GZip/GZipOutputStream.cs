using System;
using System.IO;
using ICSharpCode.SharpZipLib.Checksums;
using ICSharpCode.SharpZipLib.Zip.Compression;
using ICSharpCode.SharpZipLib.Zip.Compression.Streams;

namespace ICSharpCode.SharpZipLib.GZip
{
	// Token: 0x02000029 RID: 41
	public class GZipOutputStream : DeflaterOutputStream
	{
		// Token: 0x0600013E RID: 318 RVA: 0x00009280 File Offset: 0x00008280
		public GZipOutputStream(Stream baseOutputStream) : this(baseOutputStream, 4096)
		{
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0000929C File Offset: 0x0000829C
		public GZipOutputStream(Stream baseOutputStream, int size) : base(baseOutputStream, new Deflater(-1, true), size)
		{
		}

		// Token: 0x06000140 RID: 320 RVA: 0x000092CC File Offset: 0x000082CC
		public void SetLevel(int level)
		{
			if (level < 1)
			{
				throw new ArgumentOutOfRangeException("level");
			}
			this.deflater_.SetLevel(level);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x000092F4 File Offset: 0x000082F4
		public int GetLevel()
		{
			return this.deflater_.GetLevel();
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0000930C File Offset: 0x0000830C
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this.state_ == GZipOutputStream.OutputState.Header)
			{
				this.WriteHeader();
			}
			if (this.state_ != GZipOutputStream.OutputState.Footer)
			{
				throw new InvalidOperationException("Write not permitted in current state");
			}
			this.crc.Update(buffer, offset, count);
			base.Write(buffer, offset, count);
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00009354 File Offset: 0x00008354
		public override void Close()
		{
			try
			{
				this.Finish();
			}
			finally
			{
				if (this.state_ != GZipOutputStream.OutputState.Closed)
				{
					this.state_ = GZipOutputStream.OutputState.Closed;
					if (base.IsStreamOwner)
					{
						this.baseOutputStream_.Close();
					}
				}
			}
		}

		// Token: 0x06000144 RID: 324 RVA: 0x000093AC File Offset: 0x000083AC
		public override void Finish()
		{
			if (this.state_ == GZipOutputStream.OutputState.Header)
			{
				this.WriteHeader();
			}
			if (this.state_ == GZipOutputStream.OutputState.Footer)
			{
				this.state_ = GZipOutputStream.OutputState.Finished;
				base.Finish();
				uint num = (uint)(this.deflater_.TotalIn & (long)((ulong)-1));
				uint num2 = (uint)(this.crc.Value & (long)((ulong)-1));
				byte[] array = new byte[]
				{
					(byte)num2,
					(byte)(num2 >> 8),
					(byte)(num2 >> 16),
					(byte)(num2 >> 24),
					(byte)num,
					(byte)(num >> 8),
					(byte)(num >> 16),
					(byte)(num >> 24)
				};
				this.baseOutputStream_.Write(array, 0, array.Length);
			}
		}

		// Token: 0x06000145 RID: 325 RVA: 0x0000945C File Offset: 0x0000845C
		private void WriteHeader()
		{
			if (this.state_ == GZipOutputStream.OutputState.Header)
			{
				this.state_ = GZipOutputStream.OutputState.Footer;
				int num = (int)((DateTime.Now.Ticks - new DateTime(1970, 1, 1).Ticks) / 10000000L);
				byte[] array = new byte[]
				{
					31,
					139,
					8,
					0,
					0,
					0,
					0,
					0,
					0,
					byte.MaxValue
				};
				array[4] = (byte)num;
				array[5] = (byte)(num >> 8);
				array[6] = (byte)(num >> 16);
				array[7] = (byte)(num >> 24);
				byte[] array2 = array;
				this.baseOutputStream_.Write(array2, 0, array2.Length);
			}
		}

		// Token: 0x040000A1 RID: 161
		protected Crc32 crc = new Crc32();

		// Token: 0x040000A2 RID: 162
		private GZipOutputStream.OutputState state_ = GZipOutputStream.OutputState.Header;

		// Token: 0x0200002A RID: 42
		private enum OutputState
		{
			// Token: 0x040000A4 RID: 164
			Header,
			// Token: 0x040000A5 RID: 165
			Footer,
			// Token: 0x040000A6 RID: 166
			Finished,
			// Token: 0x040000A7 RID: 167
			Closed
		}
	}
}
