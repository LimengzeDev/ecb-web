using System;
using System.Reflection;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000062 RID: 98
	public class JsonObjectContract : JsonContract
	{
		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x000132D8 File Offset: 0x000114D8
		// (set) Token: 0x060004F3 RID: 1267 RVA: 0x000132E0 File Offset: 0x000114E0
		public MemberSerialization MemberSerialization { get; set; }

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x000132EC File Offset: 0x000114EC
		// (set) Token: 0x060004F5 RID: 1269 RVA: 0x000132F4 File Offset: 0x000114F4
		public JsonPropertyCollection Properties { get; private set; }

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x00013300 File Offset: 0x00011500
		// (set) Token: 0x060004F7 RID: 1271 RVA: 0x00013308 File Offset: 0x00011508
		public ConstructorInfo ParametrizedConstructor { get; set; }

		// Token: 0x060004F8 RID: 1272 RVA: 0x00013314 File Offset: 0x00011514
		public JsonObjectContract(Type underlyingType) : base(underlyingType)
		{
			this.Properties = new JsonPropertyCollection(this);
			base.CreatedType = underlyingType;
		}
	}
}
