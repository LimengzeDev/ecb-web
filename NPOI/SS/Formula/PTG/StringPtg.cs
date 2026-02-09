using System;
using System.Text;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x02000509 RID: 1289
	public class StringPtg : ScalarConstantPtg
	{
		// Token: 0x06002C60 RID: 11360 RVA: 0x0008E084 File Offset: 0x0008C284
		public StringPtg(ILittleEndianInput in1)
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

		// Token: 0x06002C61 RID: 11361 RVA: 0x0008E0E2 File Offset: 0x0008C2E2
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

		// Token: 0x17000C6B RID: 3179
		// (get) Token: 0x06002C62 RID: 11362 RVA: 0x0008E121 File Offset: 0x0008C321
		public string Value
		{
			get
			{
				return this.field_3_string;
			}
		}

		// Token: 0x06002C63 RID: 11363 RVA: 0x0008E12C File Offset: 0x0008C32C
		public override void Write(ILittleEndianOutput out1)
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

		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x06002C64 RID: 11364 RVA: 0x0008E18C File Offset: 0x0008C38C
		public override int Size
		{
			get
			{
				return this.field_3_string.Length * (this._is16bitUnicode ? 2 : 1) + 3;
			}
		}

		// Token: 0x06002C65 RID: 11365 RVA: 0x0008E1A8 File Offset: 0x0008C3A8
		public override string ToFormulaString()
		{
			string text = this.field_3_string;
			int length = text.Length;
			StringBuilder stringBuilder = new StringBuilder(length + 4);
			stringBuilder.Append('"');
			for (int i = 0; i < length; i++)
			{
				char c = text[i];
				if (c == '"')
				{
					stringBuilder.Append('"');
				}
				stringBuilder.Append(c);
			}
			stringBuilder.Append('"');
			return stringBuilder.ToString();
		}

		// Token: 0x06002C66 RID: 11366 RVA: 0x0008E214 File Offset: 0x0008C414
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this.field_3_string);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x040014B6 RID: 5302
		public const byte sid = 23;

		// Token: 0x040014B7 RID: 5303
		private const char FORMULA_DELIMITER = '"';

		// Token: 0x040014B8 RID: 5304
		private static BitField fHighByte = BitFieldFactory.GetInstance(1);

		// Token: 0x040014B9 RID: 5305
		private int field_1_Length;

		// Token: 0x040014BA RID: 5306
		private byte field_2_options;

		// Token: 0x040014BB RID: 5307
		private bool _is16bitUnicode;

		// Token: 0x040014BC RID: 5308
		private string field_3_string;
	}
}
