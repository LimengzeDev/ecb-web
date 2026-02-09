using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000325 RID: 805
	public class CommonObjectDataSubRecord : SubRecord
	{
		// Token: 0x06001DB1 RID: 7601 RVA: 0x000553C0 File Offset: 0x000535C0
		public CommonObjectDataSubRecord()
		{
		}

		// Token: 0x06001DB2 RID: 7602 RVA: 0x0005540C File Offset: 0x0005360C
		public CommonObjectDataSubRecord(LittleEndianInput in1, int size)
		{
			if (size != 18)
			{
				throw new RecordFormatException("Expected size 18 but got (" + size + ")");
			}
			this.field_1_objectType = in1.ReadShort();
			this.field_2_objectId = in1.ReadShort();
			this.field_3_option = in1.ReadShort();
			this.field_4_reserved1 = in1.ReadInt();
			this.field_5_reserved2 = in1.ReadInt();
			this.field_6_reserved3 = in1.ReadInt();
		}

		// Token: 0x06001DB3 RID: 7603 RVA: 0x000554C0 File Offset: 0x000536C0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[ftCmo]\n");
			stringBuilder.Append("    .objectType           = ").Append("0x").Append(HexDump.ToHex((short)this.ObjectType)).Append(" (").Append(this.ObjectType).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .objectId             = ").Append("0x").Append(HexDump.ToHex(this.ObjectId)).Append(" (").Append(this.ObjectId).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .option               = ").Append("0x").Append(HexDump.ToHex(this.Option)).Append(" (").Append(this.Option).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("         .locked                   = ").Append(this.IsLocked).Append('\n');
			stringBuilder.Append("         .printable                = ").Append(this.IsPrintable).Append('\n');
			stringBuilder.Append("         .autoFill                 = ").Append(this.IsAutoFill).Append('\n');
			stringBuilder.Append("         .autoline                 = ").Append(this.IsAutoline).Append('\n');
			stringBuilder.Append("    .reserved1            = ").Append("0x").Append(HexDump.ToHex(this.Reserved1)).Append(" (").Append(this.Reserved1).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .reserved2            = ").Append("0x").Append(HexDump.ToHex(this.Reserved2)).Append(" (").Append(this.Reserved2).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .reserved3            = ").Append("0x").Append(HexDump.ToHex(this.Reserved3)).Append(" (").Append(this.Reserved3).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/ftCmo]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001DB4 RID: 7604 RVA: 0x00055754 File Offset: 0x00053954
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort(21);
			out1.WriteShort(this.DataSize);
			out1.WriteShort((int)this.field_1_objectType);
			out1.WriteShort((int)this.field_2_objectId);
			out1.WriteShort((int)this.field_3_option);
			out1.WriteInt(this.field_4_reserved1);
			out1.WriteInt(this.field_5_reserved2);
			out1.WriteInt(this.field_6_reserved3);
		}

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x06001DB5 RID: 7605 RVA: 0x000557BD File Offset: 0x000539BD
		public override int DataSize
		{
			get
			{
				return 18;
			}
		}

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x06001DB6 RID: 7606 RVA: 0x000557C1 File Offset: 0x000539C1
		public override short Sid
		{
			get
			{
				return 21;
			}
		}

		// Token: 0x06001DB7 RID: 7607 RVA: 0x000557C8 File Offset: 0x000539C8
		public override object Clone()
		{
			return new CommonObjectDataSubRecord
			{
				field_1_objectType = this.field_1_objectType,
				field_2_objectId = this.field_2_objectId,
				field_3_option = this.field_3_option,
				field_4_reserved1 = this.field_4_reserved1,
				field_5_reserved2 = this.field_5_reserved2,
				field_6_reserved3 = this.field_6_reserved3
			};
		}

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x06001DB8 RID: 7608 RVA: 0x00055824 File Offset: 0x00053A24
		// (set) Token: 0x06001DB9 RID: 7609 RVA: 0x0005582C File Offset: 0x00053A2C
		public CommonObjectType ObjectType
		{
			get
			{
				return (CommonObjectType)this.field_1_objectType;
			}
			set
			{
				this.field_1_objectType = (short)value;
			}
		}

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x06001DBA RID: 7610 RVA: 0x00055835 File Offset: 0x00053A35
		// (set) Token: 0x06001DBB RID: 7611 RVA: 0x0005583D File Offset: 0x00053A3D
		public short ObjectId
		{
			get
			{
				return this.field_2_objectId;
			}
			set
			{
				this.field_2_objectId = value;
			}
		}

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x06001DBC RID: 7612 RVA: 0x00055846 File Offset: 0x00053A46
		// (set) Token: 0x06001DBD RID: 7613 RVA: 0x0005584E File Offset: 0x00053A4E
		public short Option
		{
			get
			{
				return this.field_3_option;
			}
			set
			{
				this.field_3_option = value;
			}
		}

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x06001DBE RID: 7614 RVA: 0x00055857 File Offset: 0x00053A57
		// (set) Token: 0x06001DBF RID: 7615 RVA: 0x0005585F File Offset: 0x00053A5F
		public int Reserved1
		{
			get
			{
				return this.field_4_reserved1;
			}
			set
			{
				this.field_4_reserved1 = value;
			}
		}

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x06001DC0 RID: 7616 RVA: 0x00055868 File Offset: 0x00053A68
		// (set) Token: 0x06001DC1 RID: 7617 RVA: 0x00055870 File Offset: 0x00053A70
		public int Reserved2
		{
			get
			{
				return this.field_5_reserved2;
			}
			set
			{
				this.field_5_reserved2 = value;
			}
		}

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x06001DC2 RID: 7618 RVA: 0x00055879 File Offset: 0x00053A79
		// (set) Token: 0x06001DC3 RID: 7619 RVA: 0x00055881 File Offset: 0x00053A81
		public int Reserved3
		{
			get
			{
				return this.field_6_reserved3;
			}
			set
			{
				this.field_6_reserved3 = value;
			}
		}

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x06001DC4 RID: 7620 RVA: 0x0005588A File Offset: 0x00053A8A
		// (set) Token: 0x06001DC5 RID: 7621 RVA: 0x0005589D File Offset: 0x00053A9D
		public bool IsLocked
		{
			get
			{
				return this.locked.IsSet((int)this.field_3_option);
			}
			set
			{
				this.field_3_option = this.locked.SetShortBoolean(this.field_3_option, value);
			}
		}

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x06001DC6 RID: 7622 RVA: 0x000558B7 File Offset: 0x00053AB7
		// (set) Token: 0x06001DC7 RID: 7623 RVA: 0x000558CA File Offset: 0x00053ACA
		public bool IsPrintable
		{
			get
			{
				return this.printable.IsSet((int)this.field_3_option);
			}
			set
			{
				this.field_3_option = this.printable.SetShortBoolean(this.field_3_option, value);
			}
		}

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x06001DC8 RID: 7624 RVA: 0x000558E4 File Offset: 0x00053AE4
		// (set) Token: 0x06001DC9 RID: 7625 RVA: 0x000558F7 File Offset: 0x00053AF7
		public bool IsAutoFill
		{
			get
			{
				return this.autoFill.IsSet((int)this.field_3_option);
			}
			set
			{
				this.field_3_option = this.autoFill.SetShortBoolean(this.field_3_option, value);
			}
		}

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x06001DCA RID: 7626 RVA: 0x00055911 File Offset: 0x00053B11
		// (set) Token: 0x06001DCB RID: 7627 RVA: 0x00055924 File Offset: 0x00053B24
		public bool IsAutoline
		{
			get
			{
				return this.autoline.IsSet((int)this.field_3_option);
			}
			set
			{
				this.field_3_option = this.autoline.SetShortBoolean(this.field_3_option, value);
			}
		}

		// Token: 0x04000E43 RID: 3651
		public const short sid = 21;

		// Token: 0x04000E44 RID: 3652
		private short field_1_objectType;

		// Token: 0x04000E45 RID: 3653
		private short field_2_objectId;

		// Token: 0x04000E46 RID: 3654
		private short field_3_option;

		// Token: 0x04000E47 RID: 3655
		private BitField locked = BitFieldFactory.GetInstance(1);

		// Token: 0x04000E48 RID: 3656
		private BitField printable = BitFieldFactory.GetInstance(16);

		// Token: 0x04000E49 RID: 3657
		private BitField autoFill = BitFieldFactory.GetInstance(8192);

		// Token: 0x04000E4A RID: 3658
		private BitField autoline = BitFieldFactory.GetInstance(16384);

		// Token: 0x04000E4B RID: 3659
		private int field_4_reserved1;

		// Token: 0x04000E4C RID: 3660
		private int field_5_reserved2;

		// Token: 0x04000E4D RID: 3661
		private int field_6_reserved3;
	}
}
