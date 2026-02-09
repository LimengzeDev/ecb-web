using System;
using System.Text;
using NPOI.SS.Formula.PTG;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003F4 RID: 1012
	public class StringEval : StringValueEval, ValueEval
	{
		// Token: 0x0600277E RID: 10110 RVA: 0x0007F62F File Offset: 0x0007D82F
		public StringEval(Ptg ptg) : this(((StringPtg)ptg).Value)
		{
		}

		// Token: 0x0600277F RID: 10111 RVA: 0x0007F642 File Offset: 0x0007D842
		public StringEval(string value)
		{
			if (value == null)
			{
				throw new ArgumentException("value must not be null");
			}
			this.value = value;
		}

		// Token: 0x17000BB2 RID: 2994
		// (get) Token: 0x06002780 RID: 10112 RVA: 0x0007F65F File Offset: 0x0007D85F
		public string StringValue
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x06002781 RID: 10113 RVA: 0x0007F668 File Offset: 0x0007D868
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this.value);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x0400130A RID: 4874
		public static readonly StringEval EMPTY_INSTANCE = new StringEval("");

		// Token: 0x0400130B RID: 4875
		private string value;
	}
}
