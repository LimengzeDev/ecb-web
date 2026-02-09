using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace System.Windows.Forms
{
	// Token: 0x02000197 RID: 407
	internal class DataGridViewCellConverter : ExpandableObjectConverter
	{
		// Token: 0x06001AE5 RID: 6885 RVA: 0x0001F9D0 File Offset: 0x0001DBD0
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06001AE6 RID: 6886 RVA: 0x00086EE4 File Offset: 0x000850E4
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			DataGridViewCell dataGridViewCell = value as DataGridViewCell;
			if (destinationType == typeof(InstanceDescriptor) && dataGridViewCell != null)
			{
				ConstructorInfo constructor = dataGridViewCell.GetType().GetConstructor(new Type[0]);
				if (constructor != null)
				{
					return new InstanceDescriptor(constructor, new object[0], false);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
