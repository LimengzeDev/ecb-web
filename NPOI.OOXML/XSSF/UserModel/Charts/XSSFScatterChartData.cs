using System;
using System.Collections.Generic;
using NPOI.OpenXmlFormats.Dml.Chart;
using NPOI.SS.UserModel;
using NPOI.SS.UserModel.Charts;

namespace NPOI.XSSF.UserModel.Charts
{
	// Token: 0x0200002B RID: 43
	public class XSSFScatterChartData<Tx, Ty> : IScatterChartData<Tx, Ty>, IChartData
	{
		// Token: 0x060001FE RID: 510 RVA: 0x0000A633 File Offset: 0x00008833
		public XSSFScatterChartData()
		{
			this.series = new List<IScatterChartSeries<Tx, Ty>>();
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000A648 File Offset: 0x00008848
		public IScatterChartSeries<Tx, Ty> AddSeries(IChartDataSource<Tx> xs, IChartDataSource<Ty> ys)
		{
			if (!ys.IsNumeric)
			{
				throw new ArgumentException("Y axis data source must be numeric.");
			}
			int count = this.series.Count;
			XSSFScatterChartData<Tx, Ty>.Series series = new XSSFScatterChartData<Tx, Ty>.Series(count, count, xs, ys);
			this.series.Add(series);
			return series;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000A68C File Offset: 0x0000888C
		public void FillChart(IChart chart, IChartAxis[] axis)
		{
			if (!(chart is XSSFChart))
			{
				throw new ArgumentException("Chart must be instance of XSSFChart");
			}
			XSSFChart xssfchart = (XSSFChart)chart;
			CT_PlotArea plotArea = xssfchart.GetCTChart().plotArea;
			CT_ScatterChart ct_ScatterChart = plotArea.AddNewScatterChart();
			this.AddStyle(ct_ScatterChart);
			foreach (IScatterChartSeries<Tx, Ty> scatterChartSeries in this.series)
			{
				XSSFScatterChartData<Tx, Ty>.Series series = (XSSFScatterChartData<Tx, Ty>.Series)scatterChartSeries;
				series.AddToChart(ct_ScatterChart);
			}
			foreach (IChartAxis chartAxis in axis)
			{
				ct_ScatterChart.AddNewAxId().val = (uint)chartAxis.Id;
			}
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0000A74C File Offset: 0x0000894C
		public List<IScatterChartSeries<Tx, Ty>> GetSeries()
		{
			return this.series;
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0000A754 File Offset: 0x00008954
		private void AddStyle(CT_ScatterChart ctScatterChart)
		{
			CT_ScatterStyle ct_ScatterStyle = ctScatterChart.AddNewScatterStyle();
			ct_ScatterStyle.val = ST_ScatterStyle.lineMarker;
		}

		// Token: 0x040000A4 RID: 164
		private List<IScatterChartSeries<Tx, Ty>> series;

		// Token: 0x0200002C RID: 44
		internal class Series : AbstractXSSFChartSeries, IScatterChartSeries<Tx, Ty>, IChartSeries
		{
			// Token: 0x06000203 RID: 515 RVA: 0x0000A76F File Offset: 0x0000896F
			internal Series(int id, int order, IChartDataSource<Tx> xs, IChartDataSource<Ty> ys)
			{
				this.id = id;
				this.order = order;
				this.xs = xs;
				this.ys = ys;
			}

			// Token: 0x06000204 RID: 516 RVA: 0x0000A794 File Offset: 0x00008994
			public IChartDataSource<Tx> GetXValues()
			{
				return this.xs;
			}

			// Token: 0x06000205 RID: 517 RVA: 0x0000A79C File Offset: 0x0000899C
			public IChartDataSource<Ty> GetYValues()
			{
				return this.ys;
			}

			// Token: 0x06000206 RID: 518 RVA: 0x0000A7A4 File Offset: 0x000089A4
			public void SetUseCache(bool useCache)
			{
				this.useCache = useCache;
			}

			// Token: 0x06000207 RID: 519 RVA: 0x0000A7B0 File Offset: 0x000089B0
			internal void AddToChart(CT_ScatterChart ctScatterChart)
			{
				CT_ScatterSer ct_ScatterSer = ctScatterChart.AddNewSer();
				ct_ScatterSer.AddNewIdx().val = (uint)this.id;
				ct_ScatterSer.AddNewOrder().val = (uint)this.order;
				CT_AxDataSource ctAxDataSource = ct_ScatterSer.AddNewXVal();
				XSSFChartUtil.BuildAxDataSource<Tx>(ctAxDataSource, this.xs);
				CT_NumDataSource ctNumDataSource = ct_ScatterSer.AddNewYVal();
				XSSFChartUtil.BuildNumDataSource<Ty>(ctNumDataSource, this.ys);
				if (base.IsTitleSet)
				{
					ct_ScatterSer.tx = base.GetCTSerTx();
				}
			}

			// Token: 0x040000A5 RID: 165
			private int id;

			// Token: 0x040000A6 RID: 166
			private int order;

			// Token: 0x040000A7 RID: 167
			private bool useCache;

			// Token: 0x040000A8 RID: 168
			private IChartDataSource<Tx> xs;

			// Token: 0x040000A9 RID: 169
			private IChartDataSource<Ty> ys;
		}
	}
}
