using System;

namespace NPOI.Util
{
	// Token: 0x02000586 RID: 1414
	public class LittleEndianByteArrayInputStream : ILittleEndianInput
	{
		// Token: 0x06003000 RID: 12288 RVA: 0x0009C5A3 File Offset: 0x0009A7A3
		public LittleEndianByteArrayInputStream(byte[] buf, int startOffset, int maxReadLen)
		{
			this._buf = buf;
			this._ReadIndex = startOffset;
			this._endIndex = startOffset + maxReadLen;
		}

		// Token: 0x06003001 RID: 12289 RVA: 0x0009C5C2 File Offset: 0x0009A7C2
		public LittleEndianByteArrayInputStream(byte[] buf, int startOffset) : this(buf, startOffset, buf.Length - startOffset)
		{
		}

		// Token: 0x06003002 RID: 12290 RVA: 0x0009C5D1 File Offset: 0x0009A7D1
		public LittleEndianByteArrayInputStream(byte[] buf) : this(buf, 0, buf.Length)
		{
		}

		// Token: 0x06003003 RID: 12291 RVA: 0x0009C5DE File Offset: 0x0009A7DE
		public int Available()
		{
			return this._endIndex - this._ReadIndex;
		}

		// Token: 0x06003004 RID: 12292 RVA: 0x0009C5ED File Offset: 0x0009A7ED
		private void CheckPosition(int i)
		{
			if (i > this._endIndex - this._ReadIndex)
			{
				throw new RuntimeException("Buffer overrun");
			}
		}

		// Token: 0x06003005 RID: 12293 RVA: 0x0009C60A File Offset: 0x0009A80A
		public int GetReadIndex()
		{
			return this._ReadIndex;
		}

		// Token: 0x06003006 RID: 12294 RVA: 0x0009C614 File Offset: 0x0009A814
		public int ReadByte()
		{
			this.CheckPosition(1);
			return (int)this._buf[this._ReadIndex++];
		}

		// Token: 0x06003007 RID: 12295 RVA: 0x0009C640 File Offset: 0x0009A840
		public int ReadInt()
		{
			this.CheckPosition(4);
			int readIndex = this._ReadIndex;
			int num = (int)(this._buf[readIndex++] & byte.MaxValue);
			int num2 = (int)(this._buf[readIndex++] & byte.MaxValue);
			int num3 = (int)(this._buf[readIndex++] & byte.MaxValue);
			int num4 = (int)(this._buf[readIndex++] & byte.MaxValue);
			this._ReadIndex = readIndex;
			return (num4 << 24) + (num3 << 16) + (num2 << 8) + num;
		}

		// Token: 0x06003008 RID: 12296 RVA: 0x0009C6C0 File Offset: 0x0009A8C0
		public long ReadLong()
		{
			this.CheckPosition(8);
			int readIndex = this._ReadIndex;
			int num = (int)(this._buf[readIndex++] & byte.MaxValue);
			int num2 = (int)(this._buf[readIndex++] & byte.MaxValue);
			int num3 = (int)(this._buf[readIndex++] & byte.MaxValue);
			int num4 = (int)(this._buf[readIndex++] & byte.MaxValue);
			int num5 = (int)(this._buf[readIndex++] & byte.MaxValue);
			int num6 = (int)(this._buf[readIndex++] & byte.MaxValue);
			int num7 = (int)(this._buf[readIndex++] & byte.MaxValue);
			int num8 = (int)(this._buf[readIndex++] & byte.MaxValue);
			this._ReadIndex = readIndex;
			return ((long)num8 << 56) + ((long)num7 << 48) + ((long)num6 << 40) + ((long)num5 << 32) + ((long)num4 << 24) + (long)((long)num3 << 16) + (long)((long)num2 << 8) + (long)num;
		}

		// Token: 0x06003009 RID: 12297 RVA: 0x0009C7AF File Offset: 0x0009A9AF
		public short ReadShort()
		{
			return (short)this.ReadUShort();
		}

		// Token: 0x0600300A RID: 12298 RVA: 0x0009C7B8 File Offset: 0x0009A9B8
		public int ReadUByte()
		{
			this.CheckPosition(1);
			return (int)(this._buf[this._ReadIndex++] & byte.MaxValue);
		}

		// Token: 0x0600300B RID: 12299 RVA: 0x0009C7EC File Offset: 0x0009A9EC
		public int ReadUShort()
		{
			this.CheckPosition(2);
			int readIndex = this._ReadIndex;
			int num = (int)(this._buf[readIndex++] & byte.MaxValue);
			int num2 = (int)(this._buf[readIndex++] & byte.MaxValue);
			this._ReadIndex = readIndex;
			return (num2 << 8) + num;
		}

		// Token: 0x0600300C RID: 12300 RVA: 0x0009C839 File Offset: 0x0009AA39
		public void ReadFully(byte[] buf, int off, int len)
		{
			this.CheckPosition(len);
			Array.Copy(this._buf, this._ReadIndex, buf, off, len);
			this._ReadIndex += len;
		}

		// Token: 0x0600300D RID: 12301 RVA: 0x0009C864 File Offset: 0x0009AA64
		public void ReadFully(byte[] buf)
		{
			this.ReadFully(buf, 0, buf.Length);
		}

		// Token: 0x0600300E RID: 12302 RVA: 0x0009C871 File Offset: 0x0009AA71
		public double ReadDouble()
		{
			return BitConverter.Int64BitsToDouble(this.ReadLong());
		}

		// Token: 0x040017E5 RID: 6117
		private byte[] _buf;

		// Token: 0x040017E6 RID: 6118
		private int _endIndex;

		// Token: 0x040017E7 RID: 6119
		private int _ReadIndex;
	}
}
