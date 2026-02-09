using System;

namespace NPOI.POIFS.Storage
{
	// Token: 0x02000328 RID: 808
	public class DataInputBlock
	{
		// Token: 0x06001E98 RID: 7832 RVA: 0x0006A16D File Offset: 0x0006836D
		internal DataInputBlock(byte[] data, int startOffset)
		{
			this._buf = data;
			this._readIndex = startOffset;
			this._maxIndex = this._buf.Length;
		}

		// Token: 0x06001E99 RID: 7833 RVA: 0x0006A191 File Offset: 0x00068391
		public int Available()
		{
			return this._maxIndex - this._readIndex;
		}

		// Token: 0x06001E9A RID: 7834 RVA: 0x0006A1A0 File Offset: 0x000683A0
		public int ReadUByte()
		{
			return (int)(this._buf[this._readIndex++] & byte.MaxValue);
		}

		// Token: 0x06001E9B RID: 7835 RVA: 0x0006A1CC File Offset: 0x000683CC
		public int ReadUshortLE()
		{
			int readIndex = this._readIndex;
			int num = (int)(this._buf[readIndex++] & byte.MaxValue);
			int num2 = (int)(this._buf[readIndex++] & byte.MaxValue);
			this._readIndex = readIndex;
			return (num2 << 8) + num;
		}

		// Token: 0x06001E9C RID: 7836 RVA: 0x0006A214 File Offset: 0x00068414
		public int ReadUshortLE(DataInputBlock prevBlock)
		{
			int num = prevBlock._buf.Length - 1;
			int num2 = (int)(prevBlock._buf[num++] & byte.MaxValue);
			int num3 = (int)(this._buf[this._readIndex++] & byte.MaxValue);
			return (num3 << 8) + num2;
		}

		// Token: 0x06001E9D RID: 7837 RVA: 0x0006A264 File Offset: 0x00068464
		public int ReadIntLE()
		{
			int readIndex = this._readIndex;
			int num = (int)(this._buf[readIndex++] & byte.MaxValue);
			int num2 = (int)(this._buf[readIndex++] & byte.MaxValue);
			int num3 = (int)(this._buf[readIndex++] & byte.MaxValue);
			int num4 = (int)(this._buf[readIndex++] & byte.MaxValue);
			this._readIndex = readIndex;
			return (num4 << 24) + (num3 << 16) + (num2 << 8) + num;
		}

		// Token: 0x06001E9E RID: 7838 RVA: 0x0006A2DC File Offset: 0x000684DC
		public int ReadIntLE(DataInputBlock prevBlock, int prevBlockAvailable)
		{
			byte[] array = new byte[4];
			this.ReadSpanning(prevBlock, prevBlockAvailable, array);
			int num = (int)(array[0] & byte.MaxValue);
			int num2 = (int)(array[1] & byte.MaxValue);
			int num3 = (int)(array[2] & byte.MaxValue);
			int num4 = (int)(array[3] & byte.MaxValue);
			return (num4 << 24) + (num3 << 16) + (num2 << 8) + num;
		}

		// Token: 0x06001E9F RID: 7839 RVA: 0x0006A334 File Offset: 0x00068534
		public long ReadLongLE()
		{
			int readIndex = this._readIndex;
			int num = (int)(this._buf[readIndex++] & byte.MaxValue);
			int num2 = (int)(this._buf[readIndex++] & byte.MaxValue);
			int num3 = (int)(this._buf[readIndex++] & byte.MaxValue);
			int num4 = (int)(this._buf[readIndex++] & byte.MaxValue);
			int num5 = (int)(this._buf[readIndex++] & byte.MaxValue);
			int num6 = (int)(this._buf[readIndex++] & byte.MaxValue);
			int num7 = (int)(this._buf[readIndex++] & byte.MaxValue);
			int num8 = (int)(this._buf[readIndex++] & byte.MaxValue);
			this._readIndex = readIndex;
			return ((long)num8 << 56) + ((long)num7 << 48) + ((long)num6 << 40) + ((long)num5 << 32) + ((long)num4 << 24) + (long)((long)num3 << 16) + (long)((long)num2 << 8) + (long)num;
		}

		// Token: 0x06001EA0 RID: 7840 RVA: 0x0006A41C File Offset: 0x0006861C
		public long ReadLongLE(DataInputBlock prevBlock, int prevBlockAvailable)
		{
			byte[] array = new byte[8];
			this.ReadSpanning(prevBlock, prevBlockAvailable, array);
			int num = (int)(array[0] & byte.MaxValue);
			int num2 = (int)(array[1] & byte.MaxValue);
			int num3 = (int)(array[2] & byte.MaxValue);
			int num4 = (int)(array[3] & byte.MaxValue);
			int num5 = (int)(array[4] & byte.MaxValue);
			int num6 = (int)(array[5] & byte.MaxValue);
			int num7 = (int)(array[6] & byte.MaxValue);
			int num8 = (int)(array[7] & byte.MaxValue);
			return ((long)num8 << 56) + ((long)num7 << 48) + ((long)num6 << 40) + ((long)num5 << 32) + ((long)num4 << 24) + (long)((long)num3 << 16) + (long)((long)num2 << 8) + (long)num;
		}

		// Token: 0x06001EA1 RID: 7841 RVA: 0x0006A4C0 File Offset: 0x000686C0
		private void ReadSpanning(DataInputBlock prevBlock, int prevBlockAvailable, byte[] buf)
		{
			Array.Copy(prevBlock._buf, prevBlock._readIndex, buf, 0, prevBlockAvailable);
			int num = buf.Length - prevBlockAvailable;
			Array.Copy(this._buf, 0, buf, prevBlockAvailable, num);
			this._readIndex = num;
		}

		// Token: 0x06001EA2 RID: 7842 RVA: 0x0006A4FD File Offset: 0x000686FD
		public void ReadFully(byte[] buf, int off, int len)
		{
			Array.Copy(this._buf, this._readIndex, buf, off, len);
			this._readIndex += len;
		}

		// Token: 0x04001113 RID: 4371
		private byte[] _buf;

		// Token: 0x04001114 RID: 4372
		private int _readIndex;

		// Token: 0x04001115 RID: 4373
		private int _maxIndex;
	}
}
