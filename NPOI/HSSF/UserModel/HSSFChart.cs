using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Chart;
using NPOI.SS.Formula.PTG;
using NPOI.SS.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020002D3 RID: 723
	public class HSSFChart
	{
		// Token: 0x06001BCA RID: 7114 RVA: 0x00061408 File Offset: 0x0005F608
		private HSSFChart(HSSFSheet sheet, ChartRecord chartRecord)
		{
			this.chartRecord = chartRecord;
			this.sheet = sheet;
		}

		// Token: 0x06001BCB RID: 7115 RVA: 0x00061434 File Offset: 0x0005F634
		public void CreateBarChart(HSSFWorkbook workbook, HSSFSheet sheet)
		{
			List<RecordBase> list = new List<RecordBase>();
			list.Add(this.CreateMSDrawingObjectRecord());
			list.Add(this.CreateOBJRecord());
			list.Add(this.CreateBOFRecord());
			list.Add(new HeaderRecord(string.Empty));
			list.Add(new FooterRecord(string.Empty));
			list.Add(this.CreateHCenterRecord());
			list.Add(this.CreateVCenterRecord());
			list.Add(this.CreatePrintSetupRecord());
			list.Add(this.CreateFontBasisRecord1());
			list.Add(this.CreateFontBasisRecord2());
			list.Add(new ProtectRecord(false));
			list.Add(this.CreateUnitsRecord());
			list.Add(this.CreateChartRecord(0, 0, 30434904, 19031616));
			list.Add(this.CreateBeginRecord());
			list.Add(this.CreateSCLRecord(1, 1));
			list.Add(this.CreatePlotGrowthRecord(65536, 65536));
			list.Add(this.CreateFrameRecord1());
			list.Add(this.CreateBeginRecord());
			list.Add(this.CreateLineFormatRecord(true));
			list.Add(this.CreateAreaFormatRecord1());
			list.Add(this.CreateEndRecord());
			list.Add(this.CreateSeriesRecord());
			list.Add(this.CreateBeginRecord());
			list.Add(this.CreateTitleLinkedDataRecord());
			list.Add(this.CreateValuesLinkedDataRecord());
			list.Add(this.CreateCategoriesLinkedDataRecord());
			list.Add(this.CreateDataFormatRecord());
			list.Add(new SerToCrtRecord());
			list.Add(this.CreateEndRecord());
			list.Add(this.CreateSheetPropsRecord());
			list.Add(this.CreateDefaultTextRecord(2));
			list.Add(this.CreateAllTextRecord());
			list.Add(this.CreateBeginRecord());
			list.Add(this.CreateFontIndexRecord(5));
			list.Add(this.CreateDirectLinkRecord());
			list.Add(this.CreateEndRecord());
			list.Add(this.CreateDefaultTextRecord(3));
			list.Add(this.CreateUnknownTextRecord());
			list.Add(this.CreateBeginRecord());
			list.Add(this.CreateFontIndexRecord(6));
			list.Add(this.CreateDirectLinkRecord());
			list.Add(this.CreateEndRecord());
			list.Add(this.CreateAxisUsedRecord(1));
			this.CreateAxisRecords(list);
			list.Add(this.CreateEndRecord());
			list.Add(this.CreateDimensionsRecord());
			list.Add(this.CreateSeriesIndexRecord(2));
			list.Add(this.CreateSeriesIndexRecord(1));
			list.Add(this.CreateSeriesIndexRecord(3));
			list.Add(EOFRecord.instance);
			sheet.InsertChartRecords(list);
			workbook.InsertChartRecord();
		}

		// Token: 0x06001BCC RID: 7116 RVA: 0x000616D0 File Offset: 0x0005F8D0
		public static HSSFChart[] GetSheetCharts(HSSFSheet sheet)
		{
			List<HSSFChart> list = new List<HSSFChart>();
			HSSFChart hssfchart = null;
			HSSFChart.HSSFSeries hssfseries = null;
			IList records = sheet.Sheet.Records;
			foreach (object obj in records)
			{
				RecordBase recordBase = (RecordBase)obj;
				if (recordBase is ChartRecord)
				{
					hssfseries = null;
					hssfchart = new HSSFChart(sheet, (ChartRecord)recordBase);
					list.Add(hssfchart);
				}
				else if (recordBase is LegendRecord)
				{
					hssfchart.legendRecord = (LegendRecord)recordBase;
				}
				else if (recordBase is SeriesRecord)
				{
					HSSFChart.HSSFSeries hssfseries2 = new HSSFChart.HSSFSeries((SeriesRecord)recordBase);
					hssfchart.series.Add(hssfseries2);
					hssfseries = hssfseries2;
				}
				else if (recordBase is AlRunsRecord)
				{
					hssfchart.chartTitleFormat = (AlRunsRecord)recordBase;
				}
				else if (recordBase is SeriesTextRecord)
				{
					SeriesTextRecord seriesTitleText = (SeriesTextRecord)recordBase;
					if (hssfchart.legendRecord == null && hssfchart.series.Count > 0)
					{
						HSSFChart.HSSFSeries hssfseries3 = hssfchart.series[hssfchart.series.Count - 1];
						hssfseries3.seriesTitleText = seriesTitleText;
					}
					else
					{
						hssfchart.chartTitleText = seriesTitleText;
					}
				}
				else if (recordBase is BRAIRecord)
				{
					BRAIRecord data = (BRAIRecord)recordBase;
					if (hssfseries != null)
					{
						hssfseries.InsertData(data);
					}
				}
				else if (recordBase is ValueRangeRecord)
				{
					hssfchart.valueRanges.Add((ValueRangeRecord)recordBase);
				}
				else if (recordBase is Record && hssfchart != null)
				{
					Record record = (Record)recordBase;
					foreach (object obj2 in Enum.GetValues(typeof(HSSFChartType)))
					{
						int num = (int)obj2;
						if (num != 0 && (int)record.Sid == num)
						{
							hssfchart.type = (HSSFChartType)num;
							break;
						}
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x06001BCD RID: 7117 RVA: 0x00061908 File Offset: 0x0005FB08
		// (set) Token: 0x06001BCE RID: 7118 RVA: 0x00061915 File Offset: 0x0005FB15
		public int ChartX
		{
			get
			{
				return this.chartRecord.X;
			}
			set
			{
				this.chartRecord.X = value;
			}
		}

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x06001BCF RID: 7119 RVA: 0x00061923 File Offset: 0x0005FB23
		// (set) Token: 0x06001BD0 RID: 7120 RVA: 0x00061930 File Offset: 0x0005FB30
		public int ChartY
		{
			get
			{
				return this.chartRecord.Y;
			}
			set
			{
				this.chartRecord.Y = value;
			}
		}

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x06001BD1 RID: 7121 RVA: 0x0006193E File Offset: 0x0005FB3E
		// (set) Token: 0x06001BD2 RID: 7122 RVA: 0x0006194B File Offset: 0x0005FB4B
		public int ChartWidth
		{
			get
			{
				return this.chartRecord.Width;
			}
			set
			{
				this.chartRecord.Width = value;
			}
		}

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x06001BD3 RID: 7123 RVA: 0x00061959 File Offset: 0x0005FB59
		// (set) Token: 0x06001BD4 RID: 7124 RVA: 0x00061966 File Offset: 0x0005FB66
		public int ChartHeight
		{
			get
			{
				return this.chartRecord.Height;
			}
			set
			{
				this.chartRecord.Height = value;
			}
		}

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06001BD5 RID: 7125 RVA: 0x00061974 File Offset: 0x0005FB74
		public HSSFChart.HSSFSeries[] Series
		{
			get
			{
				return this.series.ToArray();
			}
		}

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x06001BD6 RID: 7126 RVA: 0x00061981 File Offset: 0x0005FB81
		// (set) Token: 0x06001BD7 RID: 7127 RVA: 0x00061998 File Offset: 0x0005FB98
		public string ChartTitle
		{
			get
			{
				if (this.chartTitleText != null)
				{
					return this.chartTitleText.Text;
				}
				return null;
			}
			set
			{
				if (this.chartTitleText != null)
				{
					this.chartTitleText.Text = value;
					return;
				}
				throw new InvalidOperationException("No chart title found to change");
			}
		}

		// Token: 0x06001BD8 RID: 7128 RVA: 0x000619BC File Offset: 0x0005FBBC
		public void SetValueRange(int axisIndex, double? minimum, double? maximum, double? majorUnit, double? minorUnit)
		{
			ValueRangeRecord valueRangeRecord = this.valueRanges[axisIndex];
			if (valueRangeRecord == null)
			{
				return;
			}
			if (minimum != null)
			{
				valueRangeRecord.IsAutomaticMinimum = double.IsNaN(minimum.Value);
				valueRangeRecord.MinimumAxisValue = minimum.Value;
			}
			if (maximum != null)
			{
				valueRangeRecord.IsAutomaticMaximum = double.IsNaN(maximum.Value);
				valueRangeRecord.MaximumAxisValue = maximum.Value;
			}
			if (majorUnit != null)
			{
				valueRangeRecord.IsAutomaticMajor = double.IsNaN(majorUnit.Value);
				valueRangeRecord.MajorIncrement = majorUnit.Value;
			}
			if (minorUnit != null)
			{
				valueRangeRecord.IsAutomaticMinor = double.IsNaN(minorUnit.Value);
				valueRangeRecord.MinorIncrement = minorUnit.Value;
			}
		}

		// Token: 0x06001BD9 RID: 7129 RVA: 0x00061A84 File Offset: 0x0005FC84
		private SeriesIndexRecord CreateSeriesIndexRecord(int index)
		{
			return new SeriesIndexRecord
			{
				Index = (short)index
			};
		}

		// Token: 0x06001BDA RID: 7130 RVA: 0x00061AA0 File Offset: 0x0005FCA0
		private DimensionsRecord CreateDimensionsRecord()
		{
			return new DimensionsRecord
			{
				FirstRow = 0,
				LastRow = 31,
				FirstCol = 0,
				LastCol = 1
			};
		}

		// Token: 0x06001BDB RID: 7131 RVA: 0x00061AD4 File Offset: 0x0005FCD4
		private HCenterRecord CreateHCenterRecord()
		{
			return new HCenterRecord
			{
				HCenter = false
			};
		}

		// Token: 0x06001BDC RID: 7132 RVA: 0x00061AF0 File Offset: 0x0005FCF0
		private VCenterRecord CreateVCenterRecord()
		{
			return new VCenterRecord
			{
				VCenter = false
			};
		}

		// Token: 0x06001BDD RID: 7133 RVA: 0x00061B0C File Offset: 0x0005FD0C
		private PrintSetupRecord CreatePrintSetupRecord()
		{
			return new PrintSetupRecord
			{
				PaperSize = 0,
				Scale = 18,
				PageStart = 1,
				FitWidth = 1,
				FitHeight = 1,
				LeftToRight = false,
				Landscape = false,
				ValidSettings = true,
				NoColor = false,
				Draft = false,
				Notes = false,
				NoOrientation = false,
				UsePage = false,
				HResolution = 0,
				VResolution = 0,
				HeaderMargin = 0.5,
				FooterMargin = 0.5,
				Copies = 15
			};
		}

		// Token: 0x06001BDE RID: 7134 RVA: 0x00061BB0 File Offset: 0x0005FDB0
		private FbiRecord CreateFontBasisRecord1()
		{
			return new FbiRecord
			{
				XBasis = 9120,
				YBasis = 5640,
				HeightBasis = 200,
				Scale = 0,
				IndexToFontTable = 5
			};
		}

		// Token: 0x06001BDF RID: 7135 RVA: 0x00061BF4 File Offset: 0x0005FDF4
		private FbiRecord CreateFontBasisRecord2()
		{
			FbiRecord fbiRecord = this.CreateFontBasisRecord1();
			fbiRecord.IndexToFontTable = 6;
			return fbiRecord;
		}

		// Token: 0x06001BE0 RID: 7136 RVA: 0x00061C10 File Offset: 0x0005FE10
		private BOFRecord CreateBOFRecord()
		{
			return new BOFRecord
			{
				Version = 600,
				Type = BOFRecordType.Chart,
				Build = 7422,
				BuildYear = 1997,
				HistoryBitMask = 16585,
				RequiredVersion = 106
			};
		}

		// Token: 0x06001BE1 RID: 7137 RVA: 0x00061C7C File Offset: 0x0005FE7C
		private UnknownRecord CreateOBJRecord()
		{
			byte[] data = new byte[]
			{
				21,
				0,
				18,
				0,
				5,
				0,
				2,
				0,
				17,
				96,
				0,
				0,
				0,
				0,
				184,
				3,
				135,
				3,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0
			};
			return new UnknownRecord(93, data);
		}

		// Token: 0x06001BE2 RID: 7138 RVA: 0x00061D70 File Offset: 0x0005FF70
		private UnknownRecord CreateMSDrawingObjectRecord()
		{
			byte[] data = new byte[]
			{
				15,
				0,
				2,
				240,
				192,
				0,
				0,
				0,
				16,
				0,
				8,
				240,
				8,
				0,
				0,
				0,
				2,
				0,
				0,
				0,
				2,
				4,
				0,
				0,
				15,
				0,
				3,
				240,
				168,
				0,
				0,
				0,
				15,
				0,
				4,
				240,
				40,
				0,
				0,
				0,
				1,
				0,
				9,
				240,
				16,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				2,
				0,
				10,
				240,
				8,
				0,
				0,
				0,
				0,
				4,
				0,
				0,
				5,
				0,
				0,
				0,
				15,
				0,
				4,
				240,
				112,
				0,
				0,
				0,
				146,
				12,
				10,
				240,
				8,
				0,
				0,
				0,
				2,
				4,
				0,
				0,
				0,
				10,
				0,
				0,
				147,
				0,
				11,
				240,
				54,
				0,
				0,
				0,
				127,
				0,
				4,
				1,
				4,
				1,
				191,
				0,
				8,
				0,
				8,
				0,
				129,
				1,
				78,
				0,
				0,
				8,
				131,
				1,
				77,
				0,
				0,
				8,
				191,
				1,
				16,
				0,
				17,
				0,
				192,
				1,
				77,
				0,
				0,
				8,
				byte.MaxValue,
				1,
				8,
				0,
				8,
				0,
				63,
				2,
				0,
				0,
				2,
				0,
				191,
				3,
				0,
				0,
				8,
				0,
				0,
				0,
				16,
				240,
				18,
				0,
				0,
				0,
				0,
				0,
				4,
				0,
				192,
				2,
				10,
				0,
				244,
				0,
				14,
				0,
				102,
				1,
				32,
				0,
				233,
				0,
				0,
				0,
				17,
				240,
				0,
				0,
				0,
				0
			};
			return new UnknownRecord(236, data);
		}

		// Token: 0x06001BE3 RID: 7139 RVA: 0x00061DA0 File Offset: 0x0005FFA0
		private void CreateAxisRecords(IList records)
		{
			records.Add(this.CreateAxisParentRecord());
			records.Add(this.CreateBeginRecord());
			records.Add(this.CreateAxisRecord(0));
			records.Add(this.CreateBeginRecord());
			records.Add(this.CreateCategorySeriesAxisRecord());
			records.Add(this.CreateAxisOptionsRecord());
			records.Add(this.CreateTickRecord1());
			records.Add(this.CreateEndRecord());
			records.Add(this.CreateAxisRecord(1));
			records.Add(this.CreateBeginRecord());
			records.Add(this.CreateValueRangeRecord());
			records.Add(this.CreateTickRecord2());
			records.Add(this.CreateAxisLineFormatRecord(1));
			records.Add(this.CreateLineFormatRecord(false));
			records.Add(this.CreateEndRecord());
			records.Add(this.CreatePlotAreaRecord());
			records.Add(this.CreateFrameRecord2());
			records.Add(this.CreateBeginRecord());
			records.Add(this.CreateLineFormatRecord2());
			records.Add(this.CreateAreaFormatRecord2());
			records.Add(this.CreateEndRecord());
			records.Add(this.CreateChartFormatRecord());
			records.Add(this.CreateBeginRecord());
			records.Add(this.CreateBarRecord());
			records.Add(this.CreateLegendRecord());
			records.Add(this.CreateBeginRecord());
			records.Add(this.CreateTextRecord());
			records.Add(this.CreateBeginRecord());
			records.Add(this.CreateLinkedDataRecord());
			records.Add(this.CreateEndRecord());
			records.Add(this.CreateEndRecord());
			records.Add(this.CreateEndRecord());
			records.Add(this.CreateEndRecord());
		}

		// Token: 0x06001BE4 RID: 7140 RVA: 0x00061F60 File Offset: 0x00060160
		private BRAIRecord CreateLinkedDataRecord()
		{
			return new BRAIRecord
			{
				LinkType = 0,
				ReferenceType = 1,
				IsCustomNumberFormat = false,
				IndexNumberFmtRecord = 0,
				FormulaOfLink = null
			};
		}

		// Token: 0x06001BE5 RID: 7141 RVA: 0x00061F98 File Offset: 0x00060198
		private TextRecord CreateTextRecord()
		{
			return new TextRecord
			{
				HorizontalAlignment = 2,
				VerticalAlignment = 2,
				DisplayMode = 1,
				RgbColor = 0,
				X = -37,
				Y = -60,
				Width = 0,
				Height = 0,
				IsAutoColor = true,
				ShowKey = false,
				ShowValue = false,
				IsAutoGeneratedText = true,
				IsGenerated = true,
				IsAutoLabelDeleted = false,
				IsAutoBackground = true,
				ShowCategoryLabelAsPercentage = false,
				ShowValueAsPercentage = false,
				ShowBubbleSizes = false,
				ShowLabel = false,
				IndexOfColorValue = 77,
				DataLabelPlacement = 0,
				TextRotation = 0
			};
		}

		// Token: 0x06001BE6 RID: 7142 RVA: 0x0006204C File Offset: 0x0006024C
		private LegendRecord CreateLegendRecord()
		{
			return new LegendRecord
			{
				XAxisUpperLeft = 3542,
				YAxisUpperLeft = 1566,
				XSize = 437,
				YSize = 213,
				Type = 3,
				Spacing = 1,
				IsAutoPosition = true,
				IsAutoSeries = true,
				IsAutoXPositioning = true,
				IsAutoYPositioning = true,
				IsVertical = true,
				IsDataTable = false
			};
		}

		// Token: 0x06001BE7 RID: 7143 RVA: 0x000620C4 File Offset: 0x000602C4
		private BarRecord CreateBarRecord()
		{
			return new BarRecord
			{
				BarSpace = 0,
				CategorySpace = 150,
				IsHorizontal = false,
				IsStacked = false,
				IsDisplayAsPercentage = false,
				IsShadow = false
			};
		}

		// Token: 0x06001BE8 RID: 7144 RVA: 0x00062108 File Offset: 0x00060308
		private ChartFormatRecord CreateChartFormatRecord()
		{
			return new ChartFormatRecord
			{
				XPosition = 0,
				YPosition = 0,
				Width = 0,
				Height = 0,
				VaryDisplayPattern = false
			};
		}

		// Token: 0x06001BE9 RID: 7145 RVA: 0x00062140 File Offset: 0x00060340
		private PlotAreaRecord CreatePlotAreaRecord()
		{
			return new PlotAreaRecord();
		}

		// Token: 0x06001BEA RID: 7146 RVA: 0x00062154 File Offset: 0x00060354
		private AxisLineRecord CreateAxisLineFormatRecord(short format)
		{
			return new AxisLineRecord
			{
				AxisType = format
			};
		}

		// Token: 0x06001BEB RID: 7147 RVA: 0x00062170 File Offset: 0x00060370
		private ValueRangeRecord CreateValueRangeRecord()
		{
			return new ValueRangeRecord
			{
				MinimumAxisValue = 0.0,
				MaximumAxisValue = 0.0,
				MajorIncrement = 0.0,
				MinorIncrement = 0.0,
				CategoryAxisCross = 0.0,
				IsAutomaticMinimum = true,
				IsAutomaticMaximum = true,
				IsAutomaticMajor = true,
				IsAutomaticMinor = true,
				IsAutomaticCategoryCrossing = true,
				IsLogarithmicScale = false,
				IsValuesInReverse = false,
				IsCrossCategoryAxisAtMaximum = false,
				IsReserved = true
			};
		}

		// Token: 0x06001BEC RID: 7148 RVA: 0x00062210 File Offset: 0x00060410
		private TickRecord CreateTickRecord1()
		{
			return new TickRecord
			{
				MajorTickType = 2,
				MinorTickType = 0,
				LabelPosition = 3,
				Background = 1,
				LabelColorRgb = 0,
				Zero1 = 0,
				Zero2 = 0,
				Zero3 = 45,
				IsAutorotate = true,
				IsAutoTextBackground = true,
				Rotation = 0,
				IsAutorotate = true,
				TickColor = 77
			};
		}

		// Token: 0x06001BED RID: 7149 RVA: 0x00062284 File Offset: 0x00060484
		private TickRecord CreateTickRecord2()
		{
			TickRecord tickRecord = this.CreateTickRecord1();
			tickRecord.Zero3 = 0;
			return tickRecord;
		}

		// Token: 0x06001BEE RID: 7150 RVA: 0x000622A0 File Offset: 0x000604A0
		private AxcExtRecord CreateAxisOptionsRecord()
		{
			return new AxcExtRecord
			{
				MinimumDate = -28644,
				MaximumDate = -28715,
				MajorInterval = 2,
				MajorUnit = DateUnit.Days,
				MinorInterval = 1,
				MinorUnit = DateUnit.Days,
				BaseUnit = DateUnit.Days,
				CrossDate = -28644,
				IsAutoMin = true,
				IsAutoMax = true,
				IsAutoMajor = true,
				IsAutoMinor = true,
				IsDateAxis = true,
				IsAutoBase = true,
				IsAutoCross = true,
				IsAutoDate = true
			};
		}

		// Token: 0x06001BEF RID: 7151 RVA: 0x00062330 File Offset: 0x00060530
		private CatSerRangeRecord CreateCategorySeriesAxisRecord()
		{
			return new CatSerRangeRecord
			{
				CrossPoint = 1,
				LabelInterval = 1,
				MarkInterval = 1,
				IsBetween = true,
				IsMaxCross = false,
				IsReverse = false
			};
		}

		// Token: 0x06001BF0 RID: 7152 RVA: 0x00062370 File Offset: 0x00060570
		private AxisRecord CreateAxisRecord(short axisType)
		{
			return new AxisRecord
			{
				AxisType = axisType
			};
		}

		// Token: 0x06001BF1 RID: 7153 RVA: 0x0006238C File Offset: 0x0006058C
		private AxisParentRecord CreateAxisParentRecord()
		{
			return new AxisParentRecord
			{
				AxisType = 0,
				X = 479,
				Y = 221,
				Width = 2995,
				Height = 2902
			};
		}

		// Token: 0x06001BF2 RID: 7154 RVA: 0x000623D4 File Offset: 0x000605D4
		private AxesUsedRecord CreateAxisUsedRecord(short numAxis)
		{
			return new AxesUsedRecord
			{
				NumAxis = numAxis
			};
		}

		// Token: 0x06001BF3 RID: 7155 RVA: 0x000623F0 File Offset: 0x000605F0
		private BRAIRecord CreateDirectLinkRecord()
		{
			return new BRAIRecord
			{
				LinkType = 0,
				ReferenceType = 1,
				IsCustomNumberFormat = false,
				IndexNumberFmtRecord = 0,
				FormulaOfLink = null
			};
		}

		// Token: 0x06001BF4 RID: 7156 RVA: 0x00062428 File Offset: 0x00060628
		private FontXRecord CreateFontIndexRecord(int index)
		{
			return new FontXRecord
			{
				FontIndex = (short)index
			};
		}

		// Token: 0x06001BF5 RID: 7157 RVA: 0x00062444 File Offset: 0x00060644
		private TextRecord CreateAllTextRecord()
		{
			return new TextRecord
			{
				HorizontalAlignment = 2,
				VerticalAlignment = 2,
				DisplayMode = 1,
				RgbColor = 0,
				X = -37,
				Y = -60,
				Width = 0,
				Height = 0,
				IsAutoColor = true,
				ShowKey = false,
				ShowValue = true,
				IsAutoGeneratedText = true,
				IsGenerated = true,
				IsAutoLabelDeleted = false,
				IsAutoBackground = true,
				ShowCategoryLabelAsPercentage = false,
				ShowValueAsPercentage = false,
				ShowBubbleSizes = false,
				ShowLabel = false,
				IndexOfColorValue = 77,
				DataLabelPlacement = 0,
				TextRotation = 0
			};
		}

		// Token: 0x06001BF6 RID: 7158 RVA: 0x000624F8 File Offset: 0x000606F8
		private TextRecord CreateUnknownTextRecord()
		{
			return new TextRecord
			{
				HorizontalAlignment = 2,
				VerticalAlignment = 2,
				DisplayMode = 1,
				RgbColor = 0,
				X = -37,
				Y = -60,
				Width = 0,
				Height = 0,
				IsAutoColor = true,
				ShowKey = false,
				ShowValue = false,
				IsAutoGeneratedText = true,
				IsGenerated = true,
				IsAutoLabelDeleted = false,
				IsAutoBackground = true,
				ShowCategoryLabelAsPercentage = false,
				ShowValueAsPercentage = false,
				ShowBubbleSizes = false,
				ShowLabel = false,
				IndexOfColorValue = 77,
				DataLabelPlacement = 11088,
				TextRotation = 0
			};
		}

		// Token: 0x06001BF7 RID: 7159 RVA: 0x000625B0 File Offset: 0x000607B0
		private DefaultTextRecord CreateDefaultTextRecord(short categoryDataType)
		{
			return new DefaultTextRecord
			{
				FormatType = (TextFormatInfo)categoryDataType
			};
		}

		// Token: 0x06001BF8 RID: 7160 RVA: 0x000625CC File Offset: 0x000607CC
		private ShtPropsRecord CreateSheetPropsRecord()
		{
			return new ShtPropsRecord
			{
				IsManSerAlloc = false,
				IsPlotVisibleOnly = true,
				IsNotSizeWithWindow = false,
				IsManPlotArea = true,
				IsAlwaysAutoPlotArea = false
			};
		}

		// Token: 0x06001BF9 RID: 7161 RVA: 0x00062604 File Offset: 0x00060804
		private DataFormatRecord CreateDataFormatRecord()
		{
			return new DataFormatRecord
			{
				PointNumber = -1,
				SeriesIndex = 0,
				SeriesNumber = 0,
				UseExcel4Colors = false
			};
		}

		// Token: 0x06001BFA RID: 7162 RVA: 0x00062634 File Offset: 0x00060834
		private BRAIRecord CreateCategoriesLinkedDataRecord()
		{
			BRAIRecord brairecord = new BRAIRecord();
			brairecord.LinkType = 2;
			brairecord.ReferenceType = 2;
			brairecord.IsCustomNumberFormat = false;
			brairecord.IndexNumberFmtRecord = 0;
			Area3DPtg area3DPtg = new Area3DPtg(0, 31, 1, 1, false, false, false, false, 0);
			brairecord.FormulaOfLink = new Ptg[]
			{
				area3DPtg
			};
			return brairecord;
		}

		// Token: 0x06001BFB RID: 7163 RVA: 0x00062688 File Offset: 0x00060888
		private BRAIRecord CreateValuesLinkedDataRecord()
		{
			BRAIRecord brairecord = new BRAIRecord();
			brairecord.LinkType = 1;
			brairecord.ReferenceType = 2;
			brairecord.IsCustomNumberFormat = false;
			brairecord.IndexNumberFmtRecord = 0;
			Area3DPtg area3DPtg = new Area3DPtg(0, 31, 0, 0, false, false, false, false, 0);
			brairecord.FormulaOfLink = new Ptg[]
			{
				area3DPtg
			};
			return brairecord;
		}

		// Token: 0x06001BFC RID: 7164 RVA: 0x000626DC File Offset: 0x000608DC
		private BRAIRecord CreateTitleLinkedDataRecord()
		{
			return new BRAIRecord
			{
				LinkType = 0,
				ReferenceType = 1,
				IsCustomNumberFormat = false,
				IndexNumberFmtRecord = 0,
				FormulaOfLink = null
			};
		}

		// Token: 0x06001BFD RID: 7165 RVA: 0x00062714 File Offset: 0x00060914
		private SeriesRecord CreateSeriesRecord()
		{
			return new SeriesRecord
			{
				CategoryDataType = 1,
				ValuesDataType = 1,
				NumCategories = 32,
				NumValues = 31,
				BubbleSeriesType = 1,
				NumBubbleValues = 0
			};
		}

		// Token: 0x06001BFE RID: 7166 RVA: 0x00062754 File Offset: 0x00060954
		private EndRecord CreateEndRecord()
		{
			return new EndRecord();
		}

		// Token: 0x06001BFF RID: 7167 RVA: 0x0006275C File Offset: 0x0006095C
		private AreaFormatRecord CreateAreaFormatRecord1()
		{
			return new AreaFormatRecord
			{
				ForegroundColor = 16777215,
				BackgroundColor = 0,
				Pattern = 1,
				IsAutomatic = true,
				IsInvert = false,
				ForecolorIndex = 78,
				BackcolorIndex = 77
			};
		}

		// Token: 0x06001C00 RID: 7168 RVA: 0x000627A8 File Offset: 0x000609A8
		private AreaFormatRecord CreateAreaFormatRecord2()
		{
			return new AreaFormatRecord
			{
				ForegroundColor = 12632256,
				BackgroundColor = 0,
				Pattern = 1,
				IsAutomatic = false,
				IsInvert = false,
				ForecolorIndex = 22,
				BackcolorIndex = 79
			};
		}

		// Token: 0x06001C01 RID: 7169 RVA: 0x000627F4 File Offset: 0x000609F4
		private LineFormatRecord CreateLineFormatRecord(bool drawTicks)
		{
			return new LineFormatRecord
			{
				LineColor = 0,
				LinePattern = 0,
				Weight = -1,
				IsAuto = true,
				IsDrawTicks = drawTicks,
				ColourPaletteIndex = 77
			};
		}

		// Token: 0x06001C02 RID: 7170 RVA: 0x00062834 File Offset: 0x00060A34
		private LineFormatRecord CreateLineFormatRecord2()
		{
			return new LineFormatRecord
			{
				LineColor = 8421504,
				LinePattern = 0,
				Weight = 0,
				IsAuto = false,
				IsDrawTicks = false,
				IsUnknown = false,
				ColourPaletteIndex = 23
			};
		}

		// Token: 0x06001C03 RID: 7171 RVA: 0x00062880 File Offset: 0x00060A80
		private FrameRecord CreateFrameRecord1()
		{
			return new FrameRecord
			{
				BorderType = 0,
				IsAutoSize = false,
				IsAutoPosition = true
			};
		}

		// Token: 0x06001C04 RID: 7172 RVA: 0x000628AC File Offset: 0x00060AAC
		private FrameRecord CreateFrameRecord2()
		{
			return new FrameRecord
			{
				BorderType = 0,
				IsAutoSize = true,
				IsAutoPosition = true
			};
		}

		// Token: 0x06001C05 RID: 7173 RVA: 0x000628D8 File Offset: 0x00060AD8
		private PlotGrowthRecord CreatePlotGrowthRecord(int horizScale, int vertScale)
		{
			return new PlotGrowthRecord
			{
				HorizontalScale = horizScale,
				VerticalScale = vertScale
			};
		}

		// Token: 0x06001C06 RID: 7174 RVA: 0x000628FC File Offset: 0x00060AFC
		private SCLRecord CreateSCLRecord(short numerator, short denominator)
		{
			return new SCLRecord
			{
				Denominator = denominator,
				Numerator = numerator
			};
		}

		// Token: 0x06001C07 RID: 7175 RVA: 0x0006291E File Offset: 0x00060B1E
		private BeginRecord CreateBeginRecord()
		{
			return new BeginRecord();
		}

		// Token: 0x06001C08 RID: 7176 RVA: 0x00062928 File Offset: 0x00060B28
		private ChartRecord CreateChartRecord(int x, int y, int width, int height)
		{
			return new ChartRecord
			{
				X = x,
				Y = y,
				Width = width,
				Height = height
			};
		}

		// Token: 0x06001C09 RID: 7177 RVA: 0x0006295C File Offset: 0x00060B5C
		private UnitsRecord CreateUnitsRecord()
		{
			return new UnitsRecord
			{
				Units = 0
			};
		}

		// Token: 0x06001C0A RID: 7178 RVA: 0x00062978 File Offset: 0x00060B78
		public HSSFChart.HSSFSeries CreateSeries()
		{
			List<RecordBase> list = new List<RecordBase>();
			bool flag = false;
			int num = 0;
			int num2 = 0;
			int num3 = -1;
			int num4 = -1;
			int num5 = -1;
			int num6 = -1;
			int num7 = 0;
			IList records = this.sheet.Sheet.Records;
			foreach (object obj in records)
			{
				RecordBase recordBase = (RecordBase)obj;
				num++;
				if (recordBase is BeginRecord)
				{
					num2++;
				}
				else if (recordBase is EndRecord)
				{
					num2--;
					if (num5 == num2)
					{
						num5 = -1;
						num6 = num;
						if (!flag)
						{
							list.Add(recordBase);
							flag = true;
						}
					}
					if (num4 == num2)
					{
						break;
					}
				}
				if (recordBase is ChartRecord)
				{
					if (recordBase == this.chartRecord)
					{
						num3 = num;
						num4 = num2;
					}
				}
				else if (recordBase is SeriesRecord && num3 != -1)
				{
					num7++;
					num5 = num2;
				}
				if (num5 != -1 && !flag)
				{
					list.Add(recordBase);
				}
			}
			if (num6 == -1)
			{
				return null;
			}
			num = num6 + 1;
			HSSFChart.HSSFSeries hssfseries = null;
			List<RecordBase> list2 = new List<RecordBase>();
			foreach (RecordBase recordBase2 in list)
			{
				Record record = null;
				if (recordBase2 is BeginRecord)
				{
					record = new BeginRecord();
				}
				else if (recordBase2 is EndRecord)
				{
					record = new EndRecord();
				}
				else if (recordBase2 is SeriesRecord)
				{
					SeriesRecord seriesRecord = (SeriesRecord)((SeriesRecord)recordBase2).Clone();
					hssfseries = new HSSFChart.HSSFSeries(seriesRecord);
					record = seriesRecord;
				}
				else if (recordBase2 is BRAIRecord)
				{
					BRAIRecord brairecord = (BRAIRecord)((BRAIRecord)recordBase2).Clone();
					if (hssfseries != null)
					{
						hssfseries.InsertData(brairecord);
					}
					record = brairecord;
				}
				else if (recordBase2 is DataFormatRecord)
				{
					DataFormatRecord dataFormatRecord = (DataFormatRecord)((DataFormatRecord)recordBase2).Clone();
					dataFormatRecord.SeriesIndex = (short)num7;
					dataFormatRecord.SeriesNumber = (short)num7;
					record = dataFormatRecord;
				}
				else if (recordBase2 is SeriesTextRecord)
				{
					SeriesTextRecord seriesTextRecord = (SeriesTextRecord)((SeriesTextRecord)recordBase2).Clone();
					if (hssfseries != null)
					{
						hssfseries.SetSeriesTitleText(seriesTextRecord);
					}
					record = seriesTextRecord;
				}
				else if (recordBase2 is Record)
				{
					record = (Record)((Record)recordBase2).Clone();
				}
				if (record != null)
				{
					list2.Add(record);
				}
			}
			if (hssfseries == null)
			{
				return null;
			}
			foreach (RecordBase value in list2)
			{
				records.Insert(num++, value);
			}
			return hssfseries;
		}

		// Token: 0x06001C0B RID: 7179 RVA: 0x00062C64 File Offset: 0x00060E64
		public bool RemoveSeries(HSSFChart.HSSFSeries series)
		{
			int num = 0;
			int num2 = 0;
			int num3 = -1;
			int num4 = -1;
			int num5 = -1;
			bool flag = false;
			bool flag2 = false;
			bool result = false;
			IList records = this.sheet.Sheet.Records;
			foreach (object obj in records)
			{
				RecordBase recordBase = (RecordBase)obj;
				num++;
				if (recordBase is BeginRecord)
				{
					num2++;
				}
				else if (recordBase is EndRecord)
				{
					num2--;
					if (num4 == num2)
					{
						num4 = -1;
						if (flag)
						{
							flag = false;
							result = true;
							records.Remove(recordBase);
						}
					}
					if (num3 == num2)
					{
						break;
					}
				}
				if (recordBase is ChartRecord)
				{
					if (recordBase == this.chartRecord)
					{
						num3 = num2;
						flag2 = true;
					}
				}
				else if (recordBase is SeriesRecord)
				{
					if (flag2)
					{
						if (series.series == recordBase)
						{
							num4 = num2;
							flag = true;
						}
						else
						{
							num5++;
						}
					}
				}
				else if (recordBase is DataFormatRecord && flag2 && !flag)
				{
					DataFormatRecord dataFormatRecord = (DataFormatRecord)recordBase;
					dataFormatRecord.SeriesIndex = (short)num5;
					dataFormatRecord.SeriesNumber = (short)num5;
				}
				if (flag)
				{
					records.Remove(recordBase);
				}
			}
			return result;
		}

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x06001C0C RID: 7180 RVA: 0x00062D7C File Offset: 0x00060F7C
		public HSSFChartType Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x0400100E RID: 4110
		private HSSFSheet sheet;

		// Token: 0x0400100F RID: 4111
		private ChartRecord chartRecord;

		// Token: 0x04001010 RID: 4112
		private LegendRecord legendRecord;

		// Token: 0x04001011 RID: 4113
		private AlRunsRecord chartTitleFormat;

		// Token: 0x04001012 RID: 4114
		private SeriesTextRecord chartTitleText;

		// Token: 0x04001013 RID: 4115
		private List<ValueRangeRecord> valueRanges = new List<ValueRangeRecord>();

		// Token: 0x04001014 RID: 4116
		private HSSFChartType type;

		// Token: 0x04001015 RID: 4117
		private List<HSSFChart.HSSFSeries> series = new List<HSSFChart.HSSFSeries>();

		// Token: 0x020002D4 RID: 724
		public class HSSFSeries
		{
			// Token: 0x06001C0D RID: 7181 RVA: 0x00062D84 File Offset: 0x00060F84
			public HSSFSeries(SeriesRecord series)
			{
				this.series = series;
			}

			// Token: 0x06001C0E RID: 7182 RVA: 0x00062D94 File Offset: 0x00060F94
			internal void InsertData(BRAIRecord data)
			{
				switch (data.LinkType)
				{
				case 0:
					this.dataName = data;
					return;
				case 1:
					this.dataValues = data;
					return;
				case 2:
					this.dataCategoryLabels = data;
					return;
				case 3:
					this.dataSecondaryCategoryLabels = data;
					return;
				default:
					return;
				}
			}

			// Token: 0x06001C0F RID: 7183 RVA: 0x00062DDE File Offset: 0x00060FDE
			internal void SetSeriesTitleText(SeriesTextRecord seriesTitleText)
			{
				this.seriesTitleText = seriesTitleText;
			}

			// Token: 0x1700083C RID: 2108
			// (get) Token: 0x06001C10 RID: 7184 RVA: 0x00062DE7 File Offset: 0x00060FE7
			public short NumValues
			{
				get
				{
					return this.series.NumValues;
				}
			}

			// Token: 0x1700083D RID: 2109
			// (get) Token: 0x06001C11 RID: 7185 RVA: 0x00062DF4 File Offset: 0x00060FF4
			public short ValueType
			{
				get
				{
					return this.series.ValuesDataType;
				}
			}

			// Token: 0x1700083E RID: 2110
			// (get) Token: 0x06001C12 RID: 7186 RVA: 0x00062E01 File Offset: 0x00061001
			// (set) Token: 0x06001C13 RID: 7187 RVA: 0x00062E18 File Offset: 0x00061018
			public string SeriesTitle
			{
				get
				{
					if (this.seriesTitleText != null)
					{
						return this.seriesTitleText.Text;
					}
					return null;
				}
				set
				{
					if (this.seriesTitleText != null)
					{
						this.seriesTitleText.Text = value;
						return;
					}
					throw new InvalidOperationException("No series title found to Change");
				}
			}

			// Token: 0x06001C14 RID: 7188 RVA: 0x00062E39 File Offset: 0x00061039
			public BRAIRecord GetDataName()
			{
				return this.dataName;
			}

			// Token: 0x06001C15 RID: 7189 RVA: 0x00062E41 File Offset: 0x00061041
			public BRAIRecord GetDataValues()
			{
				return this.dataValues;
			}

			// Token: 0x06001C16 RID: 7190 RVA: 0x00062E49 File Offset: 0x00061049
			public BRAIRecord GetDataCategoryLabels()
			{
				return this.dataCategoryLabels;
			}

			// Token: 0x06001C17 RID: 7191 RVA: 0x00062E51 File Offset: 0x00061051
			public BRAIRecord GetDataSecondaryCategoryLabels()
			{
				return this.dataSecondaryCategoryLabels;
			}

			// Token: 0x06001C18 RID: 7192 RVA: 0x00062E59 File Offset: 0x00061059
			public SeriesRecord GetSeries()
			{
				return this.series;
			}

			// Token: 0x06001C19 RID: 7193 RVA: 0x00062E64 File Offset: 0x00061064
			private CellRangeAddressBase GetCellRange(BRAIRecord linkedDataRecord)
			{
				if (linkedDataRecord == null)
				{
					return null;
				}
				int firstRow = 0;
				int lastRow = 0;
				int firstCol = 0;
				int lastCol = 0;
				foreach (Ptg ptg in linkedDataRecord.FormulaOfLink)
				{
					if (ptg is AreaPtgBase)
					{
						AreaPtgBase areaPtgBase = (AreaPtgBase)ptg;
						firstRow = areaPtgBase.FirstRow;
						lastRow = areaPtgBase.LastRow;
						firstCol = areaPtgBase.FirstColumn;
						lastCol = areaPtgBase.LastColumn;
					}
				}
				return new CellRangeAddress(firstRow, lastRow, firstCol, lastCol);
			}

			// Token: 0x06001C1A RID: 7194 RVA: 0x00062EDB File Offset: 0x000610DB
			public CellRangeAddressBase GetValuesCellRange()
			{
				return this.GetCellRange(this.dataValues);
			}

			// Token: 0x06001C1B RID: 7195 RVA: 0x00062EE9 File Offset: 0x000610E9
			public CellRangeAddressBase GetCategoryLabelsCellRange()
			{
				return this.GetCellRange(this.dataCategoryLabels);
			}

			// Token: 0x06001C1C RID: 7196 RVA: 0x00062EF8 File Offset: 0x000610F8
			private int SetVerticalCellRange(BRAIRecord linkedDataRecord, CellRangeAddressBase range)
			{
				if (linkedDataRecord == null)
				{
					throw new ArgumentNullException("linkedDataRecord should not be null");
				}
				List<Ptg> list = new List<Ptg>();
				int num = range.LastRow - range.FirstRow + 1;
				int num2 = range.LastColumn - range.FirstColumn + 1;
				foreach (Ptg ptg in linkedDataRecord.FormulaOfLink)
				{
					if (ptg is AreaPtgBase)
					{
						AreaPtgBase areaPtgBase = (AreaPtgBase)ptg;
						areaPtgBase.FirstRow = range.FirstRow;
						areaPtgBase.LastRow = range.LastRow;
						areaPtgBase.FirstColumn = range.FirstColumn;
						areaPtgBase.LastColumn = range.LastColumn;
						list.Add(areaPtgBase);
					}
				}
				linkedDataRecord.FormulaOfLink = list.ToArray();
				return num * num2;
			}

			// Token: 0x06001C1D RID: 7197 RVA: 0x00062FB8 File Offset: 0x000611B8
			public void SetValuesCellRange(CellRangeAddressBase range)
			{
				int num = this.SetVerticalCellRange(this.dataValues, range);
				this.series.NumValues = (short)num;
			}

			// Token: 0x06001C1E RID: 7198 RVA: 0x00062FE0 File Offset: 0x000611E0
			public void SetCategoryLabelsCellRange(CellRangeAddressBase range)
			{
				int num = this.SetVerticalCellRange(this.dataCategoryLabels, range);
				this.series.NumCategories = (short)num;
			}

			// Token: 0x04001016 RID: 4118
			internal SeriesRecord series;

			// Token: 0x04001017 RID: 4119
			internal SeriesTextRecord seriesTitleText;

			// Token: 0x04001018 RID: 4120
			private BRAIRecord dataName;

			// Token: 0x04001019 RID: 4121
			private BRAIRecord dataValues;

			// Token: 0x0400101A RID: 4122
			private BRAIRecord dataCategoryLabels;

			// Token: 0x0400101B RID: 4123
			private BRAIRecord dataSecondaryCategoryLabels;
		}
	}
}
