using System;
using System.Globalization;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000283 RID: 643
	public class NoteRecord : StandardRecord
	{
		// Token: 0x06001828 RID: 6184 RVA: 0x00055594 File Offset: 0x00053794
		public NoteRecord()
		{
			this.field_6_author = "";
			this.field_3_flags = 0;
			this.field_7_padding = new byte?(0);
		}

		// Token: 0x06001829 RID: 6185 RVA: 0x000555BC File Offset: 0x000537BC
		public NoteRecord(RecordInputStream in1)
		{
			this.field_1_row = (int)in1.ReadShort();
			this.field_2_col = in1.ReadUShort();
			this.field_3_flags = in1.ReadShort();
			this.field_4_shapeid = in1.ReadUShort();
			int num = (int)in1.ReadShort();
			this.field_5_hasMultibyte = (in1.ReadByte() != 0);
			if (this.field_5_hasMultibyte)
			{
				this.field_6_author = StringUtil.ReadUnicodeLE(in1, num);
			}
			else
			{
				this.field_6_author = StringUtil.ReadCompressedUnicode(in1, num);
			}
			if (in1.Available() == 1)
			{
				this.field_7_padding = new byte?((byte)in1.ReadByte());
				return;
			}
			if (in1.Available() == 2 && num == 0)
			{
				this.field_7_padding = new byte?((byte)in1.ReadByte());
				in1.ReadByte();
			}
		}

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x0600182A RID: 6186 RVA: 0x0005567D File Offset: 0x0005387D
		public override short Sid
		{
			get
			{
				return 28;
			}
		}

		// Token: 0x0600182B RID: 6187 RVA: 0x00055684 File Offset: 0x00053884
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this.field_1_row);
			out1.WriteShort(this.field_2_col);
			out1.WriteShort((int)this.field_3_flags);
			out1.WriteShort(this.field_4_shapeid);
			out1.WriteShort(this.field_6_author.Length);
			out1.WriteByte(this.field_5_hasMultibyte ? 1 : 0);
			if (this.field_5_hasMultibyte)
			{
				StringUtil.PutUnicodeLE(this.field_6_author, out1);
			}
			else
			{
				StringUtil.PutCompressedUnicode(this.field_6_author, out1);
			}
			byte? b = this.field_7_padding;
			int? num = (b != null) ? new int?((int)b.GetValueOrDefault()) : null;
			if (num != null)
			{
				out1.WriteByte(Convert.ToInt32(this.field_7_padding, CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x0600182C RID: 6188 RVA: 0x00055754 File Offset: 0x00053954
		protected override int DataSize
		{
			get
			{
				int num = 11 + this.field_6_author.Length * (this.field_5_hasMultibyte ? 2 : 1);
				byte? b = this.field_7_padding;
				int? num2 = (b != null) ? new int?((int)b.GetValueOrDefault()) : null;
				return num + ((num2 == null) ? 0 : 1);
			}
		}

		// Token: 0x0600182D RID: 6189 RVA: 0x000557B4 File Offset: 0x000539B4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[NOTE]\n");
			stringBuilder.Append(string.Concat(new object[]
			{
				"    .recordid = 0x",
				StringUtil.ToHexString(this.Sid),
				", size = ",
				this.RecordSize,
				"\n"
			}));
			stringBuilder.Append("    .row =     " + this.field_1_row + "\n");
			stringBuilder.Append("    .col =     " + this.field_2_col + "\n");
			stringBuilder.Append("    .flags =   " + this.field_3_flags + "\n");
			stringBuilder.Append("    .shapeid = " + this.field_4_shapeid + "\n");
			stringBuilder.Append("    .author =  " + this.field_6_author + "\n");
			stringBuilder.Append("[/NOTE]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x0600182E RID: 6190 RVA: 0x000558CD File Offset: 0x00053ACD
		// (set) Token: 0x0600182F RID: 6191 RVA: 0x000558D5 File Offset: 0x00053AD5
		public int Row
		{
			get
			{
				return this.field_1_row;
			}
			set
			{
				this.field_1_row = value;
			}
		}

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x06001830 RID: 6192 RVA: 0x000558DE File Offset: 0x00053ADE
		// (set) Token: 0x06001831 RID: 6193 RVA: 0x000558E6 File Offset: 0x00053AE6
		public int Column
		{
			get
			{
				return this.field_2_col;
			}
			set
			{
				this.field_2_col = value;
			}
		}

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x06001832 RID: 6194 RVA: 0x000558EF File Offset: 0x00053AEF
		// (set) Token: 0x06001833 RID: 6195 RVA: 0x000558F7 File Offset: 0x00053AF7
		public short Flags
		{
			get
			{
				return this.field_3_flags;
			}
			set
			{
				this.field_3_flags = value;
			}
		}

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x06001834 RID: 6196 RVA: 0x00055900 File Offset: 0x00053B00
		// (set) Token: 0x06001835 RID: 6197 RVA: 0x00055908 File Offset: 0x00053B08
		public int ShapeId
		{
			get
			{
				return this.field_4_shapeid;
			}
			set
			{
				this.field_4_shapeid = value;
			}
		}

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x06001836 RID: 6198 RVA: 0x00055911 File Offset: 0x00053B11
		// (set) Token: 0x06001837 RID: 6199 RVA: 0x00055919 File Offset: 0x00053B19
		public string Author
		{
			get
			{
				return this.field_6_author;
			}
			set
			{
				this.field_6_author = value;
				this.field_5_hasMultibyte = StringUtil.HasMultibyte(value);
			}
		}

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x06001838 RID: 6200 RVA: 0x0005592E File Offset: 0x00053B2E
		internal bool AuthorIsMultibyte
		{
			get
			{
				return this.field_5_hasMultibyte;
			}
		}

		// Token: 0x06001839 RID: 6201 RVA: 0x00055938 File Offset: 0x00053B38
		public override object Clone()
		{
			return new NoteRecord
			{
				field_1_row = this.field_1_row,
				field_2_col = this.field_2_col,
				field_3_flags = this.field_3_flags,
				field_4_shapeid = this.field_4_shapeid,
				field_6_author = this.field_6_author
			};
		}

		// Token: 0x04000E16 RID: 3606
		public const short sid = 28;

		// Token: 0x04000E17 RID: 3607
		public const short NOTE_HIDDEN = 0;

		// Token: 0x04000E18 RID: 3608
		public const short NOTE_VISIBLE = 2;

		// Token: 0x04000E19 RID: 3609
		private const byte DEFAULT_PADDING = 0;

		// Token: 0x04000E1A RID: 3610
		public static readonly NoteRecord[] EMPTY_ARRAY = new NoteRecord[0];

		// Token: 0x04000E1B RID: 3611
		private int field_1_row;

		// Token: 0x04000E1C RID: 3612
		private int field_2_col;

		// Token: 0x04000E1D RID: 3613
		private short field_3_flags;

		// Token: 0x04000E1E RID: 3614
		private int field_4_shapeid;

		// Token: 0x04000E1F RID: 3615
		private bool field_5_hasMultibyte;

		// Token: 0x04000E20 RID: 3616
		private string field_6_author;

		// Token: 0x04000E21 RID: 3617
		private byte? field_7_padding;
	}
}
