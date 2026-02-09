using System;
using System.Text;
using NPOI.HSSF.Record.Formula;
using NPOI.SS.Formula;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x020003E8 RID: 1000
	public class SharedFormulaRecord : SharedValueRecordBase
	{
		// Token: 0x0600241E RID: 9246 RVA: 0x0006C630 File Offset: 0x0006A830
		public SharedFormulaRecord()
		{
			this.field_7_parsed_expr = Formula.Create(Ptg.EMPTY_PTG_ARRAY);
		}

		// Token: 0x0600241F RID: 9247 RVA: 0x0006C648 File Offset: 0x0006A848
		public SharedFormulaRecord(RecordInputStream in1) : base(in1)
		{
			this.field_5_reserved = (int)in1.ReadShort();
			int encodedTokenLen = (int)in1.ReadShort();
			int totalEncodedLen = in1.Available();
			this.field_7_parsed_expr = Formula.Read(encodedTokenLen, in1, totalEncodedLen);
		}

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x06002420 RID: 9248 RVA: 0x0006C684 File Offset: 0x0006A884
		protected override int ExtraDataSize
		{
			get
			{
				return 2 + this.field_7_parsed_expr.EncodedSize;
			}
		}

		// Token: 0x06002421 RID: 9249 RVA: 0x0006C694 File Offset: 0x0006A894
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

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x06002422 RID: 9250 RVA: 0x0006C786 File Offset: 0x0006A986
		public override short Sid
		{
			get
			{
				return 1212;
			}
		}

		// Token: 0x06002423 RID: 9251 RVA: 0x0006C78D File Offset: 0x0006A98D
		public override object Clone()
		{
			throw new NotSupportedException("Cannot clone a SharedFormulaRecord");
		}

		// Token: 0x06002424 RID: 9252 RVA: 0x0006C79C File Offset: 0x0006A99C
		public static Ptg[] ConvertSharedFormulas(Ptg[] ptgs, int formulaRow, int formulaColumn)
		{
			Ptg[] array = new Ptg[ptgs.Length];
			for (int i = 0; i < ptgs.Length; i++)
			{
				Ptg ptg = ptgs[i];
				byte ptgClass = byte.MaxValue;
				if (!ptg.IsBaseToken)
				{
					ptgClass = ptg.PtgClass;
				}
				if (ptg is RefPtgBase)
				{
					RefPtgBase refPtgBase = (RefPtgBase)ptg;
					ptg = new RefPtg(SharedFormulaRecord.FixupRelativeRow(formulaRow, refPtgBase.Row, refPtgBase.IsRowRelative), SharedFormulaRecord.FixupRelativeColumn(formulaColumn, refPtgBase.Column, refPtgBase.IsColRelative), refPtgBase.IsRowRelative, refPtgBase.IsColRelative);
					ptg.PtgClass = ptgClass;
				}
				else if (ptg is AreaPtgBase)
				{
					AreaPtgBase areaPtgBase = (AreaPtgBase)ptg;
					ptg = new AreaPtg(SharedFormulaRecord.FixupRelativeRow(formulaRow, areaPtgBase.FirstRow, areaPtgBase.IsFirstRowRelative), SharedFormulaRecord.FixupRelativeRow(formulaRow, areaPtgBase.LastRow, areaPtgBase.IsLastRowRelative), SharedFormulaRecord.FixupRelativeColumn(formulaColumn, areaPtgBase.FirstColumn, areaPtgBase.IsFirstColRelative), SharedFormulaRecord.FixupRelativeColumn(formulaColumn, areaPtgBase.LastColumn, areaPtgBase.IsLastColRelative), areaPtgBase.IsFirstRowRelative, areaPtgBase.IsLastRowRelative, areaPtgBase.IsFirstColRelative, areaPtgBase.IsLastColRelative);
					ptg.PtgClass = ptgClass;
				}
				else if (ptg is OperandPtg)
				{
					ptg = ((OperandPtg)ptg).Copy();
				}
				array[i] = ptg;
			}
			return array;
		}

		// Token: 0x06002425 RID: 9253 RVA: 0x0006C8DE File Offset: 0x0006AADE
		protected override void SerializeExtraData(LittleEndianOutput out1)
		{
			out1.WriteShort(this.field_5_reserved);
			this.field_7_parsed_expr.Serialize(out1);
		}

		// Token: 0x06002426 RID: 9254 RVA: 0x0006C8F8 File Offset: 0x0006AAF8
		public Ptg[] GetFormulaTokens(FormulaRecord formula)
		{
			int row = formula.Row;
			int column = formula.Column;
			if (!base.IsInRange(row, column))
			{
				throw new Exception("Shared Formula Conversion: Coding Error");
			}
			return SharedFormulaRecord.ConvertSharedFormulas(this.field_7_parsed_expr.Tokens, row, column);
		}

		// Token: 0x06002427 RID: 9255 RVA: 0x0006C93A File Offset: 0x0006AB3A
		private static int FixupRelativeColumn(int currentcolumn, int column, bool relative)
		{
			if (relative)
			{
				return column + currentcolumn & 255;
			}
			return column;
		}

		// Token: 0x06002428 RID: 9256 RVA: 0x0006C94A File Offset: 0x0006AB4A
		private static int FixupRelativeRow(int currentrow, int row, bool relative)
		{
			if (relative)
			{
				return row + currentrow & 65535;
			}
			return row;
		}

		// Token: 0x0400110E RID: 4366
		public const short sid = 1212;

		// Token: 0x0400110F RID: 4367
		private int field_5_reserved;

		// Token: 0x04001110 RID: 4368
		private Formula field_7_parsed_expr;
	}
}
