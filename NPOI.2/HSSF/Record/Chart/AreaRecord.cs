using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200030E RID: 782
	public class AreaRecord : StandardRecord
	{
		// Token: 0x06001CD9 RID: 7385 RVA: 0x0005246D File Offset: 0x0005066D
		public AreaRecord()
		{
		}

		// Token: 0x06001CDA RID: 7386 RVA: 0x00052499 File Offset: 0x00050699
		public AreaRecord(RecordInputStream in1)
		{
			this.field_1_formatFlags = in1.ReadShort();
		}

		// Token: 0x06001CDB RID: 7387 RVA: 0x000524D4 File Offset: 0x000506D4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[AREA]\n");
			stringBuilder.Append("    .formatFlags          = ").Append("0x").Append(HexDump.ToHex(this.FormatFlags)).Append(" (").Append(this.FormatFlags).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("         .stacked                  = ").Append(this.IsStacked).Append('\n');
			stringBuilder.Append("         .DisplayAsPercentage      = ").Append(this.IsDisplayAsPercentage).Append('\n');
			stringBuilder.Append("         .shadow                   = ").Append(this.IsShadow).Append('\n');
			stringBuilder.Append("[/AREA]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001CDC RID: 7388 RVA: 0x000525B0 File Offset: 0x000507B0
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_formatFlags);
		}

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x06001CDD RID: 7389 RVA: 0x000525BE File Offset: 0x000507BE
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x06001CDE RID: 7390 RVA: 0x000525C1 File Offset: 0x000507C1
		public override short Sid
		{
			get
			{
				return 4122;
			}
		}

		// Token: 0x06001CDF RID: 7391 RVA: 0x000525C8 File Offset: 0x000507C8
		public override object Clone()
		{
			return new AreaRecord
			{
				field_1_formatFlags = this.field_1_formatFlags
			};
		}

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x06001CE0 RID: 7392 RVA: 0x000525E8 File Offset: 0x000507E8
		// (set) Token: 0x06001CE1 RID: 7393 RVA: 0x000525F0 File Offset: 0x000507F0
		public short FormatFlags
		{
			get
			{
				return this.field_1_formatFlags;
			}
			set
			{
				this.field_1_formatFlags = value;
			}
		}

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x06001CE2 RID: 7394 RVA: 0x000525F9 File Offset: 0x000507F9
		// (set) Token: 0x06001CE3 RID: 7395 RVA: 0x0005260C File Offset: 0x0005080C
		public bool IsStacked
		{
			get
			{
				return this.stacked.IsSet((int)this.field_1_formatFlags);
			}
			set
			{
				this.field_1_formatFlags = this.stacked.SetShortBoolean(this.field_1_formatFlags, value);
			}
		}

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06001CE4 RID: 7396 RVA: 0x00052626 File Offset: 0x00050826
		// (set) Token: 0x06001CE5 RID: 7397 RVA: 0x00052639 File Offset: 0x00050839
		public bool IsDisplayAsPercentage
		{
			get
			{
				return this.DisplayAsPercentage.IsSet((int)this.field_1_formatFlags);
			}
			set
			{
				this.field_1_formatFlags = this.DisplayAsPercentage.SetShortBoolean(this.field_1_formatFlags, value);
			}
		}

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06001CE6 RID: 7398 RVA: 0x00052653 File Offset: 0x00050853
		// (set) Token: 0x06001CE7 RID: 7399 RVA: 0x00052666 File Offset: 0x00050866
		public bool IsShadow
		{
			get
			{
				return this.shadow.IsSet((int)this.field_1_formatFlags);
			}
			set
			{
				this.field_1_formatFlags = this.shadow.SetShortBoolean(this.field_1_formatFlags, value);
			}
		}

		// Token: 0x04000DA1 RID: 3489
		public const short sid = 4122;

		// Token: 0x04000DA2 RID: 3490
		private short field_1_formatFlags;

		// Token: 0x04000DA3 RID: 3491
		private BitField stacked = BitFieldFactory.GetInstance(1);

		// Token: 0x04000DA4 RID: 3492
		private BitField DisplayAsPercentage = BitFieldFactory.GetInstance(2);

		// Token: 0x04000DA5 RID: 3493
		private BitField shadow = BitFieldFactory.GetInstance(4);
	}
}
