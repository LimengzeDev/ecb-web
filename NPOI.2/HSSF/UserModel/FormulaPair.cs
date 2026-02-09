using System;
using NPOI.HSSF.Record.Formula;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200023C RID: 572
	public class FormulaPair
	{
		// Token: 0x060014E2 RID: 5346 RVA: 0x00038714 File Offset: 0x00036914
		public FormulaPair(Ptg[] formula1, Ptg[] formula2)
		{
			this._formula1 = formula1;
			this._formula2 = formula2;
		}

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x060014E3 RID: 5347 RVA: 0x0003872A File Offset: 0x0003692A
		public Ptg[] Formula1
		{
			get
			{
				return this._formula1;
			}
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x060014E4 RID: 5348 RVA: 0x00038732 File Offset: 0x00036932
		public Ptg[] Formula2
		{
			get
			{
				return this._formula2;
			}
		}

		// Token: 0x04000940 RID: 2368
		private Ptg[] _formula1;

		// Token: 0x04000941 RID: 2369
		private Ptg[] _formula2;
	}
}
