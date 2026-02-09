using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000043 RID: 67
	public class JsonPrimitiveContract : JsonContract
	{
		// Token: 0x060002B9 RID: 697 RVA: 0x0000AF1E File Offset: 0x0000911E
		public JsonPrimitiveContract(Type underlyingType) : base(underlyingType)
		{
			this.ContractType = JsonContractType.Primitive;
		}
	}
}
