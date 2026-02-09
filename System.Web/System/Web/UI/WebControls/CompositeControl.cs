using System;
using System.ComponentModel;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200039C RID: 924
	[Designer("System.Web.UI.Design.WebControls.CompositeControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public abstract class CompositeControl : WebControl, INamingContainer, ICompositeControlDesignerAccessor
	{
		// Token: 0x17000C89 RID: 3209
		// (get) Token: 0x06002C38 RID: 11320 RVA: 0x0008550A File Offset: 0x0008370A
		public override ControlCollection Controls
		{
			get
			{
				this.EnsureChildControls();
				return base.Controls;
			}
		}

		// Token: 0x17000C8A RID: 3210
		// (get) Token: 0x06002C39 RID: 11321 RVA: 0x000851EC File Offset: 0x000833EC
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return this.RenderingCompatibility < VersionUtil.Framework40;
			}
		}

		// Token: 0x06002C3A RID: 11322 RVA: 0x00090528 File Offset: 0x0008E728
		public override void DataBind()
		{
			this.OnDataBinding(EventArgs.Empty);
			this.EnsureChildControls();
			this.DataBindChildren();
		}

		// Token: 0x06002C3B RID: 11323 RVA: 0x00090541 File Offset: 0x0008E741
		protected virtual void RecreateChildControls()
		{
			base.ChildControlsCreated = false;
			this.EnsureChildControls();
		}

		// Token: 0x06002C3C RID: 11324 RVA: 0x00090550 File Offset: 0x0008E750
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (base.DesignMode)
			{
				this.EnsureChildControls();
			}
			base.Render(writer);
		}

		// Token: 0x06002C3D RID: 11325 RVA: 0x00090567 File Offset: 0x0008E767
		void ICompositeControlDesignerAccessor.RecreateChildControls()
		{
			this.RecreateChildControls();
		}
	}
}
