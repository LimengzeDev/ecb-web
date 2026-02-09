using System;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200036C RID: 876
	public class CrtLinkRecord : StandardRecord
	{
		// Token: 0x06002065 RID: 8293 RVA: 0x0005E013 File Offset: 0x0005C213
		public CrtLinkRecord()
		{
		}

		// Token: 0x06002066 RID: 8294 RVA: 0x0005E01B File Offset: 0x0005C21B
		public CrtLinkRecord(RecordInputStream in1)
		{
			in1.ReadInt();
			in1.ReadInt();
			in1.ReadShort();
		}

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x06002067 RID: 8295 RVA: 0x0005E038 File Offset: 0x0005C238
		protected override int DataSize
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x06002068 RID: 8296 RVA: 0x0005E03C File Offset: 0x0005C23C
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteInt(0);
			out1.WriteInt(0);
			out1.WriteShort(0);
		}

		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x06002069 RID: 8297 RVA: 0x0005E053 File Offset: 0x0005C253
		public override short Sid
		{
			get
			{
				return 4130;
			}
		}

		// Token: 0x0600206A RID: 8298 RVA: 0x0005E05A File Offset: 0x0005C25A
		public override string ToString()
		{
			return "[CrtLink]Unused[/CrtLink]";
		}

		// Token: 0x04000F95 RID: 3989
		public const short sid = 4130;
	}
}
