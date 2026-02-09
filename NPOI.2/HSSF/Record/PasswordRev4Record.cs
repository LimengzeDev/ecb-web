using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x020003EB RID: 1003
	public class PasswordRev4Record : StandardRecord
	{
		// Token: 0x0600243E RID: 9278 RVA: 0x0006CAF8 File Offset: 0x0006ACF8
		public PasswordRev4Record(int pw)
		{
			this.field_1_password = pw;
		}

		// Token: 0x0600243F RID: 9279 RVA: 0x0006CB07 File Offset: 0x0006AD07
		public PasswordRev4Record(RecordInputStream in1)
		{
			this.field_1_password = (int)in1.ReadShort();
		}

		// Token: 0x06002440 RID: 9280 RVA: 0x0006CB1B File Offset: 0x0006AD1B
		public void SetPassword(short pw)
		{
			this.field_1_password = (int)pw;
		}

		// Token: 0x06002441 RID: 9281 RVA: 0x0006CB24 File Offset: 0x0006AD24
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[PROT4REVPASSWORD]\n");
			stringBuilder.Append("    .password       = ").Append(StringUtil.ToHexString(this.field_1_password)).Append("\n");
			stringBuilder.Append("[/PROT4REVPASSWORD]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06002442 RID: 9282 RVA: 0x0006CB7B File Offset: 0x0006AD7B
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort(this.field_1_password);
		}

		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x06002443 RID: 9283 RVA: 0x0006CB89 File Offset: 0x0006AD89
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x06002444 RID: 9284 RVA: 0x0006CB8C File Offset: 0x0006AD8C
		public override short Sid
		{
			get
			{
				return 444;
			}
		}

		// Token: 0x04001119 RID: 4377
		public const short sid = 444;

		// Token: 0x0400111A RID: 4378
		private int field_1_password;
	}
}
