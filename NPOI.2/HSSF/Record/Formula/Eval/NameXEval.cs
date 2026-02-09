using System;
using System.Text;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x020003A6 RID: 934
	public class NameXEval : ValueEval
	{
		// Token: 0x060021DF RID: 8671 RVA: 0x0006307A File Offset: 0x0006127A
		public NameXEval(NameXPtg ptg)
		{
			this._ptg = ptg;
		}

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x060021E0 RID: 8672 RVA: 0x00063089 File Offset: 0x00061289
		public NameXPtg Ptg
		{
			get
			{
				return this._ptg;
			}
		}

		// Token: 0x060021E1 RID: 8673 RVA: 0x00063094 File Offset: 0x00061294
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this._ptg.SheetRefIndex).Append(", ").Append(this._ptg.NameIndex);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x04001009 RID: 4105
		private NameXPtg _ptg;
	}
}
