using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace System.Windows.Forms
{
	// Token: 0x020001FB RID: 507
	internal class DataGridViewRowConverter : ExpandableObjectConverter
	{
		// Token: 0x06001F26 RID: 7974 RVA: 0x0001F9D0 File Offset: 0x0001DBD0
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06001F27 RID: 7975 RVA: 0x0009CE3C File Offset: 0x0009B03C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			DataGridViewRow dataGridViewRow = value as DataGridViewRow;
			if (destinationType == typeof(InstanceDescriptor) && dataGridViewRow != null)
			{
				ConstructorInfo constructor = dataGridViewRow.GetType().GetConstructor(new Type[0]);
				if (constructor != null)
				{
					return new InstanceDescriptor(constructor, new object[0], false);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
