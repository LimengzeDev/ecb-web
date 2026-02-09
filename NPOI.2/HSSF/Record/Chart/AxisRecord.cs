using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000184 RID: 388
	public class AxisRecord : StandardRecord
	{
		// Token: 0x06000E54 RID: 3668 RVA: 0x00024D5C File Offset: 0x00022F5C
		public AxisRecord()
		{
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x00024D64 File Offset: 0x00022F64
		public AxisRecord(RecordInputStream in1)
		{
			this.field_1_axisType = in1.ReadShort();
			this.field_2_reserved1 = in1.ReadInt();
			this.field_3_reserved2 = in1.ReadInt();
			this.field_4_reserved3 = in1.ReadInt();
			this.field_5_reserved4 = in1.ReadInt();
		}

		// Token: 0x06000E56 RID: 3670 RVA: 0x00024DB4 File Offset: 0x00022FB4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[AXIS]\n");
			stringBuilder.Append("    .axisType             = ").Append("0x").Append(HexDump.ToHex(this.AxisType)).Append(" (").Append(this.AxisType).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .reserved1            = ").Append("0x").Append(HexDump.ToHex(this.Reserved1)).Append(" (").Append(this.Reserved1).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .reserved2            = ").Append("0x").Append(HexDump.ToHex(this.Reserved2)).Append(" (").Append(this.Reserved2).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .reserved3            = ").Append("0x").Append(HexDump.ToHex(this.Reserved3)).Append(" (").Append(this.Reserved3).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .reserved4            = ").Append("0x").Append(HexDump.ToHex(this.Reserved4)).Append(" (").Append(this.Reserved4).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/AXIS]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x00024F7A File Offset: 0x0002317A
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_axisType);
			out1.WriteInt(this.field_2_reserved1);
			out1.WriteInt(this.field_3_reserved2);
			out1.WriteInt(this.field_4_reserved3);
			out1.WriteInt(this.field_5_reserved4);
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06000E58 RID: 3672 RVA: 0x00024FB8 File Offset: 0x000231B8
		protected override int DataSize
		{
			get
			{
				return 18;
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06000E59 RID: 3673 RVA: 0x00024FBC File Offset: 0x000231BC
		public override short Sid
		{
			get
			{
				return 4125;
			}
		}

		// Token: 0x06000E5A RID: 3674 RVA: 0x00024FC4 File Offset: 0x000231C4
		public override object Clone()
		{
			return new AxisRecord
			{
				field_1_axisType = this.field_1_axisType,
				field_2_reserved1 = this.field_2_reserved1,
				field_3_reserved2 = this.field_3_reserved2,
				field_4_reserved3 = this.field_4_reserved3,
				field_5_reserved4 = this.field_5_reserved4
			};
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06000E5B RID: 3675 RVA: 0x00025014 File Offset: 0x00023214
		// (set) Token: 0x06000E5C RID: 3676 RVA: 0x0002501C File Offset: 0x0002321C
		public short AxisType
		{
			get
			{
				return this.field_1_axisType;
			}
			set
			{
				this.field_1_axisType = value;
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06000E5D RID: 3677 RVA: 0x00025025 File Offset: 0x00023225
		// (set) Token: 0x06000E5E RID: 3678 RVA: 0x0002502D File Offset: 0x0002322D
		public int Reserved1
		{
			get
			{
				return this.field_2_reserved1;
			}
			set
			{
				this.field_2_reserved1 = value;
			}
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06000E5F RID: 3679 RVA: 0x00025036 File Offset: 0x00023236
		// (set) Token: 0x06000E60 RID: 3680 RVA: 0x0002503E File Offset: 0x0002323E
		public int Reserved2
		{
			get
			{
				return this.field_3_reserved2;
			}
			set
			{
				this.field_3_reserved2 = value;
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06000E61 RID: 3681 RVA: 0x00025047 File Offset: 0x00023247
		// (set) Token: 0x06000E62 RID: 3682 RVA: 0x0002504F File Offset: 0x0002324F
		public int Reserved3
		{
			get
			{
				return this.field_4_reserved3;
			}
			set
			{
				this.field_4_reserved3 = value;
			}
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06000E63 RID: 3683 RVA: 0x00025058 File Offset: 0x00023258
		// (set) Token: 0x06000E64 RID: 3684 RVA: 0x00025060 File Offset: 0x00023260
		public int Reserved4
		{
			get
			{
				return this.field_5_reserved4;
			}
			set
			{
				this.field_5_reserved4 = value;
			}
		}

		// Token: 0x04000584 RID: 1412
		public const short sid = 4125;

		// Token: 0x04000585 RID: 1413
		private short field_1_axisType;

		// Token: 0x04000586 RID: 1414
		public static short AXIS_TYPE_CATEGORY_OR_X_AXIS = 0;

		// Token: 0x04000587 RID: 1415
		public static short AXIS_TYPE_VALUE_AXIS = 1;

		// Token: 0x04000588 RID: 1416
		public static short AXIS_TYPE_SERIES_AXIS = 2;

		// Token: 0x04000589 RID: 1417
		private int field_2_reserved1;

		// Token: 0x0400058A RID: 1418
		private int field_3_reserved2;

		// Token: 0x0400058B RID: 1419
		private int field_4_reserved3;

		// Token: 0x0400058C RID: 1420
		private int field_5_reserved4;
	}
}
