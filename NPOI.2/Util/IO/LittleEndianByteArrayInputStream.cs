using System;

namespace NPOI.Util.IO
{
	// Token: 0x02000122 RID: 290
	public class LittleEndianByteArrayInputStream : LittleEndianInput
	{
		// Token: 0x06000A3C RID: 2620 RVA: 0x00017C40 File Offset: 0x00015E40
		public LittleEndianByteArrayInputStream(byte[] buf, int startOffset, int maxReadLen)
		{
			this._buf = buf;
			this._ReadIndex = startOffset;
			this._endIndex = startOffset + maxReadLen;
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x00017C5F File Offset: 0x00015E5F
		public LittleEndianByteArrayInputStream(byte[] buf, int startOffset) : this(buf, startOffset, buf.Length - startOffset)
		{
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x00017C6E File Offset: 0x00015E6E
		public LittleEndianByteArrayInputStream(byte[] buf) : this(buf, 0, buf.Length)
		{
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x00017C7B File Offset: 0x00015E7B
		public int Available()
		{
			return this._endIndex - this._ReadIndex;
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x00017C8A File Offset: 0x00015E8A
		private void CheckPosition(int i)
		{
			if (i > this._endIndex - this._ReadIndex)
			{
				throw new Exception("Buffer overrun");
			}
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x00017CA7 File Offset: 0x00015EA7
		public int GetReadIndex()
		{
			return this._ReadIndex;
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x00017CB0 File Offset: 0x00015EB0
		public int ReadByte()
		{
			this.CheckPosition(1);
			return (int)this._buf[this._ReadIndex++];
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x00017CDC File Offset: 0x00015EDC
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

		// Token: 0x06000A44 RID: 2628 RVA: 0x00017D5C File Offset: 0x00015F5C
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

		// Token: 0x06000A45 RID: 2629 RVA: 0x00017E4B File Offset: 0x0001604B
		public short ReadShort()
		{
			return (short)this.ReadUShort();
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x00017E54 File Offset: 0x00016054
		public int ReadUByte()
		{
			this.CheckPosition(1);
			return (int)(this._buf[this._ReadIndex++] & byte.MaxValue);
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x00017E88 File Offset: 0x00016088
		public int ReadUShort()
		{
			this.CheckPosition(2);
			int readIndex = this._ReadIndex;
			int num = (int)(this._buf[readIndex++] & byte.MaxValue);
			int num2 = (int)(this._buf[readIndex++] & byte.MaxValue);
			this._ReadIndex = readIndex;
			return (num2 << 8) + num;
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x00017ED5 File Offset: 0x000160D5
		public void ReadFully(byte[] buf, int off, int len)
		{
			this.CheckPosition(len);
			Array.Copy(this._buf, this._ReadIndex, this._buf, off, len);
			this._ReadIndex += len;
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x00017F05 File Offset: 0x00016105
		public void ReadFully(byte[] buf)
		{
			this.ReadFully(buf, 0, buf.Length);
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x00017F12 File Offset: 0x00016112
		public double ReadDouble()
		{
			return BitConverter.Int64BitsToDouble(this.ReadLong());
		}

		// Token: 0x04000405 RID: 1029
		private byte[] _buf;

		// Token: 0x04000406 RID: 1030
		private int _endIndex;

		// Token: 0x04000407 RID: 1031
		private int _ReadIndex;
	}
}
