using System;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x0200001B RID: 27
	public abstract class DateTimeConverterBase : JsonConverter
	{
		// Token: 0x0600013B RID: 315 RVA: 0x000062DC File Offset: 0x000044DC
		public override bool CanConvert(Type objectType)
		{
			return objectType == typeof(DateTime) || objectType == typeof(DateTime?) || (objectType == typeof(DateTimeOffset) || objectType == typeof(DateTimeOffset?));
		}
	}
}
