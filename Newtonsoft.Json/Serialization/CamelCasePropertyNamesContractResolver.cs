using System;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200008D RID: 141
	public class CamelCasePropertyNamesContractResolver : DefaultContractResolver
	{
		// Token: 0x06000713 RID: 1811 RVA: 0x000188E6 File Offset: 0x00016AE6
		public CamelCasePropertyNamesContractResolver() : base(true)
		{
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x000188EF File Offset: 0x00016AEF
		protected internal override string ResolvePropertyName(string propertyName)
		{
			return StringUtils.ToCamelCase(propertyName);
		}
	}
}
