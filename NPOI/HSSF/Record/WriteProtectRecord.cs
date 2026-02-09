using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002D0 RID: 720
	public class WriteProtectRecord : StandardRecord
	{
		// Token: 0x06001BA8 RID: 7080 RVA: 0x00060FB2 File Offset: 0x0005F1B2
		public WriteProtectRecord()
		{
		}

		// Token: 0x06001BA9 RID: 7081 RVA: 0x00060FBA File Offset: 0x0005F1BA
		public WriteProtectRecord(RecordInputStream in1)
		{
		}

		// Token: 0x06001BAA RID: 7082 RVA: 0x00060FC4 File Offset: 0x0005F1C4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[WritePROTECT]\n");
			stringBuilder.Append("[/WritePROTECT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001BAB RID: 7083 RVA: 0x00060FF5 File Offset: 0x0005F1F5
		public override void Serialize(ILittleEndianOutput out1)
		{
		}

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x06001BAC RID: 7084 RVA: 0x00060FF7 File Offset: 0x0005F1F7
		protected override int DataSize
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x06001BAD RID: 7085 RVA: 0x00060FFA File Offset: 0x0005F1FA
		public override short Sid
		{
			get
			{
				return 134;
			}
		}

		// Token: 0x04000FFA RID: 4090
		public const short sid = 134;
	}
}
