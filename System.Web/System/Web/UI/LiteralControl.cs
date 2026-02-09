using System;
using System.ComponentModel;

namespace System.Web.UI
{
	// Token: 0x020002BF RID: 703
	[ToolboxItem(false)]
	public class LiteralControl : Control, ITextControl
	{
		// Token: 0x06001FDC RID: 8156 RVA: 0x000655F8 File Offset: 0x000637F8
		public LiteralControl()
		{
			base.PreventAutoID();
			base.SetEnableViewStateInternal(false);
		}

		// Token: 0x06001FDD RID: 8157 RVA: 0x0006560D File Offset: 0x0006380D
		public LiteralControl(string text) : this()
		{
			this._text = ((text != null) ? text : string.Empty);
		}

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06001FDE RID: 8158 RVA: 0x00065626 File Offset: 0x00063826
		// (set) Token: 0x06001FDF RID: 8159 RVA: 0x0006562E File Offset: 0x0006382E
		public virtual string Text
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

		// Token: 0x06001FE0 RID: 8160 RVA: 0x0006099F File Offset: 0x0005EB9F
		protected override ControlCollection CreateControlCollection()
		{
			return new EmptyControlCollection(this);
		}

		// Token: 0x06001FE1 RID: 8161 RVA: 0x00065641 File Offset: 0x00063841
		protected internal override void Render(HtmlTextWriter output)
		{
			output.Write(this._text);
		}

		// Token: 0x06001FE2 RID: 8162 RVA: 0x0006564F File Offset: 0x0006384F
		internal override void InitRecursive(Control namingContainer)
		{
			this.ResolveAdapter();
			if (base.AdapterInternal != null)
			{
				base.AdapterInternal.OnInit(EventArgs.Empty);
				return;
			}
			this.OnInit(EventArgs.Empty);
		}

		// Token: 0x06001FE3 RID: 8163 RVA: 0x0006567C File Offset: 0x0006387C
		internal override void LoadRecursive()
		{
			if (base.AdapterInternal != null)
			{
				base.AdapterInternal.OnLoad(EventArgs.Empty);
				return;
			}
			this.OnLoad(EventArgs.Empty);
		}

		// Token: 0x06001FE4 RID: 8164 RVA: 0x000656A2 File Offset: 0x000638A2
		internal override void PreRenderRecursiveInternal()
		{
			if (base.AdapterInternal != null)
			{
				base.AdapterInternal.OnPreRender(EventArgs.Empty);
				return;
			}
			this.OnPreRender(EventArgs.Empty);
		}

		// Token: 0x06001FE5 RID: 8165 RVA: 0x000656C8 File Offset: 0x000638C8
		internal override void UnloadRecursive(bool dispose)
		{
			if (base.AdapterInternal != null)
			{
				base.AdapterInternal.OnUnload(EventArgs.Empty);
			}
			else
			{
				this.OnUnload(EventArgs.Empty);
			}
			if (dispose)
			{
				this.Dispose();
			}
		}

		// Token: 0x04001AB6 RID: 6838
		internal string _text;
	}
}
