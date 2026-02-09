using System;
using NPOI.HSSF.Record;
using NPOI.Util;

namespace NPOI.HSSF.EventUserModel.DummyRecord
{
	// Token: 0x020000E0 RID: 224
	public abstract class DummyRecordBase : Record
	{
		// Token: 0x17000165 RID: 357
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x000131E8 File Offset: 0x000113E8
		public override short Sid
		{
			get
			{
				return -1;
			}
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x000131EB File Offset: 0x000113EB
		public override int Serialize(int offset, byte[] data)
		{
			throw new RecordFormatException("Cannot serialize a dummy record");
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x000131F7 File Offset: 0x000113F7
		public override int RecordSize
		{
			get
			{
				throw new RecordFormatException("Cannot serialize a dummy record");
			}
		}
	}
}
