using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000169 RID: 361
	public class StyleRecord : Record
	{
		// Token: 0x06000D81 RID: 3457 RVA: 0x00021C74 File Offset: 0x0001FE74
		public StyleRecord()
		{
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x00021C7C File Offset: 0x0001FE7C
		public StyleRecord(RecordInputStream in1)
		{
			this.fHighByte = BitFieldFactory.GetInstance(1);
			this.field_1_xf_index = in1.ReadShort();
			if (this.Type == StyleRecord.STYLE_BUILT_IN)
			{
				this.field_2_builtin_style = (byte)in1.ReadByte();
				this.field_3_outline_style_level = (byte)in1.ReadByte();
				return;
			}
			if (this.Type == StyleRecord.STYLE_USER_DEFINED)
			{
				this.field_2_name_length = in1.ReadShort();
				if (in1.Remaining > 0)
				{
					this.field_3_string_options = (byte)in1.ReadByte();
					byte[] str = in1.ReadRemainder();
					if (this.fHighByte.IsSet((int)this.field_3_string_options))
					{
						this.field_4_name = StringUtil.GetFromUnicodeBE(str, 0, (int)this.field_2_name_length);
						return;
					}
					this.field_4_name = StringUtil.GetFromCompressedUnicode(str, 0, (int)this.field_2_name_length);
				}
			}
		}

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06000D83 RID: 3459 RVA: 0x00021D3F File Offset: 0x0001FF3F
		// (set) Token: 0x06000D84 RID: 3460 RVA: 0x00021D47 File Offset: 0x0001FF47
		public short Index
		{
			get
			{
				return this.field_1_xf_index;
			}
			set
			{
				this.field_1_xf_index = value;
			}
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06000D85 RID: 3461 RVA: 0x00021D50 File Offset: 0x0001FF50
		// (set) Token: 0x06000D86 RID: 3462 RVA: 0x00021D62 File Offset: 0x0001FF62
		public short Type
		{
			get
			{
				return (short)(((int)this.field_1_xf_index & 32768) >> 15);
			}
			set
			{
				this.field_1_xf_index = this.SetField((int)this.field_1_xf_index, (int)value, 32768, 15);
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000D87 RID: 3463 RVA: 0x00021D7E File Offset: 0x0001FF7E
		// (set) Token: 0x06000D88 RID: 3464 RVA: 0x00021D8D File Offset: 0x0001FF8D
		public short XFIndex
		{
			get
			{
				return this.field_1_xf_index & 8191;
			}
			set
			{
				this.field_1_xf_index = this.SetField((int)this.field_1_xf_index, (int)value, 8191, 0);
			}
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000D89 RID: 3465 RVA: 0x00021DA8 File Offset: 0x0001FFA8
		// (set) Token: 0x06000D8A RID: 3466 RVA: 0x00021DB0 File Offset: 0x0001FFB0
		public short NameLength
		{
			get
			{
				return this.field_2_name_length;
			}
			set
			{
				this.field_2_name_length = value;
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000D8B RID: 3467 RVA: 0x00021DB9 File Offset: 0x0001FFB9
		// (set) Token: 0x06000D8C RID: 3468 RVA: 0x00021DC1 File Offset: 0x0001FFC1
		public string Name
		{
			get
			{
				return this.field_4_name;
			}
			set
			{
				this.field_4_name = value;
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000D8D RID: 3469 RVA: 0x00021DCA File Offset: 0x0001FFCA
		// (set) Token: 0x06000D8E RID: 3470 RVA: 0x00021DD2 File Offset: 0x0001FFD2
		public byte Builtin
		{
			get
			{
				return this.field_2_builtin_style;
			}
			set
			{
				this.field_2_builtin_style = value;
			}
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06000D8F RID: 3471 RVA: 0x00021DDB File Offset: 0x0001FFDB
		// (set) Token: 0x06000D90 RID: 3472 RVA: 0x00021DE3 File Offset: 0x0001FFE3
		public byte OutlineStyleLevel
		{
			get
			{
				return this.field_3_outline_style_level;
			}
			set
			{
				this.field_3_outline_style_level = value;
			}
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x00021DEC File Offset: 0x0001FFEC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[STYLE]\n");
			stringBuilder.Append("    .xf_index_raw    = ").Append(StringUtil.ToHexString(this.Index)).Append("\n");
			stringBuilder.Append("        .type        = ").Append(StringUtil.ToHexString(this.Type)).Append("\n");
			stringBuilder.Append("        .xf_index    = ").Append(StringUtil.ToHexString(this.XFIndex)).Append("\n");
			if (this.Type == StyleRecord.STYLE_BUILT_IN)
			{
				stringBuilder.Append("    .builtin_style   = ").Append(StringUtil.ToHexString((short)this.Builtin)).Append("\n");
				stringBuilder.Append("    .outline_level   = ").Append(StringUtil.ToHexString((short)this.OutlineStyleLevel)).Append("\n");
			}
			else if (this.Type == StyleRecord.STYLE_USER_DEFINED)
			{
				stringBuilder.Append("    .name_length     = ").Append(StringUtil.ToHexString(this.NameLength)).Append("\n");
				stringBuilder.Append("    .name            = ").Append(this.Name).Append("\n");
			}
			stringBuilder.Append("[/STYLE]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x00021F3E File Offset: 0x0002013E
		private short SetField(int fieldValue, int new_value, int mask, int ShiftLeft)
		{
			return (short)((fieldValue & ~mask) | (new_value << ShiftLeft & mask));
		}

		// Token: 0x06000D93 RID: 3475 RVA: 0x00021F50 File Offset: 0x00020150
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 659);
			if (this.Type == StyleRecord.STYLE_BUILT_IN)
			{
				LittleEndian.PutShort(data, 2 + offset, 4);
			}
			else
			{
				LittleEndian.PutShort(data, 2 + offset, (short)(this.RecordSize - 4));
			}
			LittleEndian.PutShort(data, 4 + offset, this.Index);
			if (this.Type == StyleRecord.STYLE_BUILT_IN)
			{
				data[6 + offset] = this.Builtin;
				data[7 + offset] = this.OutlineStyleLevel;
			}
			else
			{
				LittleEndian.PutShort(data, 6 + offset, this.NameLength);
				data[8 + offset] = this.field_3_string_options;
				StringUtil.PutCompressedUnicode(this.Name, data, 9 + offset);
			}
			return this.RecordSize;
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000D94 RID: 3476 RVA: 0x00021FF8 File Offset: 0x000201F8
		public override int RecordSize
		{
			get
			{
				int result;
				if (this.Type == StyleRecord.STYLE_BUILT_IN)
				{
					result = 8;
				}
				else if (this.fHighByte.IsSet((int)this.field_3_string_options))
				{
					result = (int)(9 + 2 * this.NameLength);
				}
				else
				{
					result = (int)(9 + this.NameLength);
				}
				return result;
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000D95 RID: 3477 RVA: 0x00022042 File Offset: 0x00020242
		public override short Sid
		{
			get
			{
				return 659;
			}
		}

		// Token: 0x0400050C RID: 1292
		public const short sid = 659;

		// Token: 0x0400050D RID: 1293
		public static short STYLE_USER_DEFINED = 0;

		// Token: 0x0400050E RID: 1294
		public static short STYLE_BUILT_IN = 1;

		// Token: 0x0400050F RID: 1295
		private short field_1_xf_index;

		// Token: 0x04000510 RID: 1296
		private byte field_2_builtin_style;

		// Token: 0x04000511 RID: 1297
		private byte field_3_outline_style_level;

		// Token: 0x04000512 RID: 1298
		private short field_2_name_length;

		// Token: 0x04000513 RID: 1299
		private byte field_3_string_options;

		// Token: 0x04000514 RID: 1300
		private BitField fHighByte;

		// Token: 0x04000515 RID: 1301
		private string field_4_name;
	}
}
