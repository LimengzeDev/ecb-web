using System;
using System.Text;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record.CF;
using NPOI.HSSF.Record.Formula;
using NPOI.HSSF.UserModel;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020003D5 RID: 981
	public class CFRuleRecord : Record, ICloneable
	{
		// Token: 0x06002360 RID: 9056 RVA: 0x00068296 File Offset: 0x00066496
		private static BitField bf(int i)
		{
			return BitFieldFactory.GetInstance(i);
		}

		// Token: 0x06002361 RID: 9057 RVA: 0x000682A0 File Offset: 0x000664A0
		private CFRuleRecord(byte conditionType, ComparisonOperator comparisonOperation)
		{
			this.field_1_condition_type = conditionType;
			this.field_2_comparison_operator = (byte)comparisonOperation;
			this.field_5_options = CFRuleRecord.modificationBits.SetValue(this.field_5_options, -1);
			this.field_5_options = CFRuleRecord.fmtBlockBits.SetValue(this.field_5_options, 0);
			this.field_5_options = CFRuleRecord.Undocumented.Clear(this.field_5_options);
			this.field_6_not_used = -32766;
			this.fontFormatting = null;
			this.field_8_align_text_break = 0;
			this.field_9_align_text_rotation_angle = 0;
			this.field_10_align_indentation = 0;
			this.field_11_relative_indentation = 0;
			this.field_12_not_used = 0;
			this.borderFormatting = null;
			this.patternFormatting = null;
			this.field_17_formula1 = null;
			this.field_18_formula2 = null;
		}

		// Token: 0x06002362 RID: 9058 RVA: 0x00068356 File Offset: 0x00066556
		private CFRuleRecord(byte conditionType, ComparisonOperator comparisonOperation, Ptg[] formula1, Ptg[] formula2) : this(conditionType, comparisonOperation)
		{
			this.field_1_condition_type = 1;
			this.field_2_comparison_operator = (byte)comparisonOperation;
			this.field_17_formula1 = formula1;
			this.field_18_formula2 = formula2;
		}

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x06002363 RID: 9059 RVA: 0x0006837D File Offset: 0x0006657D
		// (set) Token: 0x06002364 RID: 9060 RVA: 0x00068385 File Offset: 0x00066585
		public Ptg[] ParsedExpression1
		{
			get
			{
				return this.field_17_formula1;
			}
			set
			{
				this.field_17_formula1 = CFRuleRecord.SafeClone(value);
			}
		}

		// Token: 0x06002365 RID: 9061 RVA: 0x00068393 File Offset: 0x00066593
		private static Ptg[] SafeClone(Ptg[] ptgs)
		{
			if (ptgs == null)
			{
				return null;
			}
			return (Ptg[])ptgs.Clone();
		}

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x06002366 RID: 9062 RVA: 0x000683A5 File Offset: 0x000665A5
		// (set) Token: 0x06002367 RID: 9063 RVA: 0x000683AD File Offset: 0x000665AD
		public Ptg[] ParsedExpression2
		{
			get
			{
				return this.field_18_formula2;
			}
			set
			{
				this.field_18_formula2 = CFRuleRecord.SafeClone(value);
			}
		}

		// Token: 0x06002368 RID: 9064 RVA: 0x000683BC File Offset: 0x000665BC
		public static CFRuleRecord Create(HSSFWorkbook workbook, string formulaText)
		{
			Ptg[] formula = CFRuleRecord.ParseFormula(formulaText, workbook);
			return new CFRuleRecord(2, ComparisonOperator.NO_COMPARISON, formula, null);
		}

		// Token: 0x06002369 RID: 9065 RVA: 0x000683DC File Offset: 0x000665DC
		public static CFRuleRecord Create(HSSFWorkbook workbook, ComparisonOperator comparisonOperation, string formulaText1, string formulaText2)
		{
			Ptg[] formula = CFRuleRecord.ParseFormula(formulaText1, workbook);
			Ptg[] formula2 = CFRuleRecord.ParseFormula(formulaText2, workbook);
			return new CFRuleRecord(1, comparisonOperation, formula, formula2);
		}

		// Token: 0x0600236A RID: 9066 RVA: 0x00068404 File Offset: 0x00066604
		public CFRuleRecord(RecordInputStream in1)
		{
			this.field_1_condition_type = (byte)in1.ReadByte();
			this.field_2_comparison_operator = (byte)in1.ReadByte();
			int num = in1.ReadUShort();
			int num2 = in1.ReadUShort();
			this.field_5_options = in1.ReadInt();
			this.field_6_not_used = in1.ReadShort();
			if (this.ContainsFontFormattingBlock)
			{
				this.fontFormatting = new FontFormatting(in1);
			}
			if (this.ContainsBorderFormattingBlock)
			{
				this.borderFormatting = new BorderFormatting(in1);
			}
			if (this.ContainsPatternFormattingBlock)
			{
				this.patternFormatting = new PatternFormatting(in1);
			}
			if (num > 0)
			{
				this.field_17_formula1 = Ptg.ReadTokens(num, in1);
			}
			if (num2 > 0)
			{
				this.field_18_formula2 = Ptg.ReadTokens(num2, in1);
			}
		}

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x0600236B RID: 9067 RVA: 0x000684B5 File Offset: 0x000666B5
		public byte ConditionType
		{
			get
			{
				return this.field_1_condition_type;
			}
		}

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x0600236C RID: 9068 RVA: 0x000684BD File Offset: 0x000666BD
		public bool ContainsFontFormattingBlock
		{
			get
			{
				return this.GetOptionFlag(CFRuleRecord.font);
			}
		}

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x0600236D RID: 9069 RVA: 0x000684CA File Offset: 0x000666CA
		// (set) Token: 0x0600236E RID: 9070 RVA: 0x000684DC File Offset: 0x000666DC
		public FontFormatting FontFormatting
		{
			get
			{
				if (this.ContainsFontFormattingBlock)
				{
					return this.fontFormatting;
				}
				return null;
			}
			set
			{
				this.fontFormatting = value;
				this.SetOptionFlag(this.fontFormatting != null, CFRuleRecord.font);
			}
		}

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x0600236F RID: 9071 RVA: 0x000684FC File Offset: 0x000666FC
		public bool ContainsAlignFormattingBlock
		{
			get
			{
				return this.GetOptionFlag(CFRuleRecord.align);
			}
		}

		// Token: 0x06002370 RID: 9072 RVA: 0x00068509 File Offset: 0x00066709
		public void SetAlignFormattingUnChanged()
		{
			this.SetOptionFlag(false, CFRuleRecord.align);
		}

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x06002371 RID: 9073 RVA: 0x00068517 File Offset: 0x00066717
		public bool ContainsBorderFormattingBlock
		{
			get
			{
				return this.GetOptionFlag(CFRuleRecord.bord);
			}
		}

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x06002372 RID: 9074 RVA: 0x00068524 File Offset: 0x00066724
		// (set) Token: 0x06002373 RID: 9075 RVA: 0x00068536 File Offset: 0x00066736
		public BorderFormatting BorderFormatting
		{
			get
			{
				if (this.ContainsBorderFormattingBlock)
				{
					return this.borderFormatting;
				}
				return null;
			}
			set
			{
				this.borderFormatting = value;
				this.SetOptionFlag(this.borderFormatting != null, CFRuleRecord.bord);
			}
		}

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x06002374 RID: 9076 RVA: 0x00068556 File Offset: 0x00066756
		public bool ContainsPatternFormattingBlock
		{
			get
			{
				return this.GetOptionFlag(CFRuleRecord.patt);
			}
		}

		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x06002375 RID: 9077 RVA: 0x00068563 File Offset: 0x00066763
		// (set) Token: 0x06002376 RID: 9078 RVA: 0x00068575 File Offset: 0x00066775
		public PatternFormatting PatternFormatting
		{
			get
			{
				if (this.ContainsPatternFormattingBlock)
				{
					return this.patternFormatting;
				}
				return null;
			}
			set
			{
				this.patternFormatting = value;
				this.SetOptionFlag(this.patternFormatting != null, CFRuleRecord.patt);
			}
		}

		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x06002377 RID: 9079 RVA: 0x00068595 File Offset: 0x00066795
		public bool ContainsProtectionFormattingBlock
		{
			get
			{
				return this.GetOptionFlag(CFRuleRecord.prot);
			}
		}

		// Token: 0x06002378 RID: 9080 RVA: 0x000685A2 File Offset: 0x000667A2
		public void SetProtectionFormattingUnChanged()
		{
			this.SetOptionFlag(false, CFRuleRecord.prot);
		}

		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x06002379 RID: 9081 RVA: 0x000685B0 File Offset: 0x000667B0
		// (set) Token: 0x0600237A RID: 9082 RVA: 0x000685B8 File Offset: 0x000667B8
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

		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x0600237B RID: 9083 RVA: 0x000685C1 File Offset: 0x000667C1
		public int Options
		{
			get
			{
				return this.field_5_options;
			}
		}

		// Token: 0x0600237C RID: 9084 RVA: 0x000685C9 File Offset: 0x000667C9
		private bool IsModified(BitField field)
		{
			return !field.IsSet(this.field_5_options);
		}

		// Token: 0x0600237D RID: 9085 RVA: 0x000685DA File Offset: 0x000667DA
		private void SetModified(bool modified, BitField field)
		{
			this.field_5_options = field.SetBoolean(this.field_5_options, !modified);
		}

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x0600237E RID: 9086 RVA: 0x000685F2 File Offset: 0x000667F2
		// (set) Token: 0x0600237F RID: 9087 RVA: 0x000685FF File Offset: 0x000667FF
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

		// Token: 0x170009D8 RID: 2520
		// (get) Token: 0x06002380 RID: 9088 RVA: 0x0006860D File Offset: 0x0006680D
		// (set) Token: 0x06002381 RID: 9089 RVA: 0x0006861A File Offset: 0x0006681A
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

		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x06002382 RID: 9090 RVA: 0x00068628 File Offset: 0x00066828
		// (set) Token: 0x06002383 RID: 9091 RVA: 0x00068635 File Offset: 0x00066835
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

		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x06002384 RID: 9092 RVA: 0x00068643 File Offset: 0x00066843
		// (set) Token: 0x06002385 RID: 9093 RVA: 0x00068650 File Offset: 0x00066850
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

		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x06002386 RID: 9094 RVA: 0x0006865E File Offset: 0x0006685E
		// (set) Token: 0x06002387 RID: 9095 RVA: 0x0006866B File Offset: 0x0006686B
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

		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x06002388 RID: 9096 RVA: 0x00068679 File Offset: 0x00066879
		// (set) Token: 0x06002389 RID: 9097 RVA: 0x00068686 File Offset: 0x00066886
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

		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x0600238A RID: 9098 RVA: 0x00068694 File Offset: 0x00066894
		// (set) Token: 0x0600238B RID: 9099 RVA: 0x000686A1 File Offset: 0x000668A1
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

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x0600238C RID: 9100 RVA: 0x000686AF File Offset: 0x000668AF
		// (set) Token: 0x0600238D RID: 9101 RVA: 0x000686BC File Offset: 0x000668BC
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

		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x0600238E RID: 9102 RVA: 0x000686CA File Offset: 0x000668CA
		// (set) Token: 0x0600238F RID: 9103 RVA: 0x000686D7 File Offset: 0x000668D7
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

		// Token: 0x06002390 RID: 9104 RVA: 0x000686E5 File Offset: 0x000668E5
		private bool GetOptionFlag(BitField field)
		{
			return field.IsSet(this.field_5_options);
		}

		// Token: 0x06002391 RID: 9105 RVA: 0x000686F3 File Offset: 0x000668F3
		private void SetOptionFlag(bool flag, BitField field)
		{
			this.field_5_options = field.SetBoolean(this.field_5_options, flag);
		}

		// Token: 0x06002392 RID: 9106 RVA: 0x00068708 File Offset: 0x00066908
		public Ptg[] GetParsedExpression1()
		{
			return this.field_17_formula1;
		}

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x06002393 RID: 9107 RVA: 0x00068710 File Offset: 0x00066910
		public override short Sid
		{
			get
			{
				return 433;
			}
		}

		// Token: 0x06002394 RID: 9108 RVA: 0x00068717 File Offset: 0x00066917
		private static int GetFormulaSize(Ptg[] ptgs)
		{
			if (ptgs == null)
			{
				return 0;
			}
			return Ptg.GetEncodedSize(ptgs);
		}

		// Token: 0x06002395 RID: 9109 RVA: 0x00068724 File Offset: 0x00066924
		public override int Serialize(int pOffset, byte[] data)
		{
			int formulaSize = CFRuleRecord.GetFormulaSize(this.field_17_formula1);
			int formulaSize2 = CFRuleRecord.GetFormulaSize(this.field_18_formula2);
			int recordSize = this.RecordSize;
			LittleEndian.PutShort(data, pOffset, 433);
			LittleEndian.PutShort(data, 2 + pOffset, (short)(recordSize - 4));
			LittleEndian.PutByte(data, 4 + pOffset, (int)this.field_1_condition_type);
			LittleEndian.PutByte(data, 5 + pOffset, (int)this.field_2_comparison_operator);
			LittleEndian.PutUShort(data, 6 + pOffset, formulaSize);
			LittleEndian.PutUShort(data, 8 + pOffset, formulaSize2);
			LittleEndian.PutInt(data, 10 + pOffset, this.field_5_options);
			LittleEndian.PutShort(data, 14 + pOffset, this.field_6_not_used);
			int num = pOffset + 16;
			if (this.ContainsFontFormattingBlock)
			{
				byte[] rawRecord = this.fontFormatting.GetRawRecord();
				Array.Copy(rawRecord, 0, data, num, rawRecord.Length);
				num += rawRecord.Length;
			}
			if (this.ContainsBorderFormattingBlock)
			{
				num += this.borderFormatting.Serialize(num, data);
			}
			if (this.ContainsPatternFormattingBlock)
			{
				num += this.patternFormatting.Serialize(num, data);
			}
			if (this.field_17_formula1 != null)
			{
				num += Ptg.SerializePtgs(this.field_17_formula1, data, num);
			}
			if (this.field_18_formula2 != null)
			{
				num += Ptg.SerializePtgs(this.field_18_formula2, data, num);
			}
			if (num - pOffset != recordSize)
			{
				throw new InvalidOperationException(string.Concat(new object[]
				{
					"Write mismatch (",
					num - pOffset,
					"!=",
					recordSize,
					")"
				}));
			}
			return recordSize;
		}

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x06002396 RID: 9110 RVA: 0x0006889C File Offset: 0x00066A9C
		public override int RecordSize
		{
			get
			{
				return 16 + (this.ContainsFontFormattingBlock ? this.fontFormatting.GetRawRecord().Length : 0) + (this.ContainsBorderFormattingBlock ? 8 : 0) + (this.ContainsPatternFormattingBlock ? 4 : 0) + CFRuleRecord.GetFormulaSize(this.field_17_formula1) + CFRuleRecord.GetFormulaSize(this.field_18_formula2);
			}
		}

		// Token: 0x06002397 RID: 9111 RVA: 0x000688F8 File Offset: 0x00066AF8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[CFRULE]\n");
			stringBuilder.Append("    OPTION FLAGS=0x" + StringUtil.ToHexString(this.Options));
			return stringBuilder.ToString();
		}

		// Token: 0x06002398 RID: 9112 RVA: 0x0006893C File Offset: 0x00066B3C
		public override object Clone()
		{
			CFRuleRecord cfruleRecord = new CFRuleRecord(this.field_1_condition_type, (ComparisonOperator)this.field_2_comparison_operator);
			cfruleRecord.field_5_options = this.field_5_options;
			cfruleRecord.field_6_not_used = this.field_6_not_used;
			if (this.ContainsFontFormattingBlock)
			{
				cfruleRecord.fontFormatting = (FontFormatting)this.fontFormatting.Clone();
			}
			if (this.ContainsBorderFormattingBlock)
			{
				cfruleRecord.borderFormatting = (BorderFormatting)this.borderFormatting.Clone();
			}
			if (this.ContainsPatternFormattingBlock)
			{
				cfruleRecord.patternFormatting = (PatternFormatting)this.patternFormatting.Clone();
			}
			if (this.field_17_formula1 != null)
			{
				cfruleRecord.field_17_formula1 = (Ptg[])this.field_17_formula1.Clone();
			}
			if (this.field_18_formula2 != null)
			{
				cfruleRecord.field_18_formula2 = (Ptg[])this.field_18_formula2.Clone();
			}
			return cfruleRecord;
		}

		// Token: 0x06002399 RID: 9113 RVA: 0x00068A0A File Offset: 0x00066C0A
		private static Ptg[] ParseFormula(string formula, HSSFWorkbook workbook)
		{
			if (formula == null)
			{
				return null;
			}
			return HSSFFormulaParser.Parse(formula, workbook);
		}

		// Token: 0x040010A6 RID: 4262
		public const short sid = 433;

		// Token: 0x040010A7 RID: 4263
		public const byte CONDITION_TYPE_CELL_VALUE_IS = 1;

		// Token: 0x040010A8 RID: 4264
		public const byte CONDITION_TYPE_FORMULA = 2;

		// Token: 0x040010A9 RID: 4265
		private byte field_1_condition_type;

		// Token: 0x040010AA RID: 4266
		private byte field_2_comparison_operator;

		// Token: 0x040010AB RID: 4267
		private int field_5_options;

		// Token: 0x040010AC RID: 4268
		private static BitField modificationBits = CFRuleRecord.bf(4194303);

		// Token: 0x040010AD RID: 4269
		private static BitField alignHor = CFRuleRecord.bf(1);

		// Token: 0x040010AE RID: 4270
		private static BitField alignVer = CFRuleRecord.bf(2);

		// Token: 0x040010AF RID: 4271
		private static BitField alignWrap = CFRuleRecord.bf(4);

		// Token: 0x040010B0 RID: 4272
		private static BitField alignRot = CFRuleRecord.bf(8);

		// Token: 0x040010B1 RID: 4273
		private static BitField alignJustLast = CFRuleRecord.bf(16);

		// Token: 0x040010B2 RID: 4274
		private static BitField alignIndent = CFRuleRecord.bf(32);

		// Token: 0x040010B3 RID: 4275
		private static BitField alignShrin = CFRuleRecord.bf(64);

		// Token: 0x040010B4 RID: 4276
		private static BitField notUsed1 = CFRuleRecord.bf(128);

		// Token: 0x040010B5 RID: 4277
		private static BitField protLocked = CFRuleRecord.bf(256);

		// Token: 0x040010B6 RID: 4278
		private static BitField protHidden = CFRuleRecord.bf(512);

		// Token: 0x040010B7 RID: 4279
		private static BitField bordLeft = CFRuleRecord.bf(1024);

		// Token: 0x040010B8 RID: 4280
		private static BitField bordRight = CFRuleRecord.bf(2048);

		// Token: 0x040010B9 RID: 4281
		private static BitField bordTop = CFRuleRecord.bf(4096);

		// Token: 0x040010BA RID: 4282
		private static BitField bordBot = CFRuleRecord.bf(8192);

		// Token: 0x040010BB RID: 4283
		private static BitField bordTlBr = CFRuleRecord.bf(16384);

		// Token: 0x040010BC RID: 4284
		private static BitField bordBlTr = CFRuleRecord.bf(32768);

		// Token: 0x040010BD RID: 4285
		private static BitField pattStyle = CFRuleRecord.bf(65536);

		// Token: 0x040010BE RID: 4286
		private static BitField pattCol = CFRuleRecord.bf(131072);

		// Token: 0x040010BF RID: 4287
		private static BitField pattBgCol = CFRuleRecord.bf(262144);

		// Token: 0x040010C0 RID: 4288
		private static BitField notUsed2 = CFRuleRecord.bf(3670016);

		// Token: 0x040010C1 RID: 4289
		private static BitField Undocumented = CFRuleRecord.bf(62914560);

		// Token: 0x040010C2 RID: 4290
		private static BitField fmtBlockBits = CFRuleRecord.bf(2080374784);

		// Token: 0x040010C3 RID: 4291
		private static BitField font = CFRuleRecord.bf(67108864);

		// Token: 0x040010C4 RID: 4292
		private static BitField align = CFRuleRecord.bf(134217728);

		// Token: 0x040010C5 RID: 4293
		private static BitField bord = CFRuleRecord.bf(268435456);

		// Token: 0x040010C6 RID: 4294
		private static BitField patt = CFRuleRecord.bf(536870912);

		// Token: 0x040010C7 RID: 4295
		private static BitField prot = CFRuleRecord.bf(1073741824);

		// Token: 0x040010C8 RID: 4296
		private static BitField alignTextDir = CFRuleRecord.bf(int.MinValue);

		// Token: 0x040010C9 RID: 4297
		private short field_6_not_used;

		// Token: 0x040010CA RID: 4298
		private FontFormatting fontFormatting;

		// Token: 0x040010CB RID: 4299
		private byte field_8_align_text_break;

		// Token: 0x040010CC RID: 4300
		private byte field_9_align_text_rotation_angle;

		// Token: 0x040010CD RID: 4301
		private short field_10_align_indentation;

		// Token: 0x040010CE RID: 4302
		private short field_11_relative_indentation;

		// Token: 0x040010CF RID: 4303
		private short field_12_not_used;

		// Token: 0x040010D0 RID: 4304
		private BorderFormatting borderFormatting;

		// Token: 0x040010D1 RID: 4305
		private PatternFormatting patternFormatting;

		// Token: 0x040010D2 RID: 4306
		private Ptg[] field_17_formula1;

		// Token: 0x040010D3 RID: 4307
		private Ptg[] field_18_formula2;
	}
}
