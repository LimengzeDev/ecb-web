using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200024E RID: 590
	public class LabelRecord : Record, CellValueRecordInterface
	{
		// Token: 0x060015E6 RID: 5606 RVA: 0x0003B905 File Offset: 0x00039B05
		public LabelRecord()
		{
		}

		// Token: 0x060015E7 RID: 5607 RVA: 0x0003B910 File Offset: 0x00039B10
		public LabelRecord(RecordInputStream in1)
		{
			this.field_1_row = in1.ReadUShort();
			this.field_2_column = in1.ReadUShort();
			this.field_3_xf_index = in1.ReadShort();
			this.field_4_string_len = in1.ReadShort();
			this.field_5_unicode_flag = (byte)in1.ReadByte();
			if (this.field_4_string_len <= 0)
			{
				this.field_6_value = "";
				return;
			}
			if (this.IsUncompressedUnicode)
			{
				this.field_6_value = in1.ReadUnicodeLEString((int)this.field_4_string_len);
				return;
			}
			this.field_6_value = in1.ReadCompressedUnicode((int)this.field_4_string_len);
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x060015E8 RID: 5608 RVA: 0x0003B9A2 File Offset: 0x00039BA2
		// (set) Token: 0x060015E9 RID: 5609 RVA: 0x0003B9AA File Offset: 0x00039BAA
		public int Row
		{
			get
			{
				return this.field_1_row;
			}
			set
			{
				throw new NotSupportedException("Use LabelSST instead");
			}
		}

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x060015EA RID: 5610 RVA: 0x0003B9B6 File Offset: 0x00039BB6
		// (set) Token: 0x060015EB RID: 5611 RVA: 0x0003B9BE File Offset: 0x00039BBE
		public int Column
		{
			get
			{
				return this.field_2_column;
			}
			set
			{
				throw new NotSupportedException("Use LabelSST instead");
			}
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x060015EC RID: 5612 RVA: 0x0003B9CA File Offset: 0x00039BCA
		// (set) Token: 0x060015ED RID: 5613 RVA: 0x0003B9D2 File Offset: 0x00039BD2
		public short XFIndex
		{
			get
			{
				return this.field_3_xf_index;
			}
			set
			{
				throw new NotSupportedException("Use LabelSST instead");
			}
		}

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x060015EE RID: 5614 RVA: 0x0003B9DE File Offset: 0x00039BDE
		public short StringLength
		{
			get
			{
				return this.field_4_string_len;
			}
		}

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x060015EF RID: 5615 RVA: 0x0003B9E6 File Offset: 0x00039BE6
		public bool IsUncompressedUnicode
		{
			get
			{
				return this.field_5_unicode_flag == 1;
			}
		}

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x060015F0 RID: 5616 RVA: 0x0003B9F1 File Offset: 0x00039BF1
		public string Value
		{
			get
			{
				return this.field_6_value;
			}
		}

		// Token: 0x060015F1 RID: 5617 RVA: 0x0003B9F9 File Offset: 0x00039BF9
		public override int Serialize(int offset, byte[] data)
		{
			throw new RecordFormatException("Label Records are supported Read ONLY...Convert to LabelSST");
		}

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x060015F2 RID: 5618 RVA: 0x0003BA05 File Offset: 0x00039C05
		public override int RecordSize
		{
			get
			{
				throw new RecordFormatException("Label Records are supported READ ONLY...convert to LabelSST");
			}
		}

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x060015F3 RID: 5619 RVA: 0x0003BA11 File Offset: 0x00039C11
		public override short Sid
		{
			get
			{
				return 516;
			}
		}

		// Token: 0x060015F4 RID: 5620 RVA: 0x0003BA18 File Offset: 0x00039C18
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[LABEL]\n");
			stringBuilder.Append("    .row            = ").Append(StringUtil.ToHexString(this.Row)).Append("\n");
			stringBuilder.Append("    .column         = ").Append(StringUtil.ToHexString(this.Column)).Append("\n");
			stringBuilder.Append("    .xFindex        = ").Append(StringUtil.ToHexString(this.XFIndex)).Append("\n");
			stringBuilder.Append("    .string_len       = ").Append(StringUtil.ToHexString(this.field_4_string_len)).Append("\n");
			stringBuilder.Append("    .unicode_flag       = ").Append(StringUtil.ToHexString((short)this.field_5_unicode_flag)).Append("\n");
			stringBuilder.Append("    .value       = ").Append(this.Value).Append("\n");
			stringBuilder.Append("[/LABEL]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060015F5 RID: 5621 RVA: 0x0003BB28 File Offset: 0x00039D28
		public override object Clone()
		{
			return new LabelRecord
			{
				field_1_row = this.field_1_row,
				field_2_column = this.field_2_column,
				field_3_xf_index = this.field_3_xf_index,
				field_4_string_len = this.field_4_string_len,
				field_5_unicode_flag = this.field_5_unicode_flag,
				field_6_value = this.field_6_value
			};
		}

		// Token: 0x040009BF RID: 2495
		public const short sid = 516;

		// Token: 0x040009C0 RID: 2496
		private int field_1_row;

		// Token: 0x040009C1 RID: 2497
		private int field_2_column;

		// Token: 0x040009C2 RID: 2498
		private short field_3_xf_index;

		// Token: 0x040009C3 RID: 2499
		private short field_4_string_len;

		// Token: 0x040009C4 RID: 2500
		private byte field_5_unicode_flag;

		// Token: 0x040009C5 RID: 2501
		private string field_6_value;
	}
}
