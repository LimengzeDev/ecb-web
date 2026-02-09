using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Web.UI.Design;

namespace Microsoft.Web.UI.WebControls.Design
{
	// Token: 0x0200003E RID: 62
	public class TabStripDesigner : ControlDesigner
	{
		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060003D9 RID: 985 RVA: 0x00012198 File Offset: 0x00011198
		public override bool AllowResize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060003DA RID: 986 RVA: 0x000121A8 File Offset: 0x000111A8
		public override DesignerVerbCollection Verbs
		{
			get
			{
				if (this._Verbs == null)
				{
					string stringResource = DesignUtil.GetStringResource("TabStripAddTab");
					string stringResource2 = DesignUtil.GetStringResource("TabStripAddSep");
					this._Verbs = new DesignerVerbCollection(new DesignerVerb[]
					{
						new DesignerVerb(stringResource, new EventHandler(this.OnAddTab)),
						new DesignerVerb(stringResource2, new EventHandler(this.OnAddSep))
					});
				}
				return this._Verbs;
			}
		}

		// Token: 0x060003DB RID: 987 RVA: 0x00012218 File Offset: 0x00011218
		private void OnAddTab(object sender, EventArgs e)
		{
			TabStrip tabStrip = (TabStrip)base.Component;
			PropertyDescriptor propertyDescriptor = DesignUtil.GetPropertyDescriptor(tabStrip, "Items");
			if (propertyDescriptor != null)
			{
				base.RaiseComponentChanging(propertyDescriptor);
				Tab tab = new Tab();
				tab.Text = "Tab";
				tabStrip.Items.Add(tab);
				base.RaiseComponentChanged(propertyDescriptor, null, null);
				this.UpdateDesignTimeHtml();
			}
		}

		// Token: 0x060003DC RID: 988 RVA: 0x00012274 File Offset: 0x00011274
		private void OnAddSep(object sender, EventArgs e)
		{
			TabStrip tabStrip = (TabStrip)base.Component;
			PropertyDescriptor propertyDescriptor = DesignUtil.GetPropertyDescriptor(tabStrip, "Items");
			if (propertyDescriptor != null)
			{
				base.RaiseComponentChanging(propertyDescriptor);
				TabSeparator item = new TabSeparator();
				tabStrip.Items.Add(item);
				base.RaiseComponentChanged(propertyDescriptor, null, null);
				this.UpdateDesignTimeHtml();
			}
		}

		// Token: 0x060003DD RID: 989 RVA: 0x000122C4 File Offset: 0x000112C4
		public override string GetDesignTimeHtml()
		{
			TabStrip tabStrip = (TabStrip)base.Component;
			if (tabStrip.Items.Count == 0)
			{
				return base.CreatePlaceHolderDesignTimeHtml(DesignUtil.GetStringResource("TabStripNoItems"));
			}
			return base.GetDesignTimeHtml();
		}

		// Token: 0x0400009D RID: 157
		private DesignerVerbCollection _Verbs;
	}
}
