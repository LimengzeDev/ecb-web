using System;
using System.IO;

namespace NPOI.Util
{
	// Token: 0x02000374 RID: 884
	public class ULongField
	{
		// Token: 0x060020AC RID: 8364 RVA: 0x0005EE34 File Offset: 0x0005D034
		public ULongField(int offset)
		{
			if (offset < 0)
			{
				throw new IndexOutOfRangeException("Illegal offset: " + offset);
			}
			this._offset = offset;
		}

		// Token: 0x060020AD RID: 8365 RVA: 0x0005EE5D File Offset: 0x0005D05D
		public ULongField(int offset, ulong value) : this(offset)
		{
			this.Value = value;
		}

		// Token: 0x060020AE RID: 8366 RVA: 0x0005EE6D File Offset: 0x0005D06D
		public ULongField(int offset, byte[] data)
		{
			this._offset = offset;
			this.ReadFromBytes(data);
		}

		// Token: 0x060020AF RID: 8367 RVA: 0x0005EE83 File Offset: 0x0005D083
		public ULongField(int offset, ulong value, byte[] data)
		{
			this._offset = offset;
			this.Set(value, data);
		}

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x060020B0 RID: 8368 RVA: 0x0005EE9A File Offset: 0x0005D09A
		// (set) Token: 0x060020B1 RID: 8369 RVA: 0x0005EEA2 File Offset: 0x0005D0A2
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

		// Token: 0x060020B2 RID: 8370 RVA: 0x0005EEAB File Offset: 0x0005D0AB
		public void Set(ulong value, byte[] data)
		{
			this._value = value;
			this.WriteToBytes(data);
		}

		// Token: 0x060020B3 RID: 8371 RVA: 0x0005EEBB File Offset: 0x0005D0BB
		public void ReadFromBytes(byte[] data)
		{
			this._value = LittleEndian.GetULong(data, this._offset);
		}

		// Token: 0x060020B4 RID: 8372 RVA: 0x0005EECF File Offset: 0x0005D0CF
		public void ReadFromStream(Stream stream)
		{
			this._value = LittleEndian.ReadULong(stream);
		}

		// Token: 0x060020B5 RID: 8373 RVA: 0x0005EEDD File Offset: 0x0005D0DD
		public void WriteToBytes(byte[] data)
		{
			LittleEndian.PutULong(data, this._offset, this._value);
		}

		// Token: 0x060020B6 RID: 8374 RVA: 0x0005EEF1 File Offset: 0x0005D0F1
		public override string ToString()
		{
			return Convert.ToString(this._value);
		}

		// Token: 0x04000FB2 RID: 4018
		private ulong _value;

		// Token: 0x04000FB3 RID: 4019
		private int _offset;
	}
}
