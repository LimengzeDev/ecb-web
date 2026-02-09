using System;
using System.Collections;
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
	// Token: 0x020002D8 RID: 728
	public class EventBasedExcelExtractor : POIOLE2TextExtractor
	{
		// Token: 0x06001A98 RID: 6808 RVA: 0x0004AA17 File Offset: 0x00048C17
		public EventBasedExcelExtractor(POIFSFileSystem fs) : base(null)
		{
			this.fs = fs;
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06001A99 RID: 6809 RVA: 0x0004AA2E File Offset: 0x00048C2E
		public override DocumentSummaryInformation DocSummaryInformation
		{
			get
			{
				throw new NotImplementedException("Metadata extraction not supported in streaming mode, please use ExcelExtractor");
			}
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06001A9A RID: 6810 RVA: 0x0004AA3A File Offset: 0x00048C3A
		public override SummaryInformation SummaryInformation
		{
			get
			{
				throw new NotImplementedException("Metadata extraction not supported in streaming mode, please use ExcelExtractor");
			}
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x06001A9B RID: 6811 RVA: 0x0004AA46 File Offset: 0x00048C46
		// (set) Token: 0x06001A9C RID: 6812 RVA: 0x0004AA4E File Offset: 0x00048C4E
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

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06001A9D RID: 6813 RVA: 0x0004AA57 File Offset: 0x00048C57
		// (set) Token: 0x06001A9E RID: 6814 RVA: 0x0004AA5F File Offset: 0x00048C5F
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

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06001A9F RID: 6815 RVA: 0x0004AA68 File Offset: 0x00048C68
		public override string Text
		{
			get
			{
				string text = null;
				try
				{
					EventBasedExcelExtractor.TextListener textListener = this.TriggerExtraction();
					text = textListener.text.ToString();
					if (!text.EndsWith("\n"))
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

		// Token: 0x06001AA0 RID: 6816 RVA: 0x0004AABC File Offset: 0x00048CBC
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

		// Token: 0x04000C95 RID: 3221
		private POIFSFileSystem fs;

		// Token: 0x04000C96 RID: 3222
		private bool includeSheetNames = true;

		// Token: 0x04000C97 RID: 3223
		private bool formulasNotResults;

		// Token: 0x020002D9 RID: 729
		private class TextListener : HSSFListener
		{
			// Token: 0x06001AA1 RID: 6817 RVA: 0x0004AB0A File Offset: 0x00048D0A
			public TextListener(bool includeSheetNames, bool formulasNotResults)
			{
				this.includeSheetNames = includeSheetNames;
				this.formulasNotResults = formulasNotResults;
			}

			// Token: 0x06001AA2 RID: 6818 RVA: 0x0004AB44 File Offset: 0x00048D44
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
								if (bofrecord.Type == 16)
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

			// Token: 0x06001AA3 RID: 6819 RVA: 0x0004ADD8 File Offset: 0x00048FD8
			private string FormatNumberDateCell(CellValueRecordInterface cell, double value)
			{
				int formatIndex = this.ft.GetFormatIndex(cell);
				string text = this.ft.GetFormatString(cell);
				if (text == null)
				{
					return value.ToString();
				}
				if (DateUtil.IsADateFormat(formatIndex, text) && DateUtil.IsValidExcelDate(value))
				{
					text = text.Replace('m', 'M');
					text = text.Replace("\\\\-", "-");
					DateTime javaDate = DateUtil.GetJavaDate(value, false);
					SimpleDateFormat simpleDateFormat = new SimpleDateFormat(text);
					return simpleDateFormat.Format(javaDate);
				}
				if (text == "General")
				{
					return value.ToString();
				}
				DecimalFormat decimalFormat = new DecimalFormat(text);
				return decimalFormat.Format(value);
			}

			// Token: 0x04000C98 RID: 3224
			public FormatTrackingHSSFListener ft;

			// Token: 0x04000C99 RID: 3225
			private SSTRecord sstRecord;

			// Token: 0x04000C9A RID: 3226
			private IList sheetNames = new ArrayList();

			// Token: 0x04000C9B RID: 3227
			public StringBuilder text = new StringBuilder();

			// Token: 0x04000C9C RID: 3228
			private int sheetNum = -1;

			// Token: 0x04000C9D RID: 3229
			private int rowNum;

			// Token: 0x04000C9E RID: 3230
			private bool outputNextStringValue;

			// Token: 0x04000C9F RID: 3231
			private int nextRow = -1;

			// Token: 0x04000CA0 RID: 3232
			private bool includeSheetNames;

			// Token: 0x04000CA1 RID: 3233
			private bool formulasNotResults;
		}
	}
}
