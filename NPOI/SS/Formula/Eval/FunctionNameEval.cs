using System;
using System.Text;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003E4 RID: 996
	public class FunctionNameEval : ValueEval
	{
		// Token: 0x0600273A RID: 10042 RVA: 0x0007EB9B File Offset: 0x0007CD9B
		public FunctionNameEval(string functionName)
		{
			this._functionName = functionName;
		}

		// Token: 0x17000BA3 RID: 2979
		// (get) Token: 0x0600273B RID: 10043 RVA: 0x0007EBAA File Offset: 0x0007CDAA
		public string FunctionName
		{
			get
			{
				return this._functionName;
			}
		}

		// Token: 0x0600273C RID: 10044 RVA: 0x0007EBB4 File Offset: 0x0007CDB4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this._functionName);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x040012F6 RID: 4854
		private string _functionName;
	}
}
