using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000526 RID: 1318
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class CollectionConverter : TypeConverter
	{
		// Token: 0x060031EC RID: 12780 RVA: 0x000DFCF8 File Offset: 0x000DDEF8
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (destinationType == typeof(string) && value is ICollection)
			{
				return SR.GetString("CollectionConverterText");
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x060031ED RID: 12781 RVA: 0x000DFD4B File Offset: 0x000DDF4B
		public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
		{
			return null;
		}

		// Token: 0x060031EE RID: 12782 RVA: 0x000DFD4E File Offset: 0x000DDF4E
		public override bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			return false;
		}
	}
}
