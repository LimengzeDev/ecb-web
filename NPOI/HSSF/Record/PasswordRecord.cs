using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200028A RID: 650
	public class PasswordRecord : StandardRecord
	{
		// Token: 0x0600187B RID: 6267 RVA: 0x00056925 File Offset: 0x00054B25
		public PasswordRecord(int password)
		{
			this.field_1_password = password;
		}

		// Token: 0x0600187C RID: 6268 RVA: 0x00056934 File Offset: 0x00054B34
		public PasswordRecord(RecordInputStream in1)
		{
			this.field_1_password = (int)in1.ReadShort();
		}

		// Token: 0x0600187D RID: 6269 RVA: 0x00056948 File Offset: 0x00054B48
		public static short HashPassword(string password)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(password);
			int num = 0;
			if (bytes.Length > 0)
			{
				int num2 = bytes.Length;
				while (num2-- > 0)
				{
					num = ((num >> 14 & 1) | (num << 1 & 32767));
					num ^= (int)bytes[num2];
				}
				num = ((num >> 14 & 1) | (num << 1 & 32767));
				num ^= bytes.Length;
				num ^= 52811;
			}
			return (short)num;
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x0600187E RID: 6270 RVA: 0x000569AF File Offset: 0x00054BAF
		// (set) Token: 0x0600187F RID: 6271 RVA: 0x000569B7 File Offset: 0x00054BB7
		public int Password
		{
			get
			{
				return this.field_1_password;
			}
			set
			{
				this.field_1_password = value;
			}
		}

		// Token: 0x06001880 RID: 6272 RVA: 0x000569C0 File Offset: 0x00054BC0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[PASSWORD]\n");
			stringBuilder.Append("    .password       = ").Append(StringUtil.ToHexString(this.Password)).Append("\n");
			stringBuilder.Append("[/PASSWORD]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001881 RID: 6273 RVA: 0x00056A17 File Offset: 0x00054C17
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this.field_1_password);
		}

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x06001882 RID: 6274 RVA: 0x00056A25 File Offset: 0x00054C25
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x06001883 RID: 6275 RVA: 0x00056A28 File Offset: 0x00054C28
		public override short Sid
		{
			get
			{
				return 19;
			}
		}

		// Token: 0x06001884 RID: 6276 RVA: 0x00056A2C File Offset: 0x00054C2C
		public override object Clone()
		{
			return new PasswordRecord(this.field_1_password);
		}

		// Token: 0x04000E3E RID: 3646
		public const short sid = 19;

		// Token: 0x04000E3F RID: 3647
		private int field_1_password;
	}
}
