using System;
using System.Globalization;
using System.IO;

namespace NPOI.Util
{
	// Token: 0x02000597 RID: 1431
	public class ShortField
	{
		// Token: 0x060030CD RID: 12493 RVA: 0x0009E5A0 File Offset: 0x0009C7A0
		public ShortField(int offset)
		{
			if (offset < 0)
			{
				throw new IndexOutOfRangeException("Illegal offset: " + offset);
			}
			this._offset = offset;
		}

		// Token: 0x060030CE RID: 12494 RVA: 0x0009E5C9 File Offset: 0x0009C7C9
		public ShortField(int offset, short value) : this(offset)
		{
			this._value = value;
		}

		// Token: 0x060030CF RID: 12495 RVA: 0x0009E5D9 File Offset: 0x0009C7D9
		public ShortField(int offset, byte[] data) : this(offset)
		{
			this.ReadFromBytes(data);
		}

		// Token: 0x060030D0 RID: 12496 RVA: 0x0009E5E9 File Offset: 0x0009C7E9
		public ShortField(int offset, short value, ref byte[] data) : this(offset)
		{
			this.Set(value, ref data);
		}

		// Token: 0x17000CFF RID: 3327
		// (get) Token: 0x060030D1 RID: 12497 RVA: 0x0009E5FA File Offset: 0x0009C7FA
		// (set) Token: 0x060030D2 RID: 12498 RVA: 0x0009E602 File Offset: 0x0009C802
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

		// Token: 0x060030D3 RID: 12499 RVA: 0x0009E60B File Offset: 0x0009C80B
		public void Set(short value, ref byte[] data)
		{
			this._value = value;
			this.WriteToBytes(data);
		}

		// Token: 0x060030D4 RID: 12500 RVA: 0x0009E61C File Offset: 0x0009C81C
		public void ReadFromBytes(byte[] data)
		{
			this._value = LittleEndian.GetShort(data, this._offset);
		}

		// Token: 0x060030D5 RID: 12501 RVA: 0x0009E630 File Offset: 0x0009C830
		public void ReadFromStream(Stream stream)
		{
			this._value = LittleEndian.ReadShort(stream);
		}

		// Token: 0x060030D6 RID: 12502 RVA: 0x0009E63E File Offset: 0x0009C83E
		public void WriteToBytes(byte[] data)
		{
			LittleEndian.PutShort(data, this._offset, this._value);
		}

		// Token: 0x060030D7 RID: 12503 RVA: 0x0009E652 File Offset: 0x0009C852
		public static void Write(int offset, short value, ref byte[] data)
		{
			LittleEndian.PutShort(data, offset, value);
		}

		// Token: 0x060030D8 RID: 12504 RVA: 0x0009E65D File Offset: 0x0009C85D
		public override string ToString()
		{
			return Convert.ToString(this._value, CultureInfo.CurrentCulture);
		}

		// Token: 0x04001809 RID: 6153
		private short _value;

		// Token: 0x0400180A RID: 6154
		private int _offset;
	}
}
