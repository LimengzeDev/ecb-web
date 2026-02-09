using System;
using System.IO;

namespace NPOI.Util
{
	// Token: 0x020000E8 RID: 232
	public class LongField
	{
		// Token: 0x060007F4 RID: 2036 RVA: 0x0001281D File Offset: 0x00010A1D
		public LongField(int offset)
		{
			if (offset < 0)
			{
				throw new IndexOutOfRangeException("Illegal offset: " + offset);
			}
			this._offset = offset;
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x00012846 File Offset: 0x00010A46
		public LongField(int offset, long value) : this(offset)
		{
			this.Value = value;
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x00012856 File Offset: 0x00010A56
		public LongField(int offset, byte[] data)
		{
			this._offset = offset;
			this.ReadFromBytes(data);
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x0001286C File Offset: 0x00010A6C
		public LongField(int offset, long value, byte[] data)
		{
			this._offset = offset;
			this.Set(value, data);
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x060007F8 RID: 2040 RVA: 0x00012883 File Offset: 0x00010A83
		// (set) Token: 0x060007F9 RID: 2041 RVA: 0x0001288B File Offset: 0x00010A8B
		public long Value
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

		// Token: 0x060007FA RID: 2042 RVA: 0x00012894 File Offset: 0x00010A94
		public void Set(long value, byte[] data)
		{
			this._value = value;
			this.WriteToBytes(data);
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x000128A4 File Offset: 0x00010AA4
		public void ReadFromBytes(byte[] data)
		{
			this._value = LittleEndian.GetLong(data, this._offset);
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x000128B8 File Offset: 0x00010AB8
		public void ReadFromStream(Stream stream)
		{
			this._value = LittleEndian.ReadLong(stream);
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x000128C6 File Offset: 0x00010AC6
		public void WriteToBytes(byte[] data)
		{
			LittleEndian.PutLong(data, this._offset, this._value);
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x000128DA File Offset: 0x00010ADA
		public override string ToString()
		{
			return Convert.ToString(this._value);
		}

		// Token: 0x04000345 RID: 837
		private long _value;

		// Token: 0x04000346 RID: 838
		private int _offset;
	}
}
