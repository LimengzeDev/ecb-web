using System;
using NPOI.OpenXmlFormats.Dml.Chart;
using NPOI.SS.UserModel.Charts;
using NPOI.SS.Util;

namespace NPOI.XSSF.UserModel.Charts
{
	// Token: 0x02000022 RID: 34
	public class AbstractXSSFChartSeries : IChartSeries
	{
		// Token: 0x06000186 RID: 390 RVA: 0x0000956A File Offset: 0x0000776A
		public void SetTitle(string title)
		{
			this.titleType = new TitleType?(0);
			this.titleValue = title;
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0000957F File Offset: 0x0000777F
		public void SetTitle(CellReference titleReference)
		{
			this.titleType = new TitleType?(1);
			this.titleRef = titleReference;
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00009594 File Offset: 0x00007794
		public string GetTitleString()
		{
			if (this.titleType == 0)
			{
				return this.titleValue;
			}
			throw new InvalidOperationException("Title type is not String.");
		}

		// Token: 0x06000189 RID: 393 RVA: 0x000095D0 File Offset: 0x000077D0
		public CellReference GetTitleCellReference()
		{
			if (this.titleType == 1)
			{
				return this.titleRef;
			}
			throw new InvalidOperationException("Title type is not CellReference.");
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000960B File Offset: 0x0000780B
		public TitleType? GetTitleType()
		{
			return this.titleType;
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600018B RID: 395 RVA: 0x00009613 File Offset: 0x00007813
		protected bool IsTitleSet
		{
			get
			{
				return this.titleType != null;
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00009620 File Offset: 0x00007820
		protected CT_SerTx GetCTSerTx()
		{
			CT_SerTx ct_SerTx = new CT_SerTx();
			TitleType? titleType = this.titleType;
			TitleType valueOrDefault = titleType.GetValueOrDefault();
			if (titleType != null)
			{
				switch (valueOrDefault)
				{
				case 0:
					ct_SerTx.v = this.titleValue;
					return ct_SerTx;
				case 1:
					ct_SerTx.AddNewStrRef().f = this.titleRef.FormatAsString();
					return ct_SerTx;
				}
			}
			throw new InvalidOperationException("Unkown title type: " + this.titleType);
		}

		// Token: 0x04000093 RID: 147
		private string titleValue;

		// Token: 0x04000094 RID: 148
		private CellReference titleRef;

		// Token: 0x04000095 RID: 149
		private TitleType? titleType;
	}
}
