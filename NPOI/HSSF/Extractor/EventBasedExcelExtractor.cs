using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using NPOI.HPSF;
using NPOI.HSSF.EventUserModel;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;
using NPOI.POIFS.FileSystem;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace NPOI.HSSF.Extractor
{
	// Token: 0x0200017A RID: 378
	public class EventBasedExcelExtractor : POIOLE2TextExtractor
	{
		// Token: 0x06000B5A RID: 2906 RVA: 0x0002B749 File Offset: 0x00029949
		public EventBasedExcelExtractor(POIFSFileSystem fs) : base(null)
		{
			this.fs = fs;
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000B5B RID: 2907 RVA: 0x0002B760 File Offset: 0x00029960
		public override DocumentSummaryInformation DocSummaryInformation
		{
			get
			{
				throw new NotImplementedException("Metadata extraction not supported in streaming mode, please use ExcelExtractor");
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000B5C RID: 2908 RVA: 0x0002B76C File Offset: 0x0002996C
		public override SummaryInformation SummaryInformation
		{
			get
			{
				throw new NotImplementedException("Metadata extraction not supported in streaming mode, please use ExcelExtractor");
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000B5D RID: 2909 RVA: 0x0002B778 File Offset: 0x00029978
		// (set) Token: 0x06000B5E RID: 2910 RVA: 0x0002B780 File Offset: 0x00029980
		public bool IncludeSheetNames
		{
			get
			{
				return this.includeSheetNames;
			}
			set
			{
				this.includeSheetNames = value;
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000B5F RID: 2911 RVA: 0x0002B789 File Offset: 0x00029989
		// (set) Token: 0x06000B60 RID: 2912 RVA: 0x0002B791 File Offset: 0x00029991
		public bool FormulasNotResults
		{
			get
			{
				return this.formulasNotResults;
			}
			set
			{
				this.formulasNotResults = value;
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000B61 RID: 2913 RVA: 0x0002B79C File Offset: 0x0002999C
		public override string Text
		{
			get
			{
				string text = null;
				try
				{
					EventBasedExcelExtractor.TextListener textListener = this.TriggerExtraction();
					text = textListener.text.ToString();
					if (!text.EndsWith("\n", StringComparison.Ordinal))
					{
						text += "\n";
					}
				}
				catch (IOException)
				{
					throw;
				}
				return text;
			}
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x0002B7F0 File Offset: 0x000299F0
		private EventBasedExcelExtractor.TextListener TriggerExtraction()
		{
			EventBasedExcelExtractor.TextListener textListener = new EventBasedExcelExtractor.TextListener(this.includeSheetNames, this.formulasNotResults);
			FormatTrackingHSSFListener formatTrackingHSSFListener = new FormatTrackingHSSFListener(textListener);
			textListener.ft = formatTrackingHSSFListener;
			HSSFEventFactory hssfeventFactory = new HSSFEventFactory();
			HSSFRequest hssfrequest = new HSSFRequest();
			hssfrequest.AddListenerForAllRecords(formatTrackingHSSFListener);
			hssfeventFactory.ProcessWorkbookEvents(hssfrequest, this.fs);
			return textListener;
		}

		// Token: 0x0400079D RID: 1949
		private POIFSFileSystem fs;

		// Token: 0x0400079E RID: 1950
		private bool includeSheetNames = true;

		// Token: 0x0400079F RID: 1951
		private bool formulasNotResults;

		// Token: 0x0200017B RID: 379
		private class TextListener : IHSSFListener
		{
			// Token: 0x06000B63 RID: 2915 RVA: 0x0002B83E File Offset: 0x00029A3E
			public TextListener(bool includeSheetNames, bool formulasNotResults)
			{
				this.includeSheetNames = includeSheetNames;
				this.formulasNotResults = formulasNotResults;
			}

			// Token: 0x06000B64 RID: 2916 RVA: 0x0002B878 File Offset: 0x00029A78
			public void ProcessRecord(Record record)
			{
				string text = null;
				int num = -1;
				short sid = record.Sid;
				if (sid <= 133)
				{
					if (sid != 6)
					{
						if (sid != 28)
						{
							if (sid == 133)
							{
								BoundSheetRecord boundSheetRecord = (BoundSheetRecord)record;
								this.sheetNames.Add(boundSheetRecord.Sheetname);
							}
						}
						else
						{
							NoteRecord noteRecord = (NoteRecord)record;
							num = noteRecord.Row;
						}
					}
					else
					{
						FormulaRecord formulaRecord = (FormulaRecord)record;
						num = formulaRecord.Row;
						if (this.formulasNotResults)
						{
							text = HSSFFormulaParser.ToFormulaString(null, formulaRecord.ParsedExpression);
						}
						else if (formulaRecord.HasCachedResultString)
						{
							this.outputNextStringValue = true;
							this.nextRow = formulaRecord.Row;
						}
						else
						{
							text = this.FormatNumberDateCell(formulaRecord, formulaRecord.Value);
						}
					}
				}
				else
				{
					switch (sid)
					{
					case 252:
						this.sstRecord = (SSTRecord)record;
						break;
					case 253:
					{
						LabelSSTRecord labelSSTRecord = (LabelSSTRecord)record;
						num = labelSSTRecord.Row;
						if (this.sstRecord == null)
						{
							throw new Exception("No SST record found");
						}
						text = this.sstRecord.GetString(labelSSTRecord.SSTIndex).ToString();
						break;
					}
					default:
						switch (sid)
						{
						case 515:
						{
							NumberRecord numberRecord = (NumberRecord)record;
							num = numberRecord.Row;
							text = this.FormatNumberDateCell(numberRecord, numberRecord.Value);
							break;
						}
						case 516:
						{
							LabelRecord labelRecord = (LabelRecord)record;
							num = labelRecord.Row;
							text = labelRecord.Value;
							break;
						}
						case 517:
						case 518:
							break;
						case 519:
							if (this.outputNextStringValue)
							{
								StringRecord stringRecord = (StringRecord)record;
								text = stringRecord.String;
								num = this.nextRow;
								this.outputNextStringValue = false;
							}
							break;
						default:
							if (sid == 2057)
							{
								BOFRecord bofrecord = (BOFRecord)record;
								if (bofrecord.Type == BOFRecordType.Worksheet)
								{
									this.sheetNum++;
									this.rowNum = -1;
									if (this.includeSheetNames)
									{
										if (this.text.Length > 0)
										{
											this.text.Append("\n");
										}
										this.text.Append(this.sheetNames[this.sheetNum]);
									}
								}
							}
							break;
						}
						break;
					}
				}
				if (text != null)
				{
					if (num != this.rowNum)
					{
						this.rowNum = num;
						if (this.text.Length > 0)
						{
							this.text.Append("\n");
						}
					}
					else
					{
						this.text.Append("\t");
					}
					this.text.Append(text);
				}
			}

			// Token: 0x06000B65 RID: 2917 RVA: 0x0002BB0C File Offset: 0x00029D0C
			private string FormatNumberDateCell(CellValueRecordInterface cell, double value)
			{
				int formatIndex = this.ft.GetFormatIndex(cell);
				string text = this.ft.GetFormatString(cell);
				if (text == null)
				{
					return value.ToString(CultureInfo.InvariantCulture);
				}
				if (DateUtil.IsADateFormat(formatIndex, text) && DateUtil.IsValidExcelDate(value))
				{
					text = text.Replace('m', 'M');
					text = text.Replace("\\\\-", "-");
					DateTime javaDate = DateUtil.GetJavaDate(value, false);
					SimpleDateFormat simpleDateFormat = new SimpleDateFormat(text);
					return simpleDateFormat.Format(javaDate, CultureInfo.CurrentCulture);
				}
				if (text == "General")
				{
					return value.ToString(CultureInfo.InvariantCulture);
				}
				DecimalFormat decimalFormat = new DecimalFormat(text);
				return decimalFormat.Format(value, CultureInfo.CurrentCulture);
			}

			// Token: 0x040007A0 RID: 1952
			public FormatTrackingHSSFListener ft;

			// Token: 0x040007A1 RID: 1953
			private SSTRecord sstRecord;

			// Token: 0x040007A2 RID: 1954
			private IList sheetNames = new ArrayList();

			// Token: 0x040007A3 RID: 1955
			public StringBuilder text = new StringBuilder();

			// Token: 0x040007A4 RID: 1956
			private int sheetNum = -1;

			// Token: 0x040007A5 RID: 1957
			private int rowNum;

			// Token: 0x040007A6 RID: 1958
			private bool outputNextStringValue;

			// Token: 0x040007A7 RID: 1959
			private int nextRow = -1;

			// Token: 0x040007A8 RID: 1960
			private bool includeSheetNames;

			// Token: 0x040007A9 RID: 1961
			private bool formulasNotResults;
		}
	}
}
