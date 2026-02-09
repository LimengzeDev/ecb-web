using System;
using System.Configuration;

namespace System.Web.Profile
{
	// Token: 0x02000169 RID: 361
	public abstract class ProfileProvider : SettingsProvider
	{
		// Token: 0x0600143E RID: 5182
		public abstract int DeleteProfiles(ProfileInfoCollection profiles);

		// Token: 0x0600143F RID: 5183
		public abstract int DeleteProfiles(string[] usernames);

		// Token: 0x06001440 RID: 5184
		public abstract int DeleteInactiveProfiles(ProfileAuthenticationOption authenticationOption, DateTime userInactiveSinceDate);

		// Token: 0x06001441 RID: 5185
		public abstract int GetNumberOfInactiveProfiles(ProfileAuthenticationOption authenticationOption, DateTime userInactiveSinceDate);

		// Token: 0x06001442 RID: 5186
		public abstract ProfileInfoCollection GetAllProfiles(ProfileAuthenticationOption authenticationOption, int pageIndex, int pageSize, out int totalRecords);

		// Token: 0x06001443 RID: 5187
		public abstract ProfileInfoCollection GetAllInactiveProfiles(ProfileAuthenticationOption authenticationOption, DateTime userInactiveSinceDate, int pageIndex, int pageSize, out int totalRecords);

		// Token: 0x06001444 RID: 5188
		public abstract ProfileInfoCollection FindProfilesByUserName(ProfileAuthenticationOption authenticationOption, string usernameToMatch, int pageIndex, int pageSize, out int totalRecords);

		// Token: 0x06001445 RID: 5189
		public abstract ProfileInfoCollection FindInactiveProfilesByUserName(ProfileAuthenticationOption authenticationOption, string usernameToMatch, DateTime userInactiveSinceDate, int pageIndex, int pageSize, out int totalRecords);
	}
}
