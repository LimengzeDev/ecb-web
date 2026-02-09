using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000041 RID: 65
	public class JsonISerializableContract : JsonContainerContract
	{
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x0000AEED File Offset: 0x000090ED
		// (set) Token: 0x060002B6 RID: 694 RVA: 0x0000AEF5 File Offset: 0x000090F5
		public ObjectConstructor<object> ISerializableCreator { get; set; }

		// Token: 0x060002B7 RID: 695 RVA: 0x0000AEFE File Offset: 0x000090FE
		public JsonISerializableContract(Type underlyingType) : base(underlyingType)
		{
			this.ContractType = JsonContractType.Serializable;
		}
	}
}
