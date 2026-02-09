using System;
using System.IO;
using MySql.Data.MySqlClient;

namespace MySql.Data.Common
{
	// Token: 0x02000055 RID: 85
	internal class NamedPipeStream : Stream
	{
		// Token: 0x06000490 RID: 1168 RVA: 0x0001D8D4 File Offset: 0x0001C8D4
		public NamedPipeStream(string host, FileAccess mode)
		{
			this.Open(host, mode);
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x0001D8E4 File Offset: 0x0001C8E4
		public void Open(string host, FileAccess mode)
		{
			this._mode = mode;
			uint num = 0U;
			if ((mode & FileAccess.Read) > (FileAccess)0)
			{
				num |= 2147483648U;
			}
			if ((mode & FileAccess.Write) > (FileAccess)0)
			{
				num |= 1073741824U;
			}
			this.pipeHandle = NativeMethods.CreateFile(host, num, 0U, null, 3U, 0U, 0U);
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x0001D928 File Offset: 0x0001C928
		public override bool CanRead
		{
			get
			{
				return (this._mode & FileAccess.Read) > (FileAccess)0;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000493 RID: 1171 RVA: 0x0001D935 File Offset: 0x0001C935
		public override bool CanWrite
		{
			get
			{
				return (this._mode & FileAccess.Write) > (FileAccess)0;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x0001D942 File Offset: 0x0001C942
		public override bool CanSeek
		{
			get
			{
				throw new NotSupportedException(Resources.NamedPipeNoSeek);
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x0001D94E File Offset: 0x0001C94E
		public override long Length
		{
			get
			{
				throw new NotSupportedException(Resources.NamedPipeNoSeek);
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x0001D95A File Offset: 0x0001C95A
		// (set) Token: 0x06000497 RID: 1175 RVA: 0x0001D966 File Offset: 0x0001C966
		public override long Position
		{
			get
			{
				throw new NotSupportedException(Resources.NamedPipeNoSeek);
			}
			set
			{
			}
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x0001D968 File Offset: 0x0001C968
		public override void Flush()
		{
			if (this.pipeHandle != 0)
			{
				NativeMethods.FlushFileBuffers((IntPtr)this.pipeHandle);
			}
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x0001D984 File Offset: 0x0001C984
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer", Resources.BufferCannotBeNull);
			}
			if (buffer.Length < offset + count)
			{
				throw new ArgumentException(Resources.BufferNotLargeEnough);
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset", offset, Resources.OffsetCannotBeNegative);
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", count, Resources.CountCannotBeNegative);
			}
			if (!this.CanRead)
			{
				throw new NotSupportedException(Resources.StreamNoRead);
			}
			if (this.pipeHandle == 0)
			{
				throw new ObjectDisposedException("NamedPipeStream", Resources.StreamAlreadyClosed);
			}
			byte[] array = new byte[count];
			uint num;
			if (!NativeMethods.ReadFile((IntPtr)this.pipeHandle, array, (uint)count, out num, IntPtr.Zero))
			{
				this.Close();
				throw new MySqlException(Resources.ReadFromStreamFailed, true, null);
			}
			Array.Copy(array, 0, buffer, offset, (int)num);
			return (int)num;
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x0001DA58 File Offset: 0x0001CA58
		public override void Close()
		{
			if (this.pipeHandle != 0)
			{
				NativeMethods.CloseHandle((IntPtr)this.pipeHandle);
				this.pipeHandle = 0;
			}
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0001DA7A File Offset: 0x0001CA7A
		public override void SetLength(long length)
		{
			throw new NotSupportedException(Resources.NamedPipeNoSetLength);
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x0001DA88 File Offset: 0x0001CA88
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer", Resources.BufferCannotBeNull);
			}
			if (buffer.Length < offset + count)
			{
				throw new ArgumentException(Resources.BufferNotLargeEnough, "buffer");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset", offset, Resources.OffsetCannotBeNegative);
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", count, Resources.CountCannotBeNegative);
			}
			if (!this.CanWrite)
			{
				throw new NotSupportedException(Resources.StreamNoWrite);
			}
			if (this.pipeHandle == 0)
			{
				throw new ObjectDisposedException("NamedPipeStream", Resources.StreamAlreadyClosed);
			}
			uint num = 0U;
			bool flag;
			if (offset == 0 && count <= 65535)
			{
				flag = NativeMethods.WriteFile((IntPtr)this.pipeHandle, buffer, (uint)count, out num, IntPtr.Zero);
			}
			else
			{
				byte[] array = new byte[65535];
				flag = true;
				while (count != 0 && flag)
				{
					int num2 = Math.Min(count, 65535);
					Array.Copy(buffer, offset, array, 0, num2);
					uint num3;
					flag = NativeMethods.WriteFile((IntPtr)this.pipeHandle, array, (uint)num2, out num3, IntPtr.Zero);
					num += num3;
					count -= num2;
					offset += num2;
				}
			}
			if (!flag)
			{
				this.Close();
				throw new MySqlException(Resources.WriteToStreamFailed, true, null);
			}
			if ((ulong)num < (ulong)((long)count))
			{
				throw new IOException("Unable to write entire buffer to stream");
			}
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x0001DBC7 File Offset: 0x0001CBC7
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException(Resources.NamedPipeNoSeek);
		}

		// Token: 0x0400032D RID: 813
		private int pipeHandle;

		// Token: 0x0400032E RID: 814
		private FileAccess _mode;
	}
}
