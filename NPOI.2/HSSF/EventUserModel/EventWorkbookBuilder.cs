using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;
using NPOI.HSSF.UserModel;

namespace NPOI.HSSF.EventUserModel
{
	// Token: 0x0200022B RID: 555
	public class EventWorkbookBuilder
	{
		// Token: 0x0600145E RID: 5214 RVA: 0x00036FE6 File Offset: 0x000351E6
		public static HSSFWorkbook CreateStubHSSFWorkbook(InternalWorkbook workbook)
		{
			return new EventWorkbookBuilder.StubHSSFWorkbook(workbook);
		}

		// Token: 0x0600145F RID: 5215 RVA: 0x00036FF0 File Offset: 0x000351F0
		public static InternalWorkbook CreateStubWorkbook(ExternSheetRecord[] externs, BoundSheetRecord[] bounds, SSTRecord sst)
		{
			List<Record> list = new List<Record>();
			if (bounds != null)
			{
				for (int i = 0; i < bounds.Length; i++)
				{
					list.Add(bounds[i]);
				}
			}
			if (sst != null)
			{
				list.Add(sst);
			}
			if (externs != null)
			{
				list.Add(SupBookRecord.CreateInternalReferences((short)externs.Length));
				for (int j = 0; j < externs.Length; j++)
				{
					list.Add(externs[j]);
				}
			}
			list.Add(EOFRecord.instance);
			return InternalWorkbook.CreateWorkbook(list);
		}

		// Token: 0x06001460 RID: 5216 RVA: 0x00037061 File Offset: 0x00035261
		public static InternalWorkbook CreateStubWorkbook(ExternSheetRecord[] externs, BoundSheetRecord[] bounds)
		{
			return EventWorkbookBuilder.CreateStubWorkbook(externs, bounds, null);
		}

		// Token: 0x0200022C RID: 556
		public class SheetRecordCollectingListener : HSSFListener
		{
			// Token: 0x06001462 RID: 5218 RVA: 0x00037073 File Offset: 0x00035273
			public SheetRecordCollectingListener(HSSFListener childListener)
			{
				this.childListener = childListener;
			}

			// Token: 0x06001463 RID: 5219 RVA: 0x00037098 File Offset: 0x00035298
			public BoundSheetRecord[] GetBoundSheetRecords()
			{
				return (BoundSheetRecord[])this.boundSheetRecords.ToArray(typeof(BoundSheetRecord));
			}

			// Token: 0x06001464 RID: 5220 RVA: 0x000370B4 File Offset: 0x000352B4
			public ExternSheetRecord[] GetExternSheetRecords()
			{
				return (ExternSheetRecord[])this.externSheetRecords.ToArray(typeof(ExternSheetRecord));
			}

			// Token: 0x06001465 RID: 5221 RVA: 0x000370D0 File Offset: 0x000352D0
			public SSTRecord GetSSTRecord()
			{
				return this.sstRecord;
			}

			// Token: 0x06001466 RID: 5222 RVA: 0x000370D8 File Offset: 0x000352D8
			public HSSFWorkbook GetStubHSSFWorkbook()
			{
				return EventWorkbookBuilder.CreateStubHSSFWorkbook(this.GetStubWorkbook());
			}

			// Token: 0x06001467 RID: 5223 RVA: 0x000370E5 File Offset: 0x000352E5
			public InternalWorkbook GetStubWorkbook()
			{
				return EventWorkbookBuilder.CreateStubWorkbook(this.GetExternSheetRecords(), this.GetBoundSheetRecords(), this.GetSSTRecord());
			}

			// Token: 0x06001468 RID: 5224 RVA: 0x000370FE File Offset: 0x000352FE
			public void ProcessRecord(Record record)
			{
				this.ProcessRecordInternally(record);
				this.childListener.ProcessRecord(record);
			}

			// Token: 0x06001469 RID: 5225 RVA: 0x00037114 File Offset: 0x00035314
			public void ProcessRecordInternally(Record record)
			{
				if (record is BoundSheetRecord)
				{
					this.boundSheetRecords.Add(record);
					return;
				}
				if (record is ExternSheetRecord)
				{
					this.externSheetRecords.Add(record);
					return;
				}
				if (record is SSTRecord)
				{
					this.sstRecord = (SSTRecord)record;
				}
			}

			// Token: 0x04000914 RID: 2324
			private HSSFListener childListener;

			// Token: 0x04000915 RID: 2325
			private ArrayList boundSheetRecords = new ArrayList();

			// Token: 0x04000916 RID: 2326
			private ArrayList externSheetRecords = new ArrayList();

			// Token: 0x04000917 RID: 2327
			private SSTRecord sstRecord;
		}

		// Token: 0x0200022D RID: 557
		private class StubHSSFWorkbook : HSSFWorkbook
		{
			// Token: 0x0600146A RID: 5226 RVA: 0x00037161 File Offset: 0x00035361
			public StubHSSFWorkbook(InternalWorkbook wb) : base(wb)
			{
			}
		}
	}
}
