using System;
using System.Text;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000C5 RID: 197
	public class Proper : SingleArgTextFunc
	{
		// Token: 0x0600044A RID: 1098 RVA: 0x0001101C File Offset: 0x0000F21C
		public override ValueEval Evaluate(string text)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text2 = text.ToLower();
			string text3 = text.ToUpper();
			bool flag = char.IsLetter(text[0]);
			stringBuilder.Append(text3[0]);
			for (int i = 1; i < text.Length; i++)
			{
				bool flag2 = !flag;
				if (flag2)
				{
					stringBuilder.Append(text3[i]);
				}
				else
				{
					stringBuilder.Append(text2[i]);
				}
				flag = char.IsLetter(text[i]);
			}
			return new StringEval(stringBuilder.ToString());
		}
	}
}
