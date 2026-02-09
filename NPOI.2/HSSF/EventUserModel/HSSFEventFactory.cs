using System;
using System.IO;
using NPOI.HSSF.Record;
using NPOI.POIFS.FileSystem;

namespace NPOI.HSSF.EventUserModel
{
	// Token: 0x02000047 RID: 71
	public class HSSFEventFactory
	{
		// Token: 0x0600024E RID: 590 RVA: 0x00006AD8 File Offset: 0x00004CD8
		public void ProcessWorkbookEvents(HSSFRequest req, POIFSFileSystem fs)
		{
			Stream @in = fs.CreatePOIFSDocumentReader("Workbook");
			this.ProcessEvents(req, @in);
		}

		// Token: 0x0600024F RID: 591 RVA: 0x00006AFC File Offset: 0x00004CFC
		public short AbortableProcessWorkbookEvents(HSSFRequest req, POIFSFileSystem fs)
		{
			Stream @in = fs.CreatePOIFSDocumentReader("Workbook");
			return this.AbortableProcessEvents(req, @in);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00006B20 File Offset: 0x00004D20
		public void ProcessEvents(HSSFRequest req, Stream in1)
		{
			try
			{
				this.GenericProcessEvents(req, new RecordInputStream(in1));
			}
			catch (HSSFUserException)
			{
			}
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00006B50 File Offset: 0x00004D50
		public short AbortableProcessEvents(HSSFRequest req, Stream in1)
		{
			return this.GenericProcessEvents(req, new RecordInputStream(in1));
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00006B60 File Offset: 0x00004D60
		protected short GenericProcessEvents(HSSFRequest req, RecordInputStream in1)
		{
			bool flag = true;
			short num = 0;
			HSSFRecordStream hssfrecordStream = new HSSFRecordStream(in1);
			while (flag)
			{
				Record record = hssfrecordStream.NextRecord();
				if (record != null)
				{
					num = req.ProcessRecord(record);
					if (num != 0)
					{
						break;
					}
				}
				else
				{
					flag = false;
				}
			}
			return num;
		}
	}
}
