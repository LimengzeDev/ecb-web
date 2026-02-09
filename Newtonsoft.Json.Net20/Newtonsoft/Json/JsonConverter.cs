using System;

namespace Newtonsoft.Json
{
	// Token: 0x0200000A RID: 10
	public abstract class JsonConverter
	{
		// Token: 0x060000AD RID: 173
		public abstract void WriteJson(JsonWriter writer, object value, JsonSerializer serializer);

		// Token: 0x060000AE RID: 174
		public abstract object ReadJson(JsonReader reader, Type objectType, JsonSerializer serializer);

		// Token: 0x060000AF RID: 175
		public abstract bool CanConvert(Type objectType);
	}
}
