using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001D8 RID: 472
	public class CrtLinkRecord : StandardRecord
	{
		// Token: 0x0600107B RID: 4219 RVA: 0x0003DF8F File Offset: 0x0003C18F
		public CrtLinkRecord()
		{
		}

		// Token: 0x0600107C RID: 4220 RVA: 0x0003DF97 File Offset: 0x0003C197
		public CrtLinkRecord(RecordInputStream in1)
		{
			in1.ReadInt();
			in1.ReadInt();
			in1.ReadShort();
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x0600107D RID: 4221 RVA: 0x0003DFB4 File Offset: 0x0003C1B4
		protected override int DataSize
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x0600107E RID: 4222 RVA: 0x0003DFB8 File Offset: 0x0003C1B8
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteInt(0);
			out1.WriteInt(0);
			out1.WriteShort(0);
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x0600107F RID: 4223 RVA: 0x0003DFCF File Offset: 0x0003C1CF
		public override short Sid
		{
			get
			{
				return 4130;
			}
		}

		// Token: 0x06001080 RID: 4224 RVA: 0x0003DFD6 File Offset: 0x0003C1D6
		public override object Clone()
		{
			return new CrtLinkRecord();
		}

		// Token: 0x06001081 RID: 4225 RVA: 0x0003DFDD File Offset: 0x0003C1DD
		public override string ToString()
		{
			return "[CrtLink]Unused[/CrtLink]";
		}

		// Token: 0x04000995 RID: 2453
		public const short sid = 4130;
	}
}
