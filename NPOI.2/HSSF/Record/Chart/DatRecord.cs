using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000275 RID: 629
	public class DatRecord : StandardRecord
	{
		// Token: 0x060016BA RID: 5818 RVA: 0x0003D88B File Offset: 0x0003BA8B
		public DatRecord()
		{
		}

		// Token: 0x060016BB RID: 5819 RVA: 0x0003D8C4 File Offset: 0x0003BAC4
		public DatRecord(RecordInputStream in1)
		{
			this.field_1_options = in1.ReadShort();
		}

		// Token: 0x060016BC RID: 5820 RVA: 0x0003D914 File Offset: 0x0003BB14
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[DAT]\n");
			stringBuilder.Append("    .options              = ").Append("0x").Append(HexDump.ToHex(this.Options)).Append(" (").Append(this.Options).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("         .horizontalBorder         = ").Append(this.IsHorizontalBorder()).Append('\n');
			stringBuilder.Append("         .verticalBorder           = ").Append(this.IsVerticalBorder()).Append('\n');
			stringBuilder.Append("         .border                   = ").Append(this.IsBorder()).Append('\n');
			stringBuilder.Append("         .showSeriesKey            = ").Append(this.IsShowSeriesKey()).Append('\n');
			stringBuilder.Append("[/DAT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060016BD RID: 5821 RVA: 0x0003DA0E File Offset: 0x0003BC0E
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_options);
		}

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x060016BE RID: 5822 RVA: 0x0003DA1C File Offset: 0x0003BC1C
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x060016BF RID: 5823 RVA: 0x0003DA1F File Offset: 0x0003BC1F
		public override short Sid
		{
			get
			{
				return 4195;
			}
		}

		// Token: 0x060016C0 RID: 5824 RVA: 0x0003DA28 File Offset: 0x0003BC28
		public override object Clone()
		{
			return new DatRecord
			{
				field_1_options = this.field_1_options
			};
		}

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x060016C1 RID: 5825 RVA: 0x0003DA48 File Offset: 0x0003BC48
		// (set) Token: 0x060016C2 RID: 5826 RVA: 0x0003DA50 File Offset: 0x0003BC50
		public short Options
		{
			get
			{
				return this.field_1_options;
			}
			set
			{
				this.field_1_options = value;
			}
		}

		// Token: 0x060016C3 RID: 5827 RVA: 0x0003DA59 File Offset: 0x0003BC59
		public void SetHorizontalBorder(bool value)
		{
			this.field_1_options = this.horizontalBorder.SetShortBoolean(this.field_1_options, value);
		}

		// Token: 0x060016C4 RID: 5828 RVA: 0x0003DA73 File Offset: 0x0003BC73
		public bool IsHorizontalBorder()
		{
			return this.horizontalBorder.IsSet((int)this.field_1_options);
		}

		// Token: 0x060016C5 RID: 5829 RVA: 0x0003DA86 File Offset: 0x0003BC86
		public void SetVerticalBorder(bool value)
		{
			this.field_1_options = this.verticalBorder.SetShortBoolean(this.field_1_options, value);
		}

		// Token: 0x060016C6 RID: 5830 RVA: 0x0003DAA0 File Offset: 0x0003BCA0
		public bool IsVerticalBorder()
		{
			return this.verticalBorder.IsSet((int)this.field_1_options);
		}

		// Token: 0x060016C7 RID: 5831 RVA: 0x0003DAB3 File Offset: 0x0003BCB3
		public void SetBorder(bool value)
		{
			this.field_1_options = this.border.SetShortBoolean(this.field_1_options, value);
		}

		// Token: 0x060016C8 RID: 5832 RVA: 0x0003DACD File Offset: 0x0003BCCD
		public bool IsBorder()
		{
			return this.border.IsSet((int)this.field_1_options);
		}

		// Token: 0x060016C9 RID: 5833 RVA: 0x0003DAE0 File Offset: 0x0003BCE0
		public void SetShowSeriesKey(bool value)
		{
			this.field_1_options = this.showSeriesKey.SetShortBoolean(this.field_1_options, value);
		}

		// Token: 0x060016CA RID: 5834 RVA: 0x0003DAFA File Offset: 0x0003BCFA
		public bool IsShowSeriesKey()
		{
			return this.showSeriesKey.IsSet((int)this.field_1_options);
		}

		// Token: 0x04000A06 RID: 2566
		public const short sid = 4195;

		// Token: 0x04000A07 RID: 2567
		private short field_1_options;

		// Token: 0x04000A08 RID: 2568
		private BitField horizontalBorder = BitFieldFactory.GetInstance(1);

		// Token: 0x04000A09 RID: 2569
		private BitField verticalBorder = BitFieldFactory.GetInstance(2);

		// Token: 0x04000A0A RID: 2570
		private BitField border = BitFieldFactory.GetInstance(4);

		// Token: 0x04000A0B RID: 2571
		private BitField showSeriesKey = BitFieldFactory.GetInstance(8);
	}
}
