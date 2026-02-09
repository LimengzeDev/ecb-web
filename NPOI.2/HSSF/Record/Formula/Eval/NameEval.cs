using System;
using System.Text;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x02000366 RID: 870
	public class NameEval : ValueEval
	{
		// Token: 0x0600203B RID: 8251 RVA: 0x0005D998 File Offset: 0x0005BB98
		public NameEval(string functionName)
		{
			this._functionName = functionName;
		}

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x0600203C RID: 8252 RVA: 0x0005D9A7 File Offset: 0x0005BBA7
		public string FunctionName
		{
			get
			{
				return this._functionName;
			}
		}

		// Token: 0x0600203D RID: 8253 RVA: 0x0005D9B0 File Offset: 0x0005BBB0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this._functionName);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x04000F81 RID: 3969
		private string _functionName;
	}
}
