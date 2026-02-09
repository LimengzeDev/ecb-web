using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x0200000A RID: 10
	internal class CssWrapper : CssCollection
	{
		// Token: 0x0600006B RID: 107 RVA: 0x00003600 File Offset: 0x00002600
		public CssWrapper(WebControl ctrl)
		{
			this._Control = ctrl;
			base.Merge(this.Style, true);
			base.ItemAdded += this.OnAdd;
			base.ItemRemoved += this.OnRemove;
			base.Cleared += this.OnClear;
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00003660 File Offset: 0x00002660
		protected CssStyleCollection Style
		{
			get
			{
				return this._Control.Style;
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00003678 File Offset: 0x00002678
		public override object Clone()
		{
			CssWrapper cssWrapper = (CssWrapper)base.Clone();
			cssWrapper._Control = this._Control;
			return cssWrapper;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000036A0 File Offset: 0x000026A0
		private void OnAdd(CssCollection c, CssEventArgs e)
		{
			this.Style.Add(e.Name, e.Value);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000036C4 File Offset: 0x000026C4
		private void OnRemove(CssCollection c, CssEventArgs e)
		{
			this.Style.Remove(e.Name);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000036E4 File Offset: 0x000026E4
		private void OnClear(object s, EventArgs e)
		{
			this.Style.Clear();
		}

		// Token: 0x04000012 RID: 18
		private WebControl _Control;
	}
}
