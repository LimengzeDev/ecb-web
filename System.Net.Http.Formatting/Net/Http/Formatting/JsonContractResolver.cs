using System;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace System.Net.Http.Formatting
{
	// Token: 0x02000031 RID: 49
	internal class JsonContractResolver : DefaultContractResolver
	{
		// Token: 0x0600018F RID: 399 RVA: 0x00007275 File Offset: 0x00005475
		public JsonContractResolver(MediaTypeFormatter formatter)
		{
			this._formatter = formatter;
			base.IgnoreSerializableAttribute = false;
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000728C File Offset: 0x0000548C
		private void ConfigureProperty(MemberInfo member, JsonProperty property)
		{
			if (this._formatter.RequiredMemberSelector != null && this._formatter.RequiredMemberSelector.IsRequiredMember(member))
			{
				property.Required = Required.AllowNull;
				property.DefaultValueHandling = new DefaultValueHandling?(DefaultValueHandling.Include);
				property.NullValueHandling = new NullValueHandling?(NullValueHandling.Include);
				return;
			}
			property.Required = Required.Default;
		}

		// Token: 0x06000191 RID: 401 RVA: 0x000072E0 File Offset: 0x000054E0
		protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
		{
			JsonProperty jsonProperty = base.CreateProperty(member, memberSerialization);
			this.ConfigureProperty(member, jsonProperty);
			return jsonProperty;
		}

		// Token: 0x0400006D RID: 109
		private readonly MediaTypeFormatter _formatter;
	}
}
