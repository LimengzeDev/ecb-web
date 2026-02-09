using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001EC RID: 492
	public class SeriesTextRecord : StandardRecord
	{
		// Token: 0x0600118A RID: 4490 RVA: 0x0004088E File Offset: 0x0003EA8E
		public SeriesTextRecord()
		{
			this.field_4_text = "";
			this.is16bit = false;
		}

		// Token: 0x0600118B RID: 4491 RVA: 0x000408A8 File Offset: 0x0003EAA8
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

		// Token: 0x0600118C RID: 4492 RVA: 0x00040908 File Offset: 0x0003EB08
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

		// Token: 0x0600118D RID: 4493 RVA: 0x00040A0C File Offset: 0x0003EC0C
		public override void Serialize(ILittleEndianOutput out1)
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

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x0600118E RID: 4494 RVA: 0x00040A65 File Offset: 0x0003EC65
		protected override int DataSize
		{
			get
			{
				return 4 + this.field_4_text.Length * (this.is16bit ? 2 : 1);
			}
		}

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x0600118F RID: 4495 RVA: 0x00040A81 File Offset: 0x0003EC81
		public override short Sid
		{
			get
			{
				return 4109;
			}
		}

		// Token: 0x06001190 RID: 4496 RVA: 0x00040A88 File Offset: 0x0003EC88
		public override object Clone()
		{
			return new SeriesTextRecord
			{
				field_1_id = this.field_1_id,
				is16bit = this.is16bit,
				field_4_text = this.field_4_text
			};
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06001191 RID: 4497 RVA: 0x00040AC0 File Offset: 0x0003ECC0
		// (set) Token: 0x06001192 RID: 4498 RVA: 0x00040AC8 File Offset: 0x0003ECC8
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

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06001193 RID: 4499 RVA: 0x00040AD1 File Offset: 0x0003ECD1
		// (set) Token: 0x06001194 RID: 4500 RVA: 0x00040ADC File Offset: 0x0003ECDC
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

		// Token: 0x04000A1F RID: 2591
		private const int MAX_LEN = 255;

		// Token: 0x04000A20 RID: 2592
		public const short sid = 4109;

		// Token: 0x04000A21 RID: 2593
		private short field_1_id;

		// Token: 0x04000A22 RID: 2594
		private bool is16bit;

		// Token: 0x04000A23 RID: 2595
		private string field_4_text;
	}
}
