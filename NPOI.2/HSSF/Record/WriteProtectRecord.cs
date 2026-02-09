using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020000FA RID: 250
	public class WriteProtectRecord : Record
	{
		// Token: 0x060008D8 RID: 2264 RVA: 0x00014CF5 File Offset: 0x00012EF5
		public WriteProtectRecord()
		{
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x00014CFD File Offset: 0x00012EFD
		public WriteProtectRecord(RecordInputStream in1)
		{
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x00014D08 File Offset: 0x00012F08
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[WritePROTECT]\n");
			stringBuilder.Append("[/WritePROTECT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x00014D39 File Offset: 0x00012F39
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 134);
			LittleEndian.PutShort(data, 2 + offset, 0);
			return this.RecordSize;
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x060008DC RID: 2268 RVA: 0x00014D57 File Offset: 0x00012F57
		public override int RecordSize
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x060008DD RID: 2269 RVA: 0x00014D5A File Offset: 0x00012F5A
		public override short Sid
		{
			get
			{
				return 134;
			}
		}

		// Token: 0x0400039C RID: 924
		public const short sid = 134;
	}
}
