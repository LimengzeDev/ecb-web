using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000249 RID: 585
	public class DefaultRowHeightRecord : StandardRecord
	{
		// Token: 0x06001505 RID: 5381 RVA: 0x0004CC40 File Offset: 0x0004AE40
		public DefaultRowHeightRecord()
		{
			this.field_1_option_flags = 0;
			this.field_2_row_height = 255;
		}

		// Token: 0x06001506 RID: 5382 RVA: 0x0004CC5A File Offset: 0x0004AE5A
		public DefaultRowHeightRecord(RecordInputStream in1)
		{
			this.field_1_option_flags = in1.ReadShort();
			this.field_2_row_height = in1.ReadShort();
		}

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06001507 RID: 5383 RVA: 0x0004CC7A File Offset: 0x0004AE7A
		// (set) Token: 0x06001508 RID: 5384 RVA: 0x0004CC82 File Offset: 0x0004AE82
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

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06001509 RID: 5385 RVA: 0x0004CC8B File Offset: 0x0004AE8B
		// (set) Token: 0x0600150A RID: 5386 RVA: 0x0004CC93 File Offset: 0x0004AE93
		public short RowHeight
		{
			get
			{
				return this.field_2_row_height;
			}
			set
			{
				this.field_2_row_height = value;
			}
		}

		// Token: 0x0600150B RID: 5387 RVA: 0x0004CC9C File Offset: 0x0004AE9C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[DEFAULTROWHEIGHT]\n");
			stringBuilder.Append("    .optionflags    = ").Append(StringUtil.ToHexString(this.OptionFlags)).Append("\n");
			stringBuilder.Append("    .rowheight      = ").Append(StringUtil.ToHexString(this.RowHeight)).Append("\n");
			stringBuilder.Append("[/DEFAULTROWHEIGHT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600150C RID: 5388 RVA: 0x0004CD19 File Offset: 0x0004AF19
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.OptionFlags);
			out1.WriteShort((int)this.RowHeight);
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x0600150D RID: 5389 RVA: 0x0004CD33 File Offset: 0x0004AF33
		protected override int DataSize
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x0600150E RID: 5390 RVA: 0x0004CD36 File Offset: 0x0004AF36
		public override short Sid
		{
			get
			{
				return 549;
			}
		}

		// Token: 0x0600150F RID: 5391 RVA: 0x0004CD40 File Offset: 0x0004AF40
		public override object Clone()
		{
			return new DefaultRowHeightRecord
			{
				field_1_option_flags = this.field_1_option_flags,
				field_2_row_height = this.field_2_row_height
			};
		}

		// Token: 0x04000BBD RID: 3005
		public const short sid = 549;

		// Token: 0x04000BBE RID: 3006
		public const short DEFAULT_ROW_HEIGHT = 255;

		// Token: 0x04000BBF RID: 3007
		private short field_1_option_flags;

		// Token: 0x04000BC0 RID: 3008
		private short field_2_row_height;
	}
}
