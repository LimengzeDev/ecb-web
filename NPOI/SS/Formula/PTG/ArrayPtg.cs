using System;
using System.Text;
using NPOI.SS.Formula.Constant;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004DE RID: 1246
	public class ArrayPtg : Ptg
	{
		// Token: 0x06002B3B RID: 11067 RVA: 0x0008BB43 File Offset: 0x00089D43
		private ArrayPtg(int reserved0, int reserved1, int reserved2, int nColumns, int nRows, object[] arrayValues)
		{
			this._reserved0Int = reserved0;
			this._reserved1Short = reserved1;
			this._reserved2Byte = reserved2;
			this._nColumns = nColumns;
			this._nRows = nRows;
			this._arrayValues = arrayValues;
		}

		// Token: 0x06002B3C RID: 11068 RVA: 0x0008BB78 File Offset: 0x00089D78
		public ArrayPtg(object[][] values2d)
		{
			int num = values2d[0].Length;
			int num2 = values2d.Length;
			this._nColumns = (int)((short)num);
			this._nRows = (int)((short)num2);
			object[] array = new object[this._nColumns * this._nRows];
			for (int i = 0; i < num2; i++)
			{
				object[] array2 = values2d[i];
				for (int j = 0; j < num; j++)
				{
					array[this.GetValueIndex(j, i)] = array2[j];
				}
			}
			this._arrayValues = array;
			this._reserved0Int = 0;
			this._reserved1Short = 0;
			this._reserved2Byte = 0;
		}

		// Token: 0x06002B3D RID: 11069 RVA: 0x0008BC08 File Offset: 0x00089E08
		public object[][] GetTokenArrayValues()
		{
			if (this._arrayValues == null)
			{
				throw new InvalidOperationException("array values not read yet");
			}
			object[][] array = new object[this._nRows][];
			for (int i = 0; i < this._nRows; i++)
			{
				array[i] = new object[this._nColumns];
				for (int j = 0; j < this._nColumns; j++)
				{
					array[i][j] = this._arrayValues[this.GetValueIndex(j, i)];
				}
			}
			return array;
		}

		// Token: 0x17000C0A RID: 3082
		// (get) Token: 0x06002B3E RID: 11070 RVA: 0x0008BC79 File Offset: 0x00089E79
		public override bool IsBaseToken
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002B3F RID: 11071 RVA: 0x0008BC7C File Offset: 0x00089E7C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder("[ArrayPtg]\n");
			stringBuilder.Append("columns = ").Append(this.ColumnCount).Append("\n");
			stringBuilder.Append("rows = ").Append(this.RowCount).Append("\n");
			for (int i = 0; i < this.ColumnCount; i++)
			{
				for (int j = 0; j < this.RowCount; j++)
				{
					object value = this._arrayValues.GetValue(this.GetValueIndex(i, j));
					stringBuilder.Append("[").Append(i).Append("][").Append(j).Append("] = ").Append(value).Append("\n");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002B40 RID: 11072 RVA: 0x0008BD50 File Offset: 0x00089F50
		public int GetValueIndex(int colIx, int rowIx)
		{
			if (colIx < 0 || colIx >= this._nColumns)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Specified colIx (",
					colIx,
					") is outside the allowed range (0..",
					this._nColumns - 1,
					")"
				}));
			}
			if (rowIx < 0 || rowIx >= this._nRows)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Specified rowIx (",
					rowIx,
					") is outside the allowed range (0..",
					this._nRows - 1,
					")"
				}));
			}
			return rowIx * this._nColumns + colIx;
		}

		// Token: 0x06002B41 RID: 11073 RVA: 0x0008BE09 File Offset: 0x0008A009
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(32 + base.PtgClass));
			out1.WriteInt(this._reserved0Int);
			out1.WriteShort(this._reserved1Short);
			out1.WriteByte(this._reserved2Byte);
		}

		// Token: 0x06002B42 RID: 11074 RVA: 0x0008BE3E File Offset: 0x0008A03E
		public int WriteTokenValueBytes(ILittleEndianOutput out1)
		{
			out1.WriteByte(this._nColumns - 1);
			out1.WriteShort(this._nRows - 1);
			ConstantValueParser.Encode(out1, this._arrayValues);
			return 3 + ConstantValueParser.GetEncodedSize(this._arrayValues);
		}

		// Token: 0x17000C0B RID: 3083
		// (get) Token: 0x06002B43 RID: 11075 RVA: 0x0008BE75 File Offset: 0x0008A075
		public int RowCount
		{
			get
			{
				return this._nRows;
			}
		}

		// Token: 0x17000C0C RID: 3084
		// (get) Token: 0x06002B44 RID: 11076 RVA: 0x0008BE7D File Offset: 0x0008A07D
		public int ColumnCount
		{
			get
			{
				return this._nColumns;
			}
		}

		// Token: 0x17000C0D RID: 3085
		// (get) Token: 0x06002B45 RID: 11077 RVA: 0x0008BE88 File Offset: 0x0008A088
		public override int Size
		{
			get
			{
				int num = 11;
				return num + ConstantValueParser.GetEncodedSize(this._arrayValues);
			}
		}

		// Token: 0x06002B46 RID: 11078 RVA: 0x0008BEA8 File Offset: 0x0008A0A8
		public override string ToFormulaString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{");
			for (int i = 0; i < this.RowCount; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(";");
				}
				for (int j = 0; j < this.ColumnCount; j++)
				{
					if (j > 0)
					{
						stringBuilder.Append(",");
					}
					object value = this._arrayValues.GetValue(this.GetValueIndex(j, i));
					stringBuilder.Append(ArrayPtg.GetConstantText(value));
				}
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}

		// Token: 0x06002B47 RID: 11079 RVA: 0x0008BF3C File Offset: 0x0008A13C
		private static string GetConstantText(object o)
		{
			if (o == null)
			{
				return "";
			}
			if (o is string)
			{
				return "\"" + (string)o + "\"";
			}
			if (o is double || o is double)
			{
				return NumberToTextConverter.ToText((double)o);
			}
			if (o is bool || o is bool)
			{
				return ((bool)o).ToString().ToUpper();
			}
			if (o is ErrorConstant)
			{
				return ((ErrorConstant)o).Text;
			}
			throw new ArgumentException("Unexpected constant class (" + o.GetType().Name + ")");
		}

		// Token: 0x17000C0E RID: 3086
		// (get) Token: 0x06002B48 RID: 11080 RVA: 0x0008BFE3 File Offset: 0x0008A1E3
		public override byte DefaultOperandClass
		{
			get
			{
				return 64;
			}
		}

		// Token: 0x04001420 RID: 5152
		public const byte sid = 32;

		// Token: 0x04001421 RID: 5153
		private const int RESERVED_FIELD_LEN = 7;

		// Token: 0x04001422 RID: 5154
		public const int PLAIN_TOKEN_SIZE = 8;

		// Token: 0x04001423 RID: 5155
		private int _reserved0Int;

		// Token: 0x04001424 RID: 5156
		private int _reserved1Short;

		// Token: 0x04001425 RID: 5157
		private int _reserved2Byte;

		// Token: 0x04001426 RID: 5158
		private int _nColumns;

		// Token: 0x04001427 RID: 5159
		private int _nRows;

		// Token: 0x04001428 RID: 5160
		private object[] _arrayValues;

		// Token: 0x020004DF RID: 1247
		public class Initial : Ptg
		{
			// Token: 0x06002B49 RID: 11081 RVA: 0x0008BFE7 File Offset: 0x0008A1E7
			public Initial(ILittleEndianInput in1)
			{
				this._reserved0 = in1.ReadInt();
				this._reserved1 = in1.ReadUShort();
				this._reserved2 = in1.ReadUByte();
			}

			// Token: 0x06002B4A RID: 11082 RVA: 0x0008C013 File Offset: 0x0008A213
			private static Exception Invalid()
			{
				throw new InvalidOperationException("This object is a partially initialised tArray, and cannot be used as a Ptg");
			}

			// Token: 0x17000C0F RID: 3087
			// (get) Token: 0x06002B4B RID: 11083 RVA: 0x0008C01F File Offset: 0x0008A21F
			public override byte DefaultOperandClass
			{
				get
				{
					throw ArrayPtg.Initial.Invalid();
				}
			}

			// Token: 0x17000C10 RID: 3088
			// (get) Token: 0x06002B4C RID: 11084 RVA: 0x0008C026 File Offset: 0x0008A226
			public override int Size
			{
				get
				{
					return 8;
				}
			}

			// Token: 0x17000C11 RID: 3089
			// (get) Token: 0x06002B4D RID: 11085 RVA: 0x0008C029 File Offset: 0x0008A229
			public override bool IsBaseToken
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06002B4E RID: 11086 RVA: 0x0008C02C File Offset: 0x0008A22C
			public override string ToFormulaString()
			{
				throw ArrayPtg.Initial.Invalid();
			}

			// Token: 0x06002B4F RID: 11087 RVA: 0x0008C033 File Offset: 0x0008A233
			public override void Write(ILittleEndianOutput out1)
			{
				throw ArrayPtg.Initial.Invalid();
			}

			// Token: 0x06002B50 RID: 11088 RVA: 0x0008C03C File Offset: 0x0008A23C
			public ArrayPtg FinishReading(ILittleEndianInput in1)
			{
				int num = in1.ReadUByte();
				short num2 = in1.ReadShort();
				num++;
				num2 += 1;
				int nValues = (int)num2 * num;
				object[] arrayValues = ConstantValueParser.Parse(in1, nValues);
				return new ArrayPtg(this._reserved0, this._reserved1, this._reserved2, num, (int)num2, arrayValues)
				{
					PtgClass = base.PtgClass
				};
			}

			// Token: 0x04001429 RID: 5161
			private int _reserved0;

			// Token: 0x0400142A RID: 5162
			private int _reserved1;

			// Token: 0x0400142B RID: 5163
			private int _reserved2;
		}
	}
}
