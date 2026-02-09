using System;

namespace Google.ProtocolBuffers
{
	// Token: 0x0200007E RID: 126
	public interface IEnumLiteMap
	{
		// Token: 0x06000A44 RID: 2628
		bool IsValidValue(IEnumLite value);

		// Token: 0x06000A45 RID: 2629
		IEnumLite FindValueByNumber(int number);

		// Token: 0x06000A46 RID: 2630
		IEnumLite FindValueByName(string name);
	}
}
