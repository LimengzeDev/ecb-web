using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Web.UI.Design;

namespace Microsoft.Web.UI.WebControls.Design
{
	// Token: 0x0200003F RID: 63
	public class MultiPageDesigner : ControlDesigner
	{
		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060003DF RID: 991 RVA: 0x00012318 File Offset: 0x00011318
		// (set) Token: 0x060003E0 RID: 992 RVA: 0x0001232C File Offset: 0x0001132C
		protected int SelectedIndex
		{
			get
			{
				return this._SelectedIndex;
			}
			set
			{
				this._SelectedIndex = value;
				this.UpdateDesignTimeHtml();
			}
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00012348 File Offset: 0x00011348
		public virtual void OnNextPage(object sender, EventArgs e)
		{
			MultiPage multiPage = (MultiPage)base.Component;
			if (this.SelectedIndex < multiPage.Controls.Count - 1)
			{
				this.SelectedIndex++;
			}
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x00012384 File Offset: 0x00011384
		public virtual void OnPrevPage(object sender, EventArgs e)
		{
			MultiPage multiPage = (MultiPage)base.Component;
			if (this.SelectedIndex > 0 && multiPage.Controls.Count > 0)
			{
				this.SelectedIndex--;
			}
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x000123C4 File Offset: 0x000113C4
		public override void OnComponentChanged(object sender, ComponentChangedEventArgs ce)
		{
			base.OnComponentChanged(sender, ce);
			PropertyDescriptor propertyDescriptor = DesignUtil.GetPropertyDescriptor(base.Component, "SelectedIndex");
			if (propertyDescriptor != null && ce.Member == propertyDescriptor)
			{
				this.SelectedIndex = (int)ce.NewValue;
				this.UpdateDesignTimeHtml();
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x00012410 File Offset: 0x00011410
		public override DesignerVerbCollection Verbs
		{
			get
			{
				if (this._Verbs == null)
				{
					string stringResource = DesignUtil.GetStringResource("MultiPageShowPrevPage");
					string stringResource2 = DesignUtil.GetStringResource("MultiPageShowNextPage");
					this._Verbs = new DesignerVerbCollection(new DesignerVerb[]
					{
						new DesignerVerb(stringResource, new EventHandler(this.OnPrevPage)),
						new DesignerVerb(stringResource2, new EventHandler(this.OnNextPage))
					});
				}
				return this._Verbs;
			}
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00012480 File Offset: 0x00011480
		public override string GetDesignTimeHtml()
		{
			MultiPage multiPage = (MultiPage)base.Component;
			int selectedIndex = 0;
			if (multiPage.Controls.Count == 0)
			{
				return base.CreatePlaceHolderDesignTimeHtml(DesignUtil.GetStringResource("MultiPageNoItems"));
			}
			selectedIndex = multiPage.SelectedIndex;
			if (this._SelectedIndex < 0)
			{
				this._SelectedIndex = selectedIndex;
			}
			multiPage.SelectedIndex = this._SelectedIndex;
			string designTimeHtml;
			try
			{
				designTimeHtml = base.GetDesignTimeHtml();
			}
			finally
			{
				multiPage.SelectedIndex = selectedIndex;
			}
			return designTimeHtml;
		}

		// Token: 0x0400009E RID: 158
		private int _SelectedIndex = -1;

		// Token: 0x0400009F RID: 159
		private DesignerVerbCollection _Verbs;
	}
}
