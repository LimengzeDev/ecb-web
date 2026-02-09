using System;
using System.Text;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.CF;
using NPOI.HSSF.UserModel;
using NPOI.SS.Formula;
using NPOI.SS.Formula.PTG;
using NPOI.SS.UserModel;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001C4 RID: 452
	public class CFRuleRecord : StandardRecord
	{
		// Token: 0x06000F25 RID: 3877 RVA: 0x0003A161 File Offset: 0x00038361
		private static BitField bf(int i)
		{
			return BitFieldFactory.GetInstance(i);
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x0003A16C File Offset: 0x0003836C
		private CFRuleRecord(byte conditionType, ComparisonOperator comparisonOperation)
		{
			this.field_1_condition_type = conditionType;
			this.field_2_comparison_operator = (byte)comparisonOperation;
			this.field_5_options = CFRuleRecord.modificationBits.SetValue(this.field_5_options, -1);
			this.field_5_options = CFRuleRecord.fmtBlockBits.SetValue(this.field_5_options, 0);
			this.field_5_options = CFRuleRecord.Undocumented.Clear(this.field_5_options);
			this.field_6_not_used = -32766;
			this._fontFormatting = null;
			this._borderFormatting = null;
			this._patternFormatting = null;
			this.field_17_formula1 = Formula.Create(Ptg.EMPTY_PTG_ARRAY);
			this.field_18_formula2 = Formula.Create(Ptg.EMPTY_PTG_ARRAY);
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x0003A211 File Offset: 0x00038411
		private CFRuleRecord(byte conditionType, ComparisonOperator comparisonOperation, Ptg[] formula1, Ptg[] formula2) : this(conditionType, comparisonOperation)
		{
			this.field_17_formula1 = Formula.Create(formula1);
			this.field_18_formula2 = Formula.Create(formula2);
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06000F28 RID: 3880 RVA: 0x0003A234 File Offset: 0x00038434
		// (set) Token: 0x06000F29 RID: 3881 RVA: 0x0003A241 File Offset: 0x00038441
		public Ptg[] ParsedExpression1
		{
			get
			{
				return this.field_17_formula1.Tokens;
			}
			set
			{
				this.field_17_formula1 = Formula.Create(value);
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06000F2A RID: 3882 RVA: 0x0003A24F File Offset: 0x0003844F
		// (set) Token: 0x06000F2B RID: 3883 RVA: 0x0003A25C File Offset: 0x0003845C
		public Ptg[] ParsedExpression2
		{
			get
			{
				return this.field_18_formula2.Tokens;
			}
			set
			{
				this.field_18_formula2 = Formula.Create(value);
			}
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x0003A26C File Offset: 0x0003846C
		[Obsolete]
		public static CFRuleRecord Create(HSSFWorkbook workbook, string formulaText)
		{
			Ptg[] formula = CFRuleRecord.ParseFormula(formulaText, workbook);
			return new CFRuleRecord(2, ComparisonOperator.NoComparison, formula, null);
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x0003A28C File Offset: 0x0003848C
		[Obsolete]
		public static CFRuleRecord Create(HSSFWorkbook workbook, ComparisonOperator comparisonOperation, string formulaText1, string formulaText2)
		{
			Ptg[] formula = CFRuleRecord.ParseFormula(formulaText1, workbook);
			Ptg[] formula2 = CFRuleRecord.ParseFormula(formulaText2, workbook);
			return new CFRuleRecord(1, comparisonOperation, formula, formula2);
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x0003A2B4 File Offset: 0x000384B4
		public static CFRuleRecord Create(HSSFSheet sheet, string formulaText)
		{
			Ptg[] formula = CFRuleRecord.ParseFormula(formulaText, sheet);
			return new CFRuleRecord(2, ComparisonOperator.NoComparison, formula, null);
		}

		// Token: 0x06000F2F RID: 3887 RVA: 0x0003A2D4 File Offset: 0x000384D4
		public static CFRuleRecord Create(HSSFSheet sheet, byte comparisonOperation, string formulaText1, string formulaText2)
		{
			Ptg[] formula = CFRuleRecord.ParseFormula(formulaText1, sheet);
			Ptg[] formula2 = CFRuleRecord.ParseFormula(formulaText2, sheet);
			return new CFRuleRecord(1, (ComparisonOperator)comparisonOperation, formula, formula2);
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x0003A2FC File Offset: 0x000384FC
		public CFRuleRecord(RecordInputStream in1)
		{
			this.field_1_condition_type = (byte)in1.ReadByte();
			this.field_2_comparison_operator = (byte)in1.ReadByte();
			int encodedTokenLen = in1.ReadUShort();
			int encodedTokenLen2 = in1.ReadUShort();
			this.field_5_options = in1.ReadInt();
			this.field_6_not_used = in1.ReadShort();
			if (this.ContainsFontFormattingBlock)
			{
				this._fontFormatting = new FontFormatting(in1);
			}
			if (this.ContainsBorderFormattingBlock)
			{
				this._borderFormatting = new BorderFormatting(in1);
			}
			if (this.ContainsPatternFormattingBlock)
			{
				this._patternFormatting = new PatternFormatting(in1);
			}
			this.field_17_formula1 = Formula.Read(encodedTokenLen, in1);
			this.field_18_formula2 = Formula.Read(encodedTokenLen2, in1);
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06000F31 RID: 3889 RVA: 0x0003A3A5 File Offset: 0x000385A5
		public byte ConditionType
		{
			get
			{
				return this.field_1_condition_type;
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06000F32 RID: 3890 RVA: 0x0003A3AD File Offset: 0x000385AD
		public bool ContainsFontFormattingBlock
		{
			get
			{
				return this.GetOptionFlag(CFRuleRecord.font);
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06000F33 RID: 3891 RVA: 0x0003A3BA File Offset: 0x000385BA
		// (set) Token: 0x06000F34 RID: 3892 RVA: 0x0003A3CC File Offset: 0x000385CC
		public FontFormatting FontFormatting
		{
			get
			{
				if (this.ContainsFontFormattingBlock)
				{
					return this._fontFormatting;
				}
				return null;
			}
			set
			{
				this._fontFormatting = value;
				this.SetOptionFlag(this._fontFormatting != null, CFRuleRecord.font);
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06000F35 RID: 3893 RVA: 0x0003A3EC File Offset: 0x000385EC
		public bool ContainsAlignFormattingBlock
		{
			get
			{
				return this.GetOptionFlag(CFRuleRecord.align);
			}
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x0003A3F9 File Offset: 0x000385F9
		public void SetAlignFormattingUnChanged()
		{
			this.SetOptionFlag(false, CFRuleRecord.align);
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06000F37 RID: 3895 RVA: 0x0003A407 File Offset: 0x00038607
		public bool ContainsBorderFormattingBlock
		{
			get
			{
				return this.GetOptionFlag(CFRuleRecord.bord);
			}
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06000F38 RID: 3896 RVA: 0x0003A414 File Offset: 0x00038614
		// (set) Token: 0x06000F39 RID: 3897 RVA: 0x0003A426 File Offset: 0x00038626
		public BorderFormatting BorderFormatting
		{
			get
			{
				if (this.ContainsBorderFormattingBlock)
				{
					return this._borderFormatting;
				}
				return null;
			}
			set
			{
				this._borderFormatting = value;
				this.SetOptionFlag(this._borderFormatting != null, CFRuleRecord.bord);
			}
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06000F3A RID: 3898 RVA: 0x0003A446 File Offset: 0x00038646
		public bool ContainsPatternFormattingBlock
		{
			get
			{
				return this.GetOptionFlag(CFRuleRecord.patt);
			}
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06000F3B RID: 3899 RVA: 0x0003A453 File Offset: 0x00038653
		// (set) Token: 0x06000F3C RID: 3900 RVA: 0x0003A465 File Offset: 0x00038665
		public PatternFormatting PatternFormatting
		{
			get
			{
				if (this.ContainsPatternFormattingBlock)
				{
					return this._patternFormatting;
				}
				return null;
			}
			set
			{
				this._patternFormatting = value;
				this.SetOptionFlag(this._patternFormatting != null, CFRuleRecord.patt);
			}
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06000F3D RID: 3901 RVA: 0x0003A485 File Offset: 0x00038685
		public bool ContainsProtectionFormattingBlock
		{
			get
			{
				return this.GetOptionFlag(CFRuleRecord.prot);
			}
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x0003A492 File Offset: 0x00038692
		public void SetProtectionFormattingUnChanged()
		{
			this.SetOptionFlag(false, CFRuleRecord.prot);
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06000F3F RID: 3903 RVA: 0x0003A4A0 File Offset: 0x000386A0
		// (set) Token: 0x06000F40 RID: 3904 RVA: 0x0003A4A8 File Offset: 0x000386A8
		public byte ComparisonOperation
		{
			get
			{
				return this.field_2_comparison_operator;
			}
			set
			{
				this.field_2_comparison_operator = value;
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06000F41 RID: 3905 RVA: 0x0003A4B1 File Offset: 0x000386B1
		public int Options
		{
			get
			{
				return this.field_5_options;
			}
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x0003A4B9 File Offset: 0x000386B9
		private bool IsModified(BitField field)
		{
			return !field.IsSet(this.field_5_options);
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x0003A4CA File Offset: 0x000386CA
		private void SetModified(bool modified, BitField field)
		{
			this.field_5_options = field.SetBoolean(this.field_5_options, !modified);
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06000F44 RID: 3908 RVA: 0x0003A4E2 File Offset: 0x000386E2
		// (set) Token: 0x06000F45 RID: 3909 RVA: 0x0003A4EF File Offset: 0x000386EF
		public bool IsLeftBorderModified
		{
			get
			{
				return this.IsModified(CFRuleRecord.bordLeft);
			}
			set
			{
				this.SetModified(value, CFRuleRecord.bordLeft);
			}
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06000F46 RID: 3910 RVA: 0x0003A4FD File Offset: 0x000386FD
		// (set) Token: 0x06000F47 RID: 3911 RVA: 0x0003A50A File Offset: 0x0003870A
		public bool IsRightBorderModified
		{
			get
			{
				return this.IsModified(CFRuleRecord.bordRight);
			}
			set
			{
				this.SetModified(value, CFRuleRecord.bordRight);
			}
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06000F48 RID: 3912 RVA: 0x0003A518 File Offset: 0x00038718
		// (set) Token: 0x06000F49 RID: 3913 RVA: 0x0003A525 File Offset: 0x00038725
		public bool IsTopBorderModified
		{
			get
			{
				return this.IsModified(CFRuleRecord.bordTop);
			}
			set
			{
				this.SetModified(value, CFRuleRecord.bordTop);
			}
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06000F4A RID: 3914 RVA: 0x0003A533 File Offset: 0x00038733
		// (set) Token: 0x06000F4B RID: 3915 RVA: 0x0003A540 File Offset: 0x00038740
		public bool IsBottomBorderModified
		{
			get
			{
				return this.IsModified(CFRuleRecord.bordBot);
			}
			set
			{
				this.SetModified(value, CFRuleRecord.bordBot);
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06000F4C RID: 3916 RVA: 0x0003A54E File Offset: 0x0003874E
		// (set) Token: 0x06000F4D RID: 3917 RVA: 0x0003A55B File Offset: 0x0003875B
		public bool IsTopLeftBottomRightBorderModified
		{
			get
			{
				return this.IsModified(CFRuleRecord.bordTlBr);
			}
			set
			{
				this.SetModified(value, CFRuleRecord.bordTlBr);
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06000F4E RID: 3918 RVA: 0x0003A569 File Offset: 0x00038769
		// (set) Token: 0x06000F4F RID: 3919 RVA: 0x0003A576 File Offset: 0x00038776
		public bool IsBottomLeftTopRightBorderModified
		{
			get
			{
				return this.IsModified(CFRuleRecord.bordBlTr);
			}
			set
			{
				this.SetModified(value, CFRuleRecord.bordBlTr);
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06000F50 RID: 3920 RVA: 0x0003A584 File Offset: 0x00038784
		// (set) Token: 0x06000F51 RID: 3921 RVA: 0x0003A591 File Offset: 0x00038791
		public bool IsPatternStyleModified
		{
			get
			{
				return this.IsModified(CFRuleRecord.pattStyle);
			}
			set
			{
				this.SetModified(value, CFRuleRecord.pattStyle);
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06000F52 RID: 3922 RVA: 0x0003A59F File Offset: 0x0003879F
		// (set) Token: 0x06000F53 RID: 3923 RVA: 0x0003A5AC File Offset: 0x000387AC
		public bool IsPatternColorModified
		{
			get
			{
				return this.IsModified(CFRuleRecord.pattCol);
			}
			set
			{
				this.SetModified(value, CFRuleRecord.pattCol);
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06000F54 RID: 3924 RVA: 0x0003A5BA File Offset: 0x000387BA
		// (set) Token: 0x06000F55 RID: 3925 RVA: 0x0003A5C7 File Offset: 0x000387C7
		public bool IsPatternBackgroundColorModified
		{
			get
			{
				return this.IsModified(CFRuleRecord.pattBgCol);
			}
			set
			{
				this.SetModified(value, CFRuleRecord.pattBgCol);
			}
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x0003A5D5 File Offset: 0x000387D5
		private bool GetOptionFlag(BitField field)
		{
			return field.IsSet(this.field_5_options);
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x0003A5E3 File Offset: 0x000387E3
		private void SetOptionFlag(bool flag, BitField field)
		{
			this.field_5_options = field.SetBoolean(this.field_5_options, flag);
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06000F58 RID: 3928 RVA: 0x0003A5F8 File Offset: 0x000387F8
		public override short Sid
		{
			get
			{
				return 433;
			}
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x0003A5FF File Offset: 0x000387FF
		private int GetFormulaSize(Formula formula)
		{
			return formula.EncodedTokenSize;
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x0003A608 File Offset: 0x00038808
		public override void Serialize(ILittleEndianOutput out1)
		{
			int formulaSize = this.GetFormulaSize(this.field_17_formula1);
			int formulaSize2 = this.GetFormulaSize(this.field_18_formula2);
			out1.WriteByte((int)this.field_1_condition_type);
			out1.WriteByte((int)this.field_2_comparison_operator);
			out1.WriteShort(formulaSize);
			out1.WriteShort(formulaSize2);
			out1.WriteInt(this.field_5_options);
			out1.WriteShort((int)this.field_6_not_used);
			if (this.ContainsFontFormattingBlock)
			{
				byte[] rawRecord = this._fontFormatting.GetRawRecord();
				out1.Write(rawRecord);
			}
			if (this.ContainsBorderFormattingBlock)
			{
				this._borderFormatting.Serialize(out1);
			}
			if (this.ContainsPatternFormattingBlock)
			{
				this._patternFormatting.Serialize(out1);
			}
			this.field_17_formula1.SerializeTokens(out1);
			this.field_18_formula2.SerializeTokens(out1);
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06000F5B RID: 3931 RVA: 0x0003A6C8 File Offset: 0x000388C8
		protected override int DataSize
		{
			get
			{
				return 12 + (this.ContainsFontFormattingBlock ? this._fontFormatting.GetRawRecord().Length : 0) + (this.ContainsBorderFormattingBlock ? 8 : 0) + (this.ContainsPatternFormattingBlock ? 4 : 0) + this.GetFormulaSize(this.field_17_formula1) + this.GetFormulaSize(this.field_18_formula2);
			}
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x0003A728 File Offset: 0x00038928
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[CFRULE]\n");
			stringBuilder.Append("    .condition_type   =").Append(this.field_1_condition_type).Append("\n");
			stringBuilder.Append("    OPTION FLAGS=0x").Append(string.Format("{0:X}", this.Options)).Append("\n");
			if (this.ContainsFontFormattingBlock)
			{
				stringBuilder.Append(this._fontFormatting.ToString()).Append("\n");
			}
			if (this.ContainsBorderFormattingBlock)
			{
				stringBuilder.Append(this._borderFormatting.ToString()).Append("\n");
			}
			if (this.ContainsPatternFormattingBlock)
			{
				stringBuilder.Append(this._patternFormatting.ToString()).Append("\n");
			}
			stringBuilder.Append("    Formula 1 =").Append(Arrays.ToString(this.field_17_formula1.Tokens)).Append("\n");
			stringBuilder.Append("    Formula 2 =").Append(Arrays.ToString(this.field_18_formula2.Tokens)).Append("\n");
			stringBuilder.Append("[/CFRULE]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x0003A86C File Offset: 0x00038A6C
		public override object Clone()
		{
			CFRuleRecord cfruleRecord = new CFRuleRecord(this.field_1_condition_type, (ComparisonOperator)this.field_2_comparison_operator);
			cfruleRecord.field_5_options = this.field_5_options;
			cfruleRecord.field_6_not_used = this.field_6_not_used;
			if (this.ContainsFontFormattingBlock)
			{
				cfruleRecord._fontFormatting = (FontFormatting)this._fontFormatting.Clone();
			}
			if (this.ContainsBorderFormattingBlock)
			{
				cfruleRecord._borderFormatting = (BorderFormatting)this._borderFormatting.Clone();
			}
			if (this.ContainsPatternFormattingBlock)
			{
				cfruleRecord._patternFormatting = (PatternFormatting)this._patternFormatting.Clone();
			}
			if (this.field_17_formula1 != null)
			{
				cfruleRecord.field_17_formula1 = this.field_17_formula1.Copy();
			}
			if (this.field_18_formula2 != null)
			{
				cfruleRecord.field_18_formula2 = this.field_18_formula2.Copy();
			}
			return cfruleRecord;
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x0003A930 File Offset: 0x00038B30
		private static Ptg[] ParseFormula(string formula, HSSFWorkbook workbook)
		{
			if (formula == null)
			{
				return null;
			}
			return HSSFFormulaParser.Parse(formula, workbook);
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x0003A940 File Offset: 0x00038B40
		private static Ptg[] ParseFormula(string formula, HSSFSheet sheet)
		{
			if (formula == null)
			{
				return null;
			}
			int sheetIndex = sheet.Workbook.GetSheetIndex(sheet);
			return HSSFFormulaParser.Parse(formula, (HSSFWorkbook)sheet.Workbook, FormulaType.Cell, sheetIndex);
		}

		// Token: 0x040008C8 RID: 2248
		public const short sid = 433;

		// Token: 0x040008C9 RID: 2249
		public const byte CONDITION_TYPE_CELL_VALUE_IS = 1;

		// Token: 0x040008CA RID: 2250
		public const byte CONDITION_TYPE_FORMULA = 2;

		// Token: 0x040008CB RID: 2251
		private byte field_1_condition_type;

		// Token: 0x040008CC RID: 2252
		private byte field_2_comparison_operator;

		// Token: 0x040008CD RID: 2253
		private int field_5_options;

		// Token: 0x040008CE RID: 2254
		private static BitField modificationBits = CFRuleRecord.bf(4194303);

		// Token: 0x040008CF RID: 2255
		private static BitField alignHor = CFRuleRecord.bf(1);

		// Token: 0x040008D0 RID: 2256
		private static BitField alignVer = CFRuleRecord.bf(2);

		// Token: 0x040008D1 RID: 2257
		private static BitField alignWrap = CFRuleRecord.bf(4);

		// Token: 0x040008D2 RID: 2258
		private static BitField alignRot = CFRuleRecord.bf(8);

		// Token: 0x040008D3 RID: 2259
		private static BitField alignJustLast = CFRuleRecord.bf(16);

		// Token: 0x040008D4 RID: 2260
		private static BitField alignIndent = CFRuleRecord.bf(32);

		// Token: 0x040008D5 RID: 2261
		private static BitField alignShrin = CFRuleRecord.bf(64);

		// Token: 0x040008D6 RID: 2262
		private static BitField notUsed1 = CFRuleRecord.bf(128);

		// Token: 0x040008D7 RID: 2263
		private static BitField protLocked = CFRuleRecord.bf(256);

		// Token: 0x040008D8 RID: 2264
		private static BitField protHidden = CFRuleRecord.bf(512);

		// Token: 0x040008D9 RID: 2265
		private static BitField bordLeft = CFRuleRecord.bf(1024);

		// Token: 0x040008DA RID: 2266
		private static BitField bordRight = CFRuleRecord.bf(2048);

		// Token: 0x040008DB RID: 2267
		private static BitField bordTop = CFRuleRecord.bf(4096);

		// Token: 0x040008DC RID: 2268
		private static BitField bordBot = CFRuleRecord.bf(8192);

		// Token: 0x040008DD RID: 2269
		private static BitField bordTlBr = CFRuleRecord.bf(16384);

		// Token: 0x040008DE RID: 2270
		private static BitField bordBlTr = CFRuleRecord.bf(32768);

		// Token: 0x040008DF RID: 2271
		private static BitField pattStyle = CFRuleRecord.bf(65536);

		// Token: 0x040008E0 RID: 2272
		private static BitField pattCol = CFRuleRecord.bf(131072);

		// Token: 0x040008E1 RID: 2273
		private static BitField pattBgCol = CFRuleRecord.bf(262144);

		// Token: 0x040008E2 RID: 2274
		private static BitField notUsed2 = CFRuleRecord.bf(3670016);

		// Token: 0x040008E3 RID: 2275
		private static BitField Undocumented = CFRuleRecord.bf(62914560);

		// Token: 0x040008E4 RID: 2276
		private static BitField fmtBlockBits = CFRuleRecord.bf(2080374784);

		// Token: 0x040008E5 RID: 2277
		private static BitField font = CFRuleRecord.bf(67108864);

		// Token: 0x040008E6 RID: 2278
		private static BitField align = CFRuleRecord.bf(134217728);

		// Token: 0x040008E7 RID: 2279
		private static BitField bord = CFRuleRecord.bf(268435456);

		// Token: 0x040008E8 RID: 2280
		private static BitField patt = CFRuleRecord.bf(536870912);

		// Token: 0x040008E9 RID: 2281
		private static BitField prot = CFRuleRecord.bf(1073741824);

		// Token: 0x040008EA RID: 2282
		private static BitField alignTextDir = CFRuleRecord.bf(int.MinValue);

		// Token: 0x040008EB RID: 2283
		private short field_6_not_used;

		// Token: 0x040008EC RID: 2284
		private FontFormatting _fontFormatting;

		// Token: 0x040008ED RID: 2285
		private BorderFormatting _borderFormatting;

		// Token: 0x040008EE RID: 2286
		private PatternFormatting _patternFormatting;

		// Token: 0x040008EF RID: 2287
		private Formula field_17_formula1;

		// Token: 0x040008F0 RID: 2288
		private Formula field_18_formula2;
	}
}
