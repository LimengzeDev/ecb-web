using System;
using System.Reflection;

namespace System.Net.Http.Formatting
{
	// Token: 0x02000028 RID: 40
	public interface IRequiredMemberSelector
	{
		// Token: 0x06000100 RID: 256
		bool IsRequiredMember(MemberInfo member);
	}
}
