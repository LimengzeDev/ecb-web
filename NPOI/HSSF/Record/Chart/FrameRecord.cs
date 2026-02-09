using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001DE RID: 478
	public class FrameRecord : StandardRecord
	{
		// Token: 0x060010C3 RID: 4291 RVA: 0x0003E9E1 File Offset: 0x0003CBE1
		public FrameRecord()
		{
		}

		// Token: 0x060010C4 RID: 4292 RVA: 0x0003EA01 File Offset: 0x0003CC01
		public FrameRecord(RecordInputStream in1)
		{
			this.field_1_borderType = in1.ReadShort();
			this.field_2_options = in1.ReadShort();
		}

		// Token: 0x060010C5 RID: 4293 RVA: 0x0003EA3C File Offset: 0x0003CC3C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[FRAME]\n");
			stringBuilder.Append("    .borderType           = ").Append("0x").Append(HexDump.ToHex(this.BorderType)).Append(" (").Append(this.BorderType).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .options              = ").Append("0x").Append(HexDump.ToHex(this.Options)).Append(" (").Append(this.Options).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("         .autoSize                 = ").Append(this.IsAutoSize).Append('\n');
			stringBuilder.Append("         .autoPosition             = ").Append(this.IsAutoPosition).Append('\n');
			stringBuilder.Append("[/FRAME]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060010C6 RID: 4294 RVA: 0x0003EB4B File Offset: 0x0003CD4B
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_borderType);
			out1.WriteShort((int)this.field_2_options);
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x060010C7 RID: 4295 RVA: 0x0003EB65 File Offset: 0x0003CD65
		protected override int DataSize
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x060010C8 RID: 4296 RVA: 0x0003EB68 File Offset: 0x0003CD68
		public override short Sid
		{
			get
			{
				return 4146;
			}
		}

		// Token: 0x060010C9 RID: 4297 RVA: 0x0003EB70 File Offset: 0x0003CD70
		public override object Clone()
		{
			return new FrameRecord
			{
				field_1_borderType = this.field_1_borderType,
				field_2_options = this.field_2_options
			};
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x060010CA RID: 4298 RVA: 0x0003EB9C File Offset: 0x0003CD9C
		// (set) Token: 0x060010CB RID: 4299 RVA: 0x0003EBA4 File Offset: 0x0003CDA4
		public short BorderType
		{
			get
			{
				return this.field_1_borderType;
			}
			set
			{
				this.field_1_borderType = value;
			}
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x060010CC RID: 4300 RVA: 0x0003EBAD File Offset: 0x0003CDAD
		// (set) Token: 0x060010CD RID: 4301 RVA: 0x0003EBB5 File Offset: 0x0003CDB5
		public short Options
		{
			get
			{
				return this.field_2_options;
			}
			set
			{
				this.field_2_options = value;
			}
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x060010CE RID: 4302 RVA: 0x0003EBBE File Offset: 0x0003CDBE
		// (set) Token: 0x060010CF RID: 4303 RVA: 0x0003EBD1 File Offset: 0x0003CDD1
		public bool IsAutoSize
		{
			get
			{
				return this.autoSize.IsSet((int)this.field_2_options);
			}
			set
			{
				this.field_2_options = this.autoSize.SetShortBoolean(this.field_2_options, value);
			}
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x060010D0 RID: 4304 RVA: 0x0003EBEB File Offset: 0x0003CDEB
		// (set) Token: 0x060010D1 RID: 4305 RVA: 0x0003EBFE File Offset: 0x0003CDFE
		public bool IsAutoPosition
		{
			get
			{
				return this.autoPosition.IsSet((int)this.field_2_options);
			}
			set
			{
				this.field_2_options = this.autoPosition.SetShortBoolean(this.field_2_options, value);
			}
		}

		// Token: 0x040009AE RID: 2478
		public const short sid = 4146;

		// Token: 0x040009AF RID: 2479
		public const short BORDER_TYPE_REGULAR = 0;

		// Token: 0x040009B0 RID: 2480
		public const short BORDER_TYPE_SHADOW = 1;

		// Token: 0x040009B1 RID: 2481
		private short field_1_borderType;

		// Token: 0x040009B2 RID: 2482
		private short field_2_options;

		// Token: 0x040009B3 RID: 2483
		private BitField autoSize = BitFieldFactory.GetInstance(1);

		// Token: 0x040009B4 RID: 2484
		private BitField autoPosition = BitFieldFactory.GetInstance(2);
	}
}
