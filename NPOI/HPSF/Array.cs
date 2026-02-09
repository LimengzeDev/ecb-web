using System;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x0200000A RID: 10
	public class Array
	{
		// Token: 0x0600004E RID: 78 RVA: 0x00002FB8 File Offset: 0x000011B8
		public Array()
		{
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00002FC0 File Offset: 0x000011C0
		public Array(byte[] data, int offset)
		{
			this.Read(data, offset);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002FD4 File Offset: 0x000011D4
		public int Read(byte[] data, int startOffset)
		{
			this._header = new Array.ArrayHeader(data, startOffset);
			int num = startOffset + this._header.Size;
			long numberOfScalarValues = this._header.NumberOfScalarValues;
			if (numberOfScalarValues > 2147483647L)
			{
				throw new InvalidOperationException("Sorry, but POI can't store array of properties with size of " + numberOfScalarValues + " in memory");
			}
			int num2 = (int)numberOfScalarValues;
			this._values = new TypedPropertyValue[num2];
			int type = this._header._type;
			if (type == 12)
			{
				for (int i = 0; i < num2; i++)
				{
					TypedPropertyValue typedPropertyValue = new TypedPropertyValue();
					num += typedPropertyValue.Read(data, num);
				}
			}
			else
			{
				for (int j = 0; j < num2; j++)
				{
					TypedPropertyValue typedPropertyValue2 = new TypedPropertyValue(type, null);
					num += typedPropertyValue2.ReadValuePadded(data, num);
				}
			}
			return num - startOffset;
		}

		// Token: 0x04000026 RID: 38
		private Array.ArrayHeader _header;

		// Token: 0x04000027 RID: 39
		private TypedPropertyValue[] _values;

		// Token: 0x0200000B RID: 11
		internal class ArrayDimension
		{
			// Token: 0x06000051 RID: 81 RVA: 0x0000309B File Offset: 0x0000129B
			public ArrayDimension(byte[] data, int offset)
			{
				this._size = LittleEndian.GetUInt(data, offset);
				this._indexOffset = LittleEndian.GetInt(data, offset + 4);
			}

			// Token: 0x04000028 RID: 40
			public const int SIZE = 8;

			// Token: 0x04000029 RID: 41
			private int _indexOffset;

			// Token: 0x0400002A RID: 42
			internal long _size;
		}

		// Token: 0x0200000C RID: 12
		internal class ArrayHeader
		{
			// Token: 0x06000052 RID: 82 RVA: 0x000030C0 File Offset: 0x000012C0
			public ArrayHeader(byte[] data, int startOffset)
			{
				this._type = LittleEndian.GetInt(data, startOffset);
				int num = startOffset + 4;
				long @uint = LittleEndian.GetUInt(data, num);
				num += 4;
				if (1L > @uint || @uint > 31L)
				{
					throw new IllegalPropertySetDataException("Array dimension number " + @uint + " is not in [1; 31] range");
				}
				int num2 = (int)@uint;
				this._dimensions = new Array.ArrayDimension[num2];
				for (int i = 0; i < num2; i++)
				{
					this._dimensions[i] = new Array.ArrayDimension(data, num);
					num += 8;
				}
			}

			// Token: 0x17000010 RID: 16
			// (get) Token: 0x06000053 RID: 83 RVA: 0x00003148 File Offset: 0x00001348
			public long NumberOfScalarValues
			{
				get
				{
					long num = 1L;
					foreach (Array.ArrayDimension arrayDimension in this._dimensions)
					{
						num *= arrayDimension._size;
					}
					return num;
				}
			}

			// Token: 0x17000011 RID: 17
			// (get) Token: 0x06000054 RID: 84 RVA: 0x0000317B File Offset: 0x0000137B
			public int Size
			{
				get
				{
					return 8 + this._dimensions.Length * 8;
				}
			}

			// Token: 0x17000012 RID: 18
			// (get) Token: 0x06000055 RID: 85 RVA: 0x00003189 File Offset: 0x00001389
			public int Type
			{
				get
				{
					return this._type;
				}
			}

			// Token: 0x0400002B RID: 43
			private Array.ArrayDimension[] _dimensions;

			// Token: 0x0400002C RID: 44
			internal int _type;
		}
	}
}
