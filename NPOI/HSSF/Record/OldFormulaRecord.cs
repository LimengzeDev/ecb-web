using System;
using System.Text;
using NPOI.SS.Formula;
using NPOI.SS.Formula.PTG;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000075 RID: 117
	public class OldFormulaRecord : OldCellRecord
	{
		// Token: 0x060002AE RID: 686 RVA: 0x0000B0B0 File Offset: 0x000092B0
		public OldFormulaRecord(RecordInputStream ris) : base(ris, ris.Sid == 6)
		{
			if (this.IsBiff2)
			{
				this.field_4_value = ris.ReadDouble();
			}
			else
			{
				long num = ris.ReadLong();
				this.specialCachedValue = SpecialCachedValue.Create(num);
				if (this.specialCachedValue == null)
				{
					this.field_4_value = BitConverter.Int64BitsToDouble(num);
				}
			}
			if (this.IsBiff2)
			{
				this.field_5_options = (short)ris.ReadUByte();
			}
			else
			{
				this.field_5_options = ris.ReadShort();
			}
			int encodedTokenLen = (int)ris.ReadShort();
			int totalEncodedLen = ris.Available();
			this.field_6_Parsed_expr = Formula.Read(encodedTokenLen, ris, totalEncodedLen);
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000B149 File Offset: 0x00009349
		public CellType GetCachedResultType()
		{
			if (this.specialCachedValue == null)
			{
				return CellType.Numeric;
			}
			return this.specialCachedValue.GetValueType();
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000B160 File Offset: 0x00009360
		public bool GetCachedBooleanValue()
		{
			return this.specialCachedValue.GetBooleanValue();
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000B16D File Offset: 0x0000936D
		public int GetCachedErrorValue()
		{
			return this.specialCachedValue.GetErrorValue();
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x0000B17A File Offset: 0x0000937A
		public double Value
		{
			get
			{
				return this.field_4_value;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x0000B182 File Offset: 0x00009382
		public short Options
		{
			get
			{
				return this.field_5_options;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x0000B18A File Offset: 0x0000938A
		public Ptg[] ParsedExpression
		{
			get
			{
				return this.field_6_Parsed_expr.Tokens;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x0000B197 File Offset: 0x00009397
		public Formula Formula
		{
			get
			{
				return this.field_6_Parsed_expr;
			}
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000B19F File Offset: 0x0000939F
		protected override void AppendValueText(StringBuilder sb)
		{
			sb.Append("    .value       = ").Append(this.Value).Append("\n");
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x0000B1C2 File Offset: 0x000093C2
		protected override string RecordName
		{
			get
			{
				return "Old Formula";
			}
		}

		// Token: 0x040001D0 RID: 464
		public const short biff2_sid = 6;

		// Token: 0x040001D1 RID: 465
		public const short biff3_sid = 518;

		// Token: 0x040001D2 RID: 466
		public const short biff4_sid = 1030;

		// Token: 0x040001D3 RID: 467
		public const short biff5_sid = 6;

		// Token: 0x040001D4 RID: 468
		private SpecialCachedValue specialCachedValue;

		// Token: 0x040001D5 RID: 469
		private double field_4_value;

		// Token: 0x040001D6 RID: 470
		private short field_5_options;

		// Token: 0x040001D7 RID: 471
		private Formula field_6_Parsed_expr;
	}
}
