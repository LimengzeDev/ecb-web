using System;
using System.Text;
using NPOI.SS.Formula;
using NPOI.SS.Formula.PTG;
using NPOI.SS.UserModel;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000268 RID: 616
	[Serializable]
	public class FormulaRecord : CellRecord
	{
		// Token: 0x060016D8 RID: 5848 RVA: 0x00051C74 File Offset: 0x0004FE74
		public FormulaRecord()
		{
			this.field_8_parsed_expr = Formula.Create(Ptg.EMPTY_PTG_ARRAY);
		}

		// Token: 0x060016D9 RID: 5849 RVA: 0x00051CB0 File Offset: 0x0004FEB0
		public FormulaRecord(RecordInputStream in1) : base(in1)
		{
			long num = in1.ReadLong();
			this.field_5_options = in1.ReadShort();
			this.specialCachedValue = SpecialCachedValue.Create(num);
			if (this.specialCachedValue == null)
			{
				this.field_4_value = BitConverter.Int64BitsToDouble(num);
			}
			this.field_6_zero = in1.ReadInt();
			int encodedTokenLen = (int)in1.ReadShort();
			this.field_8_parsed_expr = Formula.Read(encodedTokenLen, in1, in1.Available());
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x060016DA RID: 5850 RVA: 0x00051D41 File Offset: 0x0004FF41
		public bool HasCachedResultString
		{
			get
			{
				return this.specialCachedValue != null && this.specialCachedValue.GetTypeCode() == 0;
			}
		}

		// Token: 0x060016DB RID: 5851 RVA: 0x00051D5B File Offset: 0x0004FF5B
		public void SetParsedExpression(Ptg[] ptgs)
		{
			this.field_8_parsed_expr = Formula.Create(ptgs);
		}

		// Token: 0x060016DC RID: 5852 RVA: 0x00051D69 File Offset: 0x0004FF69
		public void SetSharedFormula(bool flag)
		{
			this.field_5_options = this.sharedFormula.SetShortBoolean(this.field_5_options, flag);
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x060016DD RID: 5853 RVA: 0x00051D83 File Offset: 0x0004FF83
		// (set) Token: 0x060016DE RID: 5854 RVA: 0x00051D8B File Offset: 0x0004FF8B
		public double Value
		{
			get
			{
				return this.field_4_value;
			}
			set
			{
				this.field_4_value = value;
				this.specialCachedValue = null;
			}
		}

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x060016DF RID: 5855 RVA: 0x00051D9B File Offset: 0x0004FF9B
		// (set) Token: 0x060016E0 RID: 5856 RVA: 0x00051DA3 File Offset: 0x0004FFA3
		public short Options
		{
			get
			{
				return this.field_5_options;
			}
			set
			{
				this.field_5_options = value;
			}
		}

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x060016E1 RID: 5857 RVA: 0x00051DAC File Offset: 0x0004FFAC
		// (set) Token: 0x060016E2 RID: 5858 RVA: 0x00051DBF File Offset: 0x0004FFBF
		public bool IsSharedFormula
		{
			get
			{
				return this.sharedFormula.IsSet((int)this.field_5_options);
			}
			set
			{
				this.field_5_options = this.sharedFormula.SetShortBoolean(this.field_5_options, value);
			}
		}

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x060016E3 RID: 5859 RVA: 0x00051DD9 File Offset: 0x0004FFD9
		// (set) Token: 0x060016E4 RID: 5860 RVA: 0x00051DEC File Offset: 0x0004FFEC
		public bool IsAlwaysCalc
		{
			get
			{
				return this.alwaysCalc.IsSet((int)this.field_5_options);
			}
			set
			{
				this.field_5_options = this.alwaysCalc.SetShortBoolean(this.field_5_options, value);
			}
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x060016E5 RID: 5861 RVA: 0x00051E06 File Offset: 0x00050006
		// (set) Token: 0x060016E6 RID: 5862 RVA: 0x00051E19 File Offset: 0x00050019
		public bool IsCalcOnLoad
		{
			get
			{
				return this.calcOnLoad.IsSet((int)this.field_5_options);
			}
			set
			{
				this.field_5_options = this.calcOnLoad.SetShortBoolean(this.field_5_options, value);
			}
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x060016E7 RID: 5863 RVA: 0x00051E33 File Offset: 0x00050033
		// (set) Token: 0x060016E8 RID: 5864 RVA: 0x00051E40 File Offset: 0x00050040
		public Ptg[] ParsedExpression
		{
			get
			{
				return this.field_8_parsed_expr.Tokens;
			}
			set
			{
				this.field_8_parsed_expr = Formula.Create(value);
			}
		}

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x060016E9 RID: 5865 RVA: 0x00051E4E File Offset: 0x0005004E
		public Formula Formula
		{
			get
			{
				return this.field_8_parsed_expr;
			}
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x060016EA RID: 5866 RVA: 0x00051E56 File Offset: 0x00050056
		protected override string RecordName
		{
			get
			{
				return "FORMULA";
			}
		}

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x060016EB RID: 5867 RVA: 0x00051E5D File Offset: 0x0005005D
		protected override int ValueDataSize
		{
			get
			{
				return 14 + this.field_8_parsed_expr.EncodedSize;
			}
		}

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x060016EC RID: 5868 RVA: 0x00051E6D File Offset: 0x0005006D
		public override short Sid
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x060016ED RID: 5869 RVA: 0x00051E70 File Offset: 0x00050070
		public void SetCachedResultTypeEmptyString()
		{
			this.specialCachedValue = SpecialCachedValue.CreateCachedEmptyValue();
		}

		// Token: 0x060016EE RID: 5870 RVA: 0x00051E7D File Offset: 0x0005007D
		public void SetCachedResultTypeString()
		{
			this.specialCachedValue = SpecialCachedValue.CreateForString();
		}

		// Token: 0x060016EF RID: 5871 RVA: 0x00051E8A File Offset: 0x0005008A
		public void SetCachedResultErrorCode(int errorCode)
		{
			this.specialCachedValue = SpecialCachedValue.CreateCachedErrorCode(errorCode);
		}

		// Token: 0x060016F0 RID: 5872 RVA: 0x00051E98 File Offset: 0x00050098
		public void SetCachedResultBoolean(bool value)
		{
			this.specialCachedValue = SpecialCachedValue.CreateCachedBoolean(value);
		}

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x060016F1 RID: 5873 RVA: 0x00051EA6 File Offset: 0x000500A6
		public bool CachedBooleanValue
		{
			get
			{
				return this.specialCachedValue.GetBooleanValue();
			}
		}

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x060016F2 RID: 5874 RVA: 0x00051EB3 File Offset: 0x000500B3
		public int CachedErrorValue
		{
			get
			{
				return this.specialCachedValue.GetErrorValue();
			}
		}

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x060016F3 RID: 5875 RVA: 0x00051EC0 File Offset: 0x000500C0
		public CellType CachedResultType
		{
			get
			{
				if (this.specialCachedValue == null)
				{
					return CellType.Numeric;
				}
				return this.specialCachedValue.GetValueType();
			}
		}

		// Token: 0x060016F4 RID: 5876 RVA: 0x00051ED8 File Offset: 0x000500D8
		public override bool Equals(object obj)
		{
			if (!(obj is CellValueRecordInterface))
			{
				return false;
			}
			CellValueRecordInterface cellValueRecordInterface = (CellValueRecordInterface)obj;
			return base.Row == cellValueRecordInterface.Row && base.Column == cellValueRecordInterface.Column;
		}

		// Token: 0x060016F5 RID: 5877 RVA: 0x00051F15 File Offset: 0x00050115
		public override int GetHashCode()
		{
			return base.Row ^ base.Column;
		}

		// Token: 0x060016F6 RID: 5878 RVA: 0x00051F24 File Offset: 0x00050124
		protected override void SerializeValue(ILittleEndianOutput out1)
		{
			if (this.specialCachedValue == null)
			{
				out1.WriteDouble(this.field_4_value);
			}
			else
			{
				this.specialCachedValue.Serialize(out1);
			}
			out1.WriteShort((int)this.Options);
			out1.WriteInt(this.field_6_zero);
			this.field_8_parsed_expr.Serialize(out1);
		}

		// Token: 0x060016F7 RID: 5879 RVA: 0x00051F78 File Offset: 0x00050178
		protected override void AppendValueText(StringBuilder buffer)
		{
			buffer.Append("    .value           = ");
			if (this.specialCachedValue == null)
			{
				buffer.Append(this.field_4_value).Append("\n");
			}
			else
			{
				buffer.Append(this.specialCachedValue.FormatDebugString).Append("\n");
			}
			buffer.Append("    .options         = ").Append(this.Options).Append("\n");
			buffer.Append("      .alwaysCalc         = ").Append(this.alwaysCalc.IsSet((int)this.Options)).Append("\n");
			buffer.Append("      .CalcOnLoad         = ").Append(this.calcOnLoad.IsSet((int)this.Options)).Append("\n");
			buffer.Append("      .sharedFormula         = ").Append(this.sharedFormula.IsSet((int)this.Options)).Append("\n");
			buffer.Append("    .zero            = ").Append(this.field_6_zero).Append("\n");
			Ptg[] tokens = this.field_8_parsed_expr.Tokens;
			for (int i = 0; i < tokens.Length; i++)
			{
				buffer.Append("\t Ptg[").Append(i).Append("]=");
				Ptg ptg = tokens[i];
				buffer.Append(ptg.ToString()).Append(ptg.RVAType).Append("\n");
			}
		}

		// Token: 0x060016F8 RID: 5880 RVA: 0x000520F0 File Offset: 0x000502F0
		public override object Clone()
		{
			FormulaRecord formulaRecord = new FormulaRecord();
			base.CopyBaseFields(formulaRecord);
			formulaRecord.field_4_value = this.field_4_value;
			formulaRecord.field_5_options = this.field_5_options;
			formulaRecord.field_6_zero = this.field_6_zero;
			formulaRecord.field_8_parsed_expr = this.field_8_parsed_expr.Copy();
			formulaRecord.specialCachedValue = this.specialCachedValue;
			return formulaRecord;
		}

		// Token: 0x04000D7F RID: 3455
		public const short sid = 6;

		// Token: 0x04000D80 RID: 3456
		private const int FIXED_SIZE = 14;

		// Token: 0x04000D81 RID: 3457
		private double field_4_value;

		// Token: 0x04000D82 RID: 3458
		private short field_5_options;

		// Token: 0x04000D83 RID: 3459
		private BitField alwaysCalc = BitFieldFactory.GetInstance(1);

		// Token: 0x04000D84 RID: 3460
		private BitField calcOnLoad = BitFieldFactory.GetInstance(2);

		// Token: 0x04000D85 RID: 3461
		private BitField sharedFormula = BitFieldFactory.GetInstance(8);

		// Token: 0x04000D86 RID: 3462
		private int field_6_zero;

		// Token: 0x04000D87 RID: 3463
		[NonSerialized]
		private Formula field_8_parsed_expr;

		// Token: 0x04000D88 RID: 3464
		[NonSerialized]
		private SpecialCachedValue specialCachedValue;
	}
}
