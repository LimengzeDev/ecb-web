using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000042 RID: 66
	public class JsonLinqContract : JsonContract
	{
		// Token: 0x060002B8 RID: 696 RVA: 0x0000AF0E File Offset: 0x0000910E
		public JsonLinqContract(Type underlyingType) : base(underlyingType)
		{
			this.ContractType = JsonContractType.Linq;
		}
	}
}
