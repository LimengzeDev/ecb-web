using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000400 RID: 1024
	public class FrameRecord : StandardRecord
	{
		// Token: 0x060024D9 RID: 9433 RVA: 0x0006F639 File Offset: 0x0006D839
		public FrameRecord()
		{
		}

		// Token: 0x060024DA RID: 9434 RVA: 0x0006F659 File Offset: 0x0006D859
		public FrameRecord(RecordInputStream in1)
		{
			this.field_1_borderType = in1.ReadShort();
			this.field_2_options = in1.ReadShort();
		}

		// Token: 0x060024DB RID: 9435 RVA: 0x0006F694 File Offset: 0x0006D894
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

		// Token: 0x060024DC RID: 9436 RVA: 0x0006F7A3 File Offset: 0x0006D9A3
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_borderType);
			out1.WriteShort((int)this.field_2_options);
		}

		// Token: 0x17000A28 RID: 2600
		// (get) Token: 0x060024DD RID: 9437 RVA: 0x0006F7BD File Offset: 0x0006D9BD
		protected override int DataSize
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x17000A29 RID: 2601
		// (get) Token: 0x060024DE RID: 9438 RVA: 0x0006F7C0 File Offset: 0x0006D9C0
		public override short Sid
		{
			get
			{
				return 4146;
			}
		}

		// Token: 0x060024DF RID: 9439 RVA: 0x0006F7C8 File Offset: 0x0006D9C8
		public override object Clone()
		{
			return new FrameRecord
			{
				field_1_borderType = this.field_1_borderType,
				field_2_options = this.field_2_options
			};
		}

		// Token: 0x17000A2A RID: 2602
		// (get) Token: 0x060024E0 RID: 9440 RVA: 0x0006F7F4 File Offset: 0x0006D9F4
		// (set) Token: 0x060024E1 RID: 9441 RVA: 0x0006F7FC File Offset: 0x0006D9FC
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

		// Token: 0x17000A2B RID: 2603
		// (get) Token: 0x060024E2 RID: 9442 RVA: 0x0006F805 File Offset: 0x0006DA05
		// (set) Token: 0x060024E3 RID: 9443 RVA: 0x0006F80D File Offset: 0x0006DA0D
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

		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x060024E4 RID: 9444 RVA: 0x0006F816 File Offset: 0x0006DA16
		// (set) Token: 0x060024E5 RID: 9445 RVA: 0x0006F829 File Offset: 0x0006DA29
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

		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x060024E6 RID: 9446 RVA: 0x0006F843 File Offset: 0x0006DA43
		// (set) Token: 0x060024E7 RID: 9447 RVA: 0x0006F856 File Offset: 0x0006DA56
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

		// Token: 0x04001245 RID: 4677
		public const short sid = 4146;

		// Token: 0x04001246 RID: 4678
		private short field_1_borderType;

		// Token: 0x04001247 RID: 4679
		public static short BORDER_TYPE_REGULAR = 0;

		// Token: 0x04001248 RID: 4680
		public static short BORDER_TYPE_SHADOW = 1;

		// Token: 0x04001249 RID: 4681
		private short field_2_options;

		// Token: 0x0400124A RID: 4682
		private BitField autoSize = BitFieldFactory.GetInstance(1);

		// Token: 0x0400124B RID: 4683
		private BitField autoPosition = BitFieldFactory.GetInstance(2);
	}
}
