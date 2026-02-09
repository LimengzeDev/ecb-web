using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x02000412 RID: 1042
	public class TreeViewImageKeyConverter : ImageKeyConverter
	{
		// Token: 0x06004762 RID: 18274 RVA: 0x00130E20 File Offset: 0x0012F020
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (destinationType == typeof(string) && value == null)
			{
				return SR.GetString("toStringDefault");
			}
			string text = value as string;
			if (text != null && text.Length == 0)
			{
				return SR.GetString("toStringDefault");
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
