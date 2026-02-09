using System;
using System.Globalization;
using System.IO;

namespace NPOI.Util
{
	// Token: 0x0200058E RID: 1422
	public class LongField
	{
		// Token: 0x06003068 RID: 12392 RVA: 0x0009D743 File Offset: 0x0009B943
		public LongField(int offset)
		{
			if (offset < 0)
			{
				throw new IndexOutOfRangeException("Illegal offset: " + offset);
			}
			this._offset = offset;
		}

		// Token: 0x06003069 RID: 12393 RVA: 0x0009D76C File Offset: 0x0009B96C
		public LongField(int offset, long value) : this(offset)
		{
			this.Value = value;
		}

		// Token: 0x0600306A RID: 12394 RVA: 0x0009D77C File Offset: 0x0009B97C
		public LongField(int offset, byte[] data) : this(offset)
		{
			this.ReadFromBytes(data);
		}

		// Token: 0x0600306B RID: 12395 RVA: 0x0009D78C File Offset: 0x0009B98C
		public LongField(int offset, long value, byte[] data) : this(offset)
		{
			this.Set(value, data);
		}

		// Token: 0x17000CF9 RID: 3321
		// (get) Token: 0x0600306C RID: 12396 RVA: 0x0009D79D File Offset: 0x0009B99D
		// (set) Token: 0x0600306D RID: 12397 RVA: 0x0009D7A5 File Offset: 0x0009B9A5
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

		// Token: 0x0600306E RID: 12398 RVA: 0x0009D7AE File Offset: 0x0009B9AE
		public void Set(long value, byte[] data)
		{
			this._value = value;
			this.WriteToBytes(data);
		}

		// Token: 0x0600306F RID: 12399 RVA: 0x0009D7BE File Offset: 0x0009B9BE
		public void ReadFromBytes(byte[] data)
		{
			this._value = LittleEndian.GetLong(data, this._offset);
		}

		// Token: 0x06003070 RID: 12400 RVA: 0x0009D7D2 File Offset: 0x0009B9D2
		public void ReadFromStream(Stream stream)
		{
			this._value = LittleEndian.ReadLong(stream);
		}

		// Token: 0x06003071 RID: 12401 RVA: 0x0009D7E0 File Offset: 0x0009B9E0
		public void WriteToBytes(byte[] data)
		{
			LittleEndian.PutLong(data, this._offset, this._value);
		}

		// Token: 0x06003072 RID: 12402 RVA: 0x0009D7F4 File Offset: 0x0009B9F4
		public static void Write(int offset, long value, byte[] data)
		{
			LittleEndian.PutLong(data, offset, value);
		}

		// Token: 0x06003073 RID: 12403 RVA: 0x0009D7FE File Offset: 0x0009B9FE
		public override string ToString()
		{
			return Convert.ToString(this._value, CultureInfo.CurrentCulture);
		}

		// Token: 0x040017F4 RID: 6132
		private long _value;

		// Token: 0x040017F5 RID: 6133
		private int _offset;
	}
}
