using System;
using System.Text;
using NPOI.SS;
using NPOI.SS.Formula;
using NPOI.SS.Formula.PTG;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002AF RID: 687
	public class SharedFormulaRecord : SharedValueRecordBase
	{
		// Token: 0x060019F4 RID: 6644 RVA: 0x0005B680 File Offset: 0x00059880
		public SharedFormulaRecord() : this(new CellRangeAddress8Bit(0, 0, 0, 0))
		{
		}

		// Token: 0x060019F5 RID: 6645 RVA: 0x0005B691 File Offset: 0x00059891
		private SharedFormulaRecord(CellRangeAddress8Bit range) : base(range)
		{
			this.field_7_parsed_expr = Formula.Create(Ptg.EMPTY_PTG_ARRAY);
		}

		// Token: 0x060019F6 RID: 6646 RVA: 0x0005B6AC File Offset: 0x000598AC
		public SharedFormulaRecord(RecordInputStream in1) : base(in1)
		{
			this.field_5_reserved = (int)in1.ReadShort();
			int encodedTokenLen = (int)in1.ReadShort();
			int totalEncodedLen = in1.Available();
			this.field_7_parsed_expr = Formula.Read(encodedTokenLen, in1, totalEncodedLen);
		}

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x060019F7 RID: 6647 RVA: 0x0005B6E8 File Offset: 0x000598E8
		protected override int ExtraDataSize
		{
			get
			{
				return 2 + this.field_7_parsed_expr.EncodedSize;
			}
		}

		// Token: 0x060019F8 RID: 6648 RVA: 0x0005B6F8 File Offset: 0x000598F8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SHARED FORMULA (").Append(HexDump.IntToHex(1212)).Append("]\n");
			stringBuilder.Append("    .range      = ").Append(base.Range.ToString()).Append("\n");
			stringBuilder.Append("    .reserved    = ").Append(HexDump.ShortToHex(this.field_5_reserved)).Append("\n");
			Ptg[] tokens = this.field_7_parsed_expr.Tokens;
			for (int i = 0; i < tokens.Length; i++)
			{
				stringBuilder.Append("Formula[").Append(i).Append("]");
				Ptg ptg = tokens[i];
				stringBuilder.Append(ptg.ToString()).Append(ptg.RVAType).Append("\n");
			}
			stringBuilder.Append("[/SHARED FORMULA]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x060019F9 RID: 6649 RVA: 0x0005B7EA File Offset: 0x000599EA
		public override short Sid
		{
			get
			{
				return 1212;
			}
		}

		// Token: 0x060019FA RID: 6650 RVA: 0x0005B7F4 File Offset: 0x000599F4
		public override object Clone()
		{
			return new SharedFormulaRecord(base.Range)
			{
				field_5_reserved = this.field_5_reserved,
				field_7_parsed_expr = this.field_7_parsed_expr.Copy()
			};
		}

		// Token: 0x060019FB RID: 6651 RVA: 0x0005B82B File Offset: 0x00059A2B
		protected override void SerializeExtraData(ILittleEndianOutput out1)
		{
			out1.WriteShort(this.field_5_reserved);
			this.field_7_parsed_expr.Serialize(out1);
		}

		// Token: 0x060019FC RID: 6652 RVA: 0x0005B848 File Offset: 0x00059A48
		public Ptg[] GetFormulaTokens(FormulaRecord formula)
		{
			int row = formula.Row;
			int column = formula.Column;
			if (!base.IsInRange(row, column))
			{
				throw new Exception("Shared Formula Conversion: Coding Error");
			}
			SharedFormula sharedFormula = new SharedFormula(SpreadsheetVersion.EXCEL97);
			return sharedFormula.ConvertSharedFormulas(this.field_7_parsed_expr.Tokens, row, column);
		}

		// Token: 0x060019FD RID: 6653 RVA: 0x0005B896 File Offset: 0x00059A96
		public bool IsFormulaSame(SharedFormulaRecord other)
		{
			return this.field_7_parsed_expr.IsSame(other.field_7_parsed_expr);
		}

		// Token: 0x04000EF9 RID: 3833
		public const short sid = 1212;

		// Token: 0x04000EFA RID: 3834
		private int field_5_reserved;

		// Token: 0x04000EFB RID: 3835
		private Formula field_7_parsed_expr;
	}
}
