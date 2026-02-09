using System;
using System.Globalization;
using System.IO;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x02000019 RID: 25
	public class JRaw : JValue
	{
		// Token: 0x0600016C RID: 364 RVA: 0x00007130 File Offset: 0x00005330
		public JRaw(JRaw other) : base(other)
		{
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000713C File Offset: 0x0000533C
		public JRaw(string rawJson) : base(rawJson, JTokenType.Raw)
		{
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00007148 File Offset: 0x00005348
		public static JRaw Create(JsonReader reader)
		{
			JRaw result;
			using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
			{
				using (JsonTextWriter jsonTextWriter = new JsonTextWriter(stringWriter))
				{
					jsonTextWriter.WriteToken(reader);
					result = new JRaw(stringWriter.ToString());
				}
			}
			return result;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x000071B8 File Offset: 0x000053B8
		internal override JToken CloneToken()
		{
			return new JRaw(this);
		}
	}
}
