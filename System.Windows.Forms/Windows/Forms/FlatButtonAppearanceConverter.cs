using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x02000245 RID: 581
	internal class FlatButtonAppearanceConverter : ExpandableObjectConverter
	{
		// Token: 0x06002269 RID: 8809 RVA: 0x000A78C4 File Offset: 0x000A5AC4
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(string))
			{
				return "";
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x0600226A RID: 8810 RVA: 0x000A78EC File Offset: 0x000A5AEC
		public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
		{
			if (context != null && context.Instance is Button)
			{
				Attribute[] array = new Attribute[attributes.Length + 1];
				attributes.CopyTo(array, 0);
				array[attributes.Length] = new ApplicableToButtonAttribute();
				attributes = array;
			}
			return TypeDescriptor.GetProperties(value, attributes);
		}
	}
}
