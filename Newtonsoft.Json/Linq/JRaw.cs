using System;
using System.Globalization;
using System.IO;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x0200003D RID: 61
	public class JRaw : JValue
	{
		// Token: 0x06000299 RID: 665 RVA: 0x0000ACCF File Offset: 0x00008ECF
		public JRaw(JRaw other) : base(other)
		{
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000ACD8 File Offset: 0x00008ED8
		public JRaw(object rawJson) : base(rawJson, JTokenType.Raw)
		{
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000ACE4 File Offset: 0x00008EE4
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

		// Token: 0x0600029C RID: 668 RVA: 0x0000AD4C File Offset: 0x00008F4C
		internal override JToken CloneToken()
		{
			return new JRaw(this);
		}
	}
}
