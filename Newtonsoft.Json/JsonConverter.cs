using System;
using Newtonsoft.Json.Schema;

namespace Newtonsoft.Json
{
	// Token: 0x02000016 RID: 22
	public abstract class JsonConverter
	{
		// Token: 0x0600011F RID: 287
		public abstract void WriteJson(JsonWriter writer, object value, JsonSerializer serializer);

		// Token: 0x06000120 RID: 288
		public abstract object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer);

		// Token: 0x06000121 RID: 289
		public abstract bool CanConvert(Type objectType);

		// Token: 0x06000122 RID: 290 RVA: 0x00005C59 File Offset: 0x00003E59
		public virtual JsonSchema GetSchema()
		{
			return null;
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00005C5C File Offset: 0x00003E5C
		public virtual bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00005C5F File Offset: 0x00003E5F
		public virtual bool CanWrite
		{
			get
			{
				return true;
			}
		}
	}
}
