using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Microsoft.Web.UI.WebControls.Design
{
	// Token: 0x02000043 RID: 67
	public class NodeTypeEditor : UITypeEditor
	{
		// Token: 0x06000401 RID: 1025 RVA: 0x0001388C File Offset: 0x0001288C
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.DropDown;
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x0001389C File Offset: 0x0001289C
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (provider != null)
			{
				IWindowsFormsEditorService windowsFormsEditorService = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (windowsFormsEditorService != null)
				{
					object obj = null;
					if (context.Instance is BaseChildNode || context.Instance is TreeView)
					{
						obj = context.Instance;
					}
					else if (context.Instance is object[])
					{
						object[] array = (object[])context.Instance;
						if (array[0] is BaseChildNode)
						{
							obj = array[0];
						}
					}
					while (obj != null && obj is BaseChildNode)
					{
						obj = ((BaseChildNode)obj).Parent;
					}
					if (obj != null && obj is TreeView)
					{
						TreeNodeTypeCollection treeNodeTypes = ((TreeView)obj).TreeNodeTypes;
						ListBox listBox = new ListBox();
						TreeNodeType treeNodeType = null;
						foreach (object obj2 in treeNodeTypes)
						{
							TreeNodeType treeNodeType2 = (TreeNodeType)obj2;
							if (treeNodeType2.Type != string.Empty && treeNodeType2.Type == (string)value)
							{
								treeNodeType = treeNodeType2;
							}
							listBox.Items.Add(treeNodeType2);
						}
						if (treeNodeType != null)
						{
							int num = listBox.Items.IndexOf(treeNodeType);
							if (num >= 0)
							{
								listBox.SelectedIndex = num;
							}
						}
						listBox.BorderStyle = BorderStyle.None;
						listBox.SelectedIndexChanged += this.OnSelectedIndexChanged;
						this._edSvc = windowsFormsEditorService;
						windowsFormsEditorService.DropDownControl(listBox);
						this._edSvc = null;
						if (listBox.SelectedItem != null && listBox.SelectedItem != treeNodeType)
						{
							value = ((TreeNodeType)listBox.SelectedItem).Type;
						}
					}
				}
			}
			return value;
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00013A60 File Offset: 0x00012A60
		private void OnSelectedIndexChanged(object source, EventArgs e)
		{
			this._edSvc.CloseDropDown();
		}

		// Token: 0x040000B3 RID: 179
		private IWindowsFormsEditorService _edSvc = null;
	}
}
