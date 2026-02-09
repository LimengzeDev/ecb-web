using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000149 RID: 329
	public class ObjectLinkRecord : StandardRecord
	{
		// Token: 0x06000BA4 RID: 2980 RVA: 0x0001C1CE File Offset: 0x0001A3CE
		public ObjectLinkRecord()
		{
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x0001C1D6 File Offset: 0x0001A3D6
		public ObjectLinkRecord(RecordInputStream in1)
		{
			this.field_1_anchorId = in1.ReadShort();
			this.field_2_link1 = in1.ReadShort();
			this.field_3_link2 = in1.ReadShort();
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x0001C204 File Offset: 0x0001A404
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

		// Token: 0x06000BA7 RID: 2983 RVA: 0x0001C328 File Offset: 0x0001A528
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_anchorId);
			out1.WriteShort((int)this.field_2_link1);
			out1.WriteShort((int)this.field_3_link2);
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000BA8 RID: 2984 RVA: 0x0001C34E File Offset: 0x0001A54E
		protected override int DataSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000BA9 RID: 2985 RVA: 0x0001C351 File Offset: 0x0001A551
		public override short Sid
		{
			get
			{
				return 4135;
			}
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x0001C358 File Offset: 0x0001A558
		public override object Clone()
		{
			return new ObjectLinkRecord
			{
				field_1_anchorId = this.field_1_anchorId,
				field_2_link1 = this.field_2_link1,
				field_3_link2 = this.field_3_link2
			};
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000BAB RID: 2987 RVA: 0x0001C390 File Offset: 0x0001A590
		// (set) Token: 0x06000BAC RID: 2988 RVA: 0x0001C398 File Offset: 0x0001A598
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

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000BAD RID: 2989 RVA: 0x0001C3A1 File Offset: 0x0001A5A1
		// (set) Token: 0x06000BAE RID: 2990 RVA: 0x0001C3A9 File Offset: 0x0001A5A9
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

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000BAF RID: 2991 RVA: 0x0001C3B2 File Offset: 0x0001A5B2
		// (set) Token: 0x06000BB0 RID: 2992 RVA: 0x0001C3BA File Offset: 0x0001A5BA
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

		// Token: 0x0400045D RID: 1117
		public const short sid = 4135;

		// Token: 0x0400045E RID: 1118
		private short field_1_anchorId;

		// Token: 0x0400045F RID: 1119
		public static short ANCHOR_ID_CHART_TITLE = 1;

		// Token: 0x04000460 RID: 1120
		public static short ANCHOR_ID_Y_AXIS = 2;

		// Token: 0x04000461 RID: 1121
		public static short ANCHOR_ID_X_AXIS = 3;

		// Token: 0x04000462 RID: 1122
		public static short ANCHOR_ID_SERIES_OR_POINT = 4;

		// Token: 0x04000463 RID: 1123
		public static short ANCHOR_ID_Z_AXIS = 7;

		// Token: 0x04000464 RID: 1124
		private short field_2_link1;

		// Token: 0x04000465 RID: 1125
		private short field_3_link2;
	}
}
