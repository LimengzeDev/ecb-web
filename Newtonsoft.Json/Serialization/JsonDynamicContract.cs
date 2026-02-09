using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200003F RID: 63
	public class JsonDynamicContract : JsonContainerContract
	{
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600029D RID: 669 RVA: 0x0000AD54 File Offset: 0x00008F54
		// (set) Token: 0x0600029E RID: 670 RVA: 0x0000AD5C File Offset: 0x00008F5C
		public JsonPropertyCollection Properties { get; private set; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600029F RID: 671 RVA: 0x0000AD65 File Offset: 0x00008F65
		// (set) Token: 0x060002A0 RID: 672 RVA: 0x0000AD6D File Offset: 0x00008F6D
		public Func<string, string> PropertyNameResolver { get; set; }

		// Token: 0x060002A1 RID: 673 RVA: 0x0000AD76 File Offset: 0x00008F76
		public JsonDynamicContract(Type underlyingType) : base(underlyingType)
		{
			this.ContractType = JsonContractType.Dynamic;
			this.Properties = new JsonPropertyCollection(base.UnderlyingType);
		}
	}
}
