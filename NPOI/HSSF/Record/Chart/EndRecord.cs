using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001DC RID: 476
	public class EndRecord : StandardRecord
	{
		// Token: 0x060010AA RID: 4266 RVA: 0x0003E661 File Offset: 0x0003C861
		public EndRecord()
		{
		}

		// Token: 0x060010AB RID: 4267 RVA: 0x0003E669 File Offset: 0x0003C869
		public EndRecord(RecordInputStream in1)
		{
		}

		// Token: 0x060010AC RID: 4268 RVA: 0x0003E674 File Offset: 0x0003C874
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[END]\n");
			stringBuilder.Append("[/END]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060010AD RID: 4269 RVA: 0x0003E6A5 File Offset: 0x0003C8A5
		public override void Serialize(ILittleEndianOutput out1)
		{
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x060010AE RID: 4270 RVA: 0x0003E6A7 File Offset: 0x0003C8A7
		protected override int DataSize
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x060010AF RID: 4271 RVA: 0x0003E6AA File Offset: 0x0003C8AA
		public override short Sid
		{
			get
			{
				return 4148;
			}
		}

		// Token: 0x060010B0 RID: 4272 RVA: 0x0003E6B4 File Offset: 0x0003C8B4
		public override object Clone()
		{
			return new EndRecord();
		}

		// Token: 0x040009A6 RID: 2470
		public const short sid = 4148;

		// Token: 0x040009A7 RID: 2471
		public static EndRecord instance = new EndRecord();
	}
}
