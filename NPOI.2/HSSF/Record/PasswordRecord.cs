using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200016A RID: 362
	public class PasswordRecord : StandardRecord
	{
		// Token: 0x06000D97 RID: 3479 RVA: 0x00022057 File Offset: 0x00020257
		public PasswordRecord(int password)
		{
			this.field_1_password = password;
		}

		// Token: 0x06000D98 RID: 3480 RVA: 0x00022066 File Offset: 0x00020266
		public PasswordRecord(RecordInputStream in1)
		{
			this.field_1_password = (int)in1.ReadShort();
		}

		// Token: 0x06000D99 RID: 3481 RVA: 0x0002207C File Offset: 0x0002027C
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

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000D9A RID: 3482 RVA: 0x000220E3 File Offset: 0x000202E3
		// (set) Token: 0x06000D9B RID: 3483 RVA: 0x000220EB File Offset: 0x000202EB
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

		// Token: 0x06000D9C RID: 3484 RVA: 0x000220F4 File Offset: 0x000202F4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[PASSWORD]\n");
			stringBuilder.Append("    .password       = ").Append(StringUtil.ToHexString(this.Password)).Append("\n");
			stringBuilder.Append("[/PASSWORD]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x0002214B File Offset: 0x0002034B
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort(this.field_1_password);
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06000D9E RID: 3486 RVA: 0x00022159 File Offset: 0x00020359
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06000D9F RID: 3487 RVA: 0x0002215C File Offset: 0x0002035C
		public override short Sid
		{
			get
			{
				return 19;
			}
		}

		// Token: 0x06000DA0 RID: 3488 RVA: 0x00022160 File Offset: 0x00020360
		public override object Clone()
		{
			return new PasswordRecord(this.field_1_password);
		}

		// Token: 0x04000516 RID: 1302
		public const short sid = 19;

		// Token: 0x04000517 RID: 1303
		private int field_1_password;
	}
}
