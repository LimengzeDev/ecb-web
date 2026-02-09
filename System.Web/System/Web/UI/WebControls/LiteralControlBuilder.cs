using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000459 RID: 1113
	public class LiteralControlBuilder : ControlBuilder
	{
		// Token: 0x060035F3 RID: 13811 RVA: 0x0000782E File Offset: 0x00005A2E
		public override bool AllowWhitespaceLiterals()
		{
			return false;
		}

		// Token: 0x060035F4 RID: 13812 RVA: 0x000AE857 File Offset: 0x000ACA57
		public override void AppendLiteralString(string s)
		{
			if (Util.IsWhiteSpaceString(s))
			{
				base.AppendLiteralString(s);
				return;
			}
			base.PreprocessAttribute(string.Empty, "text", s, false, 0, 0);
		}

		// Token: 0x060035F5 RID: 13813 RVA: 0x000AE87D File Offset: 0x000ACA7D
		public override void AppendSubBuilder(ControlBuilder subBuilder)
		{
			throw new HttpException(SR.GetString("Control_does_not_allow_children", new object[]
			{
				base.ControlType.ToString()
			}));
		}
	}
}
