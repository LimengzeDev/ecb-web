using System;
using System.IO;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002A4 RID: 676
	internal class SimpleHeaderInput : BiffHeaderInput
	{
		// Token: 0x06001944 RID: 6468 RVA: 0x00059E6B File Offset: 0x0005806B
		internal static ILittleEndianInput GetLEI(Stream in1)
		{
			if (in1 is ILittleEndianInput)
			{
				return (ILittleEndianInput)in1;
			}
			return new LittleEndianInputStream(in1);
		}

		// Token: 0x06001945 RID: 6469 RVA: 0x00059E82 File Offset: 0x00058082
		public SimpleHeaderInput(Stream in1)
		{
			this._lei = SimpleHeaderInput.GetLEI(in1);
		}

		// Token: 0x06001946 RID: 6470 RVA: 0x00059E96 File Offset: 0x00058096
		public int Available()
		{
			return this._lei.Available();
		}

		// Token: 0x06001947 RID: 6471 RVA: 0x00059EA3 File Offset: 0x000580A3
		public int ReadDataSize()
		{
			return this._lei.ReadUShort();
		}

		// Token: 0x06001948 RID: 6472 RVA: 0x00059EB0 File Offset: 0x000580B0
		public int ReadRecordSID()
		{
			return this._lei.ReadUShort();
		}

		// Token: 0x04000EBD RID: 3773
		private ILittleEndianInput _lei;
	}
}
