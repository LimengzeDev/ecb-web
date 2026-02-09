using System;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x0200000F RID: 15
	public abstract class DateTimeConverterBase : JsonConverter
	{
		// Token: 0x060000C4 RID: 196 RVA: 0x00005010 File Offset: 0x00003210
		public override bool CanConvert(Type objectType)
		{
			return objectType == typeof(DateTime) || objectType == typeof(DateTime?);
		}
	}
}
