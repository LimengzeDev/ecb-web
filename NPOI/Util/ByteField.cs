using System;
using System.Globalization;
using System.IO;

namespace NPOI.Util
{
	// Token: 0x02000579 RID: 1401
	public class ByteField : FixedField
	{
		// Token: 0x06002F73 RID: 12147 RVA: 0x0009A31B File Offset: 0x0009851B
		public ByteField(int offset) : this(offset, 0)
		{
		}

		// Token: 0x06002F74 RID: 12148 RVA: 0x0009A325 File Offset: 0x00098525
		public ByteField(int offset, byte value)
		{
			if (offset < 0)
			{
				throw new IndexOutOfRangeException("offset cannot be negative");
			}
			this._offset = offset;
			this.Value = value;
		}

		// Token: 0x06002F75 RID: 12149 RVA: 0x0009A34A File Offset: 0x0009854A
		public ByteField(int offset, byte[] data) : this(offset)
		{
			this.ReadFromBytes(data);
		}

		// Token: 0x06002F76 RID: 12150 RVA: 0x0009A35A File Offset: 0x0009855A
		public ByteField(int offset, byte _value, byte[] data) : this(offset, _value)
		{
			this.WriteToBytes(data);
		}

		// Token: 0x17000CEE RID: 3310
		// (get) Token: 0x06002F77 RID: 12151 RVA: 0x0009A36B File Offset: 0x0009856B
		// (set) Token: 0x06002F78 RID: 12152 RVA: 0x0009A373 File Offset: 0x00098573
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

		// Token: 0x06002F79 RID: 12153 RVA: 0x0009A37C File Offset: 0x0009857C
		public virtual void ReadFromBytes(byte[] data)
		{
			this._value = data[this._offset];
		}

		// Token: 0x06002F7A RID: 12154 RVA: 0x0009A38C File Offset: 0x0009858C
		public virtual void ReadFromStream(Stream stream)
		{
			int num = stream.ReadByte();
			if (num < 0)
			{
				throw new BufferUnderflowException();
			}
			this._value = (byte)num;
		}

		// Token: 0x06002F7B RID: 12155 RVA: 0x0009A3B2 File Offset: 0x000985B2
		public virtual void Set(byte value, byte[] data)
		{
			this.Value = value;
			this.WriteToBytes(data);
		}

		// Token: 0x06002F7C RID: 12156 RVA: 0x0009A3C2 File Offset: 0x000985C2
		public override string ToString()
		{
			return Convert.ToString(this._value, CultureInfo.CurrentCulture);
		}

		// Token: 0x06002F7D RID: 12157 RVA: 0x0009A3D4 File Offset: 0x000985D4
		public virtual void WriteToBytes(byte[] data)
		{
			data[this._offset] = this._value;
		}

		// Token: 0x04001792 RID: 6034
		private const byte _default_value = 0;

		// Token: 0x04001793 RID: 6035
		private int _offset;

		// Token: 0x04001794 RID: 6036
		private byte _value;
	}
}
