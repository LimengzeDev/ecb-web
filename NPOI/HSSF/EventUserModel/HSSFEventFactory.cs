using System;
using System.IO;
using NPOI.HSSF.Record;
using NPOI.POIFS.FileSystem;

namespace NPOI.HSSF.EventUserModel
{
	// Token: 0x02000174 RID: 372
	public class HSSFEventFactory
	{
		// Token: 0x06000B42 RID: 2882 RVA: 0x0002B000 File Offset: 0x00029200
		public void ProcessWorkbookEvents(HSSFRequest req, POIFSFileSystem fs)
		{
			Stream @in = fs.CreateDocumentInputStream("Workbook");
			this.ProcessEvents(req, @in);
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x0002B024 File Offset: 0x00029224
		public short AbortableProcessWorkbookEvents(HSSFRequest req, POIFSFileSystem fs)
		{
			Stream @in = fs.CreateDocumentInputStream("Workbook");
			return this.AbortableProcessEvents(req, @in);
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x0002B048 File Offset: 0x00029248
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

		// Token: 0x06000B45 RID: 2885 RVA: 0x0002B078 File Offset: 0x00029278
		public short AbortableProcessEvents(HSSFRequest req, Stream in1)
		{
			return this.GenericProcessEvents(req, new RecordInputStream(in1));
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x0002B088 File Offset: 0x00029288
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
