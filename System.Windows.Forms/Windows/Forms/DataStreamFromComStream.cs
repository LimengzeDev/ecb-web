using System;
using System.IO;

namespace System.Windows.Forms
{
	// Token: 0x02000215 RID: 533
	internal class DataStreamFromComStream : Stream
	{
		// Token: 0x0600206A RID: 8298 RVA: 0x000A277A File Offset: 0x000A097A
		public DataStreamFromComStream(UnsafeNativeMethods.IStream comStream)
		{
			this.comStream = comStream;
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x0600206B RID: 8299 RVA: 0x000A2789 File Offset: 0x000A0989
		// (set) Token: 0x0600206C RID: 8300 RVA: 0x000A2794 File Offset: 0x000A0994
		public override long Position
		{
			get
			{
				return this.Seek(0L, SeekOrigin.Current);
			}
			set
			{
				this.Seek(value, SeekOrigin.Begin);
			}
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x0600206D RID: 8301 RVA: 0x0000E244 File Offset: 0x0000C444
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x0600206E RID: 8302 RVA: 0x0000E244 File Offset: 0x0000C444
		public override bool CanSeek
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x0600206F RID: 8303 RVA: 0x0000E244 File Offset: 0x0000C444
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06002070 RID: 8304 RVA: 0x000A27A0 File Offset: 0x000A09A0
		public override long Length
		{
			get
			{
				long position = this.Position;
				long num = this.Seek(0L, SeekOrigin.End);
				this.Position = position;
				return num - position;
			}
		}

		// Token: 0x06002071 RID: 8305 RVA: 0x000A27C8 File Offset: 0x000A09C8
		private unsafe int _Read(void* handle, int bytes)
		{
			return this.comStream.Read((IntPtr)handle, bytes);
		}

		// Token: 0x06002072 RID: 8306 RVA: 0x000A27DC File Offset: 0x000A09DC
		private unsafe int _Write(void* handle, int bytes)
		{
			return this.comStream.Write((IntPtr)handle, bytes);
		}

		// Token: 0x06002073 RID: 8307 RVA: 0x0000704A File Offset: 0x0000524A
		public override void Flush()
		{
		}

		// Token: 0x06002074 RID: 8308 RVA: 0x000A27F0 File Offset: 0x000A09F0
		public unsafe override int Read(byte[] buffer, int index, int count)
		{
			int result = 0;
			if (count > 0 && index >= 0 && count + index <= buffer.Length)
			{
				fixed (byte* ptr = buffer)
				{
					result = this._Read((void*)((byte*)ptr + index), count);
				}
			}
			return result;
		}

		// Token: 0x06002075 RID: 8309 RVA: 0x000A2836 File Offset: 0x000A0A36
		public override void SetLength(long value)
		{
			this.comStream.SetSize(value);
		}

		// Token: 0x06002076 RID: 8310 RVA: 0x000A2844 File Offset: 0x000A0A44
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.comStream.Seek(offset, (int)origin);
		}

		// Token: 0x06002077 RID: 8311 RVA: 0x000A2854 File Offset: 0x000A0A54
		public unsafe override void Write(byte[] buffer, int index, int count)
		{
			int num = 0;
			if (count > 0 && index >= 0 && count + index <= buffer.Length)
			{
				try
				{
					try
					{
						fixed (byte* ptr = buffer)
						{
							num = this._Write((void*)((byte*)ptr + index), count);
						}
					}
					finally
					{
						byte* ptr = null;
					}
				}
				catch
				{
				}
			}
			if (num < count)
			{
				throw new IOException(SR.GetString("DataStreamWrite"));
			}
		}

		// Token: 0x06002078 RID: 8312 RVA: 0x000A28D4 File Offset: 0x000A0AD4
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this.comStream != null)
				{
					try
					{
						this.comStream.Commit(0);
					}
					catch (Exception)
					{
					}
				}
				this.comStream = null;
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06002079 RID: 8313 RVA: 0x000A292C File Offset: 0x000A0B2C
		~DataStreamFromComStream()
		{
			this.Dispose(false);
		}

		// Token: 0x04000DFD RID: 3581
		private UnsafeNativeMethods.IStream comStream;
	}
}
