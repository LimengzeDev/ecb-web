using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005B5 RID: 1461
	public class WebPartVerbsEventArgs : EventArgs
	{
		// Token: 0x060049E8 RID: 18920 RVA: 0x000F53B8 File Offset: 0x000F35B8
		public WebPartVerbsEventArgs() : this(null)
		{
		}

		// Token: 0x060049E9 RID: 18921 RVA: 0x000F53C1 File Offset: 0x000F35C1
		public WebPartVerbsEventArgs(WebPartVerbCollection verbs)
		{
			this._verbs = verbs;
		}

		// Token: 0x170015B0 RID: 5552
		// (get) Token: 0x060049EA RID: 18922 RVA: 0x000F53D0 File Offset: 0x000F35D0
		// (set) Token: 0x060049EB RID: 18923 RVA: 0x000F53E6 File Offset: 0x000F35E6
		public WebPartVerbCollection Verbs
		{
			get
			{
				if (this._verbs == null)
				{
					return WebPartVerbCollection.Empty;
				}
				return this._verbs;
			}
			set
			{
				this._verbs = value;
			}
		}

		// Token: 0x040027C0 RID: 10176
		private WebPartVerbCollection _verbs;
	}
}
