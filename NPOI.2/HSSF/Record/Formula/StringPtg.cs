using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x020002C1 RID: 705
	public class StringPtg : ScalarConstantPtg
	{
		// Token: 0x060019C7 RID: 6599 RVA: 0x00048760 File Offset: 0x00046960
		public StringPtg(LittleEndianInput in1)
		{
			int nChars = in1.ReadUByte();
			this.field_2_options = (byte)in1.ReadByte();
			this._is16bitUnicode = ((this.field_2_options & 1) != 0);
			if (this._is16bitUnicode)
			{
				this.field_3_string = StringUtil.ReadUnicodeLE(in1, nChars);
				return;
			}
			this.field_3_string = StringUtil.ReadCompressedUnicode(in1, nChars);
		}

		// Token: 0x060019C8 RID: 6600 RVA: 0x000487BE File Offset: 0x000469BE
		public StringPtg(string value)
		{
			if (value.Length > 255)
			{
				throw new ArgumentException("String literals in formulas can't be bigger than 255 Chars ASCII");
			}
			this._is16bitUnicode = StringUtil.HasMultibyte(value);
			this.field_3_string = value;
			this.field_1_Length = value.Length;
		}

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x060019C9 RID: 6601 RVA: 0x000487FD File Offset: 0x000469FD
		public string Value
		{
			get
			{
				return this.field_3_string;
			}
		}

		// Token: 0x060019CA RID: 6602 RVA: 0x00048808 File Offset: 0x00046A08
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(23 + base.PtgClass));
			out1.WriteByte(this.field_3_string.Length);
			out1.WriteByte(this._is16bitUnicode ? 1 : 0);
			if (this._is16bitUnicode)
			{
				StringUtil.PutUnicodeLE(this.field_3_string, out1);
				return;
			}
			StringUtil.PutCompressedUnicode(this.field_3_string, out1);
		}

		// Token: 0x060019CB RID: 6603 RVA: 0x00048868 File Offset: 0x00046A68
		public override void WriteBytes(byte[] array, int offset)
		{
			array[offset] = 23;
			array[offset + 1] = (byte)this.field_1_Length;
			array[offset + 2] = this.field_2_options;
			if (StringPtg.fHighByte.IsSet((int)this.field_2_options))
			{
				StringUtil.PutUnicodeLE(this.Value, array, offset + 3);
				return;
			}
			StringUtil.PutCompressedUnicode(this.Value, array, offset + 3);
		}

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x060019CC RID: 6604 RVA: 0x000488C2 File Offset: 0x00046AC2
		public override int Size
		{
			get
			{
				return this.field_3_string.Length * (this._is16bitUnicode ? 2 : 1) + 3;
			}
		}

		// Token: 0x060019CD RID: 6605 RVA: 0x000488E0 File Offset: 0x00046AE0
		public override string ToFormulaString()
		{
			string text = this.field_3_string;
			int length = text.Length;
			StringBuilder stringBuilder = new StringBuilder(length + 4);
			stringBuilder.Append(StringPtg.FORMULA_DELIMITER);
			for (int i = 0; i < length; i++)
			{
				char c = text[i];
				if (c == StringPtg.FORMULA_DELIMITER)
				{
					stringBuilder.Append(StringPtg.FORMULA_DELIMITER);
				}
				stringBuilder.Append(c);
			}
			stringBuilder.Append(StringPtg.FORMULA_DELIMITER);
			return stringBuilder.ToString();
		}

		// Token: 0x060019CE RID: 6606 RVA: 0x00048958 File Offset: 0x00046B58
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this.field_3_string);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x04000C31 RID: 3121
		public const byte sid = 23;

		// Token: 0x04000C32 RID: 3122
		private static BitField fHighByte = BitFieldFactory.GetInstance(1);

		// Token: 0x04000C33 RID: 3123
		private static char FORMULA_DELIMITER = '"';

		// Token: 0x04000C34 RID: 3124
		private int field_1_Length;

		// Token: 0x04000C35 RID: 3125
		private byte field_2_options;

		// Token: 0x04000C36 RID: 3126
		private bool _is16bitUnicode;

		// Token: 0x04000C37 RID: 3127
		private string field_3_string;
	}
}
