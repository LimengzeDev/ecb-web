using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;

namespace System.Windows.Forms.Design
{
	// Token: 0x0200036B RID: 875
	[ToolboxItemFilter("System.Windows.Forms.UserControl", ToolboxItemFilterType.Custom)]
	[ToolboxItemFilter("System.Windows.Forms.MainMenu", ToolboxItemFilterType.Prevent)]
	internal class UserControlDocumentDesigner : DocumentDesigner
	{
		// Token: 0x060023E4 RID: 9188 RVA: 0x000E0150 File Offset: 0x000DE350
		public UserControlDocumentDesigner()
		{
			base.AutoResizeHandles = true;
		}

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x060023E5 RID: 9189 RVA: 0x000E015F File Offset: 0x000DE35F
		// (set) Token: 0x060023E6 RID: 9190 RVA: 0x000E016C File Offset: 0x000DE36C
		private Size Size
		{
			get
			{
				return this.Control.ClientSize;
			}
			set
			{
				this.Control.ClientSize = value;
			}
		}

		// Token: 0x060023E7 RID: 9191 RVA: 0x000E017C File Offset: 0x000DE37C
		internal override bool CanDropComponents(DragEventArgs de)
		{
			bool flag = base.CanDropComponents(de);
			if (flag)
			{
				OleDragDropHandler oleDragHandler = base.GetOleDragHandler();
				object[] draggingObjects = oleDragHandler.GetDraggingObjects(de);
				if (draggingObjects != null)
				{
					IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
					for (int i = 0; i < draggingObjects.Length; i++)
					{
						if (designerHost != null && draggingObjects[i] != null && draggingObjects[i] is IComponent && draggingObjects[i] is MainMenu)
						{
							return false;
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x060023E8 RID: 9192 RVA: 0x000E01F0 File Offset: 0x000DE3F0
		protected override void PreFilterProperties(IDictionary properties)
		{
			base.PreFilterProperties(properties);
			string[] array = new string[]
			{
				"Size"
			};
			Attribute[] attributes = new Attribute[0];
			for (int i = 0; i < array.Length; i++)
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)properties[array[i]];
				if (propertyDescriptor != null)
				{
					properties[array[i]] = TypeDescriptor.CreateProperty(typeof(UserControlDocumentDesigner), propertyDescriptor, attributes);
				}
			}
		}
	}
}
