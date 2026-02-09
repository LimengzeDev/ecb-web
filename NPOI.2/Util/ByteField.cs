using System;
using System.IO;

namespace NPOI.Util
{
	// Token: 0x0200015B RID: 347
	public class ByteField : FixedField
	{
		// Token: 0x06000D0F RID: 3343 RVA: 0x00021012 File Offset: 0x0001F212
		public ByteField(int offset) : this(offset, 0)
		{
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x0002101C File Offset: 0x0001F21C
		public ByteField(int offset, byte value)
		{
			if (offset < 0)
			{
				throw new IndexOutOfRangeException("offset cannot be negative");
			}
			this._offset = offset;
			this.Value = value;
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x00021041 File Offset: 0x0001F241
		public ByteField(int offset, byte[] data) : this(offset)
		{
			this.ReadFromBytes(data);
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x00021051 File Offset: 0x0001F251
		public ByteField(int offset, byte _value, byte[] data) : this(offset, _value)
		{
			this.WriteToBytes(data);
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000D13 RID: 3347 RVA: 0x00021062 File Offset: 0x0001F262
		// (set) Token: 0x06000D14 RID: 3348 RVA: 0x0002106A File Offset: 0x0001F26A
		public virtual byte Value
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

		// Token: 0x06000D15 RID: 3349 RVA: 0x00021073 File Offset: 0x0001F273
		public virtual void ReadFromBytes(byte[] data)
		{
			this._value = data[this._offset];
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x00021083 File Offset: 0x0001F283
		public virtual void ReadFromStream(Stream stream)
		{
			this._value = LittleEndian.ReadFromStream(stream, 1)[0];
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x00021094 File Offset: 0x0001F294
		public virtual void Set(byte value, byte[] data)
		{
			this.Value = value;
			this.WriteToBytes(data);
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x000210A4 File Offset: 0x0001F2A4
		public override string ToString()
		{
			return Convert.ToString(this._value);
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x000210B1 File Offset: 0x0001F2B1
		public virtual void WriteToBytes(byte[] data)
		{
			data[this._offset] = this._value;
		}

		// Token: 0x040004D9 RID: 1241
		private const byte _default_value = 0;

		// Token: 0x040004DA RID: 1242
		private int _offset;

		// Token: 0x040004DB RID: 1243
		private byte _value;
	}
}
