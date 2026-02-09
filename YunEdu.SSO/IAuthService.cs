using System;
using System.ServiceModel;

namespace YunEdu.SSO
{
	// Token: 0x0200002D RID: 45
	[ServiceContract]
	public interface IAuthService
	{
		// Token: 0x06000108 RID: 264
		[OperationContract]
		AuthResult ValidateToken(string appKey, string token);

		// Token: 0x06000109 RID: 265
		[OperationContract]
		bool RefreshTokenTime(string appKey, string token);

		// Token: 0x0600010A RID: 266
		[OperationContract]
		bool SignOut();
	}
}
