using System;
using log4net.Util.TypeConverters;

namespace log4net.Layout
{
	// Token: 0x020000AE RID: 174
	public class RawLayoutConverter : IConvertFrom
	{
		// Token: 0x060004ED RID: 1261 RVA: 0x00013FF4 File Offset: 0x00012FF4
		public bool CanConvertFrom(Type sourceType)
		{
			return typeof(ILayout).IsAssignableFrom(sourceType);
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x00014018 File Offset: 0x00013018
		public object ConvertFrom(object source)
		{
			ILayout layout = source as ILayout;
			if (layout != null)
			{
				return new Layout2RawLayoutAdapter(layout);
			}
			throw ConversionNotSupportedException.Create(typeof(IRawLayout), source);
		}
	}
}
