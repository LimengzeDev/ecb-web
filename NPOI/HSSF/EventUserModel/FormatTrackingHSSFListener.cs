using System;
using System.Collections.Generic;
using System.Globalization;
using NPOI.HSSF.Record;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.Util;

namespace NPOI.HSSF.EventUserModel
{
	// Token: 0x02000173 RID: 371
	public class FormatTrackingHSSFListener : IHSSFListener
	{
		// Token: 0x06000B37 RID: 2871 RVA: 0x0002ADAE File Offset: 0x00028FAE
		public FormatTrackingHSSFListener(IHSSFListener childListener)
		{
			this.childListener = childListener;
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000B38 RID: 2872 RVA: 0x0002ADDE File Offset: 0x00028FDE
		public int NumberOfCustomFormats
		{
			get
			{
				return this.customFormatRecords.Count;
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000B39 RID: 2873 RVA: 0x0002ADEB File Offset: 0x00028FEB
		public int NumberOfExtendedFormats
		{
			get
			{
				return this.xfRecords.Count;
			}
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x0002ADF8 File Offset: 0x00028FF8
		public void ProcessRecord(Record record)
		{
			this.ProcessRecordInternally(record);
			this.childListener.ProcessRecord(record);
		}

		// Token: 0x06000B3B RID: 2875 RVA: 0x0002AE10 File Offset: 0x00029010
		public void ProcessRecordInternally(Record record)
		{
			if (record is FormatRecord)
			{
				FormatRecord formatRecord = (FormatRecord)record;
				this.customFormatRecords[formatRecord.IndexCode] = formatRecord;
				return;
			}
			if (record is ExtendedFormatRecord)
			{
				ExtendedFormatRecord item = (ExtendedFormatRecord)record;
				this.xfRecords.Add(item);
			}
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x0002AE5C File Offset: 0x0002905C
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
				return value.ToString(CultureInfo.InvariantCulture);
			}
			return this.formatter.FormatRawCellContents(value, formatIndex, formatString);
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x0002AED4 File Offset: 0x000290D4
		public string GetFormatString(int formatIndex)
		{
			string result = null;
			if (formatIndex >= HSSFDataFormat.NumberOfBuiltinBuiltinFormats)
			{
				FormatRecord formatRecord = this.customFormatRecords[formatIndex];
				if (formatRecord == null)
				{
					FormatTrackingHSSFListener.logger.Log(7, "Requested format at index " + formatIndex + ", but it wasn't found");
				}
				else
				{
					result = formatRecord.FormatString;
				}
			}
			else
			{
				result = HSSFDataFormat.GetBuiltinFormat((short)formatIndex);
			}
			return result;
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x0002AF30 File Offset: 0x00029130
		public string GetFormatString(CellValueRecordInterface cell)
		{
			int formatIndex = this.GetFormatIndex(cell);
			if (formatIndex == -1)
			{
				return null;
			}
			return this.GetFormatString(formatIndex);
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x0002AF54 File Offset: 0x00029154
		public int GetFormatIndex(CellValueRecordInterface cell)
		{
			ExtendedFormatRecord extendedFormatRecord = this.xfRecords[(int)cell.XFIndex];
			if (extendedFormatRecord == null)
			{
				FormatTrackingHSSFListener.logger.Log(7, string.Concat(new object[]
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

		// Token: 0x0400078C RID: 1932
		private static POILogger logger = POILogFactory.GetLogger(typeof(FormatTrackingHSSFListener));

		// Token: 0x0400078D RID: 1933
		private IHSSFListener childListener;

		// Token: 0x0400078E RID: 1934
		private Dictionary<int, FormatRecord> customFormatRecords = new Dictionary<int, FormatRecord>();

		// Token: 0x0400078F RID: 1935
		private DataFormatter formatter = new DataFormatter();

		// Token: 0x04000790 RID: 1936
		private List<ExtendedFormatRecord> xfRecords = new List<ExtendedFormatRecord>();
	}
}
