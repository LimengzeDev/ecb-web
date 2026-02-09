using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000271 RID: 625
	public class FormatRecord : Record
	{
		// Token: 0x06001683 RID: 5763 RVA: 0x0003D0B9 File Offset: 0x0003B2B9
		public FormatRecord()
		{
		}

		// Token: 0x06001684 RID: 5764 RVA: 0x0003D0C4 File Offset: 0x0003B2C4
		public FormatRecord(RecordInputStream in1)
		{
			this.field_1_index_code = in1.ReadShort();
			this.field_3_unicode_len = in1.ReadShort();
			this.field_3_unicode_flag = ((in1.ReadByte() & 1) != 0);
			if (this.field_3_unicode_flag)
			{
				this.field_4_formatstring = in1.ReadUnicodeLEString((int)this.field_3_unicode_len);
				return;
			}
			this.field_4_formatstring = in1.ReadCompressedUnicode((int)this.field_3_unicode_len);
		}

		// Token: 0x06001685 RID: 5765 RVA: 0x0003D130 File Offset: 0x0003B330
		public void SetIndexCode(short index)
		{
			this.field_1_index_code = index;
		}

		// Token: 0x06001686 RID: 5766 RVA: 0x0003D139 File Offset: 0x0003B339
		public void SetFormatStringLength(byte len)
		{
			this.field_3_unicode_len = (short)len;
		}

		// Token: 0x06001687 RID: 5767 RVA: 0x0003D142 File Offset: 0x0003B342
		public void SetUnicodeFlag(bool Unicode)
		{
			this.field_3_unicode_flag = Unicode;
		}

		// Token: 0x06001688 RID: 5768 RVA: 0x0003D14B File Offset: 0x0003B34B
		public void SetFormatString(string fs)
		{
			this.field_4_formatstring = fs;
			this.SetUnicodeFlag(StringUtil.HasMultibyte(fs));
		}

		// Token: 0x06001689 RID: 5769 RVA: 0x0003D160 File Offset: 0x0003B360
		public short GetIndexCode()
		{
			return this.field_1_index_code;
		}

		// Token: 0x0600168A RID: 5770 RVA: 0x0003D168 File Offset: 0x0003B368
		public bool GetUnicodeFlag()
		{
			return this.field_3_unicode_flag;
		}

		// Token: 0x0600168B RID: 5771 RVA: 0x0003D170 File Offset: 0x0003B370
		public string GetFormatString()
		{
			return this.field_4_formatstring;
		}

		// Token: 0x0600168C RID: 5772 RVA: 0x0003D178 File Offset: 0x0003B378
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[FORMAT]\n");
			stringBuilder.Append("    .indexcode       = ").Append(StringUtil.ToHexString(this.GetIndexCode())).Append("\n");
			stringBuilder.Append("    .unicode Length  = ").Append(StringUtil.ToHexString(this.field_3_unicode_len)).Append("\n");
			stringBuilder.Append("    .IsUnicode       = ").Append(this.field_3_unicode_flag).Append("\n");
			stringBuilder.Append("    .formatstring    = ").Append(this.GetFormatString()).Append("\n");
			stringBuilder.Append("[/FORMAT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600168D RID: 5773 RVA: 0x0003D238 File Offset: 0x0003B438
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 1054);
			LittleEndian.PutShort(data, 2 + offset, 5 + (this.field_3_unicode_flag ? (2 * this.field_3_unicode_len) : this.field_3_unicode_len));
			LittleEndian.PutShort(data, 4 + offset, this.GetIndexCode());
			LittleEndian.PutShort(data, 6 + offset, this.field_3_unicode_len);
			data[8 + offset] = (this.field_3_unicode_flag ? 1 : 0);
			if (this.field_3_unicode_flag)
			{
				StringUtil.PutUnicodeLE(this.GetFormatString(), data, 9 + offset);
			}
			else
			{
				StringUtil.PutCompressedUnicode(this.GetFormatString(), data, 9 + offset);
			}
			return this.RecordSize;
		}

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x0600168E RID: 5774 RVA: 0x0003D2D5 File Offset: 0x0003B4D5
		public override int RecordSize
		{
			get
			{
				return (int)(9 + (this.field_3_unicode_flag ? (2 * this.field_3_unicode_len) : this.field_3_unicode_len));
			}
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x0600168F RID: 5775 RVA: 0x0003D2F2 File Offset: 0x0003B4F2
		public override short Sid
		{
			get
			{
				return 1054;
			}
		}

		// Token: 0x040009F5 RID: 2549
		public const short sid = 1054;

		// Token: 0x040009F6 RID: 2550
		private short field_1_index_code;

		// Token: 0x040009F7 RID: 2551
		private short field_3_unicode_len;

		// Token: 0x040009F8 RID: 2552
		private bool field_3_unicode_flag;

		// Token: 0x040009F9 RID: 2553
		private string field_4_formatstring;
	}
}
