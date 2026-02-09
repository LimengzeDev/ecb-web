using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000325 RID: 805
	internal class RichTextBoxDesigner : TextBoxBaseDesigner
	{
		// Token: 0x06001FDB RID: 8155 RVA: 0x000C10A8 File Offset: 0x000BF2A8
		public override void InitializeNewComponent(IDictionary defaultValues)
		{
			base.InitializeNewComponent(defaultValues);
			Control control = this.Control;
			if (control != null && control.Handle != IntPtr.Zero)
			{
				NativeMethods.RevokeDragDrop(control.Handle);
			}
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x06001FDC RID: 8156 RVA: 0x000C10E4 File Offset: 0x000BF2E4
		public override DesignerActionListCollection ActionLists
		{
			get
			{
				if (this._actionLists == null)
				{
					this._actionLists = new DesignerActionListCollection();
					this._actionLists.Add(new RichTextBoxActionList(this));
				}
				return this._actionLists;
			}
		}

		// Token: 0x06001FDD RID: 8157 RVA: 0x000C1114 File Offset: 0x000BF314
		protected override void PreFilterProperties(IDictionary properties)
		{
			base.PreFilterProperties(properties);
			string[] array = new string[]
			{
				"Text"
			};
			Attribute[] attributes = new Attribute[0];
			for (int i = 0; i < array.Length; i++)
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)properties[array[i]];
				if (propertyDescriptor != null)
				{
					properties[array[i]] = TypeDescriptor.CreateProperty(typeof(RichTextBoxDesigner), propertyDescriptor, attributes);
				}
			}
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x06001FDE RID: 8158 RVA: 0x000C1178 File Offset: 0x000BF378
		// (set) Token: 0x06001FDF RID: 8159 RVA: 0x000C1188 File Offset: 0x000BF388
		private string Text
		{
			get
			{
				return this.Control.Text;
			}
			set
			{
				string text = this.Control.Text;
				if (value != null)
				{
					value = value.Replace("\r\n", "\n");
				}
				if (text != value)
				{
					this.Control.Text = value;
				}
			}
		}

		// Token: 0x04001897 RID: 6295
		private DesignerActionListCollection _actionLists;
	}
}
