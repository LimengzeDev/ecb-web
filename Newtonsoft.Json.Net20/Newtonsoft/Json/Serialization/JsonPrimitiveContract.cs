using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000057 RID: 87
	public class JsonPrimitiveContract : JsonContract
	{
		// Token: 0x06000467 RID: 1127 RVA: 0x00011584 File Offset: 0x0000F784
		public JsonPrimitiveContract(Type underlyingType) : base(underlyingType)
		{
			base.CreatedType = underlyingType;
		}
	}
}
