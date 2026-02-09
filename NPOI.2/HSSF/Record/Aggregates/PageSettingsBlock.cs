using System;
using System.Collections;
using NPOI.HSSF.Model;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.Record.Aggregates
{
	// Token: 0x0200033B RID: 827
	public class PageSettingsBlock : RecordAggregate
	{
		// Token: 0x06001F15 RID: 7957 RVA: 0x00059B2C File Offset: 0x00057D2C
		public PageSettingsBlock(RecordStream rs)
		{
			this._rowRecords = new ArrayList();
			while (this.ReadARecord(rs))
			{
			}
		}

		// Token: 0x06001F16 RID: 7958 RVA: 0x00059B48 File Offset: 0x00057D48
		public PageSettingsBlock()
		{
			this._rowBreaksRecord = new HorizontalPageBreakRecord();
			this._columnBreaksRecord = new VerticalPageBreakRecord();
			this._rowRecords = new ArrayList();
			this.header = new HeaderRecord(string.Empty);
			this.footer = new FooterRecord(string.Empty);
			this._hCenter = PageSettingsBlock.CreateHCenter();
			this._vCenter = PageSettingsBlock.CreateVCenter();
			this.printSetup = PageSettingsBlock.CreatePrintSetup();
		}

		// Token: 0x06001F17 RID: 7959 RVA: 0x00059BC0 File Offset: 0x00057DC0
		public override void Dispose()
		{
			this._rowBreaksRecord = null;
			this._columnBreaksRecord = null;
			this.header = null;
			this.footer = null;
			this._hCenter = null;
			this._vCenter = null;
			this._leftMargin = null;
			this._rightMargin = null;
			this._topMargin = null;
			this._bottomMargin = null;
			this._pls = null;
			this.printSetup = null;
			this._bitmap = null;
		}

		// Token: 0x06001F18 RID: 7960 RVA: 0x00059C28 File Offset: 0x00057E28
		public static bool IsComponentRecord(int sid)
		{
			if (sid <= 41)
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
						switch (sid)
						{
						case 38:
						case 39:
						case 40:
						case 41:
							break;
						default:
							return false;
						}
						break;
					}
					break;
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
			else if (sid != 161 && sid != 233)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06001F19 RID: 7961 RVA: 0x00059CB0 File Offset: 0x00057EB0
		private bool ReadARecord(RecordStream rs)
		{
			int num = rs.PeekNextSid();
			if (num <= 41)
			{
				switch (num)
				{
				case 20:
					this.header = (HeaderRecord)rs.GetNext();
					this._rowRecords.Add(this.header);
					return true;
				case 21:
					this.footer = (FooterRecord)rs.GetNext();
					this._rowRecords.Add(this.footer);
					return true;
				default:
					switch (num)
					{
					case 26:
						this._columnBreaksRecord = (PageBreakRecord)rs.GetNext();
						this._rowRecords.Add(this._columnBreaksRecord);
						return true;
					case 27:
						this._rowBreaksRecord = (PageBreakRecord)rs.GetNext();
						this._rowRecords.Add(this._rowBreaksRecord);
						return true;
					default:
						switch (num)
						{
						case 38:
							this._leftMargin = (LeftMarginRecord)rs.GetNext();
							this._rowRecords.Add(this._leftMargin);
							return true;
						case 39:
							this._rightMargin = (RightMarginRecord)rs.GetNext();
							this._rowRecords.Add(this._rightMargin);
							return true;
						case 40:
							this._topMargin = (TopMarginRecord)rs.GetNext();
							this._rowRecords.Add(this._topMargin);
							return true;
						case 41:
							this._bottomMargin = (BottomMarginRecord)rs.GetNext();
							this._rowRecords.Add(this._bottomMargin);
							return true;
						}
						break;
					}
					break;
				}
			}
			else if (num <= 132)
			{
				if (num == 77)
				{
					this._pls = rs.GetNext();
					this._rowRecords.Add(this._pls);
					return true;
				}
				switch (num)
				{
				case 131:
					this._hCenter = (HCenterRecord)rs.GetNext();
					this._rowRecords.Add(this._hCenter);
					return true;
				case 132:
					this._vCenter = (VCenterRecord)rs.GetNext();
					this._rowRecords.Add(this._vCenter);
					return true;
				}
			}
			else
			{
				if (num == 161)
				{
					this.printSetup = (PrintSetupRecord)rs.GetNext();
					this._rowRecords.Add(this.printSetup);
					return true;
				}
				if (num == 233)
				{
					this._bitmap = rs.GetNext();
					this._rowRecords.Add(this._bitmap);
					return true;
				}
			}
			return false;
		}

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06001F1A RID: 7962 RVA: 0x00059F42 File Offset: 0x00058142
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

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x06001F1B RID: 7963 RVA: 0x00059F5D File Offset: 0x0005815D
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

		// Token: 0x06001F1C RID: 7964 RVA: 0x00059F78 File Offset: 0x00058178
		public IEnumerator GetEnumerator()
		{
			return this._rowRecords.GetEnumerator();
		}

		// Token: 0x06001F1D RID: 7965 RVA: 0x00059F85 File Offset: 0x00058185
		public void SetColumnBreak(int column, int fromRow, int toRow)
		{
			this.ColumnBreaksRecord.AddBreak(column, fromRow, toRow);
		}

		// Token: 0x06001F1E RID: 7966 RVA: 0x00059F95 File Offset: 0x00058195
		public void RemoveColumnBreak(int column)
		{
			this.ColumnBreaksRecord.RemoveBreak(column);
		}

		// Token: 0x06001F1F RID: 7967 RVA: 0x00059FA4 File Offset: 0x000581A4
		public override void VisitContainedRecords(RecordVisitor rv)
		{
			PageSettingsBlock.VisitIfPresent(this._rowBreaksRecord, rv);
			PageSettingsBlock.VisitIfPresent(this._columnBreaksRecord, rv);
			PageSettingsBlock.VisitIfPresent(this.header, rv);
			PageSettingsBlock.VisitIfPresent(this.footer, rv);
			PageSettingsBlock.VisitIfPresent(this._hCenter, rv);
			PageSettingsBlock.VisitIfPresent(this._vCenter, rv);
			PageSettingsBlock.VisitIfPresent(this._leftMargin, rv);
			PageSettingsBlock.VisitIfPresent(this._rightMargin, rv);
			PageSettingsBlock.VisitIfPresent(this._topMargin, rv);
			PageSettingsBlock.VisitIfPresent(this._bottomMargin, rv);
			PageSettingsBlock.VisitIfPresent(this._pls, rv);
			PageSettingsBlock.VisitIfPresent(this.printSetup, rv);
			PageSettingsBlock.VisitIfPresent(this._bitmap, rv);
		}

		// Token: 0x06001F20 RID: 7968 RVA: 0x0005A04D File Offset: 0x0005824D
		private static void VisitIfPresent(Record r, RecordVisitor rv)
		{
			if (r != null)
			{
				rv.VisitRecord(r);
			}
		}

		// Token: 0x06001F21 RID: 7969 RVA: 0x0005A05C File Offset: 0x0005825C
		private static HCenterRecord CreateHCenter()
		{
			return new HCenterRecord
			{
				HCenter = false
			};
		}

		// Token: 0x06001F22 RID: 7970 RVA: 0x0005A078 File Offset: 0x00058278
		private static VCenterRecord CreateVCenter()
		{
			return new VCenterRecord
			{
				VCenter = false
			};
		}

		// Token: 0x06001F23 RID: 7971 RVA: 0x0005A094 File Offset: 0x00058294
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
				Copies = 0
			};
		}

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x06001F24 RID: 7972 RVA: 0x0005A10E File Offset: 0x0005830E
		// (set) Token: 0x06001F25 RID: 7973 RVA: 0x0005A116 File Offset: 0x00058316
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

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x06001F26 RID: 7974 RVA: 0x0005A11F File Offset: 0x0005831F
		// (set) Token: 0x06001F27 RID: 7975 RVA: 0x0005A127 File Offset: 0x00058327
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

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x06001F28 RID: 7976 RVA: 0x0005A130 File Offset: 0x00058330
		// (set) Token: 0x06001F29 RID: 7977 RVA: 0x0005A138 File Offset: 0x00058338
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

		// Token: 0x06001F2A RID: 7978 RVA: 0x0005A144 File Offset: 0x00058344
		private Margin GetMarginRec(MarginType margin)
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

		// Token: 0x06001F2B RID: 7979 RVA: 0x0005A19C File Offset: 0x0005839C
		public double GetMargin(MarginType margin)
		{
			Margin marginRec = this.GetMarginRec(margin);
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

		// Token: 0x06001F2C RID: 7980 RVA: 0x0005A214 File Offset: 0x00058414
		public void SetMargin(MarginType margin, double size)
		{
			Margin margin2 = this.GetMarginRec(margin);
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

		// Token: 0x06001F2D RID: 7981 RVA: 0x0005A2B8 File Offset: 0x000584B8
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

		// Token: 0x06001F2E RID: 7982 RVA: 0x0005A35A File Offset: 0x0005855A
		public void SetRowBreak(int row, short fromCol, short toCol)
		{
			this.RowBreaksRecord.AddBreak((int)((short)row), (int)fromCol, (int)toCol);
		}

		// Token: 0x06001F2F RID: 7983 RVA: 0x0005A36B File Offset: 0x0005856B
		public void RemoveRowBreak(int row)
		{
			if (this.RowBreaksRecord.GetBreaks().Length < 1)
			{
				throw new ArgumentException("Sheet does not define any row breaks");
			}
			this.RowBreaksRecord.RemoveBreak((int)((short)row));
		}

		// Token: 0x06001F30 RID: 7984 RVA: 0x0005A395 File Offset: 0x00058595
		public bool IsRowBroken(int row)
		{
			return this.RowBreaksRecord.GetBreak(row) != null;
		}

		// Token: 0x06001F31 RID: 7985 RVA: 0x0005A3A9 File Offset: 0x000585A9
		public bool IsColumnBroken(int column)
		{
			return this.ColumnBreaksRecord.GetBreak(column) != null;
		}

		// Token: 0x06001F32 RID: 7986 RVA: 0x0005A3BD File Offset: 0x000585BD
		public void ShiftRowBreaks(int startingRow, int endingRow, int count)
		{
			PageSettingsBlock.ShiftBreaks(this.RowBreaksRecord, startingRow, endingRow, count);
		}

		// Token: 0x06001F33 RID: 7987 RVA: 0x0005A3CD File Offset: 0x000585CD
		public void ShiftColumnBreaks(short startingCol, short endingCol, short count)
		{
			PageSettingsBlock.ShiftBreaks(this.ColumnBreaksRecord, (int)startingCol, (int)endingCol, (int)count);
		}

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x06001F34 RID: 7988 RVA: 0x0005A3DD File Offset: 0x000585DD
		public int[] RowBreaks
		{
			get
			{
				return this.RowBreaksRecord.GetBreaks();
			}
		}

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x06001F35 RID: 7989 RVA: 0x0005A3EA File Offset: 0x000585EA
		public int NumRowBreaks
		{
			get
			{
				return this.RowBreaksRecord.NumBreaks;
			}
		}

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x06001F36 RID: 7990 RVA: 0x0005A3F7 File Offset: 0x000585F7
		public int[] ColumnBreaks
		{
			get
			{
				return this.ColumnBreaksRecord.GetBreaks();
			}
		}

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06001F37 RID: 7991 RVA: 0x0005A404 File Offset: 0x00058604
		public int NumColumnBreaks
		{
			get
			{
				return this.ColumnBreaksRecord.NumBreaks;
			}
		}

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x06001F38 RID: 7992 RVA: 0x0005A411 File Offset: 0x00058611
		public VCenterRecord VCenter
		{
			get
			{
				return this._vCenter;
			}
		}

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x06001F39 RID: 7993 RVA: 0x0005A419 File Offset: 0x00058619
		public HCenterRecord HCenter
		{
			get
			{
				return this._hCenter;
			}
		}

		// Token: 0x04000F07 RID: 3847
		private PageBreakRecord _rowBreaksRecord;

		// Token: 0x04000F08 RID: 3848
		private PageBreakRecord _columnBreaksRecord;

		// Token: 0x04000F09 RID: 3849
		private HeaderRecord header;

		// Token: 0x04000F0A RID: 3850
		private FooterRecord footer;

		// Token: 0x04000F0B RID: 3851
		private HCenterRecord _hCenter;

		// Token: 0x04000F0C RID: 3852
		private VCenterRecord _vCenter;

		// Token: 0x04000F0D RID: 3853
		private LeftMarginRecord _leftMargin;

		// Token: 0x04000F0E RID: 3854
		private RightMarginRecord _rightMargin;

		// Token: 0x04000F0F RID: 3855
		private TopMarginRecord _topMargin;

		// Token: 0x04000F10 RID: 3856
		private BottomMarginRecord _bottomMargin;

		// Token: 0x04000F11 RID: 3857
		private Record _pls;

		// Token: 0x04000F12 RID: 3858
		private PrintSetupRecord printSetup;

		// Token: 0x04000F13 RID: 3859
		private Record _bitmap;

		// Token: 0x04000F14 RID: 3860
		private ArrayList _rowRecords;
	}
}
