using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000056 RID: 86
	public class JsonLinqContract : JsonContract
	{
		// Token: 0x06000466 RID: 1126 RVA: 0x00011574 File Offset: 0x0000F774
		public JsonLinqContract(Type underlyingType) : base(underlyingType)
		{
			base.CreatedType = underlyingType;
		}
	}
}
