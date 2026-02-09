using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002AE RID: 686
	internal class ControlBindingsConverter : TypeConverter
	{
		// Token: 0x06001AC9 RID: 6857 RVA: 0x0009C462 File Offset: 0x0009A662
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(string))
			{
				return "";
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x06001ACA RID: 6858 RVA: 0x0009C488 File Offset: 0x0009A688
		public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
		{
			if (value is ControlBindingsCollection)
			{
				ControlBindingsCollection controlBindingsCollection = (ControlBindingsCollection)value;
				IBindableComponent bindableComponent = controlBindingsCollection.BindableComponent;
				PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(bindableComponent, null);
				ArrayList arrayList = new ArrayList();
				for (int i = 0; i < properties.Count; i++)
				{
					Binding binding = controlBindingsCollection[properties[i].Name];
					bool readOnly = binding != null && !(binding.DataSource is IListSource) && !(binding.DataSource is IList) && !(binding.DataSource is Array);
					DesignBindingPropertyDescriptor designBindingPropertyDescriptor = new DesignBindingPropertyDescriptor(properties[i], null, readOnly);
					if (((BindableAttribute)properties[i].Attributes[typeof(BindableAttribute)]).Bindable || !((DesignBinding)designBindingPropertyDescriptor.GetValue(controlBindingsCollection)).IsNull)
					{
						arrayList.Add(designBindingPropertyDescriptor);
					}
				}
				arrayList.Add(new AdvancedBindingPropertyDescriptor());
				PropertyDescriptor[] array = new PropertyDescriptor[arrayList.Count];
				arrayList.CopyTo(array, 0);
				return new PropertyDescriptorCollection(array);
			}
			return new PropertyDescriptorCollection(new PropertyDescriptor[0]);
		}

		// Token: 0x06001ACB RID: 6859 RVA: 0x00003B0F File Offset: 0x00001D0F
		public override bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			return true;
		}
	}
}
