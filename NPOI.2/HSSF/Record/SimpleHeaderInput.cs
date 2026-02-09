using System;
using System.IO;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200024A RID: 586
	internal class SimpleHeaderInput : BiffHeaderInput
	{
		// Token: 0x06001583 RID: 5507 RVA: 0x0003A3CB File Offset: 0x000385CB
		internal static LittleEndianInput GetLEI(Stream in1)
		{
			if (in1 is LittleEndianInput)
			{
				return (LittleEndianInput)in1;
			}
			return new LittleEndianInputStream(in1);
		}

		// Token: 0x06001584 RID: 5508 RVA: 0x0003A3E2 File Offset: 0x000385E2
		public SimpleHeaderInput(Stream in1)
		{
			this._lei = SimpleHeaderInput.GetLEI(in1);
		}

		// Token: 0x06001585 RID: 5509 RVA: 0x0003A3F6 File Offset: 0x000385F6
		public int Available()
		{
			return this._lei.Available();
		}

		// Token: 0x06001586 RID: 5510 RVA: 0x0003A403 File Offset: 0x00038603
		public int ReadDataSize()
		{
			return this._lei.ReadUShort();
		}

		// Token: 0x06001587 RID: 5511 RVA: 0x0003A410 File Offset: 0x00038610
		public int ReadRecordSID()
		{
			return this._lei.ReadUShort();
		}

		// Token: 0x04000985 RID: 2437
		private LittleEndianInput _lei;
	}
}
