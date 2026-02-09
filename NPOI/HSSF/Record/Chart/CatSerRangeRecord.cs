using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200004E RID: 78
	public class CatSerRangeRecord : StandardRecord
	{
		// Token: 0x06000192 RID: 402 RVA: 0x00008EB5 File Offset: 0x000070B5
		public CatSerRangeRecord()
		{
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00008EE4 File Offset: 0x000070E4
		public CatSerRangeRecord(RecordInputStream in1)
		{
			this.field_1_catCross = in1.ReadShort();
			this.field_2_catLabel = in1.ReadShort();
			this.field_3_catMark = in1.ReadShort();
			this.field_4_options = in1.ReadShort();
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00008F4C File Offset: 0x0000714C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[CATSERRANGE]\n");
			stringBuilder.Append("    .catCross        = ").Append("0x").Append(HexDump.ToHex(this.CrossPoint)).Append(" (").Append(this.CrossPoint).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .catLabel       = ").Append("0x").Append(HexDump.ToHex(this.LabelInterval)).Append(" (").Append(this.LabelInterval).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .catMark    = ").Append("0x").Append(HexDump.ToHex(this.MarkInterval)).Append(" (").Append(this.MarkInterval).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .options              = ").Append("0x").Append(HexDump.ToHex(this.Options)).Append(" (").Append(this.Options).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("         .fBetween        = ").Append(this.IsBetween).Append('\n');
			stringBuilder.Append("         .fMaxCross       = ").Append(this.IsMaxCross).Append('\n');
			stringBuilder.Append("         .fReverse        = ").Append(this.IsReverse).Append('\n');
			stringBuilder.Append("[/CATSERRANGE]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000195 RID: 405 RVA: 0x0000911B File Offset: 0x0000731B
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_catCross);
			out1.WriteShort((int)this.field_2_catLabel);
			out1.WriteShort((int)this.field_3_catMark);
			out1.WriteShort((int)this.field_4_options);
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000196 RID: 406 RVA: 0x0000914D File Offset: 0x0000734D
		protected override int DataSize
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00009150 File Offset: 0x00007350
		public override short Sid
		{
			get
			{
				return 4128;
			}
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00009158 File Offset: 0x00007358
		public override object Clone()
		{
			return new CatSerRangeRecord
			{
				field_1_catCross = this.field_1_catCross,
				field_2_catLabel = this.field_2_catLabel,
				field_3_catMark = this.field_3_catMark,
				field_4_options = this.field_4_options
			};
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000199 RID: 409 RVA: 0x0000919C File Offset: 0x0000739C
		// (set) Token: 0x0600019A RID: 410 RVA: 0x000091A4 File Offset: 0x000073A4
		public short CrossPoint
		{
			get
			{
				return this.field_1_catCross;
			}
			set
			{
				this.field_1_catCross = value;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600019B RID: 411 RVA: 0x000091AD File Offset: 0x000073AD
		// (set) Token: 0x0600019C RID: 412 RVA: 0x000091B5 File Offset: 0x000073B5
		public short LabelInterval
		{
			get
			{
				return this.field_2_catLabel;
			}
			set
			{
				this.field_2_catLabel = value;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600019D RID: 413 RVA: 0x000091BE File Offset: 0x000073BE
		// (set) Token: 0x0600019E RID: 414 RVA: 0x000091C6 File Offset: 0x000073C6
		public short MarkInterval
		{
			get
			{
				return this.field_3_catMark;
			}
			set
			{
				this.field_3_catMark = value;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600019F RID: 415 RVA: 0x000091CF File Offset: 0x000073CF
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x000091D7 File Offset: 0x000073D7
		public short Options
		{
			get
			{
				return this.field_4_options;
			}
			set
			{
				this.field_4_options = value;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x000091E0 File Offset: 0x000073E0
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x000091F3 File Offset: 0x000073F3
		public bool IsBetween
		{
			get
			{
				return this.fBetween.IsSet((int)this.field_4_options);
			}
			set
			{
				this.field_4_options = this.fBetween.SetShortBoolean(this.field_4_options, value);
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x0000920D File Offset: 0x0000740D
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x00009220 File Offset: 0x00007420
		public bool IsMaxCross
		{
			get
			{
				return this.fMaxCross.IsSet((int)this.field_4_options);
			}
			set
			{
				this.field_4_options = this.fMaxCross.SetShortBoolean(this.field_4_options, value);
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x0000923A File Offset: 0x0000743A
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x0000924D File Offset: 0x0000744D
		public bool IsReverse
		{
			get
			{
				return this.fReverse.IsSet((int)this.field_4_options);
			}
			set
			{
				this.field_4_options = this.fReverse.SetShortBoolean(this.field_4_options, value);
			}
		}

		// Token: 0x0400015F RID: 351
		public const short sid = 4128;

		// Token: 0x04000160 RID: 352
		private short field_1_catCross;

		// Token: 0x04000161 RID: 353
		private short field_2_catLabel;

		// Token: 0x04000162 RID: 354
		private short field_3_catMark;

		// Token: 0x04000163 RID: 355
		private short field_4_options;

		// Token: 0x04000164 RID: 356
		private BitField fBetween = BitFieldFactory.GetInstance(1);

		// Token: 0x04000165 RID: 357
		private BitField fMaxCross = BitFieldFactory.GetInstance(2);

		// Token: 0x04000166 RID: 358
		private BitField fReverse = BitFieldFactory.GetInstance(4);
	}
}
