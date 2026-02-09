using System;
using System.Globalization;
using System.Xml;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000078 RID: 120
	internal static class DateTimeUtils
	{
		// Token: 0x060005C8 RID: 1480 RVA: 0x00017888 File Offset: 0x00015A88
		public static string GetLocalOffset(this DateTime d)
		{
			TimeSpan utcOffset = TimeZone.CurrentTimeZone.GetUtcOffset(d);
			return utcOffset.Hours.ToString("+00;-00", CultureInfo.InvariantCulture) + ":" + utcOffset.Minutes.ToString("00;00", CultureInfo.InvariantCulture);
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x000178E4 File Offset: 0x00015AE4
		public static XmlDateTimeSerializationMode ToSerializationMode(DateTimeKind kind)
		{
			switch (kind)
			{
			case DateTimeKind.Unspecified:
				return XmlDateTimeSerializationMode.Unspecified;
			case DateTimeKind.Utc:
				return XmlDateTimeSerializationMode.Utc;
			case DateTimeKind.Local:
				return XmlDateTimeSerializationMode.Local;
			default:
				throw MiscellaneousUtils.CreateArgumentOutOfRangeException("kind", kind, "Unexpected DateTimeKind value.");
			}
		}
	}
}
