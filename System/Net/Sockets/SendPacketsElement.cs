using System;

namespace System.Net.Sockets
{
	// Token: 0x0200037A RID: 890
	public class SendPacketsElement
	{
		// Token: 0x06002121 RID: 8481 RVA: 0x0009EBC9 File Offset: 0x0009CDC9
		private SendPacketsElement()
		{
		}

		// Token: 0x06002122 RID: 8482 RVA: 0x0009EBD1 File Offset: 0x0009CDD1
		public SendPacketsElement(string filepath) : this(filepath, 0, 0, false)
		{
		}

		// Token: 0x06002123 RID: 8483 RVA: 0x0009EBDD File Offset: 0x0009CDDD
		public SendPacketsElement(string filepath, int offset, int count) : this(filepath, offset, count, false)
		{
		}

		// Token: 0x06002124 RID: 8484 RVA: 0x0009EBEC File Offset: 0x0009CDEC
		public SendPacketsElement(string filepath, int offset, int count, bool endOfPacket)
		{
			if (filepath == null)
			{
				throw new ArgumentNullException("filepath");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			this.Initialize(filepath, null, offset, count, UnsafeNclNativeMethods.OSSOCK.TransmitPacketsElementFlags.File, endOfPacket);
		}

		// Token: 0x06002125 RID: 8485 RVA: 0x0009EC38 File Offset: 0x0009CE38
		public SendPacketsElement(byte[] buffer) : this(buffer, 0, (buffer != null) ? buffer.Length : 0, false)
		{
		}

		// Token: 0x06002126 RID: 8486 RVA: 0x0009EC4C File Offset: 0x0009CE4C
		public SendPacketsElement(byte[] buffer, int offset, int count) : this(buffer, offset, count, false)
		{
		}

		// Token: 0x06002127 RID: 8487 RVA: 0x0009EC58 File Offset: 0x0009CE58
		public SendPacketsElement(byte[] buffer, int offset, int count, bool endOfPacket)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0 || offset > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0 || count > buffer.Length - offset)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			this.Initialize(null, buffer, offset, count, UnsafeNclNativeMethods.OSSOCK.TransmitPacketsElementFlags.Memory, endOfPacket);
		}

		// Token: 0x06002128 RID: 8488 RVA: 0x0009ECB2 File Offset: 0x0009CEB2
		private void Initialize(string filePath, byte[] buffer, int offset, int count, UnsafeNclNativeMethods.OSSOCK.TransmitPacketsElementFlags flags, bool endOfPacket)
		{
			this.m_FilePath = filePath;
			this.m_Buffer = buffer;
			this.m_Offset = offset;
			this.m_Count = count;
			this.m_Flags = flags;
			if (endOfPacket)
			{
				this.m_Flags |= UnsafeNclNativeMethods.OSSOCK.TransmitPacketsElementFlags.EndOfPacket;
			}
		}

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x06002129 RID: 8489 RVA: 0x0009ECEB File Offset: 0x0009CEEB
		public string FilePath
		{
			get
			{
				return this.m_FilePath;
			}
		}

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x0600212A RID: 8490 RVA: 0x0009ECF3 File Offset: 0x0009CEF3
		public byte[] Buffer
		{
			get
			{
				return this.m_Buffer;
			}
		}

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x0600212B RID: 8491 RVA: 0x0009ECFB File Offset: 0x0009CEFB
		public int Count
		{
			get
			{
				return this.m_Count;
			}
		}

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x0600212C RID: 8492 RVA: 0x0009ED03 File Offset: 0x0009CF03
		public int Offset
		{
			get
			{
				return this.m_Offset;
			}
		}

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x0600212D RID: 8493 RVA: 0x0009ED0B File Offset: 0x0009CF0B
		public bool EndOfPacket
		{
			get
			{
				return (this.m_Flags & UnsafeNclNativeMethods.OSSOCK.TransmitPacketsElementFlags.EndOfPacket) > UnsafeNclNativeMethods.OSSOCK.TransmitPacketsElementFlags.None;
			}
		}

		// Token: 0x04001E52 RID: 7762
		internal string m_FilePath;

		// Token: 0x04001E53 RID: 7763
		internal byte[] m_Buffer;

		// Token: 0x04001E54 RID: 7764
		internal int m_Offset;

		// Token: 0x04001E55 RID: 7765
		internal int m_Count;

		// Token: 0x04001E56 RID: 7766
		internal UnsafeNclNativeMethods.OSSOCK.TransmitPacketsElementFlags m_Flags;
	}
}
