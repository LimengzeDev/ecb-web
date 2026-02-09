using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200005A RID: 90
	public class FontXRecord : StandardRecord
	{
		// Token: 0x060001EF RID: 495 RVA: 0x00009B61 File Offset: 0x00007D61
		public FontXRecord()
		{
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00009B69 File Offset: 0x00007D69
		public FontXRecord(RecordInputStream in1)
		{
			this.field_1_fontIndex = in1.ReadShort();
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00009B80 File Offset: 0x00007D80
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[FONTX]\n");
			stringBuilder.Append("    .fontIndex            = ").Append("0x").Append(HexDump.ToHex(this.FontIndex)).Append(" (").Append(this.FontIndex).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/FONTX]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00009C02 File Offset: 0x00007E02
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_fontIndex);
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x00009C10 File Offset: 0x00007E10
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x00009C13 File Offset: 0x00007E13
		public override short Sid
		{
			get
			{
				return 4134;
			}
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00009C1C File Offset: 0x00007E1C
		public override object Clone()
		{
			return new FontXRecord
			{
				field_1_fontIndex = this.field_1_fontIndex
			};
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x00009C3C File Offset: 0x00007E3C
		// (set) Token: 0x060001F7 RID: 503 RVA: 0x00009C44 File Offset: 0x00007E44
		public short FontIndex
		{
			get
			{
				return this.field_1_fontIndex;
			}
			set
			{
				this.field_1_fontIndex = value;
			}
		}

		// Token: 0x04000185 RID: 389
		public const short sid = 4134;

		// Token: 0x04000186 RID: 390
		private short field_1_fontIndex;
	}
}
