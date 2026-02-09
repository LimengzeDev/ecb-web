using System;
using NPOI.SS.UserModel.Charts;

namespace NPOI.XSSF.UserModel.Charts
{
	// Token: 0x02000025 RID: 37
	public class XSSFChartDataFactory : IChartDataFactory
	{
		// Token: 0x060001C4 RID: 452 RVA: 0x00009CA1 File Offset: 0x00007EA1
		private XSSFChartDataFactory()
		{
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00009CA9 File Offset: 0x00007EA9
		public IScatterChartData<Tx, Ty> CreateScatterChartData<Tx, Ty>()
		{
			return new XSSFScatterChartData<Tx, Ty>();
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00009CB0 File Offset: 0x00007EB0
		public ILineChartData<Tx, Ty> CreateLineChartData<Tx, Ty>()
		{
			return new XSSFLineChartData<Tx, Ty>();
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00009CB7 File Offset: 0x00007EB7
		public static XSSFChartDataFactory GetInstance()
		{
			if (XSSFChartDataFactory.instance == null)
			{
				XSSFChartDataFactory.instance = new XSSFChartDataFactory();
			}
			return XSSFChartDataFactory.instance;
		}

		// Token: 0x0400009A RID: 154
		private static XSSFChartDataFactory instance;
	}
}
