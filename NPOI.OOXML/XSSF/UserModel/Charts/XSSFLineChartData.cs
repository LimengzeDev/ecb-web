using System;
using System.Collections.Generic;
using NPOI.OpenXmlFormats.Dml.Chart;
using NPOI.SS.UserModel;
using NPOI.SS.UserModel.Charts;

namespace NPOI.XSSF.UserModel.Charts
{
	// Token: 0x02000028 RID: 40
	public class XSSFLineChartData<Tx, Ty> : ILineChartData<Tx, Ty>, IChartData
	{
		// Token: 0x060001DB RID: 475 RVA: 0x0000A015 File Offset: 0x00008215
		public XSSFLineChartData()
		{
			this.series = new List<ILineChartSeries<Tx, Ty>>();
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000A028 File Offset: 0x00008228
		public ILineChartSeries<Tx, Ty> AddSeries(IChartDataSource<Tx> categoryAxisData, IChartDataSource<Ty> values)
		{
			if (!values.IsNumeric)
			{
				throw new ArgumentException("Value data source must be numeric.");
			}
			int count = this.series.Count;
			XSSFLineChartData<Tx, Ty>.Series series = new XSSFLineChartData<Tx, Ty>.Series(count, count, categoryAxisData, values);
			this.series.Add(series);
			return series;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0000A06B File Offset: 0x0000826B
		public List<ILineChartSeries<Tx, Ty>> GetSeries()
		{
			return this.series;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000A074 File Offset: 0x00008274
		public void FillChart(IChart chart, params IChartAxis[] axis)
		{
			if (!(chart is XSSFChart))
			{
				throw new ArgumentException("Chart must be instance of XSSFChart");
			}
			XSSFChart xssfchart = (XSSFChart)chart;
			CT_PlotArea plotArea = xssfchart.GetCTChart().plotArea;
			CT_LineChart ct_LineChart = plotArea.AddNewLineChart();
			ct_LineChart.AddNewVaryColors().val = 0;
			foreach (ILineChartSeries<Tx, Ty> lineChartSeries in this.series)
			{
				XSSFLineChartData<Tx, Ty>.Series series = (XSSFLineChartData<Tx, Ty>.Series)lineChartSeries;
				series.AddToChart(ct_LineChart);
			}
			foreach (IChartAxis chartAxis in axis)
			{
				ct_LineChart.AddNewAxId().val = (uint)chartAxis.Id;
			}
		}

		// Token: 0x0400009C RID: 156
		private List<ILineChartSeries<Tx, Ty>> series;

		// Token: 0x02000029 RID: 41
		public class Series : AbstractXSSFChartSeries, ILineChartSeries<Tx, Ty>, IChartSeries
		{
			// Token: 0x060001DF RID: 479 RVA: 0x0000A138 File Offset: 0x00008338
			internal Series(int id, int order, IChartDataSource<Tx> categories, IChartDataSource<Ty> values)
			{
				this.id = id;
				this.order = order;
				this.categories = categories;
				this.values = values;
			}

			// Token: 0x060001E0 RID: 480 RVA: 0x0000A15D File Offset: 0x0000835D
			public IChartDataSource<Tx> GetCategoryAxisData()
			{
				return this.categories;
			}

			// Token: 0x060001E1 RID: 481 RVA: 0x0000A165 File Offset: 0x00008365
			public IChartDataSource<Ty> GetValues()
			{
				return this.values;
			}

			// Token: 0x060001E2 RID: 482 RVA: 0x0000A170 File Offset: 0x00008370
			internal void AddToChart(CT_LineChart ctLineChart)
			{
				CT_LineSer ct_LineSer = ctLineChart.AddNewSer();
				CT_Grouping ct_Grouping = ctLineChart.AddNewGrouping();
				ct_Grouping.val = ST_Grouping.standard;
				ct_LineSer.AddNewIdx().val = (uint)this.id;
				ct_LineSer.AddNewOrder().val = (uint)this.order;
				ct_LineSer.AddNewMarker().AddNewSymbol().val = ST_MarkerStyle.none;
				CT_AxDataSource ctAxDataSource = ct_LineSer.AddNewCat();
				XSSFChartUtil.BuildAxDataSource<Tx>(ctAxDataSource, this.categories);
				CT_NumDataSource ctNumDataSource = ct_LineSer.AddNewVal();
				XSSFChartUtil.BuildNumDataSource<Ty>(ctNumDataSource, this.values);
				if (base.IsTitleSet)
				{
					ct_LineSer.tx = base.GetCTSerTx();
				}
			}

			// Token: 0x0400009D RID: 157
			private int id;

			// Token: 0x0400009E RID: 158
			private int order;

			// Token: 0x0400009F RID: 159
			private IChartDataSource<Tx> categories;

			// Token: 0x040000A0 RID: 160
			private IChartDataSource<Ty> values;
		}
	}
}
