using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020003A9 RID: 937
	public class SeriesTextRecord : StandardRecord
	{
		// Token: 0x060021F5 RID: 8693 RVA: 0x00063380 File Offset: 0x00061580
		public SeriesTextRecord()
		{
			this.field_4_text = "";
			this.is16bit = false;
		}

		// Token: 0x060021F6 RID: 8694 RVA: 0x0006339C File Offset: 0x0006159C
		public SeriesTextRecord(RecordInputStream in1)
		{
			this.field_1_id = in1.ReadShort();
			int requestedLength = (int)((byte)in1.ReadByte());
			this.is16bit = ((in1.ReadUByte() & 1) != 0);
			if (this.is16bit)
			{
				this.field_4_text = in1.ReadUnicodeLEString(requestedLength);
				return;
			}
			this.field_4_text = in1.ReadCompressedUnicode(requestedLength);
		}

		// Token: 0x060021F7 RID: 8695 RVA: 0x000633FC File Offset: 0x000615FC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SERIESTEXT]\n");
			stringBuilder.Append("    .id                   = ").Append("0x").Append(HexDump.ToHex(this.Id)).Append(" (").Append(this.Id).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .textLength           = ").Append(this.field_4_text.Length);
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .is16bit         = ").Append(this.is16bit);
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .text                 = ").Append(" (").Append(this.Text).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/SERIESTEXT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060021F8 RID: 8696 RVA: 0x00063500 File Offset: 0x00061700
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_id);
			out1.WriteByte(this.field_4_text.Length);
			if (this.is16bit)
			{
				out1.WriteByte(1);
				StringUtil.PutUnicodeLE(this.field_4_text, out1);
				return;
			}
			out1.WriteByte(0);
			StringUtil.PutCompressedUnicode(this.field_4_text, out1);
		}

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x060021F9 RID: 8697 RVA: 0x00063559 File Offset: 0x00061759
		protected override int DataSize
		{
			get
			{
				return 4 + this.field_4_text.Length * (this.is16bit ? 2 : 1);
			}
		}

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x060021FA RID: 8698 RVA: 0x00063575 File Offset: 0x00061775
		public override short Sid
		{
			get
			{
				return SeriesTextRecord.sid;
			}
		}

		// Token: 0x060021FB RID: 8699 RVA: 0x0006357C File Offset: 0x0006177C
		public override object Clone()
		{
			return new SeriesTextRecord
			{
				field_1_id = this.field_1_id,
				is16bit = this.is16bit,
				field_4_text = this.field_4_text
			};
		}

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x060021FC RID: 8700 RVA: 0x000635B4 File Offset: 0x000617B4
		// (set) Token: 0x060021FD RID: 8701 RVA: 0x000635BC File Offset: 0x000617BC
		public short Id
		{
			get
			{
				return this.field_1_id;
			}
			set
			{
				this.field_1_id = value;
			}
		}

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x060021FE RID: 8702 RVA: 0x000635C5 File Offset: 0x000617C5
		// (set) Token: 0x060021FF RID: 8703 RVA: 0x000635D0 File Offset: 0x000617D0
		public string Text
		{
			get
			{
				return this.field_4_text;
			}
			set
			{
				if (value.Length > 255)
				{
					throw new ArgumentException(string.Concat(new object[]
					{
						"Text is too long (",
						value.Length,
						">",
						255,
						")"
					}));
				}
				this.field_4_text = value;
				this.is16bit = StringUtil.HasMultibyte(value);
			}
		}

		// Token: 0x04001011 RID: 4113
		private const int MAX_LEN = 255;

		// Token: 0x04001012 RID: 4114
		public static short sid = 4109;

		// Token: 0x04001013 RID: 4115
		private short field_1_id;

		// Token: 0x04001014 RID: 4116
		private bool is16bit;

		// Token: 0x04001015 RID: 4117
		private string field_4_text;
	}
}
