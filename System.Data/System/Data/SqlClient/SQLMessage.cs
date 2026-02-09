using System;

namespace System.Data.SqlClient
{
	// Token: 0x02000203 RID: 515
	internal sealed class SQLMessage
	{
		// Token: 0x060020E1 RID: 8417 RVA: 0x000DF660 File Offset: 0x000DEA60
		private SQLMessage()
		{
		}

		// Token: 0x060020E2 RID: 8418 RVA: 0x000DF674 File Offset: 0x000DEA74
		internal static string CultureIdError()
		{
			return Res.GetString("SQL_CultureIdError");
		}

		// Token: 0x060020E3 RID: 8419 RVA: 0x000DF68C File Offset: 0x000DEA8C
		internal static string EncryptionNotSupportedByClient()
		{
			return Res.GetString("SQL_EncryptionNotSupportedByClient");
		}

		// Token: 0x060020E4 RID: 8420 RVA: 0x000DF6A4 File Offset: 0x000DEAA4
		internal static string EncryptionNotSupportedByServer()
		{
			return Res.GetString("SQL_EncryptionNotSupportedByServer");
		}

		// Token: 0x060020E5 RID: 8421 RVA: 0x000DF6BC File Offset: 0x000DEABC
		internal static string OperationCancelled()
		{
			return Res.GetString("SQL_OperationCancelled");
		}

		// Token: 0x060020E6 RID: 8422 RVA: 0x000DF6D4 File Offset: 0x000DEAD4
		internal static string SevereError()
		{
			return Res.GetString("SQL_SevereError");
		}

		// Token: 0x060020E7 RID: 8423 RVA: 0x000DF6EC File Offset: 0x000DEAEC
		internal static string SSPIInitializeError()
		{
			return Res.GetString("SQL_SSPIInitializeError");
		}

		// Token: 0x060020E8 RID: 8424 RVA: 0x000DF704 File Offset: 0x000DEB04
		internal static string SSPIGenerateError()
		{
			return Res.GetString("SQL_SSPIGenerateError");
		}

		// Token: 0x060020E9 RID: 8425 RVA: 0x000DF71C File Offset: 0x000DEB1C
		internal static string Timeout()
		{
			return Res.GetString("SQL_Timeout_Execution");
		}

		// Token: 0x060020EA RID: 8426 RVA: 0x000DF734 File Offset: 0x000DEB34
		internal static string Timeout_PreLogin_Begin()
		{
			return Res.GetString("SQL_Timeout_PreLogin_Begin");
		}

		// Token: 0x060020EB RID: 8427 RVA: 0x000DF74C File Offset: 0x000DEB4C
		internal static string Timeout_PreLogin_InitializeConnection()
		{
			return Res.GetString("SQL_Timeout_PreLogin_InitializeConnection");
		}

		// Token: 0x060020EC RID: 8428 RVA: 0x000DF764 File Offset: 0x000DEB64
		internal static string Timeout_PreLogin_SendHandshake()
		{
			return Res.GetString("SQL_Timeout_PreLogin_SendHandshake");
		}

		// Token: 0x060020ED RID: 8429 RVA: 0x000DF77C File Offset: 0x000DEB7C
		internal static string Timeout_PreLogin_ConsumeHandshake()
		{
			return Res.GetString("SQL_Timeout_PreLogin_ConsumeHandshake");
		}

		// Token: 0x060020EE RID: 8430 RVA: 0x000DF794 File Offset: 0x000DEB94
		internal static string Timeout_Login_Begin()
		{
			return Res.GetString("SQL_Timeout_Login_Begin");
		}

		// Token: 0x060020EF RID: 8431 RVA: 0x000DF7AC File Offset: 0x000DEBAC
		internal static string Timeout_Login_ProcessConnectionAuth()
		{
			return Res.GetString("SQL_Timeout_Login_ProcessConnectionAuth");
		}

		// Token: 0x060020F0 RID: 8432 RVA: 0x000DF7C4 File Offset: 0x000DEBC4
		internal static string Timeout_PostLogin()
		{
			return Res.GetString("SQL_Timeout_PostLogin");
		}

