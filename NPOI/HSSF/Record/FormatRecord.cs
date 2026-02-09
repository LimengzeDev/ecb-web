using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000266 RID: 614
	public class FormatRecord : StandardRecord
	{
		// Token: 0x060016BF RID: 5823 RVA: 0x0005183F File Offset: 0x0004FA3F
		public FormatRecord(int indexCode, string fs)
		{
			this.field_1_index_code = indexCode;
			this.field_4_formatstring = fs;
			this.field_3_hasMultibyte = StringUtil.HasMultibyte(fs);
		}

		// Token: 0x060016C0 RID: 5824 RVA: 0x00051864 File Offset: 0x0004FA64
		public FormatRecord(RecordInputStream in1)
		{
			this.field_1_index_code = (int)in1.ReadShort();
			int requestedLength = (int)in1.ReadShort();
			this.field_3_hasMultibyte = ((in1.ReadByte() & 1) != 0);
			if (this.field_3_hasMultibyte)
			{
				this.field_4_formatstring = in1.ReadUnicodeLEString(requestedLength);
				return;
			}
			this.field_4_formatstring = in1.ReadCompressedUnicode(requestedLength);
		}

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x060016C1 RID: 5825 RVA: 0x000518C1 File Offset: 0x0004FAC1
		public int IndexCode
		{
			get
			{
				return this.field_1_index_code;
			}
		}

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x060016C2 RID: 5826 RVA: 0x000518C9 File Offset: 0x0004FAC9
		public string FormatString
		{
			get
			{
				return this.field_4_formatstring;
			}
		}

		// Token: 0x060016C3 RID: 5827 RVA: 0x000518D4 File Offset: 0x0004FAD4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[FORMAT]\n");
			stringBuilder.Append("    .indexcode       = ").Append(HexDump.ShortToHex(this.IndexCode)).Append("\n");
			stringBuilder.Append("    .isUnicode       = ").Append(this.field_3_hasMultibyte).Append("\n");
			stringBuilder.Append("    .formatstring    = ").Append(this.FormatString).Append("\n");
			stringBuilder.Append("[/FORMAT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060016C4 RID: 5828 RVA: 0x00051970 File Offset: 0x0004FB70
		public override void Serialize(ILittleEndianOutput out1)
		{
			string formatString = this.FormatString;
			out1.WriteShort(this.IndexCode);
			out1.WriteShort(formatString.Length);
			out1.WriteByte(this.field_3_hasMultibyte ? 1 : 0);
			if (this.field_3_hasMultibyte)
			{
				StringUtil.PutUnicodeLE(formatString, out1);
				return;
			}
			StringUtil.PutCompressedUnicode(formatString, out1);
		}

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x060016C5 RID: 5829 RVA: 0x000519C5 File Offset: 0x0004FBC5
		protected override int DataSize
		{
			get
			{
				return 5 + this.FormatString.Length * (this.field_3_hasMultibyte ? 2 : 1);
			}
		}

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x060016C6 RID: 5830 RVA: 0x000519E1 File Offset: 0x0004FBE1
		public override short Sid
		{
			get
			{
				return 1054;
			}
		}

		// Token: 0x060016C7 RID: 5831 RVA: 0x000519E8 File Offset: 0x0004FBE8
		public override object Clone()
		{
			return this;
		}

		// Token: 0x04000D73 RID: 3443
		public const short sid = 1054;

		// Token: 0x04000D74 RID: 3444
		private int field_1_index_code;

		// Token: 0x04000D75 RID: 3445
		private bool field_3_hasMultibyte;

		// Token: 0x04000D76 RID: 3446
		private string field_4_formatstring;
	}
}
