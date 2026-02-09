using System;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x0200001C RID: 28
	public class Vector
	{
		// Token: 0x06000096 RID: 150 RVA: 0x00003F8A File Offset: 0x0000218A
		public Vector(byte[] data, int startOffset, short type)
		{
			this._type = type;
			this.Read(data, startOffset);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00003FA2 File Offset: 0x000021A2
		public Vector(short type)
		{
			this._type = type;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00003FB4 File Offset: 0x000021B4
		public int Read(byte[] data, int startOffset)
		{
			long @uint = LittleEndian.GetUInt(data, startOffset);
			int num = startOffset + 4;
			if (@uint > 2147483647L)
			{
				throw new InvalidOperationException("Vector is too long -- " + @uint);
			}
			int num2 = (int)@uint;
			this._values = new TypedPropertyValue[num2];
			if (this._type == 12)
			{
				for (int i = 0; i < num2; i++)
				{
					TypedPropertyValue typedPropertyValue = new TypedPropertyValue();
					num += typedPropertyValue.Read(data, num);
					this._values[i] = typedPropertyValue;
				}
			}
			else
			{
				for (int j = 0; j < num2; j++)
				{
					TypedPropertyValue typedPropertyValue2 = new TypedPropertyValue((int)this._type, null);
					num += typedPropertyValue2.ReadValue(data, num);
					this._values[j] = typedPropertyValue2;
				}
			}
			return num - startOffset;
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000099 RID: 153 RVA: 0x0000406A File Offset: 0x0000226A
		public TypedPropertyValue[] Values
		{
			get
			{
				return this._values;
			}
		}

		// Token: 0x0400004E RID: 78
		private short _type;

		// Token: 0x0400004F RID: 79
		private TypedPropertyValue[] _values;
	}
}
