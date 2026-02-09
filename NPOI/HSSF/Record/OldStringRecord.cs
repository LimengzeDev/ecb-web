using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000078 RID: 120
	public class OldStringRecord
	{
		// Token: 0x060002C7 RID: 711 RVA: 0x0000B478 File Offset: 0x00009678
		public OldStringRecord(RecordInputStream in1)
		{
			this.sid = in1.Sid;
			if (in1.Sid == 7)
			{
				this.field_1_string_len = (short)in1.ReadUByte();
			}
			else
			{
				this.field_1_string_len = in1.ReadShort();
			}
			this.field_2_bytes = new byte[(int)this.field_1_string_len];
			in1.Read(this.field_2_bytes, 0, (int)this.field_1_string_len);
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x0000B4E0 File Offset: 0x000096E0
		public bool IsBiff2
		{
			get
			{
				return this.sid == 7;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060002C9 RID: 713 RVA: 0x0000B4EB File Offset: 0x000096EB
		public short Sid
		{
			get
			{
				return this.sid;
			}
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0000B4F3 File Offset: 0x000096F3
		public void SetCodePage(CodepageRecord codepage)
		{
			this.codepage = codepage;
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0000B4FC File Offset: 0x000096FC
		public string GetString()
		{
			return OldStringRecord.GetString(this.field_2_bytes, this.codepage);
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0000B510 File Offset: 0x00009710
		protected internal static string GetString(byte[] data, CodepageRecord codepage)
		{
			int num = 28591;
			if (codepage != null)
			{
				num = ((int)codepage.Codepage & 65535);
			}
			string stringFromCodePage;
			try
			{
				stringFromCodePage = CodePageUtil.GetStringFromCodePage(data, num);
			}
			catch (EncoderFallbackException innerException)
			{
				throw new ArgumentException("Unsupported codepage requested", innerException);
			}
			return stringFromCodePage;
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0000B55C File Offset: 0x0000975C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[OLD STRING]\n");
			stringBuilder.Append("    .string            = ").Append(this.GetString()).Append("\n");
			stringBuilder.Append("[/OLD STRING]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x040001E4 RID: 484
		public const short biff2_sid = 7;

		// Token: 0x040001E5 RID: 485
		public const short biff345_sid = 519;

		// Token: 0x040001E6 RID: 486
		private short sid;

		// Token: 0x040001E7 RID: 487
		private short field_1_string_len;

		// Token: 0x040001E8 RID: 488
		private byte[] field_2_bytes;

		// Token: 0x040001E9 RID: 489
		private CodepageRecord codepage;
	}
}
