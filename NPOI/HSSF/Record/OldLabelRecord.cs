using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000076 RID: 118
	public class OldLabelRecord : OldCellRecord
	{
		// Token: 0x060002B8 RID: 696 RVA: 0x0000B1CC File Offset: 0x000093CC
		public OldLabelRecord(RecordInputStream in1) : base(in1, in1.Sid == 4)
		{
			if (this.IsBiff2)
			{
				this.field_4_string_len = (short)in1.ReadUByte();
			}
			else
			{
				this.field_4_string_len = in1.ReadShort();
			}
			this.field_5_bytes = new byte[(int)this.field_4_string_len];
			in1.Read(this.field_5_bytes, 0, (int)this.field_4_string_len);
			if (in1.Remaining > 0)
			{
				OldLabelRecord.logger.Log(3, string.Concat(new object[]
				{
					"LabelRecord data remains: ",
					in1.Remaining,
					" : ",
					HexDump.ToHex(in1.ReadRemainder())
				}));
			}
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000B27E File Offset: 0x0000947E
		public void SetCodePage(CodepageRecord codepage)
		{
			this.codepage = codepage;
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060002BA RID: 698 RVA: 0x0000B287 File Offset: 0x00009487
		public short StringLength
		{
			get
			{
				return this.field_4_string_len;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060002BB RID: 699 RVA: 0x0000B28F File Offset: 0x0000948F
		public string Value
		{
			get
			{
				return OldStringRecord.GetString(this.field_5_bytes, this.codepage);
			}
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000B2A2 File Offset: 0x000094A2
		public int Serialize(int offset, byte[] data)
		{
			throw new RecordFormatException("Old Label Records are supported READ ONLY");
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060002BD RID: 701 RVA: 0x0000B2AE File Offset: 0x000094AE
		public int RecordSize
		{
			get
			{
				throw new RecordFormatException("Old Label Records are supported READ ONLY");
			}
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000B2BC File Offset: 0x000094BC
		protected override void AppendValueText(StringBuilder sb)
		{
			sb.Append("    .string_len= ").Append(HexDump.ShortToHex((int)this.field_4_string_len)).Append("\n");
			sb.Append("    .value       = ").Append(this.Value).Append("\n");
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060002BF RID: 703 RVA: 0x0000B310 File Offset: 0x00009510
		protected override string RecordName
		{
			get
			{
				return "OLD LABEL";
			}
		}

		// Token: 0x040001D8 RID: 472
		public const short biff2_sid = 4;

		// Token: 0x040001D9 RID: 473
		public const short biff345_sid = 516;

		// Token: 0x040001DA RID: 474
		private static POILogger logger = POILogFactory.GetLogger(typeof(OldLabelRecord));

		// Token: 0x040001DB RID: 475
		private short field_4_string_len;

		// Token: 0x040001DC RID: 476
		private byte[] field_5_bytes;

		// Token: 0x040001DD RID: 477
		private CodepageRecord codepage;
	}
}
