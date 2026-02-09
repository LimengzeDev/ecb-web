using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000A7 RID: 167
	public class JsonStringContract : JsonPrimitiveContract
	{
		// Token: 0x06000898 RID: 2200 RVA: 0x0001F908 File Offset: 0x0001DB08
		public JsonStringContract(Type underlyingType) : base(underlyingType)
		{
			this.ContractType = JsonContractType.String;
		}
	}
}
