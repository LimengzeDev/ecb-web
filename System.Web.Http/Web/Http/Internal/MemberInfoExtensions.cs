using System;
using System.Reflection;

namespace System.Web.Http.Internal
{
	// Token: 0x02000067 RID: 103
	internal static class MemberInfoExtensions
	{
		// Token: 0x0600023C RID: 572 RVA: 0x00009984 File Offset: 0x00007B84
		public static TAttribute[] GetCustomAttributes<TAttribute>(this MemberInfo member, bool inherit) where TAttribute : class
		{
			if (member == null)
			{
				throw Error.ArgumentNull("member");
			}
			return (TAttribute[])member.GetCustomAttributes(typeof(TAttribute), inherit);
		}
	}
}
