using System;
using System.IO;

namespace NPOI.Util
{
	// Token: 0x0200059C RID: 1436
	[Obsolete]
	public class ULongField
	{
		// Token: 0x0600311F RID: 12575 RVA: 0x0009F74A File Offset: 0x0009D94A
		public ULongField(int offset)
		{
			if (offset < 0)
			{
				throw new IndexOutOfRangeException("Illegal offset: " + offset);
			}
			this._offset = offset;
		}

		// Token: 0x06003120 RID: 12576 RVA: 0x0009F773 File Offset: 0x0009D973
		public ULongField(int offset, ulong value) : this(offset)
		{
			this.Value = value;
		}

		// Token: 0x06003121 RID: 12577 RVA: 0x0009F783 File Offset: 0x0009D983
		public ULongField(int offset, byte[] data)
		{
			this._offset = offset;
			this.ReadFromBytes(data);
		}

		// Token: 0x06003122 RID: 12578 RVA: 0x0009F799 File Offset: 0x0009D999
		public ULongField(int offset, ulong value, byte[] data)
		{
			this._offset = offset;
			this.Set(value, data);
		}

		// Token: 0x17000D01 RID: 3329
		// (get) Token: 0x06003123 RID: 12579 RVA: 0x0009F7B0 File Offset: 0x0009D9B0
		// (set) Token: 0x06003124 RID: 12580 RVA: 0x0009F7B8 File Offset: 0x0009D9B8
		public ulong Value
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

		// Token: 0x06003125 RID: 12581 RVA: 0x0009F7C1 File Offset: 0x0009D9C1
		public void Set(ulong value, byte[] data)
		{
			this._value = value;
			this.WriteToBytes(data);
		}

		// Token: 0x06003126 RID: 12582 RVA: 0x0009F7D1 File Offset: 0x0009D9D1
		public void ReadFromBytes(byte[] data)
		{
			this._value = LittleEndian.GetULong(data, this._offset);
		}

		// Token: 0x06003127 RID: 12583 RVA: 0x0009F7E5 File Offset: 0x0009D9E5
		public void ReadFromStream(Stream stream)
		{
			this._value = LittleEndian.ReadULong(stream);
		}

		// Token: 0x06003128 RID: 12584 RVA: 0x0009F7F3 File Offset: 0x0009D9F3
		public void WriteToBytes(byte[] data)
		{
			LittleEndian.PutULong(data, this._offset, this._value);
		}

		// Token: 0x06003129 RID: 12585 RVA: 0x0009F807 File Offset: 0x0009DA07
		public override string ToString()
		{
			return Convert.ToString(this._value);
		}

		// Token: 0x0400181A RID: 6170
		private ulong _value;

		// Token: 0x0400181B RID: 6171
		private int _offset;
	}
}
