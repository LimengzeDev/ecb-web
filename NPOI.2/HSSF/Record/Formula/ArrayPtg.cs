using System;
using System.Text;
using NPOI.HSSF.Record.Constant;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000308 RID: 776
	public class ArrayPtg : Ptg
	{
		// Token: 0x06001C73 RID: 7283 RVA: 0x00051214 File Offset: 0x0004F414
		public ArrayPtg(LittleEndianInput in1)
		{
			this.field_1_reserved = new byte[7];
			for (int i = 0; i < 7; i++)
			{
				this.field_1_reserved[i] = (byte)in1.ReadByte();
			}
		}

		// Token: 0x06001C74 RID: 7284 RVA: 0x00051250 File Offset: 0x0004F450
		public ArrayPtg(object[][] values2d)
		{
			int num = values2d[0].Length;
			int num2 = values2d.Length;
			this.token_1_columns = (short)num;
			this.token_2_rows = (short)num2;
			object[] array = new object[(int)(this.token_1_columns * this.token_2_rows)];
			for (int i = 0; i < num2; i++)
			{
				object[] array2 = values2d[i];
				for (int j = 0; j < num; j++)
				{
					array[this.GetValueIndex(j, i)] = array2[j];
				}
			}
			this.token_3_arrayValues = array;
			this.field_1_reserved = ArrayPtg.DEFAULT_RESERVED_DATA;
		}

		// Token: 0x06001C75 RID: 7285 RVA: 0x000512D3 File Offset: 0x0004F4D3
		public object[] GetTokenArrayValues()
		{
			return (object[])this.token_3_arrayValues.Clone();
		}

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x06001C76 RID: 7286 RVA: 0x000512E5 File Offset: 0x0004F4E5
		public override bool IsBaseToken
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001C77 RID: 7287 RVA: 0x000512E8 File Offset: 0x0004F4E8
		public void ReadTokenValues(LittleEndianInput in1)
		{
			short num = (short)in1.ReadUByte();
			short num2 = in1.ReadShort();
			num += 1;
			num2 += 1;
			this.token_1_columns = num;
			this.token_2_rows = num2;
			int nValues = (int)(num2 * num);
			this.token_3_arrayValues = ConstantValueParser.Parse(in1, nValues);
		}

		// Token: 0x06001C78 RID: 7288 RVA: 0x00051330 File Offset: 0x0004F530
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder("[ArrayPtg]\n");
			stringBuilder.Append("columns = ").Append(this.ColumnCount).Append("\n");
			stringBuilder.Append("rows = ").Append(this.RowCount).Append("\n");
			for (int i = 0; i < (int)this.ColumnCount; i++)
			{
				for (int j = 0; j < (int)this.RowCount; j++)
				{
					object value = this.token_3_arrayValues.GetValue(this.GetValueIndex(i, j));
					stringBuilder.Append("[").Append(i).Append("][").Append(j).Append("] = ").Append(value).Append("\n");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001C79 RID: 7289 RVA: 0x00051404 File Offset: 0x0004F604
		public int GetValueIndex(int colIx, int rowIx)
		{
			if (colIx < 0 || colIx >= (int)this.token_1_columns)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Specified colIx (",
					colIx,
					") is outside the allowed range (0..",
					(int)(this.token_1_columns - 1),
					")"
				}));
			}
			if (rowIx < 0 || rowIx >= (int)this.token_2_rows)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Specified rowIx (",
					rowIx,
					") is outside the allowed range (0..",
					(int)(this.token_2_rows - 1),
					")"
				}));
			}
			return rowIx + (int)this.token_2_rows * colIx;
		}

		// Token: 0x06001C7A RID: 7290 RVA: 0x000514BD File Offset: 0x0004F6BD
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(32 + base.PtgClass));
			out1.Write(this.field_1_reserved);
		}

		// Token: 0x06001C7B RID: 7291 RVA: 0x000514DA File Offset: 0x0004F6DA
		public override void WriteBytes(byte[] data, int offset)
		{
			LittleEndian.PutByte(data, offset, (int)(32 + base.PtgClass));
			Array.Copy(this.field_1_reserved, 0, data, offset + 1, 7);
		}

		// Token: 0x06001C7C RID: 7292 RVA: 0x000514FD File Offset: 0x0004F6FD
		public int WriteTokenValueBytes(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(this.token_1_columns - 1));
			out1.WriteShort((int)(this.token_2_rows - 1));
			ConstantValueParser.Encode(out1, this.token_3_arrayValues);
			return 3 + ConstantValueParser.GetEncodedSize(this.token_3_arrayValues);
		}

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x06001C7D RID: 7293 RVA: 0x00051534 File Offset: 0x0004F734
		public short RowCount
		{
			get
			{
				return this.token_2_rows;
			}
		}

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x06001C7E RID: 7294 RVA: 0x0005153C File Offset: 0x0004F73C
		public short ColumnCount
		{
			get
			{
				return this.token_1_columns;
			}
		}

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x06001C7F RID: 7295 RVA: 0x00051544 File Offset: 0x0004F744
		public override int Size
		{
			get
			{
				int num = 11;
				return num + ConstantValueParser.GetEncodedSize(this.token_3_arrayValues);
			}
		}

		// Token: 0x06001C80 RID: 7296 RVA: 0x00051564 File Offset: 0x0004F764
		public override string ToFormulaString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{");
			for (int i = 0; i < (int)this.ColumnCount; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(";");
				}
				for (int j = 0; j < (int)this.RowCount; j++)
				{
					if (j > 0)
					{
						stringBuilder.Append(",");
					}
					object value = this.token_3_arrayValues.GetValue(this.GetValueIndex(i, j));
					stringBuilder.Append(ArrayPtg.GetConstantText(value));
				}
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}

		// Token: 0x06001C81 RID: 7297 RVA: 0x000515F8 File Offset: 0x0004F7F8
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
			if (o is double)
			{
				return ((double)o).ToString();
			}
			if (o is bool)
			{
				((bool)o).ToString();
			}
			if (o is ErrorConstant)
			{
				return ((ErrorConstant)o).Text;
			}
			throw new ArgumentException("Unexpected constant class (" + o.GetType().Name + ")");
		}

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x06001C82 RID: 7298 RVA: 0x0005168D File Offset: 0x0004F88D
		public override byte DefaultOperandClass
		{
			get
			{
				return 64;
			}
		}

		// Token: 0x06001C83 RID: 7299 RVA: 0x00051694 File Offset: 0x0004F894
		public override object Clone()
		{
			ArrayPtg arrayPtg = (ArrayPtg)base.Clone();
			arrayPtg.field_1_reserved = (byte[])this.field_1_reserved.Clone();
			arrayPtg.token_3_arrayValues = (object[])this.token_3_arrayValues.Clone();
			return arrayPtg;
		}

		// Token: 0x04000D74 RID: 3444
		public const byte sid = 32;

		// Token: 0x04000D75 RID: 3445
		private const int RESERVED_FIELD_LEN = 7;

		// Token: 0x04000D76 RID: 3446
		public const int PLAIN_TOKEN_SIZE = 8;

		// Token: 0x04000D77 RID: 3447
		private static byte[] DEFAULT_RESERVED_DATA = new byte[7];

		// Token: 0x04000D78 RID: 3448
		private byte[] field_1_reserved;

		// Token: 0x04000D79 RID: 3449
		private short token_1_columns;

		// Token: 0x04000D7A RID: 3450
		private short token_2_rows;

		// Token: 0x04000D7B RID: 3451
		private Array token_3_arrayValues;
	}
}
