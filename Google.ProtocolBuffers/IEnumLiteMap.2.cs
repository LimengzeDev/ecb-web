using System;

namespace Google.ProtocolBuffers
{
	// Token: 0x0200007F RID: 127
	public interface IEnumLiteMap<T> : IEnumLiteMap where T : IEnumLite
	{
		// Token: 0x06000A47 RID: 2631
		T FindValueByNumber(int number);
	}
}
