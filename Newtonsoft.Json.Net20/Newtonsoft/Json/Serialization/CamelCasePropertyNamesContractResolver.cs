using System;
using System.Globalization;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200004D RID: 77
	public class CamelCasePropertyNamesContractResolver : DefaultContractResolver
	{
		// Token: 0x06000426 RID: 1062 RVA: 0x00010C74 File Offset: 0x0000EE74
		protected override string ResolvePropertyName(string propertyName)
		{
			if (string.IsNullOrEmpty(propertyName))
			{
				return propertyName;
			}
			if (!char.IsUpper(propertyName[0]))
			{
				return propertyName;
			}
			string text = char.ToLower(propertyName[0], CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
			if (propertyName.Length > 1)
			{
				text += propertyName.Substring(1);
			}
			return text;
		}
	}
}
