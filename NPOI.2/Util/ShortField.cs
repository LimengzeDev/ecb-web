using System;
using System.IO;

namespace NPOI.Util
{
	// Token: 0x020002AF RID: 687
	public class ShortField
	{
		// Token: 0x0600191B RID: 6427 RVA: 0x000466F6 File Offset: 0x000448F6
		public ShortField(int offset)
		{
			if (offset < 0)
			{
				throw new IndexOutOfRangeException("Illegal offset: " + offset);
			}
			this._offset = offset;
		}

		// Token: 0x0600191C RID: 6428 RVA: 0x0004671F File Offset: 0x0004491F
		public ShortField(int offset, short value) : this(offset)
		{
			this._value = value;
		}

		// Token: 0x0600191D RID: 6429 RVA: 0x0004672F File Offset: 0x0004492F
		public ShortField(int offset, byte[] data)
		{
			this._offset = offset;
			this.ReadFromBytes(data);
		}

		// Token: 0x0600191E RID: 6430 RVA: 0x00046745 File Offset: 0x00044945
		public ShortField(int offset, short value, ref byte[] data)
		{
			this._offset = offset;
			this.Set(value, ref data);
		}

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x0600191F RID: 6431 RVA: 0x0004675C File Offset: 0x0004495C
		// (set) Token: 0x06001920 RID: 6432 RVA: 0x00046764 File Offset: 0x00044964
		public short Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x06001921 RID: 6433 RVA: 0x0004676D File Offset: 0x0004496D
		public void Set(short value, ref byte[] data)
		{
			this._value = value;
			this.WriteToBytes(data);
		}

		// Token: 0x06001922 RID: 6434 RVA: 0x0004677E File Offset: 0x0004497E
		public void ReadFromBytes(byte[] data)
		{
			this._value = LittleEndian.GetShort(data, this._offset);
		}

		// Token: 0x06001923 RID: 6435 RVA: 0x00046792 File Offset: 0x00044992
		public void ReadFromStream(Stream stream)
		{
			this._value = LittleEndian.ReadShort(stream);
		}

		// Token: 0x06001924 RID: 6436 RVA: 0x000467A0 File Offset: 0x000449A0
		public void WriteToBytes(byte[] data)
		{
			LittleEndian.PutShort(data, this._offset, this._value);
		}

		// Token: 0x06001925 RID: 6437 RVA: 0x000467B4 File Offset: 0x000449B4
		public override string ToString()
		{
			return Convert.ToString(this._value);
		}

		// Token: 0x04000BEC RID: 3052
		private short _value;

		// Token: 0x04000BED RID: 3053
		private int _offset;
	}
}
