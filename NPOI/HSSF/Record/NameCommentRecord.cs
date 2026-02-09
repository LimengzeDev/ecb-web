using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000280 RID: 640
	public class NameCommentRecord : StandardRecord
	{
		// Token: 0x060017F2 RID: 6130 RVA: 0x000549C1 File Offset: 0x00052BC1
		public NameCommentRecord(string name, string comment)
		{
			this.field_1_record_type = 0;
			this.field_2_frt_cell_ref_flag = 0;
			this.field_3_reserved = 0L;
			this.field_6_name_text = name;
			this.field_7_comment_text = comment;
		}

		// Token: 0x060017F3 RID: 6131 RVA: 0x000549F0 File Offset: 0x00052BF0
		public override void Serialize(ILittleEndianOutput out1)
		{
			int length = this.field_6_name_text.Length;
			int length2 = this.field_7_comment_text.Length;
			out1.WriteShort((int)this.field_1_record_type);
			out1.WriteShort((int)this.field_2_frt_cell_ref_flag);
			out1.WriteLong(this.field_3_reserved);
			out1.WriteShort(length);
			out1.WriteShort(length2);
			out1.WriteByte(0);
			StringUtil.PutCompressedUnicode(this.field_6_name_text, out1);
			out1.WriteByte(0);
			StringUtil.PutCompressedUnicode(this.field_7_comment_text, out1);
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x060017F4 RID: 6132 RVA: 0x00054A6D File Offset: 0x00052C6D
		protected override int DataSize
		{
			get
			{
				return 18 + this.field_6_name_text.Length + this.field_7_comment_text.Length;
			}
		}

		// Token: 0x060017F5 RID: 6133 RVA: 0x00054A8C File Offset: 0x00052C8C
		public NameCommentRecord(RecordInputStream ris)
		{
			this.field_1_record_type = ((ILittleEndianInput)ris).ReadShort();
			this.field_2_frt_cell_ref_flag = ((ILittleEndianInput)ris).ReadShort();
			this.field_3_reserved = ((ILittleEndianInput)ris).ReadLong();
			int nChars = (int)((ILittleEndianInput)ris).ReadShort();
			int nChars2 = (int)((ILittleEndianInput)ris).ReadShort();
			((ILittleEndianInput)ris).ReadByte();
			this.field_6_name_text = StringUtil.ReadCompressedUnicode(ris, nChars);
			((ILittleEndianInput)ris).ReadByte();
			this.field_7_comment_text = StringUtil.ReadCompressedUnicode(ris, nChars2);
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x060017F6 RID: 6134 RVA: 0x00054AFB File Offset: 0x00052CFB
		public override short Sid
		{
			get
			{
				return 2196;
			}
		}

		// Token: 0x060017F7 RID: 6135 RVA: 0x00054B04 File Offset: 0x00052D04
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[NAMECMT]\n");
			stringBuilder.Append("    .record type            = ").Append(HexDump.ShortToHex((int)this.field_1_record_type)).Append("\n");
			stringBuilder.Append("    .frt cell ref flag      = ").Append(HexDump.ByteToHex((int)this.field_2_frt_cell_ref_flag)).Append("\n");
			stringBuilder.Append("    .reserved               = ").Append(this.field_3_reserved).Append("\n");
			stringBuilder.Append("    .name length            = ").Append(this.field_6_name_text.Length).Append("\n");
			stringBuilder.Append("    .comment length         = ").Append(this.field_7_comment_text.Length).Append("\n");
			stringBuilder.Append("    .name                   = ").Append(this.field_6_name_text).Append("\n");
			stringBuilder.Append("    .comment                = ").Append(this.field_7_comment_text).Append("\n");
			stringBuilder.Append("[/NAMECMT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x060017F8 RID: 6136 RVA: 0x00054C30 File Offset: 0x00052E30
		// (set) Token: 0x060017F9 RID: 6137 RVA: 0x00054C38 File Offset: 0x00052E38
		public string NameText
		{
			get
			{
				return this.field_6_name_text;
			}
			set
			{
				this.field_6_name_text = value;
			}
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x060017FA RID: 6138 RVA: 0x00054C41 File Offset: 0x00052E41
		// (set) Token: 0x060017FB RID: 6139 RVA: 0x00054C49 File Offset: 0x00052E49
		public string CommentText
		{
			get
			{
				return this.field_7_comment_text;
			}
			set
			{
				this.field_7_comment_text = value;
			}
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x060017FC RID: 6140 RVA: 0x00054C52 File Offset: 0x00052E52
		public short RecordType
		{
			get
			{
				return this.field_1_record_type;
			}
		}

		// Token: 0x04000DED RID: 3565
		public const short sid = 2196;

		// Token: 0x04000DEE RID: 3566
		private short field_1_record_type;

		// Token: 0x04000DEF RID: 3567
		private short field_2_frt_cell_ref_flag;

		// Token: 0x04000DF0 RID: 3568
		private long field_3_reserved;

		// Token: 0x04000DF1 RID: 3569
		private string field_6_name_text;

		// Token: 0x04000DF2 RID: 3570
		private string field_7_comment_text;
	}
}
