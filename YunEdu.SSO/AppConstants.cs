using System;

namespace YunEdu.SSO
{
	// Token: 0x02000002 RID: 2
	public class AppConstants
	{
		// Token: 0x06000002 RID: 2 RVA: 0x0000205C File Offset: 0x0000025C
		public static string GetGuidHash()
		{
			return Guid.NewGuid().ToString().GetHashCode().ToString("x");
		}
	}
}
