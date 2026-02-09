using System;
using System.Globalization;
using System.Xml;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000C9 RID: 201
	internal static class DateTimeUtils
	{
		// Token: 0x0600096F RID: 2415 RVA: 0x00022BCC File Offset: 0x00020DCC
		public static string GetUtcOffsetText(this DateTime d)
		{
			TimeSpan utcOffset = d.GetUtcOffset();
			return utcOffset.Hours.ToString("+00;-00", CultureInfo.InvariantCulture) + ":" + utcOffset.Minutes.ToString("00;00", CultureInfo.InvariantCulture);
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x00022C1C File Offset: 0x00020E1C
		public static TimeSpan GetUtcOffset(this DateTime d)
		{
			return TimeZoneInfo.Local.GetUtcOffset(d);
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x00022C2C File Offset: 0x00020E2C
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
