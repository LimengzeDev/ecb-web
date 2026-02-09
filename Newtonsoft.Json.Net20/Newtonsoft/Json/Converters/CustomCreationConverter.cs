using System;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x0200000C RID: 12
	public abstract class CustomCreationConverter<T> : JsonConverter
	{
		// Token: 0x060000B6 RID: 182 RVA: 0x00004C28 File Offset: 0x00002E28
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			throw new NotSupportedException("CustomCreationConverter should only be used while deserializing.");
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00004C34 File Offset: 0x00002E34
		public override object ReadJson(JsonReader reader, Type objectType, JsonSerializer serializer)
		{
			T t = this.Create(objectType);
			if (t == null)
			{
				throw new JsonSerializationException("No object created.");
			}
			serializer.Populate(reader, t);
			return t;
		}

		// Token: 0x060000B8 RID: 184
		public abstract T Create(Type objectType);

		// Token: 0x060000B9 RID: 185 RVA: 0x00004C78 File Offset: 0x00002E78
		public override bool CanConvert(Type objectType)
		{
			return typeof(T).IsAssignableFrom(objectType);
		}
	}
}
