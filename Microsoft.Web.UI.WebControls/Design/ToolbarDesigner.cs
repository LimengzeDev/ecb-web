using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Web.UI.Design;
using System.Web.UI.WebControls;

namespace Microsoft.Web.UI.WebControls.Design
{
	// Token: 0x0200003C RID: 60
	public class ToolbarDesigner : ControlDesigner
	{
		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x00011F00 File Offset: 0x00010F00
		public override bool AllowResize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x00011F10 File Offset: 0x00010F10
		public override DesignerVerbCollection Verbs
		{
			get
			{
				if (this._Verbs == null)
				{
					string stringResource = DesignUtil.GetStringResource("ToolbarAddButton");
					this._Verbs = new DesignerVerbCollection(new DesignerVerb[]
					{
						new DesignerVerb(stringResource, new EventHandler(this.OnAddButton))
					});
				}
				return this._Verbs;
			}
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x00011F60 File Offset: 0x00010F60
		private void OnAddButton(object sender, EventArgs e)
		{
			Toolbar toolbar = (Toolbar)base.Component;
			PropertyDescriptor propertyDescriptor = DesignUtil.GetPropertyDescriptor(toolbar, "Items");
			if (propertyDescriptor != null)
			{
				base.RaiseComponentChanging(propertyDescriptor);
				ToolbarButton toolbarButton = new ToolbarButton();
				toolbarButton.Text = "Button";
				toolbar.Items.Add(toolbarButton);
				base.RaiseComponentChanged(propertyDescriptor, null, null);
				this.UpdateDesignTimeHtml();
			}
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x00011FBC File Offset: 0x00010FBC
		public override string GetDesignTimeHtml()
		{
			Toolbar toolbar = (Toolbar)base.Component;
			if (toolbar.Items.Count == 0)
			{
				return base.CreatePlaceHolderDesignTimeHtml(DesignUtil.GetStringResource("ToolbarNoItems"));
			}
			bool flag = false;
			Unit width = Unit.Empty;
			object styleAttribute = base.Behavior.GetStyleAttribute("position", false, true);
			bool flag2 = true;
			if (styleAttribute != null && styleAttribute is string)
			{
				flag2 = (string.Compare((string)styleAttribute, "absolute", true) != 0);
			}
			if (toolbar.Width == Unit.Empty && flag2)
			{
				flag = true;
				width = toolbar.Width;
				toolbar.Width = Unit.Percentage(100.0);
			}
			string designTimeHtml;
			try
			{
				designTimeHtml = base.GetDesignTimeHtml();
			}
			finally
			{
				if (flag)
				{
					toolbar.Width = width;
				}
			}
			return designTimeHtml;
		}

		// Token: 0x0400009C RID: 156
		private DesignerVerbCollection _Verbs;
	}
}
