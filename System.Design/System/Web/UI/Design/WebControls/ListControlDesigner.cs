using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;
using System.Security.Permissions;
using System.Web.UI.Design.Util;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace System.Web.UI.Design.WebControls
{
	// Token: 0x020000D9 RID: 217
	[SupportsPreviewControl(true)]
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class ListControlDesigner : DataBoundControlDesigner
	{
		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000756 RID: 1878 RVA: 0x000288B8 File Offset: 0x00026AB8
		public override DesignerActionListCollection ActionLists
		{
			get
			{
				DesignerActionListCollection designerActionListCollection = new DesignerActionListCollection();
				designerActionListCollection.AddRange(base.ActionLists);
				designerActionListCollection.Add(new ListControlActionList(this, base.DataSourceDesigner));
				return designerActionListCollection;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000757 RID: 1879 RVA: 0x000288EB File Offset: 0x00026AEB
		// (set) Token: 0x06000758 RID: 1880 RVA: 0x000288FD File Offset: 0x00026AFD
		public string DataValueField
		{
			get
			{
				return ((System.Web.UI.WebControls.ListControl)base.Component).DataValueField;
			}
			set
			{
				((System.Web.UI.WebControls.ListControl)base.Component).DataValueField = value;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000759 RID: 1881 RVA: 0x00028910 File Offset: 0x00026B10
		// (set) Token: 0x0600075A RID: 1882 RVA: 0x00028922 File Offset: 0x00026B22
		public string DataTextField
		{
			get
			{
				return ((System.Web.UI.WebControls.ListControl)base.Component).DataTextField;
			}
			set
			{
				((System.Web.UI.WebControls.ListControl)base.Component).DataTextField = value;
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x00004443 File Offset: 0x00002643
		protected override bool UseDataSourcePickerActionList
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00028935 File Offset: 0x00026B35
		internal void ConnectToDataSourceAction()
		{
			ControlDesigner.InvokeTransactedChange(base.Component, new TransactedChangeCallback(this.ConnectToDataSourceCallback), null, SR.GetString("ListControlDesigner_ConnectToDataSource"));
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x0002895C File Offset: 0x00026B5C
		private bool ConnectToDataSourceCallback(object context)
		{
			ListControlConnectToDataSourceDialog form = new ListControlConnectToDataSourceDialog(this);
			DialogResult dialogResult = UIServiceHelper.ShowDialog(base.Component.Site, form);
			return dialogResult == DialogResult.OK;
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x00003937 File Offset: 0x00001B37
		protected override void DataBind(BaseDataBoundControl dataBoundControl)
		{
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00028988 File Offset: 0x00026B88
		internal void EditItems()
		{
			PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(base.Component)["Items"];
			ControlDesigner.InvokeTransactedChange(base.Component, new TransactedChangeCallback(this.EditItemsCallback), propertyDescriptor, SR.GetString("ListControlDesigner_EditItems"), propertyDescriptor);
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x000289D0 File Offset: 0x00026BD0
		private bool EditItemsCallback(object context)
		{
			IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			PropertyDescriptor propertyDescriptor = (PropertyDescriptor)context;
			ListItemsCollectionEditor listItemsCollectionEditor = new ListItemsCollectionEditor(typeof(ListItemCollection));
			listItemsCollectionEditor.EditValue(new TypeDescriptorContext(designerHost, propertyDescriptor, base.Component), new WindowsFormsEditorServiceHelper(this), propertyDescriptor.GetValue(base.Component));
			return true;
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00028A34 File Offset: 0x00026C34
		public override string GetDesignTimeHtml()
		{
			string result;
			try
			{
				System.Web.UI.WebControls.ListControl listControl = (System.Web.UI.WebControls.ListControl)base.ViewControl;
				ListItemCollection items = listControl.Items;
				bool flag = this.IsDataBound(listControl);
				if (items.Count == 0 || flag)
				{
					if (flag)
					{
						items.Clear();
						items.Add(SR.GetString("Sample_Databound_Text"));
					}
					else
					{
						items.Add(SR.GetString("Sample_Unbound_Text"));
					}
				}
				result = base.GetDesignTimeHtml();
			}
			catch (Exception e)
			{
				result = this.GetErrorDesignTimeHtml(e);
			}
			return result;
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00028ABC File Offset: 0x00026CBC
		public IEnumerable GetResolvedSelectedDataSource()
		{
			return ((IDataSourceProvider)this).GetResolvedSelectedDataSource();
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00028AC4 File Offset: 0x00026CC4
		public object GetSelectedDataSource()
		{
			return ((IDataSourceProvider)this).GetSelectedDataSource();
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x00028ACC File Offset: 0x00026CCC
		public override void Initialize(IComponent component)
		{
			ControlDesigner.VerifyInitializeArgument(component, typeof(System.Web.UI.WebControls.ListControl));
			base.Initialize(component);
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x00028AE8 File Offset: 0x00026CE8
		private bool IsDataBound(System.Web.UI.WebControls.ListControl listControl)
		{
			return base.DataBindings["DataSource"] != null || base.DataSourceID.Length > 0 || listControl.IsDataBindingAutomatic;
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x00028B1F File Offset: 0x00026D1F
		public virtual void OnDataSourceChanged()
		{
			base.OnDataSourceChanged(true);
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x00028B28 File Offset: 0x00026D28
		protected override void OnDataSourceChanged(bool forceUpdateView)
		{
			this.OnDataSourceChanged();
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00028B30 File Offset: 0x00026D30
		protected override void PreFilterProperties(IDictionary properties)
		{
			base.PreFilterProperties(properties);
			Attribute[] attributes = new Attribute[]
			{
				new TypeConverterAttribute(typeof(DataFieldConverter))
			};
			PropertyDescriptor propertyDescriptor = (PropertyDescriptor)properties["DataTextField"];
			propertyDescriptor = TypeDescriptor.CreateProperty(base.GetType(), propertyDescriptor, attributes);
			properties["DataTextField"] = propertyDescriptor;
			propertyDescriptor = (PropertyDescriptor)properties["DataValueField"];
			propertyDescriptor = TypeDescriptor.CreateProperty(base.GetType(), propertyDescriptor, attributes);
			properties["DataValueField"] = propertyDescriptor;
		}
	}
}
