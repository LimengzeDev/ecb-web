using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Aggregates;
using NPOI.HSSF.Record.Formula;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace NPOI.HSSF.Model
{
	// Token: 0x02000151 RID: 337
	[Serializable]
	public class InternalSheet : Model, IDisposable
	{
		// Token: 0x06000C2A RID: 3114 RVA: 0x0001DB84 File Offset: 0x0001BD84
		public void Dispose()
		{
			if (this._mergedCellsTable != null)
			{
				this._mergedCellsTable.Dispose();
			}
			if (this._rowsAggregate != null)
			{
				this._rowsAggregate.Dispose();
			}
			if (this._dataValidityTable != null)
			{
				this._dataValidityTable.Dispose();
			}
			if (this._psBlock != null)
			{
				this._psBlock.Dispose();
			}
			if (this.condFormatting != null)
			{
				this.condFormatting.Dispose();
			}
		}

		// Token: 0x06000C2B RID: 3115 RVA: 0x0001DBF0 File Offset: 0x0001BDF0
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
					Record item = (Record)((Record)recordBase).Clone();
					list.Add(item);
				}
			}
			return InternalSheet.CreateSheet(new RecordStream(list, 0));
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x0001DC70 File Offset: 0x0001BE70
		public CellValueRecordInterface[] GetValueRecords()
		{
			return this._rowsAggregate.GetValueRecords();
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000C2D RID: 3117 RVA: 0x0001DC7D File Offset: 0x0001BE7D
		public WindowTwoRecord WindowTwo
		{
			get
			{
				return this.windowTwo;
			}
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x0001DC85 File Offset: 0x0001BE85
		public static InternalSheet CreateSheet(RecordStream rs)
		{
			return new InternalSheet(rs);
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x0001DC90 File Offset: 0x0001BE90
		private InternalSheet(RecordStream rs)
		{
			this._mergedCellsTable = new MergedCellsTable();
			RowRecordsAggregate rowRecordsAggregate = null;
			this.records = new List<RecordBase>(128);
			int num = 0;
			int num2 = -1;
			while (rs.HasNext())
			{
				int num3 = rs.PeekNextSid();
				if (num3 == 432)
				{
					this.condFormatting = new ConditionalFormattingTable(rs);
					this.records.Add(this.condFormatting);
				}
				else if (num3 == 125)
				{
					this._columnInfos = new ColumnInfoRecordsAggregate(rs);
					this.records.Add(this._columnInfos);
				}
				else if (num3 == 434)
				{
					this._dataValidityTable = new DataValidityTable(rs);
					this.records.Add(this._dataValidityTable);
				}
				else if (RecordOrderer.IsRowBlockRecord(num3) && num == 1)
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
				else if (PageSettingsBlock.IsComponentRecord(num3))
				{
					PageSettingsBlock pageSettingsBlock = new PageSettingsBlock(rs);
					if (num == 1 && this._psBlock == null)
					{
						this._psBlock = pageSettingsBlock;
					}
					this.records.Add(pageSettingsBlock);
				}
				else if (WorksheetProtectionBlock.IsComponentRecord(num3))
				{
					this._protectionBlock.AddRecords(rs);
				}
				else if (num3 == 229)
				{
					this._mergedCellsTable.Read(rs);
				}
				else
				{
					Record next = rs.GetNext();
					if (num3 != 523)
					{
						if (num3 == 94)
						{
							this._isUncalced = true;
						}
						else
						{
							if (num3 == 2057)
							{
								num++;
							}
							else if (num3 == 10)
							{
								num--;
								if (num == 0)
								{
									this.records.Add(next);
									break;
								}
							}
							else if (num3 == 512)
							{
								if (this._columnInfos == null)
								{
									this._columnInfos = new ColumnInfoRecordsAggregate();
									this.records.Add(this._columnInfos);
								}
								this._dimensions = (DimensionsRecord)next;
								num2 = this.records.Count;
							}
							else if (num3 == 85)
							{
								this.defaultcolwidth = (DefaultColWidthRecord)next;
							}
							else if (num3 == 549)
							{
								this.defaultrowheight = (DefaultRowHeightRecord)next;
							}
							else if (num3 == 43)
							{
								this.printGridlines = (PrintGridlinesRecord)next;
							}
							else if (num3 == 130)
							{
								this.gridset = (GridsetRecord)next;
							}
							else if (num3 == 29)
							{
								this.selection = (SelectionRecord)next;
							}
							else if (num3 == 574)
							{
								this.windowTwo = (WindowTwoRecord)next;
							}
							else if (num3 == 18)
							{
								this.protect = (ProtectRecord)next;
							}
							else if (num3 == 99)
							{
								this.objprotect = (ObjectProtectRecord)next;
							}
							else if (num3 == 221)
							{
								this.scenprotect = (ScenarioProtectRecord)next;
							}
							else if (num3 == 19)
							{
								this.password = (PasswordRecord)next;
							}
							else if (num3 == 2146)
							{
								this.sheetext = (SheetExtRecord)next;
							}
							this.records.Add(next);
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
				num2 = this.FindFirstRecordLocBySid(574);
				this._dimensions = rowRecordsAggregate.CreateDimensions();
				this.records.Insert(num2, this._dimensions);
			}
			if (rowRecordsAggregate == null)
			{
				rowRecordsAggregate = new RowRecordsAggregate();
				this.records.Insert(num2 + 1, rowRecordsAggregate);
			}
			this._rowsAggregate = rowRecordsAggregate;
			RecordOrderer.AddNewSheetRecord(this.records, this._mergedCellsTable);
			RecordOrderer.AddNewSheetRecord(this.records, this._protectionBlock);
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x0001E05A File Offset: 0x0001C25A
		public static InternalSheet CreateSheet()
		{
			return new InternalSheet();
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x0001E064 File Offset: 0x0001C264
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

		// Token: 0x06000C32 RID: 3122 RVA: 0x0001E2BC File Offset: 0x0001C4BC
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

		// Token: 0x06000C33 RID: 3123 RVA: 0x0001E368 File Offset: 0x0001C568
		public void RemoveMergedRegion(int index)
		{
			MergedCellsTable mergedRecords = this.MergedRecords;
			if (index >= mergedRecords.NumberOfMergedRegions)
			{
				return;
			}
			mergedRecords.Remove(index);
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000C34 RID: 3124 RVA: 0x0001E38D File Offset: 0x0001C58D
		public ColumnInfoRecordsAggregate ColumnInfos
		{
			get
			{
				return this._columnInfos;
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000C35 RID: 3125 RVA: 0x0001E395 File Offset: 0x0001C595
		private MergedCellsTable MergedRecords
		{
			get
			{
				return this._mergedCellsTable;
			}
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x0001E3A0 File Offset: 0x0001C5A0
		public CellRangeAddress GetMergedRegionAt(int index)
		{
			MergedCellsTable mergedRecords = this.MergedRecords;
			if (index >= mergedRecords.NumberOfMergedRegions)
			{
				return null;
			}
			return mergedRecords.Get(index);
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06000C37 RID: 3127 RVA: 0x0001E3C6 File Offset: 0x0001C5C6
		public int NumMergedRegions
		{
			get
			{
				return this.MergedRecords.NumberOfMergedRegions;
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000C38 RID: 3128 RVA: 0x0001E3D3 File Offset: 0x0001C5D3
		public int NumConditionalFormattings
		{
			get
			{
				return this.condFormatting.Count;
			}
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x0001E3E0 File Offset: 0x0001C5E0
		public void SetDimensions(int firstrow, short firstcol, int lastrow, short lastcol)
		{
			this.dims.FirstCol = (int)firstcol;
			this.dims.FirstRow = firstrow;
			this.dims.LastCol = (int)lastcol;
			this.dims.LastRow = lastrow;
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000C3A RID: 3130 RVA: 0x0001E413 File Offset: 0x0001C613
		// (set) Token: 0x06000C3B RID: 3131 RVA: 0x0001E41B File Offset: 0x0001C61B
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

		// Token: 0x06000C3C RID: 3132 RVA: 0x0001E424 File Offset: 0x0001C624
		public RowRecord CreateRow(int row)
		{
			return RowRecordsAggregate.CreateRow(row);
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x0001E42C File Offset: 0x0001C62C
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

		// Token: 0x06000C3E RID: 3134 RVA: 0x0001E460 File Offset: 0x0001C660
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

		// Token: 0x06000C3F RID: 3135 RVA: 0x0001E494 File Offset: 0x0001C694
		public BlankRecord CreateBlank(int row, short col)
		{
			return new BlankRecord
			{
				Row = row,
				Column = (int)col,
				XFIndex = 15
			};
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x0001E4C0 File Offset: 0x0001C6C0
		public void AddValueRecord(int row, CellValueRecordInterface col)
		{
			DimensionsRecord dimensions = this._dimensions;
			if (col.Column > dimensions.LastCol)
			{
				dimensions.LastCol = (int)((short)(col.Column + 1));
			}
			if (col.Column < dimensions.FirstCol)
			{
				dimensions.FirstCol = col.Column;
			}
			this._rowsAggregate.InsertCell(col);
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x0001E517 File Offset: 0x0001C717
		public void RemoveValueRecord(int row, CellValueRecordInterface col)
		{
			this._rowsAggregate.RemoveCell(col);
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x0001E525 File Offset: 0x0001C725
		public void ReplaceValueRecord(CellValueRecordInterface newval)
		{
			this._rowsAggregate.RemoveCell(newval);
			this._rowsAggregate.InsertCell(newval);
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x0001E540 File Offset: 0x0001C740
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

		// Token: 0x06000C44 RID: 3140 RVA: 0x0001E5B7 File Offset: 0x0001C7B7
		public void RemoveRow(RowRecord row)
		{
			this._rowsAggregate.RemoveRow(row);
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000C45 RID: 3141 RVA: 0x0001E5C5 File Offset: 0x0001C7C5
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

		// Token: 0x06000C46 RID: 3142 RVA: 0x0001E5FF File Offset: 0x0001C7FF
		public RowRecord GetRow(int rownum)
		{
			return this._rowsAggregate.GetRow(rownum);
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06000C47 RID: 3143 RVA: 0x0001E60D File Offset: 0x0001C80D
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

		// Token: 0x06000C48 RID: 3144 RVA: 0x0001E63C File Offset: 0x0001C83C
		public static Record CreateBOF()
		{
			return new BOFRecord
			{
				Version = 1536,
				Type = 16,
				Build = 3515,
				BuildYear = 1996,
				HistoryBitMask = 193,
				RequiredVersion = 6
			};
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x0001E68C File Offset: 0x0001C88C
		protected Record CreateIndex()
		{
			return new IndexRecord
			{
				FirstRow = 0,
				LastRowAdd1 = 0
			};
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x0001E6B0 File Offset: 0x0001C8B0
		protected Record CreateCalcMode()
		{
			CalcModeRecord calcModeRecord = new CalcModeRecord();
			calcModeRecord.SetCalcMode(1);
			return calcModeRecord;
		}

		// Token: 0x06000C4B RID: 3147 RVA: 0x0001E6CC File Offset: 0x0001C8CC
		protected Record CreateCalcCount()
		{
			return new CalcCountRecord
			{
				Iterations = 100
			};
		}

		// Token: 0x06000C4C RID: 3148 RVA: 0x0001E6E8 File Offset: 0x0001C8E8
		protected Record CreateRefMode()
		{
			return new RefModeRecord
			{
				Mode = 1
			};
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x0001E704 File Offset: 0x0001C904
		protected Record CreateIteration()
		{
			return new IterationRecord
			{
				Iteration = false
			};
		}

		// Token: 0x06000C4E RID: 3150 RVA: 0x0001E720 File Offset: 0x0001C920
		protected Record CreateDelta()
		{
			return new DeltaRecord
			{
				MaxChange = 0.001
			};
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x0001E744 File Offset: 0x0001C944
		protected Record CreateSaveRecalc()
		{
			return new SaveRecalcRecord
			{
				Recalc = true
			};
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x0001E760 File Offset: 0x0001C960
		protected Record CreatePrintHeaders()
		{
			return new PrintHeadersRecord
			{
				PrintHeaders = false
			};
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x0001E77C File Offset: 0x0001C97C
		protected PrintGridlinesRecord CreatePrintGridlines()
		{
			return new PrintGridlinesRecord
			{
				PrintGridlines = false
			};
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x0001E798 File Offset: 0x0001C998
		protected GridsetRecord CreateGridset()
		{
			return new GridsetRecord
			{
				Gridset = true
			};
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x0001E7B4 File Offset: 0x0001C9B4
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

		// Token: 0x06000C54 RID: 3156 RVA: 0x0001E7E4 File Offset: 0x0001C9E4
		protected DefaultRowHeightRecord CreateDefaultRowHeight()
		{
			return new DefaultRowHeightRecord
			{
				OptionFlags = 0,
				RowHeight = 255
			};
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x0001E80C File Offset: 0x0001CA0C
		protected Record CreateWSBool()
		{
			return new WSBoolRecord
			{
				WSBool1 = 4,
				WSBool2 = 193
			};
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x0001E834 File Offset: 0x0001CA34
		protected Record CreateHCenter()
		{
			return new HCenterRecord
			{
				HCenter = false
			};
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x0001E850 File Offset: 0x0001CA50
		protected Record CreateVCenter()
		{
			return new VCenterRecord
			{
				VCenter = false
			};
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x0001E86C File Offset: 0x0001CA6C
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

		// Token: 0x06000C59 RID: 3161 RVA: 0x0001E8E8 File Offset: 0x0001CAE8
		protected DefaultColWidthRecord CreateDefaultColWidth()
		{
			return new DefaultColWidthRecord
			{
				ColWidth = 8
			};
		}

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000C5A RID: 3162 RVA: 0x0001E903 File Offset: 0x0001CB03
		// (set) Token: 0x06000C5B RID: 3163 RVA: 0x0001E910 File Offset: 0x0001CB10
		public int DefaultColumnWidth
		{
			get
			{
				return (int)this.defaultcolwidth.ColWidth;
			}
			set
			{
				this.defaultcolwidth.ColWidth = (short)value;
			}
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000C5C RID: 3164 RVA: 0x0001E91F File Offset: 0x0001CB1F
		// (set) Token: 0x06000C5D RID: 3165 RVA: 0x0001E92C File Offset: 0x0001CB2C
		public short DefaultRowHeight
		{
			get
			{
				return this.defaultrowheight.RowHeight;
			}
			set
			{
				this.defaultrowheight.RowHeight = value;
			}
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x0001E93C File Offset: 0x0001CB3C
		public int GetColumnWidth(int columnIndex)
		{
			ColumnInfoRecord columnInfoRecord = this._columnInfos.FindColumnInfo(columnIndex);
			if (columnInfoRecord != null)
			{
				return columnInfoRecord.ColumnWidth;
			}
			return (int)(256 * this.defaultcolwidth.ColWidth);
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x0001E974 File Offset: 0x0001CB74
		public short GetXFIndexForColAt(short columnIndex)
		{
			ColumnInfoRecord columnInfoRecord = this._columnInfos.FindColumnInfo((int)columnIndex);
			if (columnInfoRecord != null)
			{
				return (short)columnInfoRecord.XFIndex;
			}
			return 15;
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x0001E99C File Offset: 0x0001CB9C
		public void SetColumnWidth(int column, int width)
		{
			this.SetColumn(column, null, new int?(width), null, null, null);
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x0001E9DC File Offset: 0x0001CBDC
		public bool IsColumnHidden(int columnIndex)
		{
			ColumnInfoRecord columnInfoRecord = this._columnInfos.FindColumnInfo(columnIndex);
			return columnInfoRecord != null && columnInfoRecord.IsHidden;
		}

		// Token: 0x06000C62 RID: 3170 RVA: 0x0001EA04 File Offset: 0x0001CC04
		public void SetColumnHidden(int column, bool hidden)
		{
			this.SetColumn(column, null, null, null, new bool?(hidden), null);
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x0001EA44 File Offset: 0x0001CC44
		public void SetDefaultColumnStyle(int column, int styleIndex)
		{
			this.SetColumn(column, new short?((short)styleIndex), null, null, null, null);
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x0001EA83 File Offset: 0x0001CC83
		public void SetColumn(int column, int width, int level, bool hidden, bool collapsed)
		{
			this._columnInfos.SetColumn(column, new short?(0), new int?(width), new int?(level), new bool?(hidden), new bool?(collapsed));
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x0001EAB1 File Offset: 0x0001CCB1
		public void SetColumn(int column, short? xfStyle, int? width, int? level, bool? hidden, bool? collapsed)
		{
			this._columnInfos.SetColumn(column, xfStyle, width, level, hidden, collapsed);
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x0001EAC8 File Offset: 0x0001CCC8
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

		// Token: 0x06000C67 RID: 3175 RVA: 0x0001EB00 File Offset: 0x0001CD00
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

		// Token: 0x06000C68 RID: 3176 RVA: 0x0001EB54 File Offset: 0x0001CD54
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

		// Token: 0x06000C69 RID: 3177 RVA: 0x0001EB84 File Offset: 0x0001CD84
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

		// Token: 0x06000C6A RID: 3178 RVA: 0x0001EBC7 File Offset: 0x0001CDC7
		private static SelectionRecord CreateSelection()
		{
			return new SelectionRecord(0, 0);
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000C6B RID: 3179 RVA: 0x0001EBD0 File Offset: 0x0001CDD0
		// (set) Token: 0x06000C6C RID: 3180 RVA: 0x0001EBE7 File Offset: 0x0001CDE7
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

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000C6D RID: 3181 RVA: 0x0001EBFD File Offset: 0x0001CDFD
		// (set) Token: 0x06000C6E RID: 3182 RVA: 0x0001EC14 File Offset: 0x0001CE14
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

		// Token: 0x06000C6F RID: 3183 RVA: 0x0001EC2A File Offset: 0x0001CE2A
		public void SetActiveCell(int row, int column)
		{
			this.SetActiveCellRange(row, row, column, column);
		}

		// Token: 0x06000C70 RID: 3184 RVA: 0x0001EC38 File Offset: 0x0001CE38
		public void SetActiveCellRange(int firstRow, int lastRow, int firstColumn, int lastColumn)
		{
			this.SetActiveCellRange(new List<CellRangeAddress8Bit>
			{
				new CellRangeAddress8Bit(firstRow, lastRow, firstColumn, lastColumn)
			}, 0, firstRow, firstColumn);
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x0001EC65 File Offset: 0x0001CE65
		public void SetActiveCellRange(List<CellRangeAddress8Bit> cellranges, int activeRange, int activeRow, int activeColumn)
		{
			this.selection.ActiveCellCol = activeColumn;
			this.selection.ActiveCellRow = activeRow;
			this.selection.ActiveCellRef = activeRange;
			this.selection.CellReferences = cellranges.ToArray();
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000C72 RID: 3186 RVA: 0x0001EC9D File Offset: 0x0001CE9D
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

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000C73 RID: 3187 RVA: 0x0001ECB4 File Offset: 0x0001CEB4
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

		// Token: 0x06000C74 RID: 3188 RVA: 0x0001ECCB File Offset: 0x0001CECB
		protected Record CreateEOF()
		{
			return new EOFRecord();
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000C75 RID: 3189 RVA: 0x0001ECD2 File Offset: 0x0001CED2
		public IList Records
		{
			get
			{
				return this.records;
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000C76 RID: 3190 RVA: 0x0001ECDA File Offset: 0x0001CEDA
		public GridsetRecord GridsetRecord
		{
			get
			{
				return this.gridset;
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000C77 RID: 3191 RVA: 0x0001ECE4 File Offset: 0x0001CEE4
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

		// Token: 0x06000C78 RID: 3192 RVA: 0x0001ED1C File Offset: 0x0001CF1C
		public Record FindFirstRecordBySid(short sid)
		{
			int num = this.FindFirstRecordLocBySid(sid);
			if (num < 0)
			{
				return null;
			}
			return (Record)this.records[num];
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x0001ED48 File Offset: 0x0001CF48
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

		// Token: 0x06000C7A RID: 3194 RVA: 0x0001ED90 File Offset: 0x0001CF90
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

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000C7B RID: 3195 RVA: 0x0001EDDD File Offset: 0x0001CFDD
		// (set) Token: 0x06000C7C RID: 3196 RVA: 0x0001EDE5 File Offset: 0x0001CFE5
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

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000C7D RID: 3197 RVA: 0x0001EDEE File Offset: 0x0001CFEE
		// (set) Token: 0x06000C7E RID: 3198 RVA: 0x0001EDFB File Offset: 0x0001CFFB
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

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000C7F RID: 3199 RVA: 0x0001EE09 File Offset: 0x0001D009
		// (set) Token: 0x06000C80 RID: 3200 RVA: 0x0001EE16 File Offset: 0x0001D016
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

		// Token: 0x06000C81 RID: 3201 RVA: 0x0001EE3D File Offset: 0x0001D03D
		public WindowTwoRecord GetWindowTwo()
		{
			return this.windowTwo;
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000C82 RID: 3202 RVA: 0x0001EE45 File Offset: 0x0001D045
		// (set) Token: 0x06000C83 RID: 3203 RVA: 0x0001EE4D File Offset: 0x0001D04D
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

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000C84 RID: 3204 RVA: 0x0001EE56 File Offset: 0x0001D056
		// (set) Token: 0x06000C85 RID: 3205 RVA: 0x0001EE5E File Offset: 0x0001D05E
		public ProtectRecord Protect
		{
			get
			{
				return this.protect;
			}
			set
			{
				this.protect = value;
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000C86 RID: 3206 RVA: 0x0001EE67 File Offset: 0x0001D067
		// (set) Token: 0x06000C87 RID: 3207 RVA: 0x0001EE6F File Offset: 0x0001D06F
		public PasswordRecord Password
		{
			get
			{
				return this.password;
			}
			set
			{
				this.password = value;
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000C88 RID: 3208 RVA: 0x0001EE78 File Offset: 0x0001D078
		// (set) Token: 0x06000C89 RID: 3209 RVA: 0x0001EE80 File Offset: 0x0001D080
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

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000C8A RID: 3210 RVA: 0x0001EE8C File Offset: 0x0001D08C
		// (set) Token: 0x06000C8B RID: 3211 RVA: 0x0001EED6 File Offset: 0x0001D0D6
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

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000C8C RID: 3212 RVA: 0x0001EEE7 File Offset: 0x0001D0E7
		// (set) Token: 0x06000C8D RID: 3213 RVA: 0x0001EEEF File Offset: 0x0001D0EF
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

		// Token: 0x06000C8E RID: 3214 RVA: 0x0001EEF8 File Offset: 0x0001D0F8
		public void SetSelected(bool sel)
		{
			this.windowTwo.IsSelected = sel;
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x0001EF08 File Offset: 0x0001D108
		public void CreateFreezePane(int colSplit, int rowSplit, int topRow, int leftmostColumn)
		{
			int num = this.FindFirstRecordLocBySid(65);
			if (num != -1)
			{
				this.records.RemoveAt(num);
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
				paneRecord.LeftColumn = 64;
				paneRecord.ActivePane = 2;
			}
			else
			{
				paneRecord.ActivePane = 0;
			}
			this.records.Insert(num2 + 1, paneRecord);
			this.windowTwo.FreezePanes = true;
			this.windowTwo.FreezePanesNoSplit = true;
			SelectionRecord selectionRecord = (SelectionRecord)this.FindFirstRecordBySid(29);
			selectionRecord.Pane = (byte)paneRecord.ActivePane;
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x0001EFD4 File Offset: 0x0001D1D4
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

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000C91 RID: 3217 RVA: 0x0001F074 File Offset: 0x0001D274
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

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000C92 RID: 3218 RVA: 0x0001F0C3 File Offset: 0x0001D2C3
		// (set) Token: 0x06000C93 RID: 3219 RVA: 0x0001F0CB File Offset: 0x0001D2CB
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

		// Token: 0x06000C94 RID: 3220 RVA: 0x0001F0D4 File Offset: 0x0001D2D4
		protected ObjectProtectRecord CreateObjectProtect()
		{
			return new ObjectProtectRecord
			{
				Protect = false
			};
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x0001F0F0 File Offset: 0x0001D2F0
		protected ScenarioProtectRecord CreateScenarioProtect()
		{
			return new ScenarioProtectRecord
			{
				Protect = false
			};
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000C96 RID: 3222 RVA: 0x0001F10B File Offset: 0x0001D30B
		public WorksheetProtectionBlock ProtectionBlock
		{
			get
			{
				return this._protectionBlock;
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000C97 RID: 3223 RVA: 0x0001F113 File Offset: 0x0001D313
		// (set) Token: 0x06000C98 RID: 3224 RVA: 0x0001F120 File Offset: 0x0001D320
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

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000C99 RID: 3225 RVA: 0x0001F12E File Offset: 0x0001D32E
		// (set) Token: 0x06000C9A RID: 3226 RVA: 0x0001F13B File Offset: 0x0001D33B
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

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000C9B RID: 3227 RVA: 0x0001F149 File Offset: 0x0001D349
		// (set) Token: 0x06000C9C RID: 3228 RVA: 0x0001F156 File Offset: 0x0001D356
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

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000C9D RID: 3229 RVA: 0x0001F164 File Offset: 0x0001D364
		// (set) Token: 0x06000C9E RID: 3230 RVA: 0x0001F16C File Offset: 0x0001D36C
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

		// Token: 0x06000C9F RID: 3231 RVA: 0x0001F178 File Offset: 0x0001D378
		public int AggregateDrawingRecords(DrawingManager2 drawingManager, bool CreateIfMissing)
		{
			int num = this.FindFirstRecordLocBySid(236);
			bool flag = num == -1;
			if (!flag)
			{
				IList list = this.Records;
				EscherAggregate value = EscherAggregate.CreateAggregate(list, num, drawingManager);
				int num2 = num;
				while (num + 1 < list.Count && list[num] is DrawingRecord && list[num + 1] is ObjRecord)
				{
					num += 2;
				}
				int num3 = num - 1;
				for (int i = 0; i < num3 - num2 + 1; i++)
				{
					list.RemoveAt(num2);
				}
				list.Insert(num2, value);
				return num2;
			}
			if (!CreateIfMissing)
			{
				return -1;
			}
			EscherAggregate value2 = new EscherAggregate(drawingManager);
			num = this.FindFirstRecordLocBySid(9876);
			if (num == -1)
			{
				num = this.FindFirstRecordLocBySid(574);
			}
			else
			{
				this.Records.RemoveAt(num);
			}
			this.Records.Insert(num, value2);
			return num;
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x0001F250 File Offset: 0x0001D450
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

		// Token: 0x06000CA1 RID: 3233 RVA: 0x0001F290 File Offset: 0x0001D490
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

		// Token: 0x06000CA2 RID: 3234 RVA: 0x0001F33B File Offset: 0x0001D53B
		public void ShiftRowBreaks(int startingRow, int endingRow, int count)
		{
			this.ShiftBreaks(this.rowBreaks, (short)startingRow, (short)endingRow, (int)((short)count));
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x0001F34F File Offset: 0x0001D54F
		public void ShiftColumnBreaks(short startingCol, short endingCol, short count)
		{
			this.ShiftBreaks(this.colBreaks, startingCol, endingCol, (int)count);
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x0001F360 File Offset: 0x0001D560
		public void SetColumnGroupCollapsed(int columnNumber, bool collapsed)
		{
			if (collapsed)
			{
				this._columnInfos.CollapseColumn(columnNumber);
				return;
			}
			this._columnInfos.ExpandColumn(columnNumber);
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000CA5 RID: 3237 RVA: 0x0001F37E File Offset: 0x0001D57E
		public RowRecordsAggregate RowsAggregate
		{
			get
			{
				return this._rowsAggregate;
			}
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x0001F386 File Offset: 0x0001D586
		public void UpdateFormulasAfterCellShift(FormulaShifter shifter, int externSheetIndex)
		{
			this.RowsAggregate.UpdateFormulasAfterRowShift(shifter, externSheetIndex);
			if (this.condFormatting != null)
			{
				this.ConditionalFormattingTable.UpdateFormulasAfterCellShift(shifter, externSheetIndex);
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000CA7 RID: 3239 RVA: 0x0001F3AA File Offset: 0x0001D5AA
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

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06000CA8 RID: 3240 RVA: 0x0001F3D8 File Offset: 0x0001D5D8
		public bool[] IsProtected
		{
			get
			{
				return new bool[]
				{
					this.protect != null && this.protect.Protect,
					this.objprotect != null && this.objprotect.Protect,
					this.scenprotect != null && this.scenprotect.Protect
				};
			}
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x0001F438 File Offset: 0x0001D638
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

		// Token: 0x06000CAA RID: 3242 RVA: 0x0001F53C File Offset: 0x0001D73C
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

		// Token: 0x06000CAB RID: 3243 RVA: 0x0001F594 File Offset: 0x0001D794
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

		// Token: 0x06000CAC RID: 3244 RVA: 0x0001F5FC File Offset: 0x0001D7FC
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

		// Token: 0x06000CAD RID: 3245 RVA: 0x0001F670 File Offset: 0x0001D870
		public DataValidityTable GetOrCreateDataValidityTable()
		{
			if (this._dataValidityTable == null)
			{
				DataValidityTable dataValidityTable = new DataValidityTable();
				RecordOrderer.AddNewSheetRecord(this.records, dataValidityTable);
				this._dataValidityTable = dataValidityTable;
			}
			return this._dataValidityTable;
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x0001F6A4 File Offset: 0x0001D8A4
		public NoteRecord[] GetNoteRecords()
		{
			ArrayList arrayList = new ArrayList();
			for (int i = this.records.Count - 1; i >= 0; i--)
			{
				RecordBase recordBase = this.records[i];
				if (recordBase is NoteRecord)
				{
					arrayList.Add((NoteRecord)recordBase);
				}
			}
			if (arrayList.Count < 1)
			{
				return NoteRecord.EMPTY_ARRAY;
			}
			NoteRecord[] array = new NoteRecord[arrayList.Count];
			return (NoteRecord[])arrayList.ToArray(typeof(NoteRecord));
		}

		// Token: 0x0400048F RID: 1167
		private int preoffset;

		// Token: 0x04000490 RID: 1168
		protected int dimsloc = -1;

		// Token: 0x04000491 RID: 1169
		protected DimensionsRecord dims;

		// Token: 0x04000492 RID: 1170
		protected DefaultColWidthRecord defaultcolwidth;

		// Token: 0x04000493 RID: 1171
		protected DefaultRowHeightRecord defaultrowheight;

		// Token: 0x04000494 RID: 1172
		protected GridsetRecord gridset;

		// Token: 0x04000495 RID: 1173
		protected PrintSetupRecord printSetup;

		// Token: 0x04000496 RID: 1174
		protected HeaderRecord header;

		// Token: 0x04000497 RID: 1175
		protected FooterRecord footer;

		// Token: 0x04000498 RID: 1176
		protected PrintGridlinesRecord printGridlines;

		// Token: 0x04000499 RID: 1177
		protected WindowTwoRecord windowTwo;

		// Token: 0x0400049A RID: 1178
		protected MergeCellsRecord merged;

		// Token: 0x0400049B RID: 1179
		private MergedCellsTable _mergedCellsTable;

		// Token: 0x0400049C RID: 1180
		protected RowRecordsAggregate _rowsAggregate;

		// Token: 0x0400049D RID: 1181
		private PageSettingsBlock _psBlock;

		// Token: 0x0400049E RID: 1182
		protected Margin[] margins;

		// Token: 0x0400049F RID: 1183
		protected SelectionRecord selection;

		// Token: 0x040004A0 RID: 1184
		public ColumnInfoRecordsAggregate _columnInfos;

		// Token: 0x040004A1 RID: 1185
		private DimensionsRecord _dimensions;

		// Token: 0x040004A2 RID: 1186
		private DataValidityTable _dataValidityTable;

		// Token: 0x040004A3 RID: 1187
		private IEnumerator rowRecEnumerator;

		// Token: 0x040004A4 RID: 1188
		protected int eofLoc;

		// Token: 0x040004A5 RID: 1189
		private GutsRecord _gutsRecord;

		// Token: 0x040004A6 RID: 1190
		protected ProtectRecord protect;

		// Token: 0x040004A7 RID: 1191
		protected PageBreakRecord rowBreaks;

		// Token: 0x040004A8 RID: 1192
		protected PageBreakRecord colBreaks;

		// Token: 0x040004A9 RID: 1193
		protected ObjectProtectRecord objprotect;

		// Token: 0x040004AA RID: 1194
		protected ScenarioProtectRecord scenprotect;

		// Token: 0x040004AB RID: 1195
		protected PasswordRecord password;

		// Token: 0x040004AC RID: 1196
		protected ConditionalFormattingTable condFormatting;

		// Token: 0x040004AD RID: 1197
		protected SheetExtRecord sheetext;

		// Token: 0x040004AE RID: 1198
		protected List<RecordBase> records;

		// Token: 0x040004AF RID: 1199
		protected bool _isUncalced;

		// Token: 0x040004B0 RID: 1200
		private WorksheetProtectionBlock _protectionBlock = new WorksheetProtectionBlock();

		// Token: 0x02000152 RID: 338
		private class RecordCloner : RecordVisitor
		{
			// Token: 0x06000CAF RID: 3247 RVA: 0x0001F723 File Offset: 0x0001D923
			public RecordCloner(IList destList)
			{
				this._destList = destList;
			}

			// Token: 0x06000CB0 RID: 3248 RVA: 0x0001F732 File Offset: 0x0001D932
			public void VisitRecord(Record r)
			{
				this._destList.Add(r.Clone());
			}

			// Token: 0x040004B1 RID: 1201
			private IList _destList;
		}
	}
}
