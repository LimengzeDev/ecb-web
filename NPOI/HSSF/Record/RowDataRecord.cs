using System;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200004A RID: 74
	public abstract class RowDataRecord : StandardRecord
	{
		// Token: 0x06000173 RID: 371 RVA: 0x00008B35 File Offset: 0x00006D35
		public RowDataRecord(RecordInputStream in1)
		{
			this._rawData = in1.ReadRemainder();
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000174 RID: 372 RVA: 0x00008B49 File Offset: 0x00006D49
		protected override int DataSize
		{
			get
			{
				return this._rawData.Length;
			}
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00008B53 File Offset: 0x00006D53
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.Write(this._rawData);
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000176 RID: 374 RVA: 0x00008B61 File Offset: 0x00006D61
		public override short Sid
		{
			get
			{
				throw new NotImplementedException("must be implemented in sub class");
			}
		}

		// Token: 0x0400014C RID: 332
		private byte[] _rawData;
	}
}
