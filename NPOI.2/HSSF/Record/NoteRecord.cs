using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200001F RID: 31
	public class NoteRecord : Record
	{
		// Token: 0x06000105 RID: 261 RVA: 0x00003BA8 File Offset: 0x00001DA8
		public NoteRecord()
		{
			this.field_5_author = "";
			this.field_3_flags = 0;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00003BC4 File Offset: 0x00001DC4
		public NoteRecord(RecordInputStream in1)
		{
			this.field_1_row = (int)in1.ReadShort();
			this.field_2_col = (int)in1.ReadShort();
			this.field_3_flags = in1.ReadShort();
			this.field_4_shapeid = in1.ReadShort();
			int count = (int)in1.ReadShort();
			byte[] bytes = in1.ReadRemainder();
			this.field_5_author = Encoding.UTF8.GetString(bytes, 1, count);
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00003C28 File Offset: 0x00001E28
		public override short Sid
		{
			get
			{
				return 28;
			}
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00003C2C File Offset: 0x00001E2C
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 28);
			LittleEndian.PutShort(data, 2 + offset, (short)(this.RecordSize - 4));
			LittleEndian.PutUShort(data, 4 + offset, this.field_1_row);
			LittleEndian.PutUShort(data, 6 + offset, this.field_2_col);
			LittleEndian.PutShort(data, 8 + offset, this.field_3_flags);
			LittleEndian.PutShort(data, 10 + offset, this.field_4_shapeid);
			LittleEndian.PutShort(data, 12 + offset, (short)this.field_5_author.Length);
			byte[] bytes = Encoding.UTF8.GetBytes(this.field_5_author);
			Array.Copy(bytes, 0, data, 15 + offset, bytes.Length);
			return this.RecordSize;
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00003CD0 File Offset: 0x00001ED0
		public override int RecordSize
		{
			get
			{
				return 15 + this.field_5_author.Length + 1;
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00003CF0 File Offset: 0x00001EF0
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
			stringBuilder.Append("    .author =  " + this.field_5_author + "\n");
			stringBuilder.Append("[/NOTE]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00003E09 File Offset: 0x00002009
		// (set) Token: 0x0600010C RID: 268 RVA: 0x00003E11 File Offset: 0x00002011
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

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600010D RID: 269 RVA: 0x00003E1A File Offset: 0x0000201A
		// (set) Token: 0x0600010E RID: 270 RVA: 0x00003E22 File Offset: 0x00002022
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

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600010F RID: 271 RVA: 0x00003E2B File Offset: 0x0000202B
		// (set) Token: 0x06000110 RID: 272 RVA: 0x00003E33 File Offset: 0x00002033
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

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00003E3C File Offset: 0x0000203C
		// (set) Token: 0x06000112 RID: 274 RVA: 0x00003E44 File Offset: 0x00002044
		public short ShapeId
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

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00003E4D File Offset: 0x0000204D
		// (set) Token: 0x06000114 RID: 276 RVA: 0x00003E55 File Offset: 0x00002055
		public string Author
		{
			get
			{
				return this.field_5_author;
			}
			set
			{
				this.field_5_author = value;
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00003E60 File Offset: 0x00002060
		public override object Clone()
		{
			return new NoteRecord
			{
				field_1_row = this.field_1_row,
				field_2_col = this.field_2_col,
				field_3_flags = this.field_3_flags,
				field_4_shapeid = this.field_4_shapeid,
				field_5_author = this.field_5_author
			};
		}

		// Token: 0x040000A8 RID: 168
		public const short sid = 28;

		// Token: 0x040000A9 RID: 169
		public static NoteRecord[] EMPTY_ARRAY = new NoteRecord[0];

		// Token: 0x040000AA RID: 170
		public static short NOTE_HIDDEN = 0;

		// Token: 0x040000AB RID: 171
		public static short NOTE_VISIBLE = 2;

		// Token: 0x040000AC RID: 172
		private int field_1_row;

		// Token: 0x040000AD RID: 173
		private int field_2_col;

		// Token: 0x040000AE RID: 174
		private short field_3_flags;

		// Token: 0x040000AF RID: 175
		private short field_4_shapeid;

		// Token: 0x040000B0 RID: 176
		private string field_5_author;
	}
}