		// Token: 0x060020F1 RID: 8433 RVA: 0x000DF7DC File Offset: 0x000DEBDC
		internal static string Timeout_FailoverInfo()
		{
			return Res.GetString("SQL_Timeout_FailoverInfo");
		}

		// Token: 0x060020F2 RID: 8434 RVA: 0x000DF7F4 File Offset: 0x000DEBF4
		internal static string Timeout_RoutingDestination()
		{
			return Res.GetString("SQL_Timeout_RoutingDestinationInfo");
		}

		// Token: 0x060020F3 RID: 8435 RVA: 0x000DF80C File Offset: 0x000DEC0C
		internal static string Duration_PreLogin_Begin(long PreLoginBeginDuration)
		{
			return Res.GetString("SQL_Duration_PreLogin_Begin", new object[]
			{
				PreLoginBeginDuration
			});
		}

		// Token: 0x060020F4 RID: 8436 RVA: 0x000DF834 File Offset: 0x000DEC34
		internal static string Duration_PreLoginHandshake(long PreLoginBeginDuration, long PreLoginHandshakeDuration)
		{
			return Res.GetString("SQL_Duration_PreLoginHandshake", new object[]
			{
				PreLoginBeginDuration,
				PreLoginHandshakeDuration
			});
		}

		// Token: 0x060020F5 RID: 8437 RVA: 0x000DF864 File Offset: 0x000DEC64
		internal static string Duration_Login_Begin(long PreLoginBeginDuration, long PreLoginHandshakeDuration, long LoginBeginDuration)
		{
			return Res.GetString("SQL_Duration_Login_Begin", new object[]
			{
				PreLoginBeginDuration,
				PreLoginHandshakeDuration,
				LoginBeginDuration
			});
		}

		// Token: 0x060020F6 RID: 8438 RVA: 0x000DF89C File Offset: 0x000DEC9C
		internal static string Duration_Login_ProcessConnectionAuth(long PreLoginBeginDuration, long PreLoginHandshakeDuration, long LoginBeginDuration, long LoginAuthDuration)
		{
			return Res.GetString("SQL_Duration_Login_ProcessConnectionAuth", new object[]
			{
				PreLoginBeginDuration,
				PreLoginHandshakeDuration,
				LoginBeginDuration,
				LoginAuthDuration
			});
		}

		// Token: 0x060020F7 RID: 8439 RVA: 0x000DF8E0 File Offset: 0x000DECE0
		internal static string Duration_PostLogin(long PreLoginBeginDuration, long PreLoginHandshakeDuration, long LoginBeginDuration, long LoginAuthDuration, long PostLoginDuration)
		{
			return Res.GetString("SQL_Duration_PostLogin", new object[]
			{
				PreLoginBeginDuration,
				PreLoginHandshakeDuration,
				LoginBeginDuration,
				LoginAuthDuration,
				PostLoginDuration
			});
		}

		// Token: 0x060020F8 RID: 8440 RVA: 0x000DF92C File Offset: 0x000DED2C
		internal static string UserInstanceFailure()
		{
			return Res.GetString("SQL_UserInstanceFailure");
		}

		// Token: 0x060020F9 RID: 8441 RVA: 0x000DF944 File Offset: 0x000DED44
		internal static string PreloginError()
		{
			return Res.GetString("Snix_PreLogin");
		}

		// Token: 0x060020FA RID: 8442 RVA: 0x000DF95C File Offset: 0x000DED5C
		internal static string ExClientConnectionId()
		{
			return Res.GetString("SQL_ExClientConnectionId");
		}

		// Token: 0x060020FB RID: 8443 RVA: 0x000DF974 File Offset: 0x000DED74
		internal static string ExErrorNumberStateClass()
		{
			return Res.GetString("SQL_ExErrorNumberStateClass");
		}

		// Token: 0x060020FC RID: 8444 RVA: 0x000DF98C File Offset: 0x000DED8C
		internal static string ExOriginalClientConnectionId()
		{
			return Res.GetString("SQL_ExOriginalClientConnectionId");
		}

		// Token: 0x060020FD RID: 8445 RVA: 0x000DF9A4 File Offset: 0x000DEDA4
		internal static string ExRoutingDestination()
		{
			return Res.GetString("SQL_ExRoutingDestination");
		}
	}
}
