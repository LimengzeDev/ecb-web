using System;

namespace System.Web
{
	// Token: 0x02000076 RID: 118
	public class HtmlString : IHtmlString
	{
		// Token: 0x060006D1 RID: 1745 RVA: 0x0000CC61 File Offset: 0x0000AE61
		public HtmlString(string value)
		{
			this._htmlString = value;
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x0000CC70 File Offset: 0x0000AE70
		public string ToHtmlString()
		{
			return this._htmlString;
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x0000CC70 File Offset: 0x0000AE70
		public override string ToString()
		{
			return this._htmlString;
		}

		// Token: 0x04000232 RID: 562
		private string _htmlString;
	}
}
