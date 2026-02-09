using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001E2 RID: 482
	public class ObjectLinkRecord : StandardRecord
	{
		// Token: 0x06001113 RID: 4371 RVA: 0x0003F7D9 File Offset: 0x0003D9D9
		public ObjectLinkRecord()
		{
		}

		// Token: 0x06001114 RID: 4372 RVA: 0x0003F7E1 File Offset: 0x0003D9E1
		public ObjectLinkRecord(RecordInputStream in1)
		{
			this.field_1_anchorId = in1.ReadShort();
			this.field_2_link1 = in1.ReadShort();
			this.field_3_link2 = in1.ReadShort();
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x0003F810 File Offset: 0x0003DA10
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[OBJECTLINK]\n");
			stringBuilder.Append("    .AnchorId             = ").Append("0x").Append(HexDump.ToHex(this.AnchorId)).Append(" (").Append(this.AnchorId).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .link1                = ").Append("0x").Append(HexDump.ToHex(this.Link1)).Append(" (").Append(this.Link1).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .link2                = ").Append("0x").Append(HexDump.ToHex(this.Link2)).Append(" (").Append(this.Link2).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/OBJECTLINK]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001116 RID: 4374 RVA: 0x0003F934 File Offset: 0x0003DB34
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_anchorId);
			out1.WriteShort((int)this.field_2_link1);
			out1.WriteShort((int)this.field_3_link2);
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06001117 RID: 4375 RVA: 0x0003F95A File Offset: 0x0003DB5A
		protected override int DataSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06001118 RID: 4376 RVA: 0x0003F95D File Offset: 0x0003DB5D
		public override short Sid
		{
			get
			{
				return 4135;
			}
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x0003F964 File Offset: 0x0003DB64
		public override object Clone()
		{
			return new ObjectLinkRecord
			{
				field_1_anchorId = this.field_1_anchorId,
				field_2_link1 = this.field_2_link1,
				field_3_link2 = this.field_3_link2
			};
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x0600111A RID: 4378 RVA: 0x0003F99C File Offset: 0x0003DB9C
		// (set) Token: 0x0600111B RID: 4379 RVA: 0x0003F9A4 File Offset: 0x0003DBA4
		public short AnchorId
		{
			get
			{
				return this.field_1_anchorId;
			}
			set
			{
				this.field_1_anchorId = value;
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x0600111C RID: 4380 RVA: 0x0003F9AD File Offset: 0x0003DBAD
		// (set) Token: 0x0600111D RID: 4381 RVA: 0x0003F9B5 File Offset: 0x0003DBB5
		public short Link1
		{
			get
			{
				return this.field_2_link1;
			}
			set
			{
				this.field_2_link1 = value;
			}
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x0600111E RID: 4382 RVA: 0x0003F9BE File Offset: 0x0003DBBE
		// (set) Token: 0x0600111F RID: 4383 RVA: 0x0003F9C6 File Offset: 0x0003DBC6
		public short Link2
		{
			get
			{
				return this.field_3_link2;
			}
			set
			{
				this.field_3_link2 = value;
			}
		}

		// Token: 0x040009E4 RID: 2532
		public const short sid = 4135;

		// Token: 0x040009E5 RID: 2533
		public const short ANCHOR_ID_CHART_TITLE = 1;

		// Token: 0x040009E6 RID: 2534
		public const short ANCHOR_ID_Y_AXIS = 2;

		// Token: 0x040009E7 RID: 2535
		public const short ANCHOR_ID_X_AXIS = 3;

		// Token: 0x040009E8 RID: 2536
		public const short ANCHOR_ID_SERIES_OR_POINT = 4;

		// Token: 0x040009E9 RID: 2537
		public const short ANCHOR_ID_Z_AXIS = 7;

		// Token: 0x040009EA RID: 2538
		private short field_1_anchorId;

		// Token: 0x040009EB RID: 2539
		private short field_2_link1;

		// Token: 0x040009EC RID: 2540
		private short field_3_link2;
	}
}
