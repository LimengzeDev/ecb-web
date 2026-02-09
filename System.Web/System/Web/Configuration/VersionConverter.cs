using System;
using System.ComponentModel;
using System.Configuration;
using System.Globalization;

namespace System.Web.Configuration
{
	// Token: 0x0200076C RID: 1900
	internal sealed class VersionConverter : ConfigurationConverterBase
	{
		// Token: 0x06005B9E RID: 23454 RVA: 0x0013D688 File Offset: 0x0013B888
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			return new Version((string)value);
		}

		// Token: 0x06005B9F RID: 23455 RVA: 0x0013D698 File Offset: 0x0013B898
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			Version version = (Version)value;
			return version.ToString();
		}
	}
}
