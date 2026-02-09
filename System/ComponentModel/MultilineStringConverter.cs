using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000590 RID: 1424
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class MultilineStringConverter : TypeConverter
	{
		// Token: 0x060034F0 RID: 13552 RVA: 0x000E6B8C File Offset: 0x000E4D8C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (destinationType == typeof(string) && value is string)
			{
				return SR.GetString("MultilineStringConverterText");
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x060034F1 RID: 13553 RVA: 0x000E6BDF File Offset: 0x000E4DDF
		public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
		{
			return null;
		}

		// Token: 0x060034F2 RID: 13554 RVA: 0x000E6BE2 File Offset: 0x000E4DE2
		public override bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			return false;
		}
	}
}
