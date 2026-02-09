using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;
using NPOI.HSSF.UserModel;

namespace NPOI.HSSF.EventUserModel
{
	// Token: 0x0200016D RID: 365
	public class EventWorkbookBuilder
	{
		// Token: 0x06000A77 RID: 2679 RVA: 0x00028E45 File Offset: 0x00027045
		public static HSSFWorkbook CreateStubHSSFWorkbook(InternalWorkbook workbook)
		{
			return new EventWorkbookBuilder.StubHSSFWorkbook(workbook);
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x00028E50 File Offset: 0x00027050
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

		// Token: 0x06000A79 RID: 2681 RVA: 0x00028EC1 File Offset: 0x000270C1
		public static InternalWorkbook CreateStubWorkbook(ExternSheetRecord[] externs, BoundSheetRecord[] bounds)
		{
			return EventWorkbookBuilder.CreateStubWorkbook(externs, bounds, null);
		}

		// Token: 0x0200016E RID: 366
		public class SheetRecordCollectingListener : IHSSFListener
		{
			// Token: 0x06000A7B RID: 2683 RVA: 0x00028ED3 File Offset: 0x000270D3
			public SheetRecordCollectingListener(IHSSFListener childListener)
			{
				this.childListener = childListener;
			}

			// Token: 0x06000A7C RID: 2684 RVA: 0x00028EF8 File Offset: 0x000270F8
			public BoundSheetRecord[] GetBoundSheetRecords()
			{
				return (BoundSheetRecord[])this.boundSheetRecords.ToArray(typeof(BoundSheetRecord));
			}

			// Token: 0x06000A7D RID: 2685 RVA: 0x00028F14 File Offset: 0x00027114
			public ExternSheetRecord[] GetExternSheetRecords()
			{
				return (ExternSheetRecord[])this.externSheetRecords.ToArray(typeof(ExternSheetRecord));
			}

			// Token: 0x06000A7E RID: 2686 RVA: 0x00028F30 File Offset: 0x00027130
			public SSTRecord GetSSTRecord()
			{
				return this.sstRecord;
			}

			// Token: 0x06000A7F RID: 2687 RVA: 0x00028F38 File Offset: 0x00027138
			public HSSFWorkbook GetStubHSSFWorkbook()
			{
				return EventWorkbookBuilder.CreateStubHSSFWorkbook(this.GetStubWorkbook());
			}

			// Token: 0x06000A80 RID: 2688 RVA: 0x00028F45 File Offset: 0x00027145
			public InternalWorkbook GetStubWorkbook()
			{
				return EventWorkbookBuilder.CreateStubWorkbook(this.GetExternSheetRecords(), this.GetBoundSheetRecords(), this.GetSSTRecord());
			}

			// Token: 0x06000A81 RID: 2689 RVA: 0x00028F5E File Offset: 0x0002715E
			public void ProcessRecord(Record record)
			{
				this.ProcessRecordInternally(record);
				this.childListener.ProcessRecord(record);
			}

			// Token: 0x06000A82 RID: 2690 RVA: 0x00028F74 File Offset: 0x00027174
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

			// Token: 0x04000779 RID: 1913
			private IHSSFListener childListener;

			// Token: 0x0400077A RID: 1914
			private ArrayList boundSheetRecords = new ArrayList();

			// Token: 0x0400077B RID: 1915
			private ArrayList externSheetRecords = new ArrayList();

			// Token: 0x0400077C RID: 1916
			private SSTRecord sstRecord;
		}

		// Token: 0x02000172 RID: 370
		private class StubHSSFWorkbook : HSSFWorkbook
		{
			// Token: 0x06000B36 RID: 2870 RVA: 0x0002ADA5 File Offset: 0x00028FA5
			public StubHSSFWorkbook(InternalWorkbook wb) : base(wb)
			{
			}
		}
	}
}
