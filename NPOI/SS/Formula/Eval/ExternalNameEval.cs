using System;
using System.Text;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003E5 RID: 997
	public class ExternalNameEval : ValueEval
	{
		// Token: 0x0600273D RID: 10045 RVA: 0x0007EC04 File Offset: 0x0007CE04
		public ExternalNameEval(IEvaluationName name)
		{
			this._name = name;
		}

		// Token: 0x17000BA4 RID: 2980
		// (get) Token: 0x0600273E RID: 10046 RVA: 0x0007EC13 File Offset: 0x0007CE13
		public IEvaluationName Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x0600273F RID: 10047 RVA: 0x0007EC1C File Offset: 0x0007CE1C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this._name.NameText);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x040012F7 RID: 4855
		private IEvaluationName _name;
	}
}
