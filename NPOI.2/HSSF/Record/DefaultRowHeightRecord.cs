using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200003C RID: 60
	public class DefaultRowHeightRecord : Record
	{
		// Token: 0x060001C8 RID: 456 RVA: 0x00005395 File Offset: 0x00003595
		public DefaultRowHeightRecord()
		{
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x000053D0 File Offset: 0x000035D0
		public DefaultRowHeightRecord(RecordInputStream in1)
		{
			this.field_1_option_flags = in1.ReadShort();
			this.field_2_row_height = in1.ReadShort();
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060001CA RID: 458 RVA: 0x0000542B File Offset: 0x0000362B
		// (set) Token: 0x060001CB RID: 459 RVA: 0x00005433 File Offset: 0x00003633
		internal short OptionFlags
		{
			get
			{
				return this.field_1_option_flags;
			}
			set
			{
				this.field_1_option_flags = value;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060001CC RID: 460 RVA: 0x0000543C File Offset: 0x0000363C
		// (set) Token: 0x060001CD RID: 461 RVA: 0x0000544F File Offset: 0x0000364F
		public bool IsDefaultHeightChanged
		{
			get
			{
				return this.isHeightChanged.IsSet((int)this.field_1_option_flags);
			}
			set
			{
				this.field_1_option_flags = this.isHeightChanged.SetShortBoolean(this.field_1_option_flags, value);
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00005469 File Offset: 0x00003669
		// (set) Token: 0x060001CF RID: 463 RVA: 0x0000547C File Offset: 0x0000367C
		public bool IsZeroHeight
		{
			get
			{
				return this.isZeroHeight.IsSet((int)this.field_1_option_flags);
			}
			set
			{
				this.field_1_option_flags = this.isZeroHeight.SetShortBoolean(this.field_1_option_flags, value);
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00005496 File Offset: 0x00003696
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x000054A9 File Offset: 0x000036A9
		public bool IsThickTopBorder
		{
			get
			{
				return this.isThickTopBorder.IsSet((int)this.field_1_option_flags);
			}
			set
			{
				this.field_1_option_flags = this.isThickTopBorder.SetShortBoolean(this.field_1_option_flags, value);
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x000054C3 File Offset: 0x000036C3
		// (set) Token: 0x060001D3 RID: 467 RVA: 0x000054D6 File Offset: 0x000036D6
		public bool IsThickBottomBorder
		{
			get
			{
				return this.isThickBottomBorder.IsSet((int)this.field_1_option_flags);
			}
			set
			{
				this.field_1_option_flags = this.isThickBottomBorder.SetShortBoolean(this.field_1_option_flags, value);
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x000054F0 File Offset: 0x000036F0
		// (set) Token: 0x060001D5 RID: 469 RVA: 0x000054F8 File Offset: 0x000036F8
		public short RowHeight
		{
			get
			{
				return this.field_2_row_height;
			}
			set
			{
				if (value != this.field_2_row_height)
				{
					this.IsDefaultHeightChanged = true;
				}
				this.field_2_row_height = value;
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00005514 File Offset: 0x00003714
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[DEFAULTROWHEIGHT]\n");
			stringBuilder.Append("    .optionflags    = ").Append(StringUtil.ToHexString(this.OptionFlags)).Append("\n");
			stringBuilder.Append("    .rowheight      = ").Append(StringUtil.ToHexString(this.RowHeight)).Append("\n");
			stringBuilder.Append("[/DEFAULTROWHEIGHT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00005591 File Offset: 0x00003791
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 549);
			LittleEndian.PutShort(data, 2 + offset, 4);
			LittleEndian.PutShort(data, 4 + offset, this.OptionFlags);
			LittleEndian.PutShort(data, 6 + offset, this.RowHeight);
			return this.RecordSize;
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x000055CD File Offset: 0x000037CD
		public override int RecordSize
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x000055D0 File Offset: 0x000037D0
		public override short Sid
		{
			get
			{
				return 549;
			}
		}

		// Token: 0x060001DA RID: 474 RVA: 0x000055D8 File Offset: 0x000037D8
		public override object Clone()
		{
			return new DefaultRowHeightRecord
			{
				field_1_option_flags = this.field_1_option_flags,
				field_2_row_height = this.field_2_row_height
			};
		}

		// Token: 0x040000DA RID: 218
		public const short sid = 549;

		// Token: 0x040000DB RID: 219
		private short field_1_option_flags;

		// Token: 0x040000DC RID: 220
		private short field_2_row_height;

		// Token: 0x040000DD RID: 221
		private BitField isHeightChanged = BitFieldFactory.GetInstance(1);

		// Token: 0x040000DE RID: 222
		private BitField isZeroHeight = BitFieldFactory.GetInstance(2);

		// Token: 0x040000DF RID: 223
		private BitField isThickTopBorder = BitFieldFactory.GetInstance(4);

		// Token: 0x040000E0 RID: 224
		private BitField isThickBottomBorder = BitFieldFactory.GetInstance(8);
	}
}
