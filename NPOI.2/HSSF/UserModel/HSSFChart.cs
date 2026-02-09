using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Chart;
using NPOI.HSSF.Record.Formula;
using NPOI.SS.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020002EE RID: 750
	public class HSSFChart
	{
		// Token: 0x06001B3E RID: 6974 RVA: 0x0004CC5B File Offset: 0x0004AE5B
		private HSSFChart(HSSFSheet sheet, ChartRecord chartRecord)
		{
			this.chartRecord = chartRecord;
			this.sheet = sheet;
		}

		// Token: 0x06001B3F RID: 6975 RVA: 0x0004CC88 File Offset: 0x0004AE88
		public void CreateBarChart(HSSFWorkbook workbook, HSSFSheet sheet)
		{
			List<Record> list = new List<Record>();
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
			list.Add(this.CreateSeriesToChartGroupRecord());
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

		// Token: 0x06001B40 RID: 6976 RVA: 0x0004CF24 File Offset: 0x0004B124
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
				else if (recordBase is ChartTitleFormatRecord)
				{
					hssfchart.chartTitleFormat = (ChartTitleFormatRecord)recordBase;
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
				else if (recordBase is LinkedDataRecord)
				{
					LinkedDataRecord data = (LinkedDataRecord)recordBase;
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

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x06001B41 RID: 6977 RVA: 0x0004D15C File Offset: 0x0004B35C
		// (set) Token: 0x06001B42 RID: 6978 RVA: 0x0004D169 File Offset: 0x0004B369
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

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06001B43 RID: 6979 RVA: 0x0004D177 File Offset: 0x0004B377
		// (set) Token: 0x06001B44 RID: 6980 RVA: 0x0004D184 File Offset: 0x0004B384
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

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x06001B45 RID: 6981 RVA: 0x0004D192 File Offset: 0x0004B392
		// (set) Token: 0x06001B46 RID: 6982 RVA: 0x0004D19F File Offset: 0x0004B39F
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

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x06001B47 RID: 6983 RVA: 0x0004D1AD File Offset: 0x0004B3AD
		// (set) Token: 0x06001B48 RID: 6984 RVA: 0x0004D1BA File Offset: 0x0004B3BA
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

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x06001B49 RID: 6985 RVA: 0x0004D1C8 File Offset: 0x0004B3C8
		public HSSFChart.HSSFSeries[] Series
		{
			get
			{
				return this.series.ToArray();
			}
		}

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x06001B4A RID: 6986 RVA: 0x0004D1D5 File Offset: 0x0004B3D5
		// (set) Token: 0x06001B4B RID: 6987 RVA: 0x0004D1EC File Offset: 0x0004B3EC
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

		// Token: 0x06001B4C RID: 6988 RVA: 0x0004D210 File Offset: 0x0004B410
		private SeriesIndexRecord CreateSeriesIndexRecord(int index)
		{
			return new SeriesIndexRecord
			{
				Index = (short)index
			};
		}

		// Token: 0x06001B4D RID: 6989 RVA: 0x0004D22C File Offset: 0x0004B42C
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

		// Token: 0x06001B4E RID: 6990 RVA: 0x0004D260 File Offset: 0x0004B460
		private HCenterRecord CreateHCenterRecord()
		{
			return new HCenterRecord
			{
				HCenter = false
			};
		}

		// Token: 0x06001B4F RID: 6991 RVA: 0x0004D27C File Offset: 0x0004B47C
		private VCenterRecord CreateVCenterRecord()
		{
			return new VCenterRecord
			{
				VCenter = false
			};
		}

		// Token: 0x06001B50 RID: 6992 RVA: 0x0004D298 File Offset: 0x0004B498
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

		// Token: 0x06001B51 RID: 6993 RVA: 0x0004D33C File Offset: 0x0004B53C
		private FontBasisRecord CreateFontBasisRecord1()
		{
			return new FontBasisRecord
			{
				XBasis = 9120,
				YBasis = 5640,
				HeightBasis = 200,
				Scale = 0,
				IndexToFontTable = 5
			};
		}

		// Token: 0x06001B52 RID: 6994 RVA: 0x0004D380 File Offset: 0x0004B580
		private FontBasisRecord CreateFontBasisRecord2()
		{
			FontBasisRecord fontBasisRecord = this.CreateFontBasisRecord1();
			fontBasisRecord.IndexToFontTable = 6;
			return fontBasisRecord;
		}

		// Token: 0x06001B53 RID: 6995 RVA: 0x0004D39C File Offset: 0x0004B59C
		private BOFRecord CreateBOFRecord()
		{
			return new BOFRecord
			{
				Version = 600,
				Type = 20,
				Build = 7422,
				BuildYear = 1997,
				HistoryBitMask = 16585,
				RequiredVersion = 106
			};
		}

		// Token: 0x06001B54 RID: 6996 RVA: 0x0004D40C File Offset: 0x0004B60C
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

		// Token: 0x06001B55 RID: 6997 RVA: 0x0004D500 File Offset: 0x0004B700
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

		// Token: 0x06001B56 RID: 6998 RVA: 0x0004D530 File Offset: 0x0004B730
		private void CreateAxisRecords(IList records)
		{
			records.Add(this.CreateAxisParentRecord());
			records.Add(this.CreateBeginRecord());
			records.Add(this.CreateAxisRecord(AxisRecord.AXIS_TYPE_CATEGORY_OR_X_AXIS));
			records.Add(this.CreateBeginRecord());
			records.Add(this.CreateCategorySeriesAxisRecord());
			records.Add(this.CreateAxisOptionsRecord());
			records.Add(this.CreateTickRecord1());
			records.Add(this.CreateEndRecord());
			records.Add(this.CreateAxisRecord(AxisRecord.AXIS_TYPE_VALUE_AXIS));
			records.Add(this.CreateBeginRecord());
			records.Add(this.CreateValueRangeRecord());
			records.Add(this.CreateTickRecord2());
			records.Add(this.CreateAxisLineFormatRecord(AxisLineFormatRecord.AXIS_TYPE_MAJOR_GRID_LINE));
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

		// Token: 0x06001B57 RID: 6999 RVA: 0x0004D6FC File Offset: 0x0004B8FC
		private LinkedDataRecord CreateLinkedDataRecord()
		{
			return new LinkedDataRecord
			{
				LinkType = 0,
				ReferenceType = 1,
				IsCustomNumberFormat = false,
				IndexNumberFmtRecord = 0,
				FormulaOfLink = null
			};
		}

		// Token: 0x06001B58 RID: 7000 RVA: 0x0004D734 File Offset: 0x0004B934
		private TextRecord CreateTextRecord()
		{
			return new TextRecord
			{
				HorizontalAlignment = TextRecord.HORIZONTAL_ALIGNMENT_CENTER,
				VerticalAlignment = TextRecord.VERTICAL_ALIGNMENT_CENTER,
				DisplayMode = 1,
				RgbColor = 0,
				X = -37,
				Y = -60,
				Width = 0,
				Height = 0,
				IsAutoColor = true,
				ShowKey = false,
				ShowValue = false,
				IsVertical = false,
				IsAutoGeneratedText = true,
				IsGenerated = true,
				IsAutoLabelDeleted = false,
				IsAutoBackground = true,
				Rotation = 0,
				ShowCategoryLabelAsPercentage = false,
				ShowValueAsPercentage = false,
				ShowBubbleSizes = false,
				ShowLabel = false,
				IndexOfColorValue = 77,
				DataLabelPlacement = 0,
				TextRotation = 0
			};
		}

		// Token: 0x06001B59 RID: 7001 RVA: 0x0004D7FC File Offset: 0x0004B9FC
		private LegendRecord CreateLegendRecord()
		{
			return new LegendRecord
			{
				XAxisUpperLeft = 3542,
				YAxisUpperLeft = 1566,
				XSize = 437,
				YSize = 213,
				Type = LegendRecord.TYPE_RIGHT,
				Spacing = LegendRecord.SPACING_MEDIUM,
				IsAutoPosition = true,
				IsAutoSeries = true,
				IsAutoXPositioning = true,
				IsAutoYPositioning = true,
				IsVertical = true,
				IsDataTable = false
			};
		}

		// Token: 0x06001B5A RID: 7002 RVA: 0x0004D87C File Offset: 0x0004BA7C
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

		// Token: 0x06001B5B RID: 7003 RVA: 0x0004D8C0 File Offset: 0x0004BAC0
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

		// Token: 0x06001B5C RID: 7004 RVA: 0x0004D8F8 File Offset: 0x0004BAF8
		private PlotAreaRecord CreatePlotAreaRecord()
		{
			return new PlotAreaRecord();
		}

		// Token: 0x06001B5D RID: 7005 RVA: 0x0004D90C File Offset: 0x0004BB0C
		private AxisLineFormatRecord CreateAxisLineFormatRecord(short format)
		{
			return new AxisLineFormatRecord
			{
				AxisType = format
			};
		}

		// Token: 0x06001B5E RID: 7006 RVA: 0x0004D928 File Offset: 0x0004BB28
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

		// Token: 0x06001B5F RID: 7007 RVA: 0x0004D9C8 File Offset: 0x0004BBC8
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

		// Token: 0x06001B60 RID: 7008 RVA: 0x0004DA3C File Offset: 0x0004BC3C
		private TickRecord CreateTickRecord2()
		{
			TickRecord tickRecord = this.CreateTickRecord1();
			tickRecord.Zero3 = 0;
			return tickRecord;
		}

		// Token: 0x06001B61 RID: 7009 RVA: 0x0004DA58 File Offset: 0x0004BC58
		private AxisOptionsRecord CreateAxisOptionsRecord()
		{
			return new AxisOptionsRecord
			{
				MinimumCategory = -28644,
				MaximumCategory = -28715,
				MajorUnitValue = 2,
				MajorUnit = 0,
				MinorUnitValue = 1,
				MinorUnit = 0,
				BaseUnit = 0,
				CrossingPoint = -28644,
				IsDefaultMinimum = true,
				IsDefaultMaximum = true,
				IsDefaultMajor = true,
				IsDefaultMinorUnit = true,
				IsDate = true,
				IsDefaultBase = true,
				IsDefaultCross = true,
				IsDefaultDateSettings = true
			};
		}

		// Token: 0x06001B62 RID: 7010 RVA: 0x0004DAE8 File Offset: 0x0004BCE8
		private CategorySeriesAxisRecord CreateCategorySeriesAxisRecord()
		{
			return new CategorySeriesAxisRecord
			{
				CrossingPoint = 1,
				LabelFrequency = 1,
				TickMarkFrequency = 1,
				IsValueAxisCrossing = true,
				IsCrossesFarRight = false,
				IsReversed = false
			};
		}

		// Token: 0x06001B63 RID: 7011 RVA: 0x0004DB28 File Offset: 0x0004BD28
		private AxisRecord CreateAxisRecord(short axisType)
		{
			return new AxisRecord
			{
				AxisType = axisType
			};
		}

		// Token: 0x06001B64 RID: 7012 RVA: 0x0004DB44 File Offset: 0x0004BD44
		private AxisParentRecord CreateAxisParentRecord()
		{
			return new AxisParentRecord
			{
				AxisType = AxisParentRecord.AXIS_TYPE_MAIN,
				X = 479,
				Y = 221,
				Width = 2995,
				Height = 2902
			};
		}

		// Token: 0x06001B65 RID: 7013 RVA: 0x0004DB90 File Offset: 0x0004BD90
		private AxisUsedRecord CreateAxisUsedRecord(short numAxis)
		{
			return new AxisUsedRecord
			{
				NumAxis = numAxis
			};
		}

		// Token: 0x06001B66 RID: 7014 RVA: 0x0004DBAC File Offset: 0x0004BDAC
		private LinkedDataRecord CreateDirectLinkRecord()
		{
			return new LinkedDataRecord
			{
				LinkType = 0,
				ReferenceType = 1,
				IsCustomNumberFormat = false,
				IndexNumberFmtRecord = 0,
				FormulaOfLink = null
			};
		}

		// Token: 0x06001B67 RID: 7015 RVA: 0x0004DBE4 File Offset: 0x0004BDE4
		private FontIndexRecord CreateFontIndexRecord(int index)
		{
			return new FontIndexRecord
			{
				FontIndex = (short)index
			};
		}

		// Token: 0x06001B68 RID: 7016 RVA: 0x0004DC00 File Offset: 0x0004BE00
		private TextRecord CreateAllTextRecord()
		{
			return new TextRecord
			{
				HorizontalAlignment = TextRecord.HORIZONTAL_ALIGNMENT_CENTER,
				VerticalAlignment = TextRecord.VERTICAL_ALIGNMENT_CENTER,
				DisplayMode = TextRecord.DISPLAY_MODE_TRANSPARENT,
				RgbColor = 0,
				X = -37,
				Y = -60,
				Width = 0,
				Height = 0,
				IsAutoColor = true,
				ShowKey = false,
				ShowValue = true,
				IsVertical = false,
				IsAutoGeneratedText = true,
				IsGenerated = true,
				IsAutoLabelDeleted = false,
				IsAutoBackground = true,
				Rotation = 0,
				ShowCategoryLabelAsPercentage = false,
				ShowValueAsPercentage = false,
				ShowBubbleSizes = false,
				ShowLabel = false,
				IndexOfColorValue = 77,
				DataLabelPlacement = 0,
				TextRotation = 0
			};
		}

		// Token: 0x06001B69 RID: 7017 RVA: 0x0004DCCC File Offset: 0x0004BECC
		private TextRecord CreateUnknownTextRecord()
		{
			return new TextRecord
			{
				HorizontalAlignment = TextRecord.HORIZONTAL_ALIGNMENT_CENTER,
				VerticalAlignment = TextRecord.VERTICAL_ALIGNMENT_CENTER,
				DisplayMode = TextRecord.DISPLAY_MODE_TRANSPARENT,
				RgbColor = 0,
				X = -37,
				Y = -60,
				Width = 0,
				Height = 0,
				IsAutoColor = true,
				ShowKey = false,
				ShowValue = false,
				IsVertical = false,
				IsAutoGeneratedText = true,
				IsGenerated = true,
				IsAutoLabelDeleted = false,
				IsAutoBackground = true,
				Rotation = 0,
				ShowCategoryLabelAsPercentage = false,
				ShowValueAsPercentage = false,
				ShowBubbleSizes = false,
				ShowLabel = false,
				IndexOfColorValue = 77,
				DataLabelPlacement = 11088,
				TextRotation = 0
			};
		}

		// Token: 0x06001B6A RID: 7018 RVA: 0x0004DD9C File Offset: 0x0004BF9C
		private DefaultDataLabelTextPropertiesRecord CreateDefaultTextRecord(short categoryDataType)
		{
			return new DefaultDataLabelTextPropertiesRecord
			{
				CategoryDataType = (CategoryDataType)categoryDataType
			};
		}

		// Token: 0x06001B6B RID: 7019 RVA: 0x0004DDB8 File Offset: 0x0004BFB8
		private SheetPropertiesRecord CreateSheetPropsRecord()
		{
			return new SheetPropertiesRecord
			{
				IsChartTypeManuallyFormatted = false,
				IsPlotVisibleOnly = true,
				IsDoNotSizeWithWindow = false,
				IsDefaultPlotDimensions = true,
				IsAutoPlotArea = false
			};
		}

		// Token: 0x06001B6C RID: 7020 RVA: 0x0004DDEF File Offset: 0x0004BFEF
		private SeriesToChartGroupRecord CreateSeriesToChartGroupRecord()
		{
			return new SeriesToChartGroupRecord();
		}

		// Token: 0x06001B6D RID: 7021 RVA: 0x0004DDF8 File Offset: 0x0004BFF8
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

		// Token: 0x06001B6E RID: 7022 RVA: 0x0004DE28 File Offset: 0x0004C028
		private LinkedDataRecord CreateCategoriesLinkedDataRecord()
		{
			LinkedDataRecord linkedDataRecord = new LinkedDataRecord();
			linkedDataRecord.LinkType = 2;
			linkedDataRecord.ReferenceType = 2;
			linkedDataRecord.IsCustomNumberFormat = false;
			linkedDataRecord.IndexNumberFmtRecord = 0;
			Area3DPtg area3DPtg = new Area3DPtg(0, 31, 1, 1, false, false, false, false, 0);
			linkedDataRecord.FormulaOfLink = new Ptg[]
			{
				area3DPtg
			};
			return linkedDataRecord;
		}

		// Token: 0x06001B6F RID: 7023 RVA: 0x0004DE7C File Offset: 0x0004C07C
		private LinkedDataRecord CreateValuesLinkedDataRecord()
		{
			LinkedDataRecord linkedDataRecord = new LinkedDataRecord();
			linkedDataRecord.LinkType = 1;
			linkedDataRecord.ReferenceType = 2;
			linkedDataRecord.IsCustomNumberFormat = false;
			linkedDataRecord.IndexNumberFmtRecord = 0;
			Area3DPtg area3DPtg = new Area3DPtg(0, 31, 0, 0, false, false, false, false, 0);
			linkedDataRecord.FormulaOfLink = new Ptg[]
			{
				area3DPtg
			};
			return linkedDataRecord;
		}

		// Token: 0x06001B70 RID: 7024 RVA: 0x0004DED0 File Offset: 0x0004C0D0
		private LinkedDataRecord CreateTitleLinkedDataRecord()
		{
			return new LinkedDataRecord
			{
				LinkType = 0,
				ReferenceType = 1,
				IsCustomNumberFormat = false,
				IndexNumberFmtRecord = 0,
				FormulaOfLink = null
			};
		}

		// Token: 0x06001B71 RID: 7025 RVA: 0x0004DF08 File Offset: 0x0004C108
		private SeriesRecord CreateSeriesRecord()
		{
			return new SeriesRecord
			{
				CategoryDataType = SeriesRecord.CATEGORY_DATA_TYPE_NUMERIC,
				ValuesDataType = SeriesRecord.VALUES_DATA_TYPE_NUMERIC,
				NumCategories = 32,
				NumValues = 31,
				BubbleSeriesType = SeriesRecord.BUBBLE_SERIES_TYPE_NUMERIC,
				NumBubbleValues = 0
			};
		}

		// Token: 0x06001B72 RID: 7026 RVA: 0x0004DF54 File Offset: 0x0004C154
		private EndRecord CreateEndRecord()
		{
			return new EndRecord();
		}

		// Token: 0x06001B73 RID: 7027 RVA: 0x0004DF5C File Offset: 0x0004C15C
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

		// Token: 0x06001B74 RID: 7028 RVA: 0x0004DFA8 File Offset: 0x0004C1A8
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

		// Token: 0x06001B75 RID: 7029 RVA: 0x0004DFF4 File Offset: 0x0004C1F4
		private LineFormatRecord CreateLineFormatRecord(bool drawTicks)
		{
			return new LineFormatRecord
			{
				LineColor = 0,
				LinePattern = LineFormatRecord.LINE_PATTERN_SOLID,
				Weight = -1,
				IsAuto = true,
				IsDrawTicks = drawTicks,
				ColourPaletteIndex = 77
			};
		}

		// Token: 0x06001B76 RID: 7030 RVA: 0x0004E038 File Offset: 0x0004C238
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

		// Token: 0x06001B77 RID: 7031 RVA: 0x0004E084 File Offset: 0x0004C284
		private FrameRecord CreateFrameRecord1()
		{
			return new FrameRecord
			{
				BorderType = FrameRecord.BORDER_TYPE_REGULAR,
				IsAutoSize = false,
				IsAutoPosition = true
			};
		}

		// Token: 0x06001B78 RID: 7032 RVA: 0x0004E0B4 File Offset: 0x0004C2B4
		private FrameRecord CreateFrameRecord2()
		{
			return new FrameRecord
			{
				BorderType = FrameRecord.BORDER_TYPE_REGULAR,
				IsAutoSize = true,
				IsAutoPosition = true
			};
		}

		// Token: 0x06001B79 RID: 7033 RVA: 0x0004E0E4 File Offset: 0x0004C2E4
		private PlotGrowthRecord CreatePlotGrowthRecord(int horizScale, int vertScale)
		{
			return new PlotGrowthRecord
			{
				HorizontalScale = horizScale,
				VerticalScale = vertScale
			};
		}

		// Token: 0x06001B7A RID: 7034 RVA: 0x0004E108 File Offset: 0x0004C308
		private SCLRecord CreateSCLRecord(short numerator, short denominator)
		{
			return new SCLRecord
			{
				Denominator = denominator,
				Numerator = numerator
			};
		}

		// Token: 0x06001B7B RID: 7035 RVA: 0x0004E12A File Offset: 0x0004C32A
		private BeginRecord CreateBeginRecord()
		{
			return new BeginRecord();
		}

		// Token: 0x06001B7C RID: 7036 RVA: 0x0004E134 File Offset: 0x0004C334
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

		// Token: 0x06001B7D RID: 7037 RVA: 0x0004E168 File Offset: 0x0004C368
		private UnitsRecord CreateUnitsRecord()
		{
			return new UnitsRecord
			{
				Units = 0
			};
		}

		// Token: 0x06001B7E RID: 7038 RVA: 0x0004E184 File Offset: 0x0004C384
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
				else if (recordBase2 is LinkedDataRecord)
				{
					LinkedDataRecord linkedDataRecord = (LinkedDataRecord)((LinkedDataRecord)recordBase2).Clone();
					if (hssfseries != null)
					{
						hssfseries.InsertData(linkedDataRecord);
					}
					record = linkedDataRecord;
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

		// Token: 0x06001B7F RID: 7039 RVA: 0x0004E470 File Offset: 0x0004C670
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

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x06001B80 RID: 7040 RVA: 0x0004E588 File Offset: 0x0004C788
		public HSSFChartType Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x04000D10 RID: 3344
		private HSSFSheet sheet;

		// Token: 0x04000D11 RID: 3345
		private ChartRecord chartRecord;

		// Token: 0x04000D12 RID: 3346
		private LegendRecord legendRecord;

		// Token: 0x04000D13 RID: 3347
		private ChartTitleFormatRecord chartTitleFormat;

		// Token: 0x04000D14 RID: 3348
		private SeriesTextRecord chartTitleText;

		// Token: 0x04000D15 RID: 3349
		private List<ValueRangeRecord> valueRanges = new List<ValueRangeRecord>();

		// Token: 0x04000D16 RID: 3350
		private HSSFChartType type;

		// Token: 0x04000D17 RID: 3351
		private List<HSSFChart.HSSFSeries> series = new List<HSSFChart.HSSFSeries>();

		// Token: 0x020002EF RID: 751
		public class HSSFSeries
		{
			// Token: 0x06001B81 RID: 7041 RVA: 0x0004E590 File Offset: 0x0004C790
			public HSSFSeries(SeriesRecord series)
			{
				this.series = series;
			}

			// Token: 0x06001B82 RID: 7042 RVA: 0x0004E5A0 File Offset: 0x0004C7A0
			internal void InsertData(LinkedDataRecord data)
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

			// Token: 0x06001B83 RID: 7043 RVA: 0x0004E5EA File Offset: 0x0004C7EA
			internal void SetSeriesTitleText(SeriesTextRecord seriesTitleText)
			{
				this.seriesTitleText = seriesTitleText;
			}

			// Token: 0x170007D3 RID: 2003
			// (get) Token: 0x06001B84 RID: 7044 RVA: 0x0004E5F3 File Offset: 0x0004C7F3
			public short NumValues
			{
				get
				{
					return this.series.NumValues;
				}
			}

			// Token: 0x170007D4 RID: 2004
			// (get) Token: 0x06001B85 RID: 7045 RVA: 0x0004E600 File Offset: 0x0004C800
			public short ValueType
			{
				get
				{
					return this.series.ValuesDataType;
				}
			}

			// Token: 0x170007D5 RID: 2005
			// (get) Token: 0x06001B86 RID: 7046 RVA: 0x0004E60D File Offset: 0x0004C80D
			// (set) Token: 0x06001B87 RID: 7047 RVA: 0x0004E624 File Offset: 0x0004C824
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

			// Token: 0x06001B88 RID: 7048 RVA: 0x0004E645 File Offset: 0x0004C845
			public LinkedDataRecord GetDataName()
			{
				return this.dataName;
			}

			// Token: 0x06001B89 RID: 7049 RVA: 0x0004E64D File Offset: 0x0004C84D
			public LinkedDataRecord GetDataValues()
			{
				return this.dataValues;
			}

			// Token: 0x06001B8A RID: 7050 RVA: 0x0004E655 File Offset: 0x0004C855
			public LinkedDataRecord GetDataCategoryLabels()
			{
				return this.dataCategoryLabels;
			}

			// Token: 0x06001B8B RID: 7051 RVA: 0x0004E65D File Offset: 0x0004C85D
			public LinkedDataRecord GetDataSecondaryCategoryLabels()
			{
				return this.dataSecondaryCategoryLabels;
			}

			// Token: 0x06001B8C RID: 7052 RVA: 0x0004E665 File Offset: 0x0004C865
			public SeriesRecord GetSeries()
			{
				return this.series;
			}

			// Token: 0x06001B8D RID: 7053 RVA: 0x0004E670 File Offset: 0x0004C870
			private CellRangeAddressBase GetCellRange(LinkedDataRecord linkedDataRecord)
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

			// Token: 0x06001B8E RID: 7054 RVA: 0x0004E6E7 File Offset: 0x0004C8E7
			public CellRangeAddressBase GetValuesCellRange()
			{
				return this.GetCellRange(this.dataValues);
			}

			// Token: 0x06001B8F RID: 7055 RVA: 0x0004E6F5 File Offset: 0x0004C8F5
			public CellRangeAddressBase GetCategoryLabelsCellRange()
			{
				return this.GetCellRange(this.dataCategoryLabels);
			}

			// Token: 0x06001B90 RID: 7056 RVA: 0x0004E704 File Offset: 0x0004C904
			private int SetVerticalCellRange(LinkedDataRecord linkedDataRecord, CellRangeAddressBase range)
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

			// Token: 0x06001B91 RID: 7057 RVA: 0x0004E7C4 File Offset: 0x0004C9C4
			public void SetValuesCellRange(CellRangeAddressBase range)
			{
				int num = this.SetVerticalCellRange(this.dataValues, range);
				this.series.NumValues = (short)num;
			}

			// Token: 0x06001B92 RID: 7058 RVA: 0x0004E7EC File Offset: 0x0004C9EC
			public void SetCategoryLabelsCellRange(CellRangeAddressBase range)
			{
				int num = this.SetVerticalCellRange(this.dataCategoryLabels, range);
				this.series.NumCategories = (short)num;
			}

			// Token: 0x04000D18 RID: 3352
			internal SeriesRecord series;

			// Token: 0x04000D19 RID: 3353
			internal SeriesTextRecord seriesTitleText;

			// Token: 0x04000D1A RID: 3354
			private LinkedDataRecord dataName;

			// Token: 0x04000D1B RID: 3355
			private LinkedDataRecord dataValues;

			// Token: 0x04000D1C RID: 3356
			private LinkedDataRecord dataCategoryLabels;

			// Token: 0x04000D1D RID: 3357
			private LinkedDataRecord dataSecondaryCategoryLabels;
		}
	}
}
