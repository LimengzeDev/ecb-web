using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Web.UI.Design;

namespace Microsoft.Web.UI.WebControls.Design
{
	// Token: 0x0200003D RID: 61
	public class TabItemCollectionEditor : ItemCollectionEditor
	{
		// Token: 0x060003D6 RID: 982 RVA: 0x000120B4 File Offset: 0x000110B4
		public TabItemCollectionEditor(Type type) : base(type)
		{
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x000120C8 File Offset: 0x000110C8
		protected override Type[] CreateNewItemTypes()
		{
			return new Type[]
			{
				typeof(Tab),
				typeof(TabSeparator)
			};
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x000120F8 File Offset: 0x000110F8
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			TabItemCollection tabItemCollection = (TabItemCollection)value;
			int num = -1;
			TabStrip tabStrip = null;
			if (tabItemCollection.Count > 0)
			{
				tabStrip = (TabStrip)tabItemCollection[0].Parent;
				if (tabStrip != null)
				{
					num = tabStrip.SelectedIndex;
				}
			}
			object result = base.EditValue(context, provider, value);
			if (tabStrip != null && num > 0 && num < tabItemCollection.NumTabs)
			{
				tabStrip.SelectedIndex = num;
				IDesignerHost designerHost = (IDesignerHost)provider.GetService(typeof(IDesignerHost));
				if (designerHost != null)
				{
					IDesigner designer = designerHost.GetDesigner(tabStrip);
					if (designer != null && designer is ControlDesigner)
					{
						((ControlDesigner)designer).UpdateDesignTimeHtml();
					}
				}
			}
			return result;
		}
	}
}
