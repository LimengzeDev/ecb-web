using System;
using System.Text;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x02000303 RID: 771
	public class StringEval : StringValueEval, ValueEval
	{
		// Token: 0x06001C5A RID: 7258 RVA: 0x00050B73 File Offset: 0x0004ED73
		public StringEval(Ptg ptg) : this(((StringPtg)ptg).Value)
		{
		}

		// Token: 0x06001C5B RID: 7259 RVA: 0x00050B86 File Offset: 0x0004ED86
		public StringEval(string value)
		{
			if (value == null)
			{
				throw new ArgumentException("value must not be null");
			}
			this.value = value;
		}

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x06001C5C RID: 7260 RVA: 0x00050BA3 File Offset: 0x0004EDA3
		public string StringValue
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x06001C5D RID: 7261 RVA: 0x00050BAC File Offset: 0x0004EDAC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this.value);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x04000D69 RID: 3433
		public static StringEval EMPTY_INSTANCE = new StringEval("");

		// Token: 0x04000D6A RID: 3434
		private string value;
	}
}
