using System;
using System.Text;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200009F RID: 159
	public class BeginRecord : StandardRecord
	{
		// Token: 0x060004E5 RID: 1253 RVA: 0x0000C5BA File Offset: 0x0000A7BA
		public BeginRecord()
		{
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x0000C5C2 File Offset: 0x0000A7C2
		public BeginRecord(RecordInputStream in1)
		{
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x0000C5CC File Offset: 0x0000A7CC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[BEGIN]\n");
			stringBuilder.Append("[/BEGIN]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x0000C5FD File Offset: 0x0000A7FD
		public override void Serialize(LittleEndianOutput out1)
		{
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x0000C5FF File Offset: 0x0000A7FF
		protected override int DataSize
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060004EA RID: 1258 RVA: 0x0000C602 File Offset: 0x0000A802
		public override short Sid
		{
			get
			{
				return 4147;
			}
		}

		// Token: 0x04000240 RID: 576
		public const short sid = 4147;
	}
}
