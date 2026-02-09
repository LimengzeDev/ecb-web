using System;
using System.Drawing;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x0200002C RID: 44
	public class HtmlColorConverter : JsonConverter
	{
		// Token: 0x060001F9 RID: 505 RVA: 0x000098D0 File Offset: 0x00007AD0
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			writer.WriteValue(ColorTranslator.ToHtml((Color)value));
		}

		// Token: 0x060001FA RID: 506 RVA: 0x000098E4 File Offset: 0x00007AE4
		public override bool CanConvert(Type valueType)
		{
			return valueType == typeof(Color);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x000098F4 File Offset: 0x00007AF4
		public override object ReadJson(JsonReader reader, Type objectType, JsonSerializer serializer)
		{
			throw new NotImplementedException();
		}
	}
}
