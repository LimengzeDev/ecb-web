using System;

namespace System.Web
{
	// Token: 0x020000DF RID: 223
	public interface IPartitionResolver
	{
		// Token: 0x06000E31 RID: 3633
		void Initialize();

		// Token: 0x06000E32 RID: 3634
		string ResolvePartition(object key);
	}
}
