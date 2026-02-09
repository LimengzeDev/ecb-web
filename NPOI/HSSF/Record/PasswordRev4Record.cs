using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200028B RID: 651
	public class PasswordRev4Record : StandardRecord
	{
		// Token: 0x06001885 RID: 6277 RVA: 0x00056A39 File Offset: 0x00054C39
		public PasswordRev4Record(int pw)
		{
			this.field_1_password = pw;
		}

		// Token: 0x06001886 RID: 6278 RVA: 0x00056A48 File Offset: 0x00054C48
		public PasswordRev4Record(RecordInputStream in1)
		{
			this.field_1_password = (int)in1.ReadShort();
		}

		// Token: 0x06001887 RID: 6279 RVA: 0x00056A5C File Offset: 0x00054C5C
		public void SetPassword(short pw)
		{
			this.field_1_password = (int)pw;
		}

		// Token: 0x06001888 RID: 6280 RVA: 0x00056A68 File Offset: 0x00054C68
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[PROT4REVPASSWORD]\n");
			stringBuilder.Append("    .password       = ").Append(StringUtil.ToHexString(this.field_1_password)).Append("\n");
			stringBuilder.Append("[/PROT4REVPASSWORD]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001889 RID: 6281 RVA: 0x00056ABF File Offset: 0x00054CBF
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this.field_1_password);
		}

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x0600188A RID: 6282 RVA: 0x00056ACD File Offset: 0x00054CCD
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x0600188B RID: 6283 RVA: 0x00056AD0 File Offset: 0x00054CD0
		public override short Sid
		{
			get
			{
				return 444;
			}
		}

		// Token: 0x04000E40 RID: 3648
		public const short sid = 444;

		// Token: 0x04000E41 RID: 3649
		private int field_1_password;
	}
}
