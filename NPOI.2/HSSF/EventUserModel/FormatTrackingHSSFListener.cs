using System;
using System.Collections;
using NPOI.HSSF.Record;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.EventUserModel
{
	// Token: 0x0200036F RID: 879
	public class FormatTrackingHSSFListener : HSSFListener
	{
		// Token: 0x0600207B RID: 8315 RVA: 0x0005E43E File Offset: 0x0005C63E
		public FormatTrackingHSSFListener(HSSFListener childListener)
		{
			this.childListener = childListener;
		}

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x0600207C RID: 8316 RVA: 0x0005E46E File Offset: 0x0005C66E
		public int NumberOfCustomFormats
		{
			get
			{
				return this.customFormatRecords.Count;
			}
		}

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x0600207D RID: 8317 RVA: 0x0005E47B File Offset: 0x0005C67B
		public int NumberOfExtendedFormats
		{
			get
			{
				return this.xfRecords.Count;
			}
		}

		// Token: 0x0600207E RID: 8318 RVA: 0x0005E488 File Offset: 0x0005C688
		public void ProcessRecord(Record record)
		{
			this.ProcessRecordInternally(record);
			this.childListener.ProcessRecord(record);
		}

		// Token: 0x0600207F RID: 8319 RVA: 0x0005E4A0 File Offset: 0x0005C6A0
		public void ProcessRecordInternally(Record record)
		{
			if (record is FormatRecord)
			{
				FormatRecord formatRecord = (FormatRecord)record;
				this.customFormatRecords[formatRecord.GetIndexCode()] = formatRecord;
				return;
			}
			if (record is ExtendedFormatRecord)
			{
				ExtendedFormatRecord value = (ExtendedFormatRecord)record;
				this.xfRecords.Add(value);
			}
		}

		// Token: 0x06002080 RID: 8320 RVA: 0x0005E4F0 File Offset: 0x0005C6F0
		public string FormatNumberDateCell(CellValueRecordInterface cell)
		{
			double value;
			if (cell is NumberRecord)
			{
				value = ((NumberRecord)cell).Value;
			}
			else
			{
				if (!(cell is FormulaRecord))
				{
					throw new ArgumentException("Unsupported CellValue Record passed in " + cell);
				}
				value = ((FormulaRecord)cell).Value;
			}
			int formatIndex = this.GetFormatIndex(cell);
			string formatString = this.GetFormatString(cell);
			if (formatString == null)
			{
				return value.ToString();
			}
			return this.formatter.FormatRawCellContents(value, formatIndex, formatString);
		}

		// Token: 0x06002081 RID: 8321 RVA: 0x0005E564 File Offset: 0x0005C764
		public string GetFormatString(int formatIndex)
		{
			string result = null;
			if (formatIndex >= HSSFDataFormat.NumberOfBuiltinBuiltinFormats)
			{
				FormatRecord formatRecord = (FormatRecord)this.customFormatRecords[formatIndex];
				if (formatRecord == null)
				{
					Console.Error.WriteLine("Requested format at index " + formatIndex + ", but it wasn't found");
				}
				else
				{
					result = formatRecord.GetFormatString();
				}
			}
			else
			{
				result = HSSFDataFormat.GetBuiltinFormat((short)formatIndex);
			}
			return result;
		}

		// Token: 0x06002082 RID: 8322 RVA: 0x0005E5C8 File Offset: 0x0005C7C8
		public string GetFormatString(CellValueRecordInterface cell)
		{
			int formatIndex = this.GetFormatIndex(cell);
			if (formatIndex == -1)
			{
				return null;
			}
			return this.GetFormatString(formatIndex);
		}

		// Token: 0x06002083 RID: 8323 RVA: 0x0005E5EC File Offset: 0x0005C7EC
		public int GetFormatIndex(CellValueRecordInterface cell)
		{
			ExtendedFormatRecord extendedFormatRecord = (ExtendedFormatRecord)this.xfRecords[(int)cell.XFIndex];
			if (extendedFormatRecord == null)
			{
				Console.Error.WriteLine(string.Concat(new object[]
				{
					"Cell ",
					cell.Row,
					",",
					cell.Column,
					" uses XF with index ",
					cell.XFIndex,
					", but we don't have that"
				}));
				return -1;
			}
			return (int)extendedFormatRecord.FormatIndex;
		}

		// Token: 0x04000F9D RID: 3997
		private HSSFListener childListener;

		// Token: 0x04000F9E RID: 3998
		private Hashtable customFormatRecords = new Hashtable();

		// Token: 0x04000F9F RID: 3999
		private DataFormatter formatter = new DataFormatter();

		// Token: 0x04000FA0 RID: 4000
		private IList xfRecords = new ArrayList();
	}
}
