using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Aggregates;
using NPOI.SS.Formula;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.HSSF.Model
{
	// Token: 0x02000191 RID: 401
	[Serializable]
	public class InternalSheet
	{
		// Token: 0x06000C17 RID: 3095 RVA: 0x0002F0CC File Offset: 0x0002D2CC
		public InternalSheet CloneSheet()
		{
			List<RecordBase> list = new List<RecordBase>(this.records.Count);
			for (int i = 0; i < this.records.Count; i++)
			{
				RecordBase recordBase = this.records[i];
				if (recordBase is RecordAggregate)
				{
					((RecordAggregate)recordBase).VisitContainedRecords(new InternalSheet.RecordCloner(list));
				}
				else
				{
					if (recordBase is EscherAggregate)
					{
						recordBase = new DrawingRecord();
					}
					Record item = (Record)((Record)recordBase).Clone();
					list.Add(item);
				}
			}
			return InternalSheet.CreateSheet(new RecordStream(list, 0));
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x0002F15A File Offset: 0x0002D35A
		public CellValueRecordInterface[] GetValueRecords()
		{
			return this._rowsAggregate.GetValueRecords();
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000C19 RID: 3097 RVA: 0x0002F167 File Offset: 0x0002D367
		public WindowTwoRecord WindowTwo
		{
			get
			{
				return this.windowTwo;
			}
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x0002F16F File Offset: 0x0002D36F
		public static InternalSheet CreateSheet(RecordStream rs)
		{
			return new InternalSheet(rs);
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x0002F178 File Offset: 0x0002D378
		private InternalSheet(RecordStream rs)
		{
			this._mergedCellsTable = new MergedCellsTable();
			RowRecordsAggregate rowRecordsAggregate = null;
			this.records = new List<RecordBase>(128);
			int num = -1;
			if (rs.PeekNextSid() != 2057)
			{
				throw new RuntimeException("BOF record expected");
			}
			BOFRecord bofrecord = (BOFRecord)rs.GetNext();
			if (bofrecord.Type != BOFRecordType.Worksheet && bofrecord.Type != BOFRecordType.Chart)
			{
				if (bofrecord.Type != BOFRecordType.Excel4Macro)
				{
					while (rs.HasNext())
					{
						Record next = rs.GetNext();
						if (next is EOFRecord)
						{
							break;
						}
					}
					throw new UnsupportedBOFType(bofrecord.Type);
				}
			}
			this.records.Add(bofrecord);
			while (rs.HasNext())
			{
				int num2 = rs.PeekNextSid();
				if (num2 == 432)
				{
					this.condFormatting = new ConditionalFormattingTable(rs);
					this.records.Add(this.condFormatting);
				}
				else if (num2 == 125)
				{
					this._columnInfos = new ColumnInfoRecordsAggregate(rs);
					this.records.Add(this._columnInfos);
				}
				else if (num2 == 434)
				{
					this._dataValidityTable = new DataValidityTable(rs);
					this.records.Add(this._dataValidityTable);
				}
				else if (RecordOrderer.IsRowBlockRecord(num2))
				{
					if (rowRecordsAggregate != null)
					{
						throw new InvalidOperationException("row/cell records found in the wrong place");
					}
					RowBlocksReader rowBlocksReader = new RowBlocksReader(rs);
					this._mergedCellsTable.AddRecords(rowBlocksReader.LooseMergedCells);
					rowRecordsAggregate = new RowRecordsAggregate(rowBlocksReader.PlainRecordStream, rowBlocksReader.SharedFormulaManager);
					this.records.Add(rowRecordsAggregate);
				}
				else if (CustomViewSettingsRecordAggregate.IsBeginRecord(num2))
				{
					this.records.Add(new CustomViewSettingsRecordAggregate(rs));
				}
				else if (PageSettingsBlock.IsComponentRecord(num2))
				{
					if (this._psBlock == null)
					{
						this._psBlock = new PageSettingsBlock(rs);
						this.records.Add(this._psBlock);
					}
					else
					{
						this._psBlock.AddLateRecords(rs);
					}
					this._psBlock.PositionRecords(this.records);
				}
				else if (WorksheetProtectionBlock.IsComponentRecord(num2))
				{
					this._protectionBlock.AddRecords(rs);
				}
				else if (num2 == 229)
				{
					this._mergedCellsTable.Read(rs);
				}
				else if (num2 == 2057)
				{
					ChartSubstreamRecordAggregate ra = new ChartSubstreamRecordAggregate(rs);
					InternalSheet.SpillAggregate(ra, this.records);
				}
				else
				{
					Record next2 = rs.GetNext();
					if (num2 != 523)
					{
						if (num2 == 94)
						{
							this._isUncalced = true;
						}
						else if (num2 == 2152 || num2 == 2151)
						{
							this.records.Add(next2);
						}
						else
						{
							if (num2 == 10)
							{
								this.records.Add(next2);
								break;
							}
							if (num2 == 512)
							{
								if (this._columnInfos == null)
								{
									this._columnInfos = new ColumnInfoRecordsAggregate();
									this.records.Add(this._columnInfos);
								}
								this._dimensions = (DimensionsRecord)next2;
								num = this.records.Count;
							}
							else if (num2 == 85)
							{
								this.defaultcolwidth = (DefaultColWidthRecord)next2;
							}
							else if (num2 == 549)
							{
								this.defaultrowheight = (DefaultRowHeightRecord)next2;
							}
							else if (num2 == 43)
							{
								this.printGridlines = (PrintGridlinesRecord)next2;
							}
							else if (num2 == 130)
							{
								this.gridset = (GridsetRecord)next2;
							}
							else if (num2 == 29)
							{
								this.selection = (SelectionRecord)next2;
							}
							else if (num2 == 574)
							{
								this.windowTwo = (WindowTwoRecord)next2;
							}
							else if (num2 == 2146)
							{
								this.sheetext = (SheetExtRecord)next2;
							}
							else if (num2 == 128)
							{
								this._gutsRecord = (GutsRecord)next2;
							}
							this.records.Add(next2);
						}
					}
				}
			}
			if (this.windowTwo == null)
			{
				throw new InvalidOperationException("WINDOW2 was not found");
			}
			if (this._dimensions == null)
			{
				if (rowRecordsAggregate == null)
				{
					rowRecordsAggregate = new RowRecordsAggregate();
				}
				num = this.FindFirstRecordLocBySid(574);
				this._dimensions = rowRecordsAggregate.CreateDimensions();
				this.records.Insert(num, this._dimensions);
			}
			if (rowRecordsAggregate == null)
			{
				rowRecordsAggregate = new RowRecordsAggregate();
				this.records.Insert(num + 1, rowRecordsAggregate);
			}
			this._rowsAggregate = rowRecordsAggregate;
			RecordOrderer.AddNewSheetRecord(this.records, this._mergedCellsTable);
			RecordOrderer.AddNewSheetRecord(this.records, this._protectionBlock);
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x0002F5FD File Offset: 0x0002D7FD
		private static void SpillAggregate(RecordAggregate ra, List<RecordBase> recs)
		{
			ra.VisitContainedRecords(new InternalSheet.RecordVisitor1(recs));
		}

		// Token: 0x06000C1D RID: 3101 RVA: 0x0002F60B File Offset: 0x0002D80B
		public static InternalSheet CreateSheet()
		{
			return new InternalSheet();
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x0002F614 File Offset: 0x0002D814
		private InternalSheet()
		{
			this._mergedCellsTable = new MergedCellsTable();
			this.records = new List<RecordBase>(32);
			this.records.Add(InternalSheet.CreateBOF());
			this.records.Add(this.CreateCalcMode());
			this.records.Add(this.CreateCalcCount());
			this.records.Add(this.CreateRefMode());
			this.records.Add(this.CreateIteration());
			this.records.Add(this.CreateDelta());
			this.records.Add(this.CreateSaveRecalc());
			this.records.Add(this.CreatePrintHeaders());
			this.printGridlines = this.CreatePrintGridlines();
			this.records.Add(this.printGridlines);
			this.gridset = this.CreateGridset();
			this.records.Add(this.gridset);
			this._gutsRecord = this.CreateGuts();
			this.records.Add(this._gutsRecord);
			this.defaultrowheight = this.CreateDefaultRowHeight();
			this.records.Add(this.defaultrowheight);
			this.records.Add(this.CreateWSBool());
			this._psBlock = new PageSettingsBlock();
			this.records.Add(this._psBlock);
			this.records.Add(this._protectionBlock);
			this.defaultcolwidth = this.CreateDefaultColWidth();
			this.records.Add(this.defaultcolwidth);
			ColumnInfoRecordsAggregate columnInfoRecordsAggregate = new ColumnInfoRecordsAggregate();
			this.records.Add(columnInfoRecordsAggregate);
			this._columnInfos = columnInfoRecordsAggregate;
			this._dimensions = InternalSheet.CreateDimensions();
			this.records.Add(this._dimensions);
			this._rowsAggregate = new RowRecordsAggregate();
			this.records.Add(this._rowsAggregate);
			this.records.Add(this.windowTwo = InternalSheet.CreateWindowTwo());
			this.selection = InternalSheet.CreateSelection();
			this.records.Add(this.selection);
			this.records.Add(this._mergedCellsTable);
			this.sheetext = new SheetExtRecord();
			this.records.Add(this.sheetext);
			this.records.Add(EOFRecord.instance);
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x0002F880 File Offset: 0x0002DA80
		public int AddMergedRegion(int rowFrom, int colFrom, int rowTo, int colTo)
		{
			if (rowTo < rowFrom)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"The 'to' row (",
					rowTo,
					") must not be less than the 'from' row (",
					rowFrom,
					")"
				}));
			}
			if (colTo < colFrom)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"The 'to' col (",
					colTo,
					") must not be less than the 'from' col (",
					colFrom,
					")"
				}));
			}
			MergedCellsTable mergedRecords = this.MergedRecords;
			mergedRecords.AddArea(rowFrom, colFrom, rowTo, colTo);
			return mergedRecords.NumberOfMergedRegions - 1;
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x0002F92C File Offset: 0x0002DB2C
		public void RemoveMergedRegion(int index)
		{
			MergedCellsTable mergedRecords = this.MergedRecords;
			if (index >= mergedRecords.NumberOfMergedRegions)
			{
				return;
			}
			mergedRecords.Remove(index);
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000C21 RID: 3105 RVA: 0x0002F951 File Offset: 0x0002DB51
		public ColumnInfoRecordsAggregate ColumnInfos
		{
			get
			{
				return this._columnInfos;
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000C22 RID: 3106 RVA: 0x0002F959 File Offset: 0x0002DB59
		internal MergedCellsTable MergedRecords
		{
			get
			{
				return this._mergedCellsTable;
			}
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x0002F964 File Offset: 0x0002DB64
		public CellRangeAddress GetMergedRegionAt(int index)
		{
			MergedCellsTable mergedRecords = this.MergedRecords;
			if (index >= mergedRecords.NumberOfMergedRegions)
			{
				return null;
			}
			return mergedRecords.Get(index);
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000C24 RID: 3108 RVA: 0x0002F98A File Offset: 0x0002DB8A
		public int NumMergedRegions
		{
			get
			{
				return this.MergedRecords.NumberOfMergedRegions;
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000C25 RID: 3109 RVA: 0x0002F997 File Offset: 0x0002DB97
		public int NumConditionalFormattings
		{
			get
			{
				return this.condFormatting.Count;
			}
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x0002F9A4 File Offset: 0x0002DBA4
		public void SetDimensions(int firstrow, short firstcol, int lastrow, short lastcol)
		{
			this.dims.FirstCol = (int)firstcol;
			this.dims.FirstRow = firstrow;
			this.dims.LastCol = (int)lastcol;
			this.dims.LastRow = lastrow;
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000C27 RID: 3111 RVA: 0x0002F9D7 File Offset: 0x0002DBD7
		// (set) Token: 0x06000C28 RID: 3112 RVA: 0x0002F9DF File Offset: 0x0002DBDF
		public int PreOffset
		{
			get
			{
				return this.preoffset;
			}
			set
			{
				this.preoffset = value;
			}
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x0002F9E8 File Offset: 0x0002DBE8
		public RowRecord CreateRow(int row)
		{
			return RowRecordsAggregate.CreateRow(row);
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x0002F9F0 File Offset: 0x0002DBF0
		public LabelSSTRecord CreateLabelSST(int row, short col, int index)
		{
			return new LabelSSTRecord
			{
				Row = row,
				Column = (int)col,
				SSTIndex = index,
				XFIndex = 15
			};
		}

		// Token: 0x06000C2B RID: 3115 RVA: 0x0002FA24 File Offset: 0x0002DC24
		public NumberRecord CreateNumber(int row, short col, double value)
		{
			return new NumberRecord
			{
				Row = row,
				Column = (int)col,
				Value = value,
				XFIndex = 15
			};
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x0002FA58 File Offset: 0x0002DC58
		public BlankRecord CreateBlank(int row, short col)
		{
			return new BlankRecord
			{
				Row = row,
				Column = (int)col,
				XFIndex = 15
			};
		}

		// Token: 0x06000C2D RID: 3117 RVA: 0x0002FA84 File Offset: 0x0002DC84
		public void AddValueRecord(int row, CellValueRecordInterface col)
		{
			DimensionsRecord dimensions = this._dimensions;
			if (col.Column >= dimensions.LastCol)
			{
				dimensions.LastCol = (int)((short)(col.Column + 1));
			}
			if (col.Column < dimensions.FirstCol)
			{
				dimensions.FirstCol = col.Column;
			}
			this._rowsAggregate.InsertCell(col);
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x0002FADB File Offset: 0x0002DCDB
		public void RemoveValueRecord(int row, CellValueRecordInterface col)
		{
			this._rowsAggregate.RemoveCell(col);
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x0002FAE9 File Offset: 0x0002DCE9
		public void ReplaceValueRecord(CellValueRecordInterface newval)
		{
			this._rowsAggregate.RemoveCell(newval);
			this._rowsAggregate.InsertCell(newval);
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x0002FB04 File Offset: 0x0002DD04
		public void AddRow(RowRecord row)
		{
			DimensionsRecord dimensions = this._dimensions;
			if (row.RowNumber >= dimensions.LastRow)
			{
				dimensions.LastRow = row.RowNumber + 1;
			}
			if (row.RowNumber < dimensions.FirstRow)
			{
				dimensions.FirstRow = row.RowNumber;
			}
			RowRecord row2 = this._rowsAggregate.GetRow(row.RowNumber);
			if (row2 != null)
			{
				this._rowsAggregate.RemoveRow(row2);
			}
			this._rowsAggregate.InsertRow(row);
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x0002FB7B File Offset: 0x0002DD7B
		public void RemoveRow(RowRecord row)
		{
			this._rowsAggregate.RemoveRow(row);
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000C32 RID: 3122 RVA: 0x0002FB89 File Offset: 0x0002DD89
		public RowRecord NextRow
		{
			get
			{
				if (this.rowRecEnumerator == null)
				{
					this.rowRecEnumerator = this._rowsAggregate.GetEnumerator();
				}
				if (!this.rowRecEnumerator.MoveNext())
				{
					return null;
				}
				return (RowRecord)this.rowRecEnumerator.Current;
			}
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x0002FBC3 File Offset: 0x0002DDC3
		public RowRecord GetRow(int rownum)
		{
			return this._rowsAggregate.GetRow(rownum);
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000C34 RID: 3124 RVA: 0x0002FBD1 File Offset: 0x0002DDD1
		public PageSettingsBlock PageSettings
		{
			get
			{
				if (this._psBlock == null)
				{
					this._psBlock = new PageSettingsBlock();
					RecordOrderer.AddNewSheetRecord(this.records, this._psBlock);
				}
				return this._psBlock;
			}
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x0002FC00 File Offset: 0x0002DE00
		public static Record CreateBOF()
		{
			return new BOFRecord
			{
				Version = 1536,
				Type = BOFRecordType.Worksheet,
				Build = 3515,
				BuildYear = 1996,
				HistoryBitMask = 193,
				RequiredVersion = 6
			};
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x0002FC50 File Offset: 0x0002DE50
		protected Record CreateIndex()
		{
			return new IndexRecord
			{
				FirstRow = 0,
				LastRowAdd1 = 0
			};
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x0002FC74 File Offset: 0x0002DE74
		protected Record CreateCalcMode()
		{
			CalcModeRecord calcModeRecord = new CalcModeRecord();
			calcModeRecord.SetCalcMode(1);
			return calcModeRecord;
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x0002FC90 File Offset: 0x0002DE90
		protected Record CreateCalcCount()
		{
			return new CalcCountRecord
			{
				Iterations = 100
			};
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x0002FCAC File Offset: 0x0002DEAC
		protected Record CreateRefMode()
		{
			return new RefModeRecord
			{
				Mode = 1
			};
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x0002FCC7 File Offset: 0x0002DEC7
		protected Record CreateIteration()
		{
			return new IterationRecord(false);
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x0002FCCF File Offset: 0x0002DECF
		protected Record CreateDelta()
		{
			return new DeltaRecord(0.001);
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x0002FCE0 File Offset: 0x0002DEE0
		protected Record CreateSaveRecalc()
		{
			return new SaveRecalcRecord
			{
				Recalc = true
			};
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x0002FCFC File Offset: 0x0002DEFC
		protected Record CreatePrintHeaders()
		{
			return new PrintHeadersRecord
			{
				PrintHeaders = false
			};
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x0002FD18 File Offset: 0x0002DF18
		protected PrintGridlinesRecord CreatePrintGridlines()
		{
			return new PrintGridlinesRecord
			{
				PrintGridlines = false
			};
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x0002FD34 File Offset: 0x0002DF34
		protected GridsetRecord CreateGridset()
		{
			return new GridsetRecord
			{
				Gridset = true
			};
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x0002FD50 File Offset: 0x0002DF50
		protected GutsRecord CreateGuts()
		{
			return new GutsRecord
			{
				LeftRowGutter = 0,
				TopColGutter = 0,
				RowLevelMax = 0,
				ColLevelMax = 0
			};
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x0002FD80 File Offset: 0x0002DF80
		protected DefaultRowHeightRecord CreateDefaultRowHeight()
		{
			return new DefaultRowHeightRecord
			{
				OptionFlags = 0,
				RowHeight = 255
			};
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x0002FDA8 File Offset: 0x0002DFA8
		protected Record CreateWSBool()
		{
			return new WSBoolRecord
			{
				WSBool1 = 4,
				WSBool2 = 1
			};
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x0002FDCC File Offset: 0x0002DFCC
		protected Record CreateHCenter()
		{
			return new HCenterRecord
			{
				HCenter = false
			};
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x0002FDE8 File Offset: 0x0002DFE8
		protected Record CreateVCenter()
		{
			return new VCenterRecord
			{
				VCenter = false
			};
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x0002FE04 File Offset: 0x0002E004
		protected Record CreatePrintSetup()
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

		// Token: 0x06000C46 RID: 3142 RVA: 0x0002FE80 File Offset: 0x0002E080
		protected DefaultColWidthRecord CreateDefaultColWidth()
		{
			return new DefaultColWidthRecord
			{
				ColWidth = 8
			};
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000C47 RID: 3143 RVA: 0x0002FE9B File Offset: 0x0002E09B
		// (set) Token: 0x06000C48 RID: 3144 RVA: 0x0002FEA8 File Offset: 0x0002E0A8
		public int DefaultColumnWidth
		{
			get
			{
				return this.defaultcolwidth.ColWidth;
			}
			set
			{
				this.defaultcolwidth.ColWidth = (int)((short)value);
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000C49 RID: 3145 RVA: 0x0002FEB7 File Offset: 0x0002E0B7
		// (set) Token: 0x06000C4A RID: 3146 RVA: 0x0002FEC4 File Offset: 0x0002E0C4
		public short DefaultRowHeight
		{
			get
			{
				return this.defaultrowheight.RowHeight;
			}
			set
			{
				this.defaultrowheight.RowHeight = value;
				this.defaultrowheight.OptionFlags = 1;
			}
		}

		// Token: 0x06000C4B RID: 3147 RVA: 0x0002FEE0 File Offset: 0x0002E0E0
		public int GetColumnWidth(int columnIndex)
		{
			ColumnInfoRecord columnInfoRecord = this._columnInfos.FindColumnInfo(columnIndex);
			if (columnInfoRecord != null)
			{
				return columnInfoRecord.ColumnWidth;
			}
			return 256 * this.defaultcolwidth.ColWidth;
		}

		// Token: 0x06000C4C RID: 3148 RVA: 0x0002FF18 File Offset: 0x0002E118
		public short GetXFIndexForColAt(short columnIndex)
		{
			ColumnInfoRecord columnInfoRecord = this._columnInfos.FindColumnInfo((int)columnIndex);
			if (columnInfoRecord != null)
			{
				return (short)columnInfoRecord.XFIndex;
			}
			return 15;
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x0002FF40 File Offset: 0x0002E140
		public void SetColumnWidth(int column, int width)
		{
			if (width > 65280)
			{
				throw new ArgumentException("The maximum column width for an individual cell is 255 characters.");
			}
			this.SetColumn(column, null, new int?(width), null, null, null);
		}

		// Token: 0x06000C4E RID: 3150 RVA: 0x0002FF94 File Offset: 0x0002E194
		public bool IsColumnHidden(int columnIndex)
		{
			ColumnInfoRecord columnInfoRecord = this._columnInfos.FindColumnInfo(columnIndex);
			return columnInfoRecord != null && columnInfoRecord.IsHidden;
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x0002FFBC File Offset: 0x0002E1BC
		public void SetColumnHidden(int column, bool hidden)
		{
			this.SetColumn(column, null, null, null, new bool?(hidden), null);
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x0002FFFC File Offset: 0x0002E1FC
		public void SetDefaultColumnStyle(int column, int styleIndex)
		{
			this.SetColumn(column, new short?((short)styleIndex), null, null, null, null);
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x0003003B File Offset: 0x0002E23B
		public void SetColumn(int column, int width, int level, bool hidden, bool collapsed)
		{
			this._columnInfos.SetColumn(column, new short?(0), new int?(width), new int?(level), new bool?(hidden), new bool?(collapsed));
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x00030069 File Offset: 0x0002E269
		public void SetColumn(int column, short? xfStyle, int? width, int? level, bool? hidden, bool? collapsed)
		{
			this._columnInfos.SetColumn(column, xfStyle, width, level, hidden, collapsed);
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x00030080 File Offset: 0x0002E280
		private GutsRecord GetGutsRecord()
		{
			if (this._gutsRecord == null)
			{
				GutsRecord gutsRecord = this.CreateGuts();
				RecordOrderer.AddNewSheetRecord(this.records, gutsRecord);
				this._gutsRecord = gutsRecord;
			}
			return this._gutsRecord;
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x000300B8 File Offset: 0x0002E2B8
		public void GroupColumnRange(int fromColumn, int toColumn, bool indent)
		{
			this._columnInfos.GroupColumnRange(fromColumn, toColumn, indent);
			int maxOutlineLevel = this._columnInfos.MaxOutlineLevel;
			GutsRecord gutsRecord = this.GetGutsRecord();
			gutsRecord.ColLevelMax = (short)(maxOutlineLevel + 1);
			if (maxOutlineLevel == 0)
			{
				gutsRecord.TopColGutter = 0;
				return;
			}
			gutsRecord.TopColGutter = (short)(29 + 12 * (maxOutlineLevel - 1));
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x0003010C File Offset: 0x0002E30C
		private static DimensionsRecord CreateDimensions()
		{
			return new DimensionsRecord
			{
				FirstCol = 0,
				LastRow = 1,
				FirstRow = 0,
				LastCol = 1
			};
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x0003013C File Offset: 0x0002E33C
		private static WindowTwoRecord CreateWindowTwo()
		{
			return new WindowTwoRecord
			{
				Options = 1718,
				TopRow = 0,
				LeftCol = 0,
				HeaderColor = 64,
				PageBreakZoom = 0,
				NormalZoom = 0
			};
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x0003017F File Offset: 0x0002E37F
		private static SelectionRecord CreateSelection()
		{
			return new SelectionRecord(0, 0);
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000C58 RID: 3160 RVA: 0x00030188 File Offset: 0x0002E388
		// (set) Token: 0x06000C59 RID: 3161 RVA: 0x0003019F File Offset: 0x0002E39F
		public short TopRow
		{
			get
			{
				if (this.windowTwo != null)
				{
					return this.windowTwo.TopRow;
				}
				return 0;
			}
			set
			{
				if (this.windowTwo != null)
				{
					this.windowTwo.TopRow = value;
				}
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000C5A RID: 3162 RVA: 0x000301B5 File Offset: 0x0002E3B5
		// (set) Token: 0x06000C5B RID: 3163 RVA: 0x000301CC File Offset: 0x0002E3CC
		public short LeftCol
		{
			get
			{
				if (this.windowTwo != null)
				{
					return this.windowTwo.LeftCol;
				}
				return 0;
			}
			set
			{
				if (this.windowTwo != null)
				{
					this.windowTwo.LeftCol = value;
				}
			}
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x000301E2 File Offset: 0x0002E3E2
		public void SetActiveCell(int row, int column)
		{
			this.SetActiveCellRange(row, row, column, column);
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x000301F0 File Offset: 0x0002E3F0
		public void SetActiveCellRange(int firstRow, int lastRow, int firstColumn, int lastColumn)
		{
			this.SetActiveCellRange(new List<CellRangeAddress8Bit>
			{
				new CellRangeAddress8Bit(firstRow, lastRow, firstColumn, lastColumn)
			}, 0, firstRow, firstColumn);
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x0003021D File Offset: 0x0002E41D
		public void SetActiveCellRange(List<CellRangeAddress8Bit> cellranges, int activeRange, int activeRow, int activeColumn)
		{
			this.selection.ActiveCellCol = activeColumn;
			this.selection.ActiveCellRow = activeRow;
			this.selection.ActiveCellRef = activeRange;
			this.selection.CellReferences = cellranges.ToArray();
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000C5F RID: 3167 RVA: 0x00030255 File Offset: 0x0002E455
		public int ActiveCellRow
		{
			get
			{
				if (this.selection == null)
				{
					return 0;
				}
				return this.selection.ActiveCellRow;
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000C60 RID: 3168 RVA: 0x0003026C File Offset: 0x0002E46C
		public int ActiveCellCol
		{
			get
			{
				if (this.selection == null)
				{
					return 0;
				}
				return this.selection.ActiveCellCol;
			}
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x00030283 File Offset: 0x0002E483
		protected Record CreateEOF()
		{
			return new EOFRecord();
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000C62 RID: 3170 RVA: 0x0003028A File Offset: 0x0002E48A
		public List<RecordBase> Records
		{
			get
			{
				return this.records;
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000C63 RID: 3171 RVA: 0x00030292 File Offset: 0x0002E492
		public GridsetRecord GridsetRecord
		{
			get
			{
				return this.gridset;
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000C64 RID: 3172 RVA: 0x0003029C File Offset: 0x0002E49C
		private GutsRecord GutsRecord
		{
			get
			{
				if (this._gutsRecord == null)
				{
					GutsRecord gutsRecord = this.CreateGuts();
					RecordOrderer.AddNewSheetRecord(this.records, gutsRecord);
					this._gutsRecord = gutsRecord;
				}
				return this._gutsRecord;
			}
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x000302D4 File Offset: 0x0002E4D4
		public Record FindFirstRecordBySid(short sid)
		{
			int num = this.FindFirstRecordLocBySid(sid);
			if (num < 0)
			{
				return null;
			}
			return (Record)this.records[num];
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x00030300 File Offset: 0x0002E500
		public void SetSCLRecord(SCLRecord sclRecord)
		{
			int num = this.FindFirstRecordLocBySid(160);
			if (num == -1)
			{
				int num2 = this.FindFirstRecordLocBySid(574);
				this.records.Insert(num2 + 1, sclRecord);
				return;
			}
			this.records[num] = sclRecord;
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x00030348 File Offset: 0x0002E548
		public int FindFirstRecordLocBySid(short sid)
		{
			int count = this.records.Count;
			for (int i = 0; i < count; i++)
			{
				object obj = this.records[i];
				if (obj is Record)
				{
					Record record = (Record)obj;
					if (record.Sid == sid)
					{
						return i;
					}
				}
			}
			return -1;
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000C68 RID: 3176 RVA: 0x00030395 File Offset: 0x0002E595
		// (set) Token: 0x06000C69 RID: 3177 RVA: 0x0003039D File Offset: 0x0002E59D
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

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000C6A RID: 3178 RVA: 0x000303A6 File Offset: 0x0002E5A6
		// (set) Token: 0x06000C6B RID: 3179 RVA: 0x000303B3 File Offset: 0x0002E5B3
		public bool IsAutoTabColor
		{
			get
			{
				return this.sheetext.IsAutoColor;
			}
			set
			{
				this.sheetext.IsAutoColor = value;
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000C6C RID: 3180 RVA: 0x000303C1 File Offset: 0x0002E5C1
		// (set) Token: 0x06000C6D RID: 3181 RVA: 0x000303CE File Offset: 0x0002E5CE
		public short TabColorIndex
		{
			get
			{
				return this.sheetext.TabColorIndex;
			}
			set
			{
				if ((value <= 8 || value >= 63) && value != 127)
				{
					throw new ArgumentException("invalid color index");
				}
				this.sheetext.TabColorIndex = value;
			}
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x000303F5 File Offset: 0x0002E5F5
		public WindowTwoRecord GetWindowTwo()
		{
			return this.windowTwo;
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000C6F RID: 3183 RVA: 0x000303FD File Offset: 0x0002E5FD
		// (set) Token: 0x06000C70 RID: 3184 RVA: 0x00030405 File Offset: 0x0002E605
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

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000C71 RID: 3185 RVA: 0x0003040E File Offset: 0x0002E60E
		// (set) Token: 0x06000C72 RID: 3186 RVA: 0x00030416 File Offset: 0x0002E616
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

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000C73 RID: 3187 RVA: 0x00030420 File Offset: 0x0002E620
		// (set) Token: 0x06000C74 RID: 3188 RVA: 0x0003046A File Offset: 0x0002E66A
		public bool IsGridsPrinted
		{
			get
			{
				if (this.gridset == null)
				{
					this.gridset = this.CreateGridset();
					int index = this.FindFirstRecordLocBySid(10);
					this.records.Insert(index, this.gridset);
				}
				return !this.gridset.Gridset;
			}
			set
			{
				this.gridset.Gridset = !value;
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000C75 RID: 3189 RVA: 0x0003047B File Offset: 0x0002E67B
		// (set) Token: 0x06000C76 RID: 3190 RVA: 0x00030483 File Offset: 0x0002E683
		public PrintGridlinesRecord PrintGridlines
		{
			get
			{
				return this.printGridlines;
			}
			set
			{
				this.printGridlines = value;
			}
		}

		// Token: 0x06000C77 RID: 3191 RVA: 0x0003048C File Offset: 0x0002E68C
		public void SetSelected(bool sel)
		{
			this.windowTwo.IsSelected = sel;
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x0003049C File Offset: 0x0002E69C
		public void CreateFreezePane(int colSplit, int rowSplit, int topRow, int leftmostColumn)
		{
			int num = this.FindFirstRecordLocBySid(65);
			if (num != -1)
			{
				this.records.RemoveAt(num);
			}
			if (colSplit == 0 && rowSplit == 0)
			{
				this.windowTwo.FreezePanes = false;
				this.windowTwo.FreezePanesNoSplit = false;
				SelectionRecord selectionRecord = (SelectionRecord)this.FindFirstRecordBySid(29);
				selectionRecord.Pane = 3;
				return;
			}
			int num2 = this.FindFirstRecordLocBySid(574);
			PaneRecord paneRecord = new PaneRecord();
			paneRecord.X = (short)colSplit;
			paneRecord.Y = (short)rowSplit;
			paneRecord.TopRow = (short)topRow;
			paneRecord.LeftColumn = (short)leftmostColumn;
			if (rowSplit == 0)
			{
				paneRecord.TopRow = 0;
				paneRecord.ActivePane = 1;
			}
			else if (colSplit == 0)
			{
				paneRecord.LeftColumn = 0;
				paneRecord.ActivePane = 2;
			}
			else
			{
				paneRecord.ActivePane = 0;
			}
			this.records.Insert(num2 + 1, paneRecord);
			this.windowTwo.FreezePanes = true;
			this.windowTwo.FreezePanesNoSplit = true;
			SelectionRecord selectionRecord2 = (SelectionRecord)this.FindFirstRecordBySid(29);
			selectionRecord2.Pane = (byte)paneRecord.ActivePane;
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x0003059C File Offset: 0x0002E79C
		public void CreateSplitPane(int xSplitPos, int ySplitPos, int topRow, int leftmostColumn, PanePosition activePane)
		{
			int num = this.FindFirstRecordLocBySid(65);
			if (num != -1)
			{
				this.records.RemoveAt(num);
			}
			int num2 = this.FindFirstRecordLocBySid(574);
			PaneRecord paneRecord = new PaneRecord();
			paneRecord.X = (short)xSplitPos;
			paneRecord.Y = (short)ySplitPos;
			paneRecord.TopRow = (short)topRow;
			paneRecord.LeftColumn = (short)leftmostColumn;
			paneRecord.ActivePane = (short)activePane;
			this.records.Insert(num2 + 1, paneRecord);
			this.windowTwo.FreezePanes = false;
			this.windowTwo.FreezePanesNoSplit = false;
			SelectionRecord selectionRecord = (SelectionRecord)this.FindFirstRecordBySid(29);
			selectionRecord.Pane = 0;
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000C7A RID: 3194 RVA: 0x0003063C File Offset: 0x0002E83C
		public PaneInformation PaneInformation
		{
			get
			{
				PaneRecord paneRecord = (PaneRecord)this.FindFirstRecordBySid(65);
				if (paneRecord == null)
				{
					return null;
				}
				return new PaneInformation(paneRecord.X, paneRecord.Y, paneRecord.TopRow, paneRecord.LeftColumn, (byte)paneRecord.ActivePane, this.windowTwo.FreezePanes);
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000C7B RID: 3195 RVA: 0x0003068B File Offset: 0x0002E88B
		// (set) Token: 0x06000C7C RID: 3196 RVA: 0x00030693 File Offset: 0x0002E893
		public SelectionRecord Selection
		{
			get
			{
				return this.selection;
			}
			set
			{
				this.selection = value;
			}
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x0003069C File Offset: 0x0002E89C
		protected static PasswordRecord CreatePassword()
		{
			return new PasswordRecord(0);
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x000306B4 File Offset: 0x0002E8B4
		protected ProtectRecord CreateProtect()
		{
			return new ProtectRecord(false);
		}

		// Token: 0x06000C7F RID: 3199 RVA: 0x000306CC File Offset: 0x0002E8CC
		protected ObjectProtectRecord CreateObjectProtect()
		{
			return new ObjectProtectRecord
			{
				Protect = false
			};
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x000306E8 File Offset: 0x0002E8E8
		protected ScenarioProtectRecord CreateScenarioProtect()
		{
			return new ScenarioProtectRecord
			{
				Protect = false
			};
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000C81 RID: 3201 RVA: 0x00030703 File Offset: 0x0002E903
		public WorksheetProtectionBlock ProtectionBlock
		{
			get
			{
				return this._protectionBlock;
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000C82 RID: 3202 RVA: 0x0003070B File Offset: 0x0002E90B
		// (set) Token: 0x06000C83 RID: 3203 RVA: 0x00030718 File Offset: 0x0002E918
		public bool DisplayGridlines
		{
			get
			{
				return this.windowTwo.DisplayGridlines;
			}
			set
			{
				this.windowTwo.DisplayGridlines = value;
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000C84 RID: 3204 RVA: 0x00030726 File Offset: 0x0002E926
		// (set) Token: 0x06000C85 RID: 3205 RVA: 0x00030733 File Offset: 0x0002E933
		public bool DisplayFormulas
		{
			get
			{
				return this.windowTwo.DisplayFormulas;
			}
			set
			{
				this.windowTwo.DisplayFormulas = value;
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000C86 RID: 3206 RVA: 0x00030741 File Offset: 0x0002E941
		// (set) Token: 0x06000C87 RID: 3207 RVA: 0x0003074E File Offset: 0x0002E94E
		public bool DisplayRowColHeadings
		{
			get
			{
				return this.windowTwo.DisplayRowColHeadings;
			}
			set
			{
				this.windowTwo.DisplayRowColHeadings = value;
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000C88 RID: 3208 RVA: 0x0003075C File Offset: 0x0002E95C
		// (set) Token: 0x06000C89 RID: 3209 RVA: 0x00030764 File Offset: 0x0002E964
		public bool IsUncalced
		{
			get
			{
				return this._isUncalced;
			}
			set
			{
				this._isUncalced = value;
			}
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x00030770 File Offset: 0x0002E970
		public int AggregateDrawingRecords(DrawingManager2 drawingManager, bool CreateIfMissing)
		{
			int num = this.FindFirstRecordLocBySid(236);
			bool flag = num == -1;
			if (!flag)
			{
				EscherAggregate.CreateAggregate(this.records, num);
				return num;
			}
			if (!CreateIfMissing)
			{
				return -1;
			}
			EscherAggregate item = new EscherAggregate(true);
			num = this.FindFirstRecordLocBySid(9876);
			if (num == -1)
			{
				num = this.FindFirstRecordLocBySid(574);
			}
			else
			{
				this.Records.RemoveAt(num);
			}
			this.Records.Insert(num, item);
			return num;
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x000307E4 File Offset: 0x0002E9E4
		public void Preserialize()
		{
			foreach (object obj in this.Records)
			{
				RecordBase recordBase = (RecordBase)obj;
				if (recordBase is EscherAggregate)
				{
					int recordSize = recordBase.RecordSize;
				}
			}
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x00030828 File Offset: 0x0002EA28
		public void ShiftBreaks(PageBreakRecord breaks, short start, short stop, int count)
		{
			if (this.rowBreaks == null)
			{
				return;
			}
			IEnumerator enumerator = breaks.GetBreaksEnumerator();
			IList list = new ArrayList();
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				PageBreakRecord.Break @break = (PageBreakRecord.Break)obj;
				int main = @break.main;
				bool flag = main >= (int)start;
				bool flag2 = main <= (int)stop;
				if (flag && flag2)
				{
					list.Add(@break);
				}
			}
			foreach (object obj2 in list)
			{
				PageBreakRecord.Break break2 = (PageBreakRecord.Break)obj2;
				breaks.RemoveBreak(break2.main);
				breaks.AddBreak(break2.main + count, break2.subFrom, break2.subTo);
			}
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x000308D3 File Offset: 0x0002EAD3
		public void ShiftRowBreaks(int startingRow, int endingRow, int count)
		{
			this.ShiftBreaks(this.rowBreaks, (short)startingRow, (short)endingRow, (int)((short)count));
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x000308E7 File Offset: 0x0002EAE7
		public void ShiftColumnBreaks(short startingCol, short endingCol, short count)
		{
			this.ShiftBreaks(this.colBreaks, startingCol, endingCol, (int)count);
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x000308F8 File Offset: 0x0002EAF8
		public void SetColumnGroupCollapsed(int columnNumber, bool collapsed)
		{
			if (collapsed)
			{
				this._columnInfos.CollapseColumn(columnNumber);
				return;
			}
			this._columnInfos.ExpandColumn(columnNumber);
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000C90 RID: 3216 RVA: 0x00030916 File Offset: 0x0002EB16
		public RowRecordsAggregate RowsAggregate
		{
			get
			{
				return this._rowsAggregate;
			}
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x0003091E File Offset: 0x0002EB1E
		public void UpdateFormulasAfterCellShift(FormulaShifter shifter, int externSheetIndex)
		{
			this.RowsAggregate.UpdateFormulasAfterRowShift(shifter, externSheetIndex);
			if (this.condFormatting != null)
			{
				this.ConditionalFormattingTable.UpdateFormulasAfterCellShift(shifter, externSheetIndex);
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000C92 RID: 3218 RVA: 0x00030942 File Offset: 0x0002EB42
		public ConditionalFormattingTable ConditionalFormattingTable
		{
			get
			{
				if (this.condFormatting == null)
				{
					this.condFormatting = new ConditionalFormattingTable();
					RecordOrderer.AddNewSheetRecord(this.records, this.condFormatting);
				}
				return this.condFormatting;
			}
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x00030970 File Offset: 0x0002EB70
		public void VisitContainedRecords(RecordVisitor rv, int offset)
		{
			PositionTrackingVisitor positionTrackingVisitor = new PositionTrackingVisitor(rv, offset);
			bool flag = false;
			int num = offset;
			for (int i = 0; i < this.records.Count; i++)
			{
				RecordBase recordBase = this.records[i];
				if (recordBase is RecordAggregate)
				{
					RecordAggregate recordAggregate = (RecordAggregate)recordBase;
					recordAggregate.VisitContainedRecords(positionTrackingVisitor);
					num += recordAggregate.RecordSize;
				}
				else
				{
					if (recordBase is DefaultColWidthRecord)
					{
						((DefaultColWidthRecord)recordBase).offsetForFilePointer = num;
					}
					positionTrackingVisitor.VisitRecord((Record)recordBase);
					num += recordBase.RecordSize;
				}
				if (recordBase is BOFRecord && !flag)
				{
					flag = true;
					if (this._isUncalced)
					{
						UncalcedRecord uncalcedRecord = new UncalcedRecord();
						positionTrackingVisitor.VisitRecord(uncalcedRecord);
						num += uncalcedRecord.RecordSize;
					}
					if (this._rowsAggregate != null)
					{
						int sizeOfInitialSheetRecords = this.GetSizeOfInitialSheetRecords(i);
						int position = positionTrackingVisitor.Position;
						IndexRecord indexRecord = this._rowsAggregate.CreateIndexRecord(position, sizeOfInitialSheetRecords, 0);
						positionTrackingVisitor.VisitRecord(indexRecord);
						num += indexRecord.RecordSize;
					}
				}
			}
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x00030A74 File Offset: 0x0002EC74
		private int GetSizeOfInitialSheetRecords(int bofRecordIndex)
		{
			int num = 0;
			for (int i = bofRecordIndex + 1; i < this.records.Count; i++)
			{
				RecordBase recordBase = this.records[i];
				if (recordBase is RowRecordsAggregate)
				{
					break;
				}
				num += recordBase.RecordSize;
			}
			if (this._isUncalced)
			{
				num += UncalcedRecord.StaticRecordSize;
			}
			return num;
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x00030ACC File Offset: 0x0002ECCC
		public void GroupRowRange(int fromRow, int toRow, bool indent)
		{
			for (int i = fromRow; i <= toRow; i++)
			{
				RowRecord rowRecord = this.GetRow(i);
				if (rowRecord == null)
				{
					rowRecord = this.CreateRow(i);
					this.AddRow(rowRecord);
				}
				int num = (int)rowRecord.OutlineLevel;
				if (indent)
				{
					num++;
				}
				else
				{
					num--;
				}
				num = Math.Max(0, num);
				num = Math.Min(7, num);
				rowRecord.OutlineLevel = (short)num;
			}
			this.RecalcRowGutter();
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x00030B34 File Offset: 0x0002ED34
		private void RecalcRowGutter()
		{
			int num = 0;
			foreach (object obj in this._rowsAggregate)
			{
				RowRecord rowRecord = (RowRecord)obj;
				num = Math.Max((int)rowRecord.OutlineLevel, num);
			}
			GutsRecord gutsRecord = this.GetGutsRecord();
			if (gutsRecord == null)
			{
				gutsRecord = new GutsRecord();
				this.records.Add(gutsRecord);
			}
			gutsRecord.RowLevelMax = (short)(num + 1);
			gutsRecord.LeftRowGutter = (short)(29 + 12 * num);
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x00030BA6 File Offset: 0x0002EDA6
		public DataValidityTable GetOrCreateDataValidityTable()
		{
			if (this._dataValidityTable == null)
			{
				this._dataValidityTable = new DataValidityTable();
				RecordOrderer.AddNewSheetRecord(this.records, this._dataValidityTable);
			}
			return this._dataValidityTable;
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x00030BD4 File Offset: 0x0002EDD4
		public NoteRecord[] GetNoteRecords()
		{
			List<NoteRecord> list = new List<NoteRecord>();
			for (int i = this.records.Count - 1; i >= 0; i--)
			{
				RecordBase recordBase = this.records[i];
				if (recordBase is NoteRecord)
				{
					list.Add((NoteRecord)recordBase);
				}
			}
			if (list.Count < 1)
			{
				return NoteRecord.EMPTY_ARRAY;
			}
			NoteRecord[] array = new NoteRecord[list.Count];
			return list.ToArray();
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x00030C43 File Offset: 0x0002EE43
		public int GetColumnOutlineLevel(int columnIndex)
		{
			return this._columnInfos.GetOutlineLevel(columnIndex);
		}

		// Token: 0x040007DB RID: 2011
		private int preoffset;

		// Token: 0x040007DC RID: 2012
		protected int dimsloc = -1;

		// Token: 0x040007DD RID: 2013
		[NonSerialized]
		protected DimensionsRecord dims;

		// Token: 0x040007DE RID: 2014
		[NonSerialized]
		protected DefaultColWidthRecord defaultcolwidth = new DefaultColWidthRecord();

		// Token: 0x040007DF RID: 2015
		[NonSerialized]
		protected DefaultRowHeightRecord defaultrowheight = new DefaultRowHeightRecord();

		// Token: 0x040007E0 RID: 2016
		[NonSerialized]
		protected GridsetRecord gridset;

		// Token: 0x040007E1 RID: 2017
		[NonSerialized]
		protected PrintSetupRecord printSetup;

		// Token: 0x040007E2 RID: 2018
		[NonSerialized]
		protected HeaderRecord header;

		// Token: 0x040007E3 RID: 2019
		[NonSerialized]
		protected FooterRecord footer;

		// Token: 0x040007E4 RID: 2020
		[NonSerialized]
		protected PrintGridlinesRecord printGridlines;

		// Token: 0x040007E5 RID: 2021
		[NonSerialized]
		protected WindowTwoRecord windowTwo;

		// Token: 0x040007E6 RID: 2022
		[NonSerialized]
		protected MergeCellsRecord merged;

		// Token: 0x040007E7 RID: 2023
		[NonSerialized]
		private MergedCellsTable _mergedCellsTable;

		// Token: 0x040007E8 RID: 2024
		[NonSerialized]
		protected RowRecordsAggregate _rowsAggregate;

		// Token: 0x040007E9 RID: 2025
		[NonSerialized]
		private PageSettingsBlock _psBlock;

		// Token: 0x040007EA RID: 2026
		protected IMargin[] margins;

		// Token: 0x040007EB RID: 2027
		[NonSerialized]
		protected SelectionRecord selection;

		// Token: 0x040007EC RID: 2028
		[NonSerialized]
		internal ColumnInfoRecordsAggregate _columnInfos;

		// Token: 0x040007ED RID: 2029
		[NonSerialized]
		private DimensionsRecord _dimensions;

		// Token: 0x040007EE RID: 2030
		[NonSerialized]
		private DataValidityTable _dataValidityTable;

		// Token: 0x040007EF RID: 2031
		private IEnumerator rowRecEnumerator;

		// Token: 0x040007F0 RID: 2032
		protected int eofLoc;

		// Token: 0x040007F1 RID: 2033
		[NonSerialized]
		private GutsRecord _gutsRecord;

		// Token: 0x040007F2 RID: 2034
		[NonSerialized]
		protected PageBreakRecord rowBreaks;

		// Token: 0x040007F3 RID: 2035
		[NonSerialized]
		protected PageBreakRecord colBreaks;

		// Token: 0x040007F4 RID: 2036
		[NonSerialized]
		protected ConditionalFormattingTable condFormatting;

		// Token: 0x040007F5 RID: 2037
		[NonSerialized]
		protected SheetExtRecord sheetext;

		// Token: 0x040007F6 RID: 2038
		protected List<RecordBase> records;

		// Token: 0x040007F7 RID: 2039
		protected bool _isUncalced;

		// Token: 0x040007F8 RID: 2040
		[NonSerialized]
		private WorksheetProtectionBlock _protectionBlock = new WorksheetProtectionBlock();

		// Token: 0x02000192 RID: 402
		private class RecordCloner : RecordVisitor
		{
			// Token: 0x06000C9A RID: 3226 RVA: 0x00030C51 File Offset: 0x0002EE51
			public RecordCloner(IList destList)
			{
				this._destList = destList;
			}

			// Token: 0x06000C9B RID: 3227 RVA: 0x00030C60 File Offset: 0x0002EE60
			public void VisitRecord(Record r)
			{
				this._destList.Add(r.Clone());
			}

			// Token: 0x040007F9 RID: 2041
			private IList _destList;
		}

		// Token: 0x02000193 RID: 403
		private class RecordVisitor1 : RecordVisitor
		{
			// Token: 0x06000C9C RID: 3228 RVA: 0x00030C74 File Offset: 0x0002EE74
			public RecordVisitor1(List<RecordBase> recs)
			{
				this._records = recs;
			}

			// Token: 0x06000C9D RID: 3229 RVA: 0x00030C83 File Offset: 0x0002EE83
			public void VisitRecord(Record r)
			{
				this._records.Add(r);
			}

			// Token: 0x040007FA RID: 2042
			private List<RecordBase> _records;
		}
	}
}
