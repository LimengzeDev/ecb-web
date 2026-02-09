using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002B6 RID: 694
	public class CommonObjectDataSubRecord : SubRecord
	{
		// Token: 0x06001A33 RID: 6707 RVA: 0x0005C220 File Offset: 0x0005A420
		public CommonObjectDataSubRecord()
		{
		}

		// Token: 0x06001A34 RID: 6708 RVA: 0x0005C26C File Offset: 0x0005A46C
		public CommonObjectDataSubRecord(ILittleEndianInput in1, int size)
		{
			if (size != 18)
			{
				throw new RecordFormatException("Expected size 18 but got (" + size + ")");
			}
			this.field_1_objectType = in1.ReadShort();
			this.field_2_objectId = in1.ReadUShort();
			this.field_3_option = in1.ReadShort();
			this.field_4_reserved1 = in1.ReadInt();
			this.field_5_reserved2 = in1.ReadInt();
			this.field_6_reserved3 = in1.ReadInt();
		}

		// Token: 0x06001A35 RID: 6709 RVA: 0x0005C320 File Offset: 0x0005A520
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

		// Token: 0x06001A36 RID: 6710 RVA: 0x0005C5B4 File Offset: 0x0005A7B4
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(21);
			out1.WriteShort(this.DataSize);
			out1.WriteShort((int)this.field_1_objectType);
			out1.WriteShort(this.field_2_objectId);
			out1.WriteShort((int)this.field_3_option);
			out1.WriteInt(this.field_4_reserved1);
			out1.WriteInt(this.field_5_reserved2);
			out1.WriteInt(this.field_6_reserved3);
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06001A37 RID: 6711 RVA: 0x0005C61D File Offset: 0x0005A81D
		public override int DataSize
		{
			get
			{
				return 18;
			}
		}

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x06001A38 RID: 6712 RVA: 0x0005C621 File Offset: 0x0005A821
		public override short Sid
		{
			get
			{
				return 21;
			}
		}

		// Token: 0x06001A39 RID: 6713 RVA: 0x0005C628 File Offset: 0x0005A828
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

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06001A3A RID: 6714 RVA: 0x0005C684 File Offset: 0x0005A884
		// (set) Token: 0x06001A3B RID: 6715 RVA: 0x0005C68C File Offset: 0x0005A88C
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

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06001A3C RID: 6716 RVA: 0x0005C695 File Offset: 0x0005A895
		// (set) Token: 0x06001A3D RID: 6717 RVA: 0x0005C69D File Offset: 0x0005A89D
		public int ObjectId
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

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06001A3E RID: 6718 RVA: 0x0005C6A6 File Offset: 0x0005A8A6
		// (set) Token: 0x06001A3F RID: 6719 RVA: 0x0005C6AE File Offset: 0x0005A8AE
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

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06001A40 RID: 6720 RVA: 0x0005C6B7 File Offset: 0x0005A8B7
		// (set) Token: 0x06001A41 RID: 6721 RVA: 0x0005C6BF File Offset: 0x0005A8BF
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

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06001A42 RID: 6722 RVA: 0x0005C6C8 File Offset: 0x0005A8C8
		// (set) Token: 0x06001A43 RID: 6723 RVA: 0x0005C6D0 File Offset: 0x0005A8D0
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

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06001A44 RID: 6724 RVA: 0x0005C6D9 File Offset: 0x0005A8D9
		// (set) Token: 0x06001A45 RID: 6725 RVA: 0x0005C6E1 File Offset: 0x0005A8E1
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

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06001A46 RID: 6726 RVA: 0x0005C6EA File Offset: 0x0005A8EA
		// (set) Token: 0x06001A47 RID: 6727 RVA: 0x0005C6FD File Offset: 0x0005A8FD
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

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06001A48 RID: 6728 RVA: 0x0005C717 File Offset: 0x0005A917
		// (set) Token: 0x06001A49 RID: 6729 RVA: 0x0005C72A File Offset: 0x0005A92A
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

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06001A4A RID: 6730 RVA: 0x0005C744 File Offset: 0x0005A944
		// (set) Token: 0x06001A4B RID: 6731 RVA: 0x0005C757 File Offset: 0x0005A957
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

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06001A4C RID: 6732 RVA: 0x0005C771 File Offset: 0x0005A971
		// (set) Token: 0x06001A4D RID: 6733 RVA: 0x0005C784 File Offset: 0x0005A984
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

		// Token: 0x04000F39 RID: 3897
		public const short sid = 21;

		// Token: 0x04000F3A RID: 3898
		private short field_1_objectType;

		// Token: 0x04000F3B RID: 3899
		private int field_2_objectId;

		// Token: 0x04000F3C RID: 3900
		private short field_3_option;

		// Token: 0x04000F3D RID: 3901
		private BitField locked = BitFieldFactory.GetInstance(1);

		// Token: 0x04000F3E RID: 3902
		private BitField printable = BitFieldFactory.GetInstance(16);

		// Token: 0x04000F3F RID: 3903
		private BitField autoFill = BitFieldFactory.GetInstance(8192);

		// Token: 0x04000F40 RID: 3904
		private BitField autoline = BitFieldFactory.GetInstance(16384);

		// Token: 0x04000F41 RID: 3905
		private int field_4_reserved1;

		// Token: 0x04000F42 RID: 3906
		private int field_5_reserved2;

		// Token: 0x04000F43 RID: 3907
		private int field_6_reserved3;
	}
}
