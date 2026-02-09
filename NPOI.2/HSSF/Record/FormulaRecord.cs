using System;
using System.Text;
using NPOI.HSSF.Record.Formula;
using NPOI.SS.Formula;
using NPOI.SS.UserModel;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002CE RID: 718
	[Serializable]
	public class FormulaRecord : CellRecord
	{
		// Token: 0x06001A0D RID: 6669 RVA: 0x0004918C File Offset: 0x0004738C
		public FormulaRecord()
		{
			this.field_8_parsed_expr = Formula.Create(Ptg.EMPTY_PTG_ARRAY);
		}

		// Token: 0x06001A0E RID: 6670 RVA: 0x000491C8 File Offset: 0x000473C8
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

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x06001A0F RID: 6671 RVA: 0x00049259 File Offset: 0x00047459
		public bool HasCachedResultString
		{
			get
			{
				return this.specialCachedValue != null && this.specialCachedValue.GetTypeCode() == 0;
			}
		}

		// Token: 0x06001A10 RID: 6672 RVA: 0x00049273 File Offset: 0x00047473
		public void SetParsedExpression(Ptg[] ptgs)
		{
			this.field_8_parsed_expr = Formula.Create(ptgs);
		}

		// Token: 0x06001A11 RID: 6673 RVA: 0x00049281 File Offset: 0x00047481
		public void SetSharedFormula(bool flag)
		{
			this.field_5_options = this.sharedFormula.SetShortBoolean(this.field_5_options, flag);
		}

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06001A12 RID: 6674 RVA: 0x0004929B File Offset: 0x0004749B
		// (set) Token: 0x06001A13 RID: 6675 RVA: 0x000492A3 File Offset: 0x000474A3
		public double Value
		{
			get
			{
				return this.field_4_value;
			}
			set
			{
				this.field_4_value = value;
			}
		}

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06001A14 RID: 6676 RVA: 0x000492AC File Offset: 0x000474AC
		// (set) Token: 0x06001A15 RID: 6677 RVA: 0x000492B4 File Offset: 0x000474B4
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

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06001A16 RID: 6678 RVA: 0x000492BD File Offset: 0x000474BD
		// (set) Token: 0x06001A17 RID: 6679 RVA: 0x000492D0 File Offset: 0x000474D0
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

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x06001A18 RID: 6680 RVA: 0x000492EA File Offset: 0x000474EA
		// (set) Token: 0x06001A19 RID: 6681 RVA: 0x000492FD File Offset: 0x000474FD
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

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06001A1A RID: 6682 RVA: 0x00049317 File Offset: 0x00047517
		// (set) Token: 0x06001A1B RID: 6683 RVA: 0x0004932A File Offset: 0x0004752A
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

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x06001A1C RID: 6684 RVA: 0x00049344 File Offset: 0x00047544
		// (set) Token: 0x06001A1D RID: 6685 RVA: 0x00049351 File Offset: 0x00047551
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

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x06001A1E RID: 6686 RVA: 0x0004935F File Offset: 0x0004755F
		public Formula Formula
		{
			get
			{
				return this.field_8_parsed_expr;
			}
		}

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x06001A1F RID: 6687 RVA: 0x00049367 File Offset: 0x00047567
		protected override string RecordName
		{
			get
			{
				return "FORMULA";
			}
		}

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x06001A20 RID: 6688 RVA: 0x0004936E File Offset: 0x0004756E
		protected override int ValueDataSize
		{
			get
			{
				return FormulaRecord.FIXED_SIZE + this.field_8_parsed_expr.EncodedSize;
			}
		}

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x06001A21 RID: 6689 RVA: 0x00049381 File Offset: 0x00047581
		public override short Sid
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x06001A22 RID: 6690 RVA: 0x00049384 File Offset: 0x00047584
		public void SetCachedResultTypeEmptyString()
		{
			this.specialCachedValue = SpecialCachedValue.CreateCachedEmptyValue();
		}

		// Token: 0x06001A23 RID: 6691 RVA: 0x00049391 File Offset: 0x00047591
		public void SetCachedResultTypeString()
		{
			this.specialCachedValue = SpecialCachedValue.CreateForString();
		}

		// Token: 0x06001A24 RID: 6692 RVA: 0x0004939E File Offset: 0x0004759E
		public void SetCachedResultErrorCode(int errorCode)
		{
			this.specialCachedValue = SpecialCachedValue.CreateCachedErrorCode(errorCode);
		}

		// Token: 0x06001A25 RID: 6693 RVA: 0x000493AC File Offset: 0x000475AC
		public void SetCachedResultBoolean(bool value)
		{
			this.specialCachedValue = SpecialCachedValue.CreateCachedBoolean(value);
		}

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x06001A26 RID: 6694 RVA: 0x000493BA File Offset: 0x000475BA
		public bool CachedBooleanValue
		{
			get
			{
				return this.specialCachedValue.GetBooleanValue();
			}
		}

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x06001A27 RID: 6695 RVA: 0x000493C7 File Offset: 0x000475C7
		public int CachedErrorValue
		{
			get
			{
				return this.specialCachedValue.GetErrorValue();
			}
		}

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x06001A28 RID: 6696 RVA: 0x000493D4 File Offset: 0x000475D4
		public CellType CachedResultType
		{
			get
			{
				if (this.specialCachedValue == null)
				{
					return CellType.NUMERIC;
				}
				return this.specialCachedValue.GetValueType();
			}
		}

		// Token: 0x06001A29 RID: 6697 RVA: 0x000493EC File Offset: 0x000475EC
		public override bool Equals(object obj)
		{
			if (!(obj is CellValueRecordInterface))
			{
				return false;
			}
			CellValueRecordInterface cellValueRecordInterface = (CellValueRecordInterface)obj;
			return base.Row == cellValueRecordInterface.Row && base.Column == cellValueRecordInterface.Column;
		}

		// Token: 0x06001A2A RID: 6698 RVA: 0x0004942C File Offset: 0x0004762C
		protected override void SerializeValue(LittleEndianOutput out1)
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

		// Token: 0x06001A2B RID: 6699 RVA: 0x00049480 File Offset: 0x00047680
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

		// Token: 0x06001A2C RID: 6700 RVA: 0x000495F8 File Offset: 0x000477F8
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

		// Token: 0x04000C4F RID: 3151
		public const short sid = 6;

		// Token: 0x04000C50 RID: 3152
		private static int FIXED_SIZE = 14;

		// Token: 0x04000C51 RID: 3153
		private double field_4_value;

		// Token: 0x04000C52 RID: 3154
		private short field_5_options;

		// Token: 0x04000C53 RID: 3155
		private BitField alwaysCalc = BitFieldFactory.GetInstance(1);

		// Token: 0x04000C54 RID: 3156
		private BitField calcOnLoad = BitFieldFactory.GetInstance(2);

		// Token: 0x04000C55 RID: 3157
		private BitField sharedFormula = BitFieldFactory.GetInstance(8);

		// Token: 0x04000C56 RID: 3158
		private int field_6_zero;

		// Token: 0x04000C57 RID: 3159
		private Formula field_8_parsed_expr;

		// Token: 0x04000C58 RID: 3160
		private SpecialCachedValue specialCachedValue;

		// Token: 0x04000C59 RID: 3161
		private byte[] value_data;

		// Token: 0x04000C5A RID: 3162
		private byte[] all_data;
	}
}
