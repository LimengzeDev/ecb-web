using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000305 RID: 773
	internal class LinkedDataMemberFieldEditor : UITypeEditor
	{
		// Token: 0x06001EA2 RID: 7842 RVA: 0x000B76EC File Offset: 0x000B58EC
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (provider != null && context != null && context.Instance != null)
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(context.Instance)["LinkedDataSource"];
				if (propertyDescriptor != null)
				{
					object value2 = propertyDescriptor.GetValue(context.Instance);
					if (value2 != null)
					{
						if (this.designBindingPicker == null)
						{
							this.designBindingPicker = new DesignBindingPicker();
						}
						DesignBinding initialSelectedItem = new DesignBinding(null, (string)value);
						DesignBinding designBinding = this.designBindingPicker.Pick(context, provider, false, true, false, value2, string.Empty, initialSelectedItem);
						if (designBinding != null)
						{
							value = designBinding.DataMember;
						}
					}
				}
			}
			return value;
		}

		// Token: 0x06001EA3 RID: 7843 RVA: 0x0003DFB6 File Offset: 0x0003C1B6
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.DropDown;
		}

		// Token: 0x040017D2 RID: 6098
		private DesignBindingPicker designBindingPicker;
	}
}
