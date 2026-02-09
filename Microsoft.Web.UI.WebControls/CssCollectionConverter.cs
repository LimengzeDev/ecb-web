using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000009 RID: 9
	public class CssCollectionConverter : TypeConverter
	{
		// Token: 0x06000066 RID: 102 RVA: 0x000034E0 File Offset: 0x000024E0
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003504 File Offset: 0x00002504
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003538 File Offset: 0x00002538
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value is string)
			{
				return new CssCollection((string)value);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003564 File Offset: 0x00002564
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(string))
			{
				return ((CssCollection)value).CssText;
			}
			if (destinationType == typeof(InstanceDescriptor) && value is CssCollection)
			{
				return new InstanceDescriptor(typeof(CssCollection).GetConstructor(new Type[]
				{
					typeof(string)
				}), new string[]
				{
					((CssCollection)value).CssText
				});
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
