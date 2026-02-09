using System;
using System.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200024E RID: 590
	public class DrawingRecordForBiffViewer : AbstractEscherHolderRecord
	{
		// Token: 0x0600153F RID: 5439 RVA: 0x0004D2C3 File Offset: 0x0004B4C3
		public DrawingRecordForBiffViewer()
		{
		}

		// Token: 0x06001540 RID: 5440 RVA: 0x0004D2CB File Offset: 0x0004B4CB
		public DrawingRecordForBiffViewer(RecordInputStream in1) : base(in1)
		{
		}

		// Token: 0x06001541 RID: 5441 RVA: 0x0004D2D4 File Offset: 0x0004B4D4
		public DrawingRecordForBiffViewer(DrawingRecord r) : base(DrawingRecordForBiffViewer.ConvertToInputStream(r))
		{
			base.ConvertRawBytesToEscherRecords();
		}

		// Token: 0x06001542 RID: 5442 RVA: 0x0004D2E8 File Offset: 0x0004B4E8
		private static RecordInputStream ConvertToInputStream(DrawingRecord r)
		{
			byte[] buffer = r.Serialize();
			RecordInputStream result;
			using (MemoryStream memoryStream = new MemoryStream(buffer))
			{
				RecordInputStream recordInputStream = new RecordInputStream(memoryStream);
				recordInputStream.NextRecord();
				result = recordInputStream;
			}
			return result;
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06001543 RID: 5443 RVA: 0x0004D330 File Offset: 0x0004B530
		protected override string RecordName
		{
			get
			{
				return "MSODRAWING";
			}
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06001544 RID: 5444 RVA: 0x0004D337 File Offset: 0x0004B537
		public override short Sid
		{
			get
			{
				return 236;
			}
		}

		// Token: 0x04000BD1 RID: 3025
		public const short sid = 236;
	}
}
