using System;
using System.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000272 RID: 626
	public class DrawingRecordForBiffViewer : AbstractEscherHolderRecord
	{
		// Token: 0x06001690 RID: 5776 RVA: 0x0003D2F9 File Offset: 0x0003B4F9
		public DrawingRecordForBiffViewer()
		{
		}

		// Token: 0x06001691 RID: 5777 RVA: 0x0003D301 File Offset: 0x0003B501
		public DrawingRecordForBiffViewer(RecordInputStream in1) : base(in1)
		{
		}

		// Token: 0x06001692 RID: 5778 RVA: 0x0003D30A File Offset: 0x0003B50A
		public DrawingRecordForBiffViewer(DrawingRecord r) : base(DrawingRecordForBiffViewer.ConvertToInputStream(r))
		{
			base.ConvertRawBytesToEscherRecords();
		}

		// Token: 0x06001693 RID: 5779 RVA: 0x0003D320 File Offset: 0x0003B520
		private static RecordInputStream ConvertToInputStream(DrawingRecord r)
		{
			byte[] buffer = r.Serialize();
			RecordInputStream recordInputStream = new RecordInputStream(new MemoryStream(buffer));
			recordInputStream.NextRecord();
			return recordInputStream;
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06001694 RID: 5780 RVA: 0x0003D347 File Offset: 0x0003B547
		protected override string RecordName
		{
			get
			{
				return "MSODRAWING";
			}
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06001695 RID: 5781 RVA: 0x0003D34E File Offset: 0x0003B54E
		public override short Sid
		{
			get
			{
				return DrawingRecordForBiffViewer.sid;
			}
		}

		// Token: 0x040009FA RID: 2554
		public static short sid = 236;
	}
}
