using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001F2 RID: 498
	public class CodepageRecord : StandardRecord
	{
		// Token: 0x06001228 RID: 4648 RVA: 0x00042787 File Offset: 0x00040987
		public CodepageRecord()
		{
		}

		// Token: 0x06001229 RID: 4649 RVA: 0x0004278F File Offset: 0x0004098F
		public CodepageRecord(RecordInputStream in1)
		{
			this.field_1_codepage = in1.ReadShort();
		}

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x0600122A RID: 4650 RVA: 0x000427A3 File Offset: 0x000409A3
		// (set) Token: 0x0600122B RID: 4651 RVA: 0x000427AB File Offset: 0x000409AB
		public short Codepage
		{
			get
			{
				return this.field_1_codepage;
			}
			set
			{
				this.field_1_codepage = value;
			}
		}

		// Token: 0x0600122C RID: 4652 RVA: 0x000427B4 File Offset: 0x000409B4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[CODEPAGE]\n");
			stringBuilder.Append("    .codepage        = ").Append(StringUtil.ToHexString(this.Codepage)).Append("\n");
			stringBuilder.Append("[/CODEPAGE]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600122D RID: 4653 RVA: 0x0004280B File Offset: 0x00040A0B
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.Codepage);
		}

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x0600122E RID: 4654 RVA: 0x00042819 File Offset: 0x00040A19
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x0600122F RID: 4655 RVA: 0x0004281C File Offset: 0x00040A1C
		public override short Sid
		{
			get
			{
				return 66;
			}
		}

		// Token: 0x04000A81 RID: 2689
		public const short sid = 66;

		// Token: 0x04000A82 RID: 2690
		public const short CODEPAGE = 1200;

		// Token: 0x04000A83 RID: 2691
		private short field_1_codepage;
	}
}
