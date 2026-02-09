using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200004B RID: 75
	public interface IContractResolver
	{
		// Token: 0x0600040E RID: 1038
		JsonContract ResolveContract(Type type);
	}
}
