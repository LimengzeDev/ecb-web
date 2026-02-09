using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002F0 RID: 752
	public class WriteAccessRecord : StandardRecord
	{
		// Token: 0x06001B93 RID: 7059 RVA: 0x0004E814 File Offset: 0x0004CA14
		static WriteAccessRecord()
		{
			Arrays.Fill(WriteAccessRecord.PADDING, 32);
		}

		// Token: 0x06001B94 RID: 7060 RVA: 0x0004E82E File Offset: 0x0004CA2E
		public WriteAccessRecord()
		{
		}

		// Token: 0x06001B95 RID: 7061 RVA: 0x0004E838 File Offset: 0x0004CA38
		public WriteAccessRecord(RecordInputStream in1)
		{
			byte[] array = in1.ReadRemainder();
			this.field_1_username = StringUtil.GetFromCompressedUnicode(array, 3, array.Length - 3);
		}

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x06001B96 RID: 7062 RVA: 0x0004E864 File Offset: 0x0004CA64
		// (set) Token: 0x06001B97 RID: 7063 RVA: 0x0004E86C File Offset: 0x0004CA6C
		public string Username
		{
			get
			{
				return this.field_1_username;
			}
			set
			{
				this.field_1_username = value;
			}
		}

		// Token: 0x06001B98 RID: 7064 RVA: 0x0004E878 File Offset: 0x0004CA78
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[WriteACCESS]\n");
			stringBuilder.Append("    .name            = ").Append(this.field_1_username.ToString()).Append("\n");
			stringBuilder.Append("[/WriteACCESS]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001B99 RID: 7065 RVA: 0x0004E8D0 File Offset: 0x0004CAD0
		public override void Serialize(LittleEndianOutput out1)
		{
			string username = this.Username;
			bool flag = StringUtil.HasMultibyte(username);
			out1.WriteShort(username.Length);
			out1.WriteByte(flag ? 1 : 0);
			if (flag)
			{
				StringUtil.PutUnicodeLE(username, out1);
			}
			else
			{
				StringUtil.PutCompressedUnicode(username, out1);
			}
			int num = 3 + username.Length * (flag ? 2 : 1);
			int len = 112 - num;
			out1.Write(WriteAccessRecord.PADDING, 0, len);
		}

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x06001B9A RID: 7066 RVA: 0x0004E93A File Offset: 0x0004CB3A
		protected override int DataSize
		{
			get
			{
				return 112;
			}
		}

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x06001B9B RID: 7067 RVA: 0x0004E93E File Offset: 0x0004CB3E
		public override short Sid
		{
			get
			{
				return 92;
			}
		}

		// Token: 0x04000D1E RID: 3358
		public const short sid = 92;

		// Token: 0x04000D1F RID: 3359
		private const byte PAD_CHAR = 32;

		// Token: 0x04000D20 RID: 3360
		private const int DATA_SIZE = 112;

		// Token: 0x04000D21 RID: 3361
		private string field_1_username;

		// Token: 0x04000D22 RID: 3362
		private static byte[] PADDING = new byte[112];
	}
}
