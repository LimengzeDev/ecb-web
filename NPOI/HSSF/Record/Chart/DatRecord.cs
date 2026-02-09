using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001DB RID: 475
	public class DatRecord : StandardRecord
	{
		// Token: 0x06001099 RID: 4249 RVA: 0x0003E3DE File Offset: 0x0003C5DE
		public DatRecord()
		{
		}

		// Token: 0x0600109A RID: 4250 RVA: 0x0003E418 File Offset: 0x0003C618
		public DatRecord(RecordInputStream in1)
		{
			this.field_1_options = in1.ReadShort();
		}

		// Token: 0x0600109B RID: 4251 RVA: 0x0003E468 File Offset: 0x0003C668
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

		// Token: 0x0600109C RID: 4252 RVA: 0x0003E562 File Offset: 0x0003C762
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_options);
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x0600109D RID: 4253 RVA: 0x0003E570 File Offset: 0x0003C770
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x0600109E RID: 4254 RVA: 0x0003E573 File Offset: 0x0003C773
		public override short Sid
		{
			get
			{
				return 4195;
			}
		}

		// Token: 0x0600109F RID: 4255 RVA: 0x0003E57C File Offset: 0x0003C77C
		public override object Clone()
		{
			return new DatRecord
			{
				field_1_options = this.field_1_options
			};
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x060010A0 RID: 4256 RVA: 0x0003E59C File Offset: 0x0003C79C
		// (set) Token: 0x060010A1 RID: 4257 RVA: 0x0003E5A4 File Offset: 0x0003C7A4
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

		// Token: 0x060010A2 RID: 4258 RVA: 0x0003E5AD File Offset: 0x0003C7AD
		public void SetHorizontalBorder(bool value)
		{
			this.field_1_options = this.horizontalBorder.SetShortBoolean(this.field_1_options, value);
		}

		// Token: 0x060010A3 RID: 4259 RVA: 0x0003E5C7 File Offset: 0x0003C7C7
		public bool IsHorizontalBorder()
		{
			return this.horizontalBorder.IsSet((int)this.field_1_options);
		}

		// Token: 0x060010A4 RID: 4260 RVA: 0x0003E5DA File Offset: 0x0003C7DA
		public void SetVerticalBorder(bool value)
		{
			this.field_1_options = this.verticalBorder.SetShortBoolean(this.field_1_options, value);
		}

		// Token: 0x060010A5 RID: 4261 RVA: 0x0003E5F4 File Offset: 0x0003C7F4
		public bool IsVerticalBorder()
		{
			return this.verticalBorder.IsSet((int)this.field_1_options);
		}

		// Token: 0x060010A6 RID: 4262 RVA: 0x0003E607 File Offset: 0x0003C807
		public void SetBorder(bool value)
		{
			this.field_1_options = this.border.SetShortBoolean(this.field_1_options, value);
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x0003E621 File Offset: 0x0003C821
		public bool IsBorder()
		{
			return this.border.IsSet((int)this.field_1_options);
		}

		// Token: 0x060010A8 RID: 4264 RVA: 0x0003E634 File Offset: 0x0003C834
		public void SetShowSeriesKey(bool value)
		{
			this.field_1_options = this.showSeriesKey.SetShortBoolean(this.field_1_options, value);
		}

		// Token: 0x060010A9 RID: 4265 RVA: 0x0003E64E File Offset: 0x0003C84E
		public bool IsShowSeriesKey()
		{
			return this.showSeriesKey.IsSet((int)this.field_1_options);
		}

		// Token: 0x040009A0 RID: 2464
		public const short sid = 4195;

		// Token: 0x040009A1 RID: 2465
		private short field_1_options;

		// Token: 0x040009A2 RID: 2466
		private BitField horizontalBorder = BitFieldFactory.GetInstance(1);

		// Token: 0x040009A3 RID: 2467
		private BitField verticalBorder = BitFieldFactory.GetInstance(2);

		// Token: 0x040009A4 RID: 2468
		private BitField border = BitFieldFactory.GetInstance(4);

		// Token: 0x040009A5 RID: 2469
		private BitField showSeriesKey = BitFieldFactory.GetInstance(8);
	}
}
