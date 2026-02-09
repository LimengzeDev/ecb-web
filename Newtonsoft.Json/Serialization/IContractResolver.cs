using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200008B RID: 139
	public interface IContractResolver
	{
		// Token: 0x060006DF RID: 1759
		JsonContract ResolveContract(Type type);
	}
}
