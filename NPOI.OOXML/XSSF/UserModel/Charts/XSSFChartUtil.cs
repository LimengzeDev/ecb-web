using System;
using NPOI.OpenXmlFormats.Dml.Chart;
using NPOI.SS.UserModel.Charts;

namespace NPOI.XSSF.UserModel.Charts
{
	// Token: 0x02000027 RID: 39
	internal class XSSFChartUtil
	{
		// Token: 0x060001D2 RID: 466 RVA: 0x00009E77 File Offset: 0x00008077
		private XSSFChartUtil()
		{
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00009E80 File Offset: 0x00008080
		public static void BuildAxDataSource<T>(CT_AxDataSource ctAxDataSource, IChartDataSource<T> dataSource)
		{
			if (dataSource.IsNumeric)
			{
				if (dataSource.IsReference)
				{
					XSSFChartUtil.BuildNumRef<T>(ctAxDataSource.AddNewNumRef(), dataSource);
					return;
				}
				XSSFChartUtil.BuildNumLit<T>(ctAxDataSource.AddNewNumLit(), dataSource);
				return;
			}
			else
			{
				if (dataSource.IsReference)
				{
					XSSFChartUtil.BuildStrRef<T>(ctAxDataSource.AddNewStrRef(), dataSource);
					return;
				}
				XSSFChartUtil.BuildStrLit<T>(ctAxDataSource.AddNewStrLit(), dataSource);
				return;
			}
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00009ED8 File Offset: 0x000080D8
		public static void BuildNumDataSource<T>(CT_NumDataSource ctNumDataSource, IChartDataSource<T> dataSource)
		{
			if (dataSource.IsReference)
			{
				XSSFChartUtil.BuildNumRef<T>(ctNumDataSource.AddNewNumRef(), dataSource);
				return;
			}
			XSSFChartUtil.BuildNumLit<T>(ctNumDataSource.AddNewNumLit(), dataSource);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00009EFC File Offset: 0x000080FC
		private static void BuildNumRef<T>(CT_NumRef ctNumRef, IChartDataSource<T> dataSource)
		{
			ctNumRef.f = dataSource.FormulaString;
			CT_NumData cache = ctNumRef.AddNewNumCache();
			XSSFChartUtil.FillNumCache<T>(cache, dataSource);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00009F23 File Offset: 0x00008123
		private static void BuildNumLit<T>(CT_NumData ctNumData, IChartDataSource<T> dataSource)
		{
			XSSFChartUtil.FillNumCache<T>(ctNumData, dataSource);
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00009F2C File Offset: 0x0000812C
		private static void BuildStrRef<T>(CT_StrRef ctStrRef, IChartDataSource<T> dataSource)
		{
			ctStrRef.f = dataSource.FormulaString;
			CT_StrData cache = ctStrRef.AddNewStrCache();
			XSSFChartUtil.FillStringCache<T>(cache, dataSource);
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00009F53 File Offset: 0x00008153
		private static void BuildStrLit<T>(CT_StrData ctStrData, IChartDataSource<T> dataSource)
		{
			XSSFChartUtil.FillStringCache<T>(ctStrData, dataSource);
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00009F5C File Offset: 0x0000815C
		private static void FillStringCache<T>(CT_StrData cache, IChartDataSource<T> dataSource)
		{
			int pointCount = dataSource.PointCount;
			cache.AddNewPtCount().val = (uint)pointCount;
			for (int i = 0; i < pointCount; i++)
			{
				object obj = dataSource.GetPointAt(i);
				if (obj != null)
				{
					CT_StrVal ct_StrVal = cache.AddNewPt();
					ct_StrVal.idx = (uint)i;
					ct_StrVal.v = obj.ToString();
				}
			}
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00009FB4 File Offset: 0x000081B4
		private static void FillNumCache<T>(CT_NumData cache, IChartDataSource<T> dataSource)
		{
			int pointCount = dataSource.PointCount;
			cache.AddNewPtCount().val = (uint)pointCount;
			for (int i = 0; i < pointCount; i++)
			{
				double d = Convert.ToDouble(dataSource.GetPointAt(i));
				if (!double.IsNaN(d))
				{
					CT_NumVal ct_NumVal = cache.AddNewPt();
					ct_NumVal.idx = (uint)i;
					ct_NumVal.v = d.ToString();
				}
			}
		}
	}
}
