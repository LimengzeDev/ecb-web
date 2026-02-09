using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.Security.Permissions;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design.WebControls
{
	// Token: 0x020000AA RID: 170
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class DataGridColumnCollectionEditor : UITypeEditor
	{
		// Token: 0x0600052B RID: 1323 RVA: 0x00018F88 File Offset: 0x00017188
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			IDesignerHost designerHost = (IDesignerHost)context.GetService(typeof(IDesignerHost));
			DataGrid component = (DataGrid)context.Instance;
			BaseDataListDesigner baseDataListDesigner = (BaseDataListDesigner)designerHost.GetDesigner(component);
			baseDataListDesigner.InvokePropertyBuilder(DataGridComponentEditor.IDX_COLUMNS);
			return value;
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x00009D34 File Offset: 0x00007F34
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.Modal;
		}
	}
}
