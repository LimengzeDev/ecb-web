using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.HSSF.Model;
using NPOI.SS.UserModel;
using NPOI.Util;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x020001A4 RID: 420
	public class PageSettingsBlock : RecordAggregate
	{
		// Token: 0x06000DD3 RID: 3539 RVA: 0x0003630C File Offset: 0x0003450C
		public PageSettingsBlock(RecordStream rs)
		{
			this._plsRecords = new List<PLSAggregate>();
			while (this.ReadARecord(rs))
			{
			}
		}

		// Token: 0x06000DD4 RID: 3540 RVA: 0x00036334 File Offset: 0x00034534
		public PageSettingsBlock()
		{
			this._plsRecords = new List<PLSAggregate>();
			this._rowBreaksRecord = new HorizontalPageBreakRecord();
			this._columnBreaksRecord = new VerticalPageBreakRecord();
			this.header = new HeaderRecord(string.Empty);
			this.footer = new FooterRecord(string.Empty);
			this._hCenter = PageSettingsBlock.CreateHCenter();
			this._vCenter = PageSettingsBlock.CreateVCenter();
			this.printSetup = PageSettingsBlock.CreatePrintSetup();
		}

		// Token: 0x06000DD5 RID: 3541 RVA: 0x000363B4 File Offset: 0x000345B4
		public static bool IsComponentRecord(int sid)
		{
			if (sid <= 51)
			{
				if (sid <= 27)
				{
					switch (sid)
					{
					case 20:
					case 21:
						break;
					default:
						switch (sid)
						{
						case 26:
						case 27:
							break;
						default:
							return false;
						}
						break;
					}
				}
				else
				{
					switch (sid)
					{
					case 38:
					case 39:
					case 40:
					case 41:
						break;
					default:
						if (sid != 51)
						{
							return false;
						}
						break;
					}
				}
			}
			else if (sid <= 132)
			{
				if (sid != 77)
				{
					switch (sid)
					{
					case 131:
					case 132:
						break;
					default:
						return false;
					}
				}
			}
			else if (sid != 161 && sid != 233 && sid != 2204)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x00036450 File Offset: 0x00034650
		private bool ReadARecord(RecordStream rs)
		{
			int num = rs.PeekNextSid();
			if (num <= 51)
			{
				if (num <= 27)
				{
					switch (num)
					{
					case 20:
						this.CheckNotPresent(this.header);
						this.header = (HeaderRecord)rs.GetNext();
						return true;
					case 21:
						this.CheckNotPresent(this.footer);
						this.footer = (FooterRecord)rs.GetNext();
						return true;
					default:
						switch (num)
						{
						case 26:
							this.CheckNotPresent(this._columnBreaksRecord);
							this._columnBreaksRecord = (PageBreakRecord)rs.GetNext();
							return true;
						case 27:
							this.CheckNotPresent(this._rowBreaksRecord);
							this._rowBreaksRecord = (PageBreakRecord)rs.GetNext();
							return true;
						}
						break;
					}
				}
				else
				{
					switch (num)
					{
					case 38:
						this.CheckNotPresent(this._leftMargin);
						this._leftMargin = (LeftMarginRecord)rs.GetNext();
						return true;
					case 39:
						this.CheckNotPresent(this._rightMargin);
						this._rightMargin = (RightMarginRecord)rs.GetNext();
						return true;
					case 40:
						this.CheckNotPresent(this._topMargin);
						this._topMargin = (TopMarginRecord)rs.GetNext();
						return true;
					case 41:
						this.CheckNotPresent(this._bottomMargin);
						this._bottomMargin = (BottomMarginRecord)rs.GetNext();
						return true;
					default:
						if (num == 51)
						{
							this.CheckNotPresent(this._printSize);
							this._printSize = rs.GetNext();
							return true;
						}
						break;
					}
				}
			}
			else if (num <= 132)
			{
				if (num == 77)
				{
					this._plsRecords.Add(new PLSAggregate(rs));
					return true;
				}
				switch (num)
				{
				case 131:
					this.CheckNotPresent(this._hCenter);
					this._hCenter = (HCenterRecord)rs.GetNext();
					return true;
				case 132:
					this.CheckNotPresent(this._vCenter);
					this._vCenter = (VCenterRecord)rs.GetNext();
					return true;
				}
			}
			else
			{
				if (num == 161)
				{
					this.CheckNotPresent(this.printSetup);
					this.printSetup = (PrintSetupRecord)rs.GetNext();
					return true;
				}
				if (num == 233)
				{
					this.CheckNotPresent(this._bitmap);
					this._bitmap = rs.GetNext();
					return true;
				}
				if (num == 2204)
				{
					HeaderFooterRecord headerFooterRecord = (HeaderFooterRecord)rs.GetNext();
					if (headerFooterRecord.IsCurrentSheet)
					{
						this._headerFooter = headerFooterRecord;
						return true;
					}
					this._sviewHeaderFooters.Add(headerFooterRecord);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000DD7 RID: 3543 RVA: 0x000366F5 File Offset: 0x000348F5
		private void CheckNotPresent(Record rec)
		{
			if (rec != null)
			{
				throw new RecordFormatException("Duplicate PageSettingsBlock record (sid=0x" + StringUtil.ToHexString(rec.Sid) + ")");
			}
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x0003671A File Offset: 0x0003491A
		private PageBreakRecord RowBreaksRecord
		{
			get
			{
				if (this._rowBreaksRecord == null)
				{
					this._rowBreaksRecord = new HorizontalPageBreakRecord();
				}
				return this._rowBreaksRecord;
			}
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x00036735 File Offset: 0x00034935
		private PageBreakRecord ColumnBreaksRecord
		{
			get
			{
				if (this._columnBreaksRecord == null)
				{
					this._columnBreaksRecord = new VerticalPageBreakRecord();
				}
				return this._columnBreaksRecord;
			}
		}

		// Token: 0x06000DDA RID: 3546 RVA: 0x00036750 File Offset: 0x00034950
		public IEnumerator GetEnumerator()
		{
			return this._plsRecords.GetEnumerator();
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x00036762 File Offset: 0x00034962
		public void SetColumnBreak(int column, int fromRow, int toRow)
		{
			this.ColumnBreaksRecord.AddBreak(column, fromRow, toRow);
		}

		// Token: 0x06000DDC RID: 3548 RVA: 0x00036772 File Offset: 0x00034972
		public void RemoveColumnBreak(int column)
		{
			this.ColumnBreaksRecord.RemoveBreak(column);
		}

		// Token: 0x06000DDD RID: 3549 RVA: 0x00036780 File Offset: 0x00034980
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			PageSettingsBlock.VisitIfPresent(this._rowBreaksRecord, rv);
			PageSettingsBlock.VisitIfPresent(this._columnBreaksRecord, rv);
			if (this.header == null)
			{
				rv.VisitRecord(new HeaderRecord(""));
			}
			else
			{
				rv.VisitRecord(this.header);
			}
			if (this.footer == null)
			{
				rv.VisitRecord(new FooterRecord(""));
			}
			else
			{
				rv.VisitRecord(this.footer);
			}
			PageSettingsBlock.VisitIfPresent(this._hCenter, rv);
			PageSettingsBlock.VisitIfPresent(this._vCenter, rv);
			PageSettingsBlock.VisitIfPresent(this._leftMargin, rv);
			PageSettingsBlock.VisitIfPresent(this._rightMargin, rv);
			PageSettingsBlock.VisitIfPresent(this._topMargin, rv);
			PageSettingsBlock.VisitIfPresent(this._bottomMargin, rv);
			foreach (RecordAggregate recordAggregate in this._plsRecords)
			{
				recordAggregate.VisitContainedRecords(rv);
			}
			PageSettingsBlock.VisitIfPresent(this.printSetup, rv);
			PageSettingsBlock.VisitIfPresent(this._printSize, rv);
			PageSettingsBlock.VisitIfPresent(this._headerFooter, rv);
			PageSettingsBlock.VisitIfPresent(this._bitmap, rv);
		}

		// Token: 0x06000DDE RID: 3550 RVA: 0x000368B0 File Offset: 0x00034AB0
		private static void VisitIfPresent(Record r, RecordVisitor rv)
		{
			if (r != null)
			{
				rv.VisitRecord(r);
			}
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x000368BC File Offset: 0x00034ABC
		private static void VisitIfPresent(PageBreakRecord r, RecordVisitor rv)
		{
			if (r != null)
			{
				if (r.IsEmpty)
				{
					return;
				}
				rv.VisitRecord(r);
			}
		}

		// Token: 0x06000DE0 RID: 3552 RVA: 0x000368D4 File Offset: 0x00034AD4
		private static HCenterRecord CreateHCenter()
		{
			return new HCenterRecord
			{
				HCenter = false
			};
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x000368F0 File Offset: 0x00034AF0
		private static VCenterRecord CreateVCenter()
		{
			return new VCenterRecord
			{
				VCenter = false
			};
		}

		// Token: 0x06000DE2 RID: 3554 RVA: 0x0003690C File Offset: 0x00034B0C
		private static PrintSetupRecord CreatePrintSetup()
		{
			return new PrintSetupRecord
			{
				PaperSize = 1,
				Scale = 100,
				PageStart = 1,
				FitWidth = 1,
				FitHeight = 1,
				Options = 2,
				HResolution = 300,
				VResolution = 300,
				HeaderMargin = 0.5,
				FooterMargin = 0.5,
				Copies = 1
			};
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000DE3 RID: 3555 RVA: 0x00036986 File Offset: 0x00034B86
		// (set) Token: 0x06000DE4 RID: 3556 RVA: 0x0003698E File Offset: 0x00034B8E
		public HeaderRecord Header
		{
			get
			{
				return this.header;
			}
			set
			{
				this.header = value;
			}
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000DE5 RID: 3557 RVA: 0x00036997 File Offset: 0x00034B97
		// (set) Token: 0x06000DE6 RID: 3558 RVA: 0x0003699F File Offset: 0x00034B9F
		public FooterRecord Footer
		{
			get
			{
				return this.footer;
			}
			set
			{
				this.footer = value;
			}
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000DE7 RID: 3559 RVA: 0x000369A8 File Offset: 0x00034BA8
		// (set) Token: 0x06000DE8 RID: 3560 RVA: 0x000369B0 File Offset: 0x00034BB0
		public PrintSetupRecord PrintSetup
		{
			get
			{
				return this.printSetup;
			}
			set
			{
				this.printSetup = value;
			}
		}

		// Token: 0x06000DE9 RID: 3561 RVA: 0x000369BC File Offset: 0x00034BBC
		private IMargin GetMarginRec(MarginType margin)
		{
			switch (margin)
			{
			case MarginType.LeftMargin:
				return this._leftMargin;
			case MarginType.RightMargin:
				return this._rightMargin;
			case MarginType.TopMargin:
				return this._topMargin;
			case MarginType.BottomMargin:
				return this._bottomMargin;
			default:
				throw new InvalidOperationException("Unknown margin constant:  " + (short)margin);
			}
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x00036A14 File Offset: 0x00034C14
		public double GetMargin(MarginType margin)
		{
			IMargin marginRec = this.GetMarginRec(margin);
			if (marginRec != null)
			{
				return marginRec.Margin;
			}
			switch (margin)
			{
			case MarginType.LeftMargin:
				return 0.75;
			case MarginType.RightMargin:
				return 0.75;
			case MarginType.TopMargin:
				return 1.0;
			case MarginType.BottomMargin:
				return 1.0;
			default:
				throw new InvalidOperationException("Unknown margin constant:  " + margin);
			}
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x00036A8C File Offset: 0x00034C8C
		public void SetMargin(MarginType margin, double size)
		{
			IMargin margin2 = this.GetMarginRec(margin);
			if (margin2 == null)
			{
				switch (margin)
				{
				case MarginType.LeftMargin:
					this._leftMargin = new LeftMarginRecord();
					margin2 = this._leftMargin;
					break;
				case MarginType.RightMargin:
					this._rightMargin = new RightMarginRecord();
					margin2 = this._rightMargin;
					break;
				case MarginType.TopMargin:
					this._topMargin = new TopMarginRecord();
					margin2 = this._topMargin;
					break;
				case MarginType.BottomMargin:
					this._bottomMargin = new BottomMarginRecord();
					margin2 = this._bottomMargin;
					break;
				default:
					throw new InvalidOperationException("Unknown margin constant:  " + margin);
				}
			}
			margin2.Margin = size;
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x00036B30 File Offset: 0x00034D30
		private static void ShiftBreaks(PageBreakRecord breaks, int start, int stop, int count)
		{
			IEnumerator enumerator = breaks.GetBreaksEnumerator();
			IList list = new ArrayList();
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				PageBreakRecord.Break @break = (PageBreakRecord.Break)obj;
				int main = @break.main;
				bool flag = main >= start;
				bool flag2 = main <= stop;
				if (flag && flag2)
				{
					list.Add(@break);
				}
			}
			foreach (object obj2 in list)
			{
				PageBreakRecord.Break break2 = (PageBreakRecord.Break)obj2;
				breaks.RemoveBreak(break2.main);
				breaks.AddBreak((int)((short)(break2.main + count)), break2.subFrom, break2.subTo);
			}
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x00036BD2 File Offset: 0x00034DD2
		public void SetRowBreak(int row, short fromCol, short toCol)
		{
			this.RowBreaksRecord.AddBreak((int)((short)row), (int)fromCol, (int)toCol);
		}

		// Token: 0x06000DEE RID: 3566 RVA: 0x00036BE3 File Offset: 0x00034DE3
		public void RemoveRowBreak(int row)
		{
			if (this.RowBreaksRecord.GetBreaks().Length < 1)
			{
				throw new ArgumentException("Sheet does not define any row breaks");
			}
			this.RowBreaksRecord.RemoveBreak((int)((short)row));
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x00036C0D File Offset: 0x00034E0D
		public bool IsRowBroken(int row)
		{
			return this.RowBreaksRecord.GetBreak(row) != null;
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x00036C21 File Offset: 0x00034E21
		public bool IsColumnBroken(int column)
		{
			return this.ColumnBreaksRecord.GetBreak(column) != null;
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x00036C35 File Offset: 0x00034E35
		public void ShiftRowBreaks(int startingRow, int endingRow, int count)
		{
			PageSettingsBlock.ShiftBreaks(this.RowBreaksRecord, startingRow, endingRow, count);
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x00036C45 File Offset: 0x00034E45
		public void ShiftColumnBreaks(short startingCol, short endingCol, short count)
		{
			PageSettingsBlock.ShiftBreaks(this.ColumnBreaksRecord, (int)startingCol, (int)endingCol, (int)count);
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000DF3 RID: 3571 RVA: 0x00036C55 File Offset: 0x00034E55
		public int[] RowBreaks
		{
			get
			{
				return this.RowBreaksRecord.GetBreaks();
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000DF4 RID: 3572 RVA: 0x00036C62 File Offset: 0x00034E62
		public int NumRowBreaks
		{
			get
			{
				return this.RowBreaksRecord.NumBreaks;
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000DF5 RID: 3573 RVA: 0x00036C6F File Offset: 0x00034E6F
		public int[] ColumnBreaks
		{
			get
			{
				return this.ColumnBreaksRecord.GetBreaks();
			}
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000DF6 RID: 3574 RVA: 0x00036C7C File Offset: 0x00034E7C
		public int NumColumnBreaks
		{
			get
			{
				return this.ColumnBreaksRecord.NumBreaks;
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000DF7 RID: 3575 RVA: 0x00036C89 File Offset: 0x00034E89
		public VCenterRecord VCenter
		{
			get
			{
				return this._vCenter;
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000DF8 RID: 3576 RVA: 0x00036C91 File Offset: 0x00034E91
		public HCenterRecord HCenter
		{
			get
			{
				return this._hCenter;
			}
		}

		// Token: 0x06000DF9 RID: 3577 RVA: 0x00036C9C File Offset: 0x00034E9C
		public void AddLateHeaderFooter(HeaderFooterRecord rec)
		{
			if (this._headerFooter != null)
			{
				throw new ArgumentNullException("This page settings block already has a header/footer record");
			}
			if (rec.Sid != 2204)
			{
				throw new RecordFormatException("Unexpected header-footer record sid: 0x" + StringUtil.ToHexString(rec.Sid));
			}
			this._headerFooter = rec;
		}

		// Token: 0x06000DFA RID: 3578 RVA: 0x00036CEB File Offset: 0x00034EEB
		public void AddLateRecords(RecordStream rs)
		{
			while (this.ReadARecord(rs))
			{
			}
		}

		// Token: 0x06000DFB RID: 3579 RVA: 0x00036CF8 File Offset: 0x00034EF8
		public void PositionRecords(List<RecordBase> sheetRecords)
		{
			List<HeaderFooterRecord> list = new List<HeaderFooterRecord>(this._sviewHeaderFooters);
			Dictionary<string, HeaderFooterRecord> dictionary = new Dictionary<string, HeaderFooterRecord>();
			foreach (HeaderFooterRecord headerFooterRecord in list)
			{
				string key = HexDump.ToHex(headerFooterRecord.Guid);
				if (dictionary.ContainsKey(key))
				{
					dictionary[key] = headerFooterRecord;
				}
				else
				{
					dictionary.Add(HexDump.ToHex(headerFooterRecord.Guid), headerFooterRecord);
				}
			}
			foreach (HeaderFooterRecord hf in list)
			{
				foreach (RecordBase recordBase in sheetRecords)
				{
					if (recordBase is CustomViewSettingsRecordAggregate)
					{
						CustomViewSettingsRecordAggregate customViewSettingsRecordAggregate = (CustomViewSettingsRecordAggregate)recordBase;
						customViewSettingsRecordAggregate.VisitContainedRecords(new PageSettingsBlock.CustomRecordVisitor1(customViewSettingsRecordAggregate, hf, this._sviewHeaderFooters, dictionary));
					}
				}
			}
		}

		// Token: 0x04000833 RID: 2099
		private PageBreakRecord _rowBreaksRecord;

		// Token: 0x04000834 RID: 2100
		private PageBreakRecord _columnBreaksRecord;

		// Token: 0x04000835 RID: 2101
		private HeaderRecord header;

		// Token: 0x04000836 RID: 2102
		private FooterRecord footer;

		// Token: 0x04000837 RID: 2103
		private HCenterRecord _hCenter;

		// Token: 0x04000838 RID: 2104
		private VCenterRecord _vCenter;

		// Token: 0x04000839 RID: 2105
		private LeftMarginRecord _leftMargin;

		// Token: 0x0400083A RID: 2106
		private RightMarginRecord _rightMargin;

		// Token: 0x0400083B RID: 2107
		private TopMarginRecord _topMargin;

		// Token: 0x0400083C RID: 2108
		private BottomMarginRecord _bottomMargin;

		// Token: 0x0400083D RID: 2109
		private PrintSetupRecord printSetup;

		// Token: 0x0400083E RID: 2110
		private Record _bitmap;

		// Token: 0x0400083F RID: 2111
		private HeaderFooterRecord _headerFooter;

		// Token: 0x04000840 RID: 2112
		private List<HeaderFooterRecord> _sviewHeaderFooters = new List<HeaderFooterRecord>();

		// Token: 0x04000841 RID: 2113
		private List<PLSAggregate> _plsRecords;

		// Token: 0x04000842 RID: 2114
		private Record _printSize;

		// Token: 0x020001A5 RID: 421
		private class CustomRecordVisitor1 : RecordVisitor
		{
			// Token: 0x06000DFC RID: 3580 RVA: 0x00036E1C File Offset: 0x0003501C
			public CustomRecordVisitor1(CustomViewSettingsRecordAggregate cv, HeaderFooterRecord hf, List<HeaderFooterRecord> sviewHeaderFooter, Dictionary<string, HeaderFooterRecord> hfGuidMap)
			{
				this._cv = cv;
				this._hf = hf;
				this._sviewHeaderFooters = sviewHeaderFooter;
				this._hfGuidMap = hfGuidMap;
			}

			// Token: 0x06000DFD RID: 3581 RVA: 0x00036E44 File Offset: 0x00035044
			public void VisitRecord(Record r)
			{
				if (r.Sid == 426)
				{
					string key = HexDump.ToHex(((UserSViewBegin)r).Guid);
					HeaderFooterRecord headerFooterRecord = this._hfGuidMap[key];
					if (headerFooterRecord != null)
					{
						this._cv.Append(this._hf);
						this._sviewHeaderFooters.Remove(this._hf);
					}
				}
			}

			// Token: 0x04000843 RID: 2115
			private CustomViewSettingsRecordAggregate _cv;

			// Token: 0x04000844 RID: 2116
			private HeaderFooterRecord _hf;

			// Token: 0x04000845 RID: 2117
			private List<HeaderFooterRecord> _sviewHeaderFooters;

			// Token: 0x04000846 RID: 2118
			private Dictionary<string, HeaderFooterRecord> _hfGuidMap;
		}
	}
}
