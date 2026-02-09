using System;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x0200001A RID: 26
	public abstract class CustomCreationConverter<T> : JsonConverter
	{
		// Token: 0x06000135 RID: 309 RVA: 0x00006267 File Offset: 0x00004467
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			throw new NotSupportedException("CustomCreationConverter should only be used while deserializing.");
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00006274 File Offset: 0x00004474
		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			if (reader.TokenType == JsonToken.Null)
			{
				return null;
			}
			T t = this.Create(objectType);
			if (t == null)
			{
				throw new JsonSerializationException("No object created.");
			}
			serializer.Populate(reader, t);
			return t;
		}

		// Token: 0x06000137 RID: 311
		public abstract T Create(Type objectType);

		// Token: 0x06000138 RID: 312 RVA: 0x000062BC File Offset: 0x000044BC
		public override bool CanConvert(Type objectType)
		{
			return typeof(T).IsAssignableFrom(objectType);
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000139 RID: 313 RVA: 0x000062CE File Offset: 0x000044CE
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}
	}
}
