using System;
using System.Security.Permissions;

namespace System.Configuration
{
	// Token: 0x020000B4 RID: 180
	internal static class TypeUtil
	{
		// Token: 0x06000614 RID: 1556 RVA: 0x00023D8C File Offset: 0x00021F8C
		[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
		internal static object CreateInstanceWithReflectionPermission(string typeString)
		{
			Type type = Type.GetType(typeString, true);
			return Activator.CreateInstance(type, true);
		}
	}
}
