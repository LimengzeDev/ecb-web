using System;
using System.ComponentModel;

namespace System.Web.UI
{
	// Token: 0x02000273 RID: 627
	[DataBindingHandler("System.Web.UI.Design.TextDataBindingHandler, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ToolboxItem(false)]
	public sealed class DesignerDataBoundLiteralControl : Control
	{
		// Token: 0x06001DD3 RID: 7635 RVA: 0x00060A39 File Offset: 0x0005EC39
		public DesignerDataBoundLiteralControl()
		{
			base.PreventAutoID();
		}

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x06001DD4 RID: 7636 RVA: 0x00060A47 File Offset: 0x0005EC47
		// (set) Token: 0x06001DD5 RID: 7637 RVA: 0x00060A4F File Offset: 0x0005EC4F
		public string Text
		{
			get
			{
				return this._text;
			}
			set
			{
				this._text = ((value != null) ? value : string.Empty);
			}
		}

		// Token: 0x06001DD6 RID: 7638 RVA: 0x0006099F File Offset: 0x0005EB9F
		protected override ControlCollection CreateControlCollection()
		{
			return new EmptyControlCollection(this);
		}

		// Token: 0x06001DD7 RID: 7639 RVA: 0x00060A62 File Offset: 0x0005EC62
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				this._text = (string)savedState;
			}
		}

		// Token: 0x06001DD8 RID: 7640 RVA: 0x00060A73 File Offset: 0x0005EC73
		protected internal override void Render(HtmlTextWriter output)
		{
			output.Write(this._text);
		}

		// Token: 0x06001DD9 RID: 7641 RVA: 0x00060A47 File Offset: 0x0005EC47
		protected override object SaveViewState()
		{
			return this._text;
		}

		// Token: 0x0400196A RID: 6506
		private string _text;
	}
}
