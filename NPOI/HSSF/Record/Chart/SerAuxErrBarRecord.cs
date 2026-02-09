using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000064 RID: 100
	public class SerAuxErrBarRecord : RowDataRecord
	{
		// Token: 0x06000223 RID: 547 RVA: 0x00009E4D File Offset: 0x0000804D
		public SerAuxErrBarRecord(RecordInputStream ris) : base(ris)
		{
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000224 RID: 548 RVA: 0x00009E56 File Offset: 0x00008056
		protected override int DataSize
		{
			get
			{
				return base.DataSize;
			}
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00009E5E File Offset: 0x0000805E
		public override void Serialize(ILittleEndianOutput out1)
		{
			base.Serialize(out1);
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000226 RID: 550 RVA: 0x00009E67 File Offset: 0x00008067
		public override short Sid
		{
			get
			{
				return 4187;
			}
		}

		// Token: 0x04000191 RID: 401
		public const short sid = 4187;
	}
}
