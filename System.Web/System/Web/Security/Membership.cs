using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Configuration.Provider;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Threading;
using System.Web.Compilation;
using System.Web.Configuration;
using System.Web.Hosting;
using System.Web.Management;
using System.Web.Util;

namespace System.Web.Security
{
	// Token: 0x020005E7 RID: 1511
	public static class Membership
	{
		// Token: 0x1700166B RID: 5739
		// (get) Token: 0x06004C2A RID: 19498 RVA: 0x00104275 File Offset: 0x00102475
		public static bool EnablePasswordRetrieval
		{
			get
			{
				Membership.Initialize();
				return Membership.Provider.EnablePasswordRetrieval;
			}
		}

		// Token: 0x1700166C RID: 5740
		// (get) Token: 0x06004C2B RID: 19499 RVA: 0x00104286 File Offset: 0x00102486
		public static bool EnablePasswordReset
		{
			get
			{
				Membership.Initialize();
				return Membership.Provider.EnablePasswordReset;
			}
		}

		// Token: 0x1700166D RID: 5741
		// (get) Token: 0x06004C2C RID: 19500 RVA: 0x00104297 File Offset: 0x00102497
		public static bool RequiresQuestionAndAnswer
		{
			get
			{
				Membership.Initialize();
				return Membership.Provider.RequiresQuestionAndAnswer;
			}
		}

		// Token: 0x1700166E RID: 5742
		// (get) Token: 0x06004C2D RID: 19501 RVA: 0x001042A8 File Offset: 0x001024A8
		public static int UserIsOnlineTimeWindow
		{
			get
			{
				Membership.Initialize();
				return Membership.s_UserIsOnlineTimeWindow;
			}
		}

		// Token: 0x1700166F RID: 5743
		// (get) Token: 0x06004C2E RID: 19502 RVA: 0x001042B4 File Offset: 0x001024B4
		public static MembershipProviderCollection Providers
		{
			get
			{
				Membership.Initialize();
				return Membership.s_Providers;
			}
		}

		// Token: 0x17001670 RID: 5744
		// (get) Token: 0x06004C2F RID: 19503 RVA: 0x001042C0 File Offset: 0x001024C0
		public static MembershipProvider Provider
		{
			get
			{
				Membership.Initialize();
				if (Membership.s_Provider == null)
				{
					throw new InvalidOperationException(SR.GetString("Def_membership_provider_not_found"));
				}
				return Membership.s_Provider;
			}
		}

		// Token: 0x17001671 RID: 5745
		// (get) Token: 0x06004C30 RID: 19504 RVA: 0x001042E3 File Offset: 0x001024E3
		public static string HashAlgorithmType
		{
			get
			{
				Membership.Initialize();
				return Membership.s_HashAlgorithmType;
			}
		}

		// Token: 0x17001672 RID: 5746
		// (get) Token: 0x06004C31 RID: 19505 RVA: 0x001042EF File Offset: 0x001024EF
		internal static bool IsHashAlgorithmFromMembershipConfig
		{
			get
			{
				Membership.Initialize();
				return Membership.s_HashAlgorithmFromConfig;
			}
		}

		// Token: 0x17001673 RID: 5747
		// (get) Token: 0x06004C32 RID: 19506 RVA: 0x001042FB File Offset: 0x001024FB
		public static int MaxInvalidPasswordAttempts
		{
			get
			{
				Membership.Initialize();
				return Membership.Provider.MaxInvalidPasswordAttempts;
			}
		}

		// Token: 0x17001674 RID: 5748
		// (get) Token: 0x06004C33 RID: 19507 RVA: 0x0010430C File Offset: 0x0010250C
		public static int PasswordAttemptWindow
		{
			get
			{
				Membership.Initialize();
				return Membership.Provider.PasswordAttemptWindow;
			}
		}

		// Token: 0x17001675 RID: 5749
		// (get) Token: 0x06004C34 RID: 19508 RVA: 0x0010431D File Offset: 0x0010251D
		public static int MinRequiredPasswordLength
		{
			get
			{
				Membership.Initialize();
				return Membership.Provider.MinRequiredPasswordLength;
			}
		}

		// Token: 0x17001676 RID: 5750
		// (get) Token: 0x06004C35 RID: 19509 RVA: 0x0010432E File Offset: 0x0010252E
		public static int MinRequiredNonAlphanumericCharacters
		{
			get
			{
				Membership.Initialize();
				return Membership.Provider.MinRequiredNonAlphanumericCharacters;
			}
		}

		// Token: 0x17001677 RID: 5751
		// (get) Token: 0x06004C36 RID: 19510 RVA: 0x0010433F File Offset: 0x0010253F
		public static string PasswordStrengthRegularExpression
		{
			get
			{
				Membership.Initialize();
				return Membership.Provider.PasswordStrengthRegularExpression;
			}
		}

		// Token: 0x17001678 RID: 5752
		// (get) Token: 0x06004C37 RID: 19511 RVA: 0x00104350 File Offset: 0x00102550
		// (set) Token: 0x06004C38 RID: 19512 RVA: 0x0010435C File Offset: 0x0010255C
		public static string ApplicationName
		{
			get
			{
				return Membership.Provider.ApplicationName;
			}
			set
			{
				Membership.Provider.ApplicationName = value;
			}
		}

		// Token: 0x06004C39 RID: 19513 RVA: 0x00104369 File Offset: 0x00102569
		public static MembershipUser CreateUser(string username, string password)
		{
			return Membership.CreateUser(username, password, null);
		}

		// Token: 0x06004C3A RID: 19514 RVA: 0x00104374 File Offset: 0x00102574
		public static MembershipUser CreateUser(string username, string password, string email)
		{
			MembershipCreateStatus statusCode;
			MembershipUser membershipUser = Membership.CreateUser(username, password, email, null, null, true, out statusCode);
			if (membershipUser == null)
			{
				throw new MembershipCreateUserException(statusCode);
			}
			return membershipUser;
		}

		// Token: 0x06004C3B RID: 19515 RVA: 0x0010439A File Offset: 0x0010259A
		public static MembershipUser CreateUser(string username, string password, string email, string passwordQuestion, string passwordAnswer, bool isApproved, out MembershipCreateStatus status)
		{
			return Membership.CreateUser(username, password, email, passwordQuestion, passwordAnswer, isApproved, null, out status);
		}

		// Token: 0x06004C3C RID: 19516 RVA: 0x001043AC File Offset: 0x001025AC
		public static MembershipUser CreateUser(string username, string password, string email, string passwordQuestion, string passwordAnswer, bool isApproved, object providerUserKey, out MembershipCreateStatus status)
		{
			if (!SecUtility.ValidateParameter(ref username, true, true, true, 0))
			{
				status = MembershipCreateStatus.InvalidUserName;
				return null;
			}
			if (!SecUtility.ValidatePasswordParameter(ref password, 0))
			{
				status = MembershipCreateStatus.InvalidPassword;
				return null;
			}
			if (!SecUtility.ValidateParameter(ref email, false, false, false, 0))
			{
				status = MembershipCreateStatus.InvalidEmail;
				return null;
			}
			if (!SecUtility.ValidateParameter(ref passwordQuestion, false, true, false, 0))
			{
				status = MembershipCreateStatus.InvalidQuestion;
				return null;
			}
			if (!SecUtility.ValidateParameter(ref passwordAnswer, false, true, false, 0))
			{
				status = MembershipCreateStatus.InvalidAnswer;
				return null;
			}
			return Membership.Provider.CreateUser(username, password, email, passwordQuestion, passwordAnswer, isApproved, providerUserKey, out status);
		}

		// Token: 0x06004C3D RID: 19517 RVA: 0x0010442B File Offset: 0x0010262B
		public static bool ValidateUser(string username, string password)
		{
			return Membership.Provider.ValidateUser(username, password);
		}

		// Token: 0x06004C3E RID: 19518 RVA: 0x00104439 File Offset: 0x00102639
		public static MembershipUser GetUser()
		{
			return Membership.GetUser(Membership.GetCurrentUserName(), true);
		}

		// Token: 0x06004C3F RID: 19519 RVA: 0x00104446 File Offset: 0x00102646
		public static MembershipUser GetUser(bool userIsOnline)
		{
			return Membership.GetUser(Membership.GetCurrentUserName(), userIsOnline);
		}

		// Token: 0x06004C40 RID: 19520 RVA: 0x00104453 File Offset: 0x00102653
		public static MembershipUser GetUser(string username)
		{
			return Membership.GetUser(username, false);
		}

		// Token: 0x06004C41 RID: 19521 RVA: 0x0010445C File Offset: 0x0010265C
		public static MembershipUser GetUser(string username, bool userIsOnline)
		{
			SecUtility.CheckParameter(ref username, true, false, true, 0, "username");
			return Membership.Provider.GetUser(username, userIsOnline);
		}

		// Token: 0x06004C42 RID: 19522 RVA: 0x0010447A File Offset: 0x0010267A
		public static MembershipUser GetUser(object providerUserKey)
		{
			return Membership.GetUser(providerUserKey, false);
		}

		// Token: 0x06004C43 RID: 19523 RVA: 0x00104483 File Offset: 0x00102683
		public static MembershipUser GetUser(object providerUserKey, bool userIsOnline)
		{
			if (providerUserKey == null)
			{
				throw new ArgumentNullException("providerUserKey");
			}
			return Membership.Provider.GetUser(providerUserKey, userIsOnline);
		}

		// Token: 0x06004C44 RID: 19524 RVA: 0x0010449F File Offset: 0x0010269F
		public static string GetUserNameByEmail(string emailToMatch)
		{
			SecUtility.CheckParameter(ref emailToMatch, false, false, false, 0, "emailToMatch");
			return Membership.Provider.GetUserNameByEmail(emailToMatch);
		}

		// Token: 0x06004C45 RID: 19525 RVA: 0x001044BC File Offset: 0x001026BC
		public static bool DeleteUser(string username)
		{
			SecUtility.CheckParameter(ref username, true, true, true, 0, "username");
			return Membership.Provider.DeleteUser(username, true);
		}

		// Token: 0x06004C46 RID: 19526 RVA: 0x001044DA File Offset: 0x001026DA
		public static bool DeleteUser(string username, bool deleteAllRelatedData)
		{
			SecUtility.CheckParameter(ref username, true, true, true, 0, "username");
			return Membership.Provider.DeleteUser(username, deleteAllRelatedData);
		}

		// Token: 0x06004C47 RID: 19527 RVA: 0x001044F8 File Offset: 0x001026F8
		public static void UpdateUser(MembershipUser user)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			user.Update();
		}

		// Token: 0x06004C48 RID: 19528 RVA: 0x00104510 File Offset: 0x00102710
		public static MembershipUserCollection GetAllUsers()
		{
			int num = 0;
			return Membership.GetAllUsers(0, int.MaxValue, out num);
		}

		// Token: 0x06004C49 RID: 19529 RVA: 0x0010452C File Offset: 0x0010272C
		public static MembershipUserCollection GetAllUsers(int pageIndex, int pageSize, out int totalRecords)
		{
			if (pageIndex < 0)
			{
				throw new ArgumentException(SR.GetString("PageIndex_bad"), "pageIndex");
			}
			if (pageSize < 1)
			{
				throw new ArgumentException(SR.GetString("PageSize_bad"), "pageSize");
			}
			return Membership.Provider.GetAllUsers(pageIndex, pageSize, out totalRecords);
		}

		// Token: 0x06004C4A RID: 19530 RVA: 0x00104578 File Offset: 0x00102778
		public static int GetNumberOfUsersOnline()
		{
			return Membership.Provider.GetNumberOfUsersOnline();
		}

		// Token: 0x06004C4B RID: 19531 RVA: 0x00104584 File Offset: 0x00102784
		public static string GeneratePassword(int length, int numberOfNonAlphanumericCharacters)
		{
			if (length < 1 || length > 128)
			{
				throw new ArgumentException(SR.GetString("Membership_password_length_incorrect"));
			}
			if (numberOfNonAlphanumericCharacters > length || numberOfNonAlphanumericCharacters < 0)
			{
				throw new ArgumentException(SR.GetString("Membership_min_required_non_alphanumeric_characters_incorrect", new object[]
				{
					"numberOfNonAlphanumericCharacters"
				}));
			}
			string text;
			int num4;
			do
			{
				byte[] array = new byte[length];
				char[] array2 = new char[length];
				int num = 0;
				new RNGCryptoServiceProvider().GetBytes(array);
				for (int i = 0; i < length; i++)
				{
					int num2 = (int)(array[i] % 87);
					if (num2 < 10)
					{
						array2[i] = (char)(48 + num2);
					}
					else if (num2 < 36)
					{
						array2[i] = (char)(65 + num2 - 10);
					}
					else if (num2 < 62)
					{
						array2[i] = (char)(97 + num2 - 36);
					}
					else
					{
						array2[i] = Membership.punctuations[num2 - 62];
						num++;
					}
				}
				if (num < numberOfNonAlphanumericCharacters)
				{
					Random random = new Random();
					for (int j = 0; j < numberOfNonAlphanumericCharacters - num; j++)
					{
						int num3;
						do
						{
							num3 = random.Next(0, length);
						}
						while (!char.IsLetterOrDigit(array2[num3]));
						array2[num3] = Membership.punctuations[random.Next(0, Membership.punctuations.Length)];
					}
				}
				text = new string(array2);
			}
			while (CrossSiteScriptingValidation.IsDangerousString(text, out num4));
			return text;
		}

		// Token: 0x06004C4C RID: 19532 RVA: 0x001046BC File Offset: 0x001028BC
		private static void Initialize()
		{
			if (Membership.s_Initialized && Membership.s_InitializedDefaultProvider)
			{
				return;
			}
			if (Membership.s_InitializeException != null)
			{
				throw Membership.s_InitializeException;
			}
			if (HostingEnvironment.IsHosted)
			{
				HttpRuntime.CheckAspNetHostingPermission(AspNetHostingPermissionLevel.Low, "Feature_not_supported_at_this_level");
			}
			object obj = Membership.s_lock;
			lock (obj)
			{
				if (!Membership.s_Initialized || !Membership.s_InitializedDefaultProvider)
				{
					if (Membership.s_InitializeException != null)
					{
						throw Membership.s_InitializeException;
					}
					bool flag2 = !Membership.s_Initialized;
					bool flag3 = !Membership.s_InitializedDefaultProvider && (!HostingEnvironment.IsHosted || BuildManager.PreStartInitStage == PreStartInitStage.AfterPreStartInit);
					if (flag3 || flag2)
					{
						bool flag4 = false;
						bool flag5;
						try
						{
							RuntimeConfig appConfig = RuntimeConfig.GetAppConfig();
							MembershipSection membership = appConfig.Membership;
							flag5 = Membership.InitializeSettings(flag2, appConfig, membership);
							flag4 = Membership.InitializeDefaultProvider(flag3, membership);
							if (AppSettings.LogMembershipPasswordFormatWarning)
							{
								Membership.CheckedPasswordFormat(membership);
							}
						}
						catch (Exception ex)
						{
							Membership.s_InitializeException = ex;
							throw;
						}
						if (flag5)
						{
							Membership.s_Initialized = true;
						}
						if (flag4)
						{
							Membership.s_InitializedDefaultProvider = true;
						}
					}
				}
			}
		}

		// Token: 0x06004C4D RID: 19533 RVA: 0x001047DC File Offset: 0x001029DC
		private static void CheckedPasswordFormat(MembershipSection settings)
		{
			try
			{
				if (settings != null && settings.Providers != null)
				{
					foreach (object obj in settings.Providers)
					{
						ProviderSettings providerSettings = (ProviderSettings)obj;
						if (providerSettings != null && providerSettings.Parameters != null)
						{
							string text = providerSettings.Parameters["passwordFormat"];
							if (StringUtil.EqualsIgnoreCase(text, "Clear") || StringUtil.EqualsIgnoreCase(text, "Encrypted"))
							{
								string text2 = providerSettings.Name ?? string.Empty;
								WebBaseEvent.RaiseRuntimeError(new ConfigurationErrorsException(SR.GetString("MembershipPasswordFormat_Obsoleted", new object[]
								{
									text2,
									text
								})), typeof(MembershipProvider));
							}
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06004C4E RID: 19534 RVA: 0x001048C8 File Offset: 0x00102AC8
		private static bool InitializeSettings(bool initializeGeneralSettings, RuntimeConfig appConfig, MembershipSection settings)
		{
			if (!initializeGeneralSettings)
			{
				return false;
			}
			Membership.s_HashAlgorithmType = settings.HashAlgorithmType;
			Membership.s_HashAlgorithmFromConfig = !string.IsNullOrEmpty(Membership.s_HashAlgorithmType);
			if (!Membership.s_HashAlgorithmFromConfig)
			{
				MachineKeyValidation validation = appConfig.MachineKey.Validation;
				if (validation != MachineKeyValidation.AES && validation != MachineKeyValidation.TripleDES)
				{
					Membership.s_HashAlgorithmType = appConfig.MachineKey.ValidationAlgorithm;
				}
				else
				{
					Membership.s_HashAlgorithmType = "SHA1";
				}
			}
			Membership.s_Providers = new MembershipProviderCollection();
			if (HostingEnvironment.IsHosted)
			{
				ProvidersHelper.InstantiateProviders(settings.Providers, Membership.s_Providers, typeof(MembershipProvider));
			}
			else
			{
				foreach (object obj in settings.Providers)
				{
					ProviderSettings providerSettings = (ProviderSettings)obj;
					Type type = Type.GetType(providerSettings.Type, true, true);
					if (!typeof(MembershipProvider).IsAssignableFrom(type))
					{
						throw new ArgumentException(SR.GetString("Provider_must_implement_type", new object[]
						{
							typeof(MembershipProvider).ToString()
						}));
					}
					MembershipProvider membershipProvider = (MembershipProvider)Activator.CreateInstance(type);
					NameValueCollection parameters = providerSettings.Parameters;
					NameValueCollection nameValueCollection = new NameValueCollection(parameters.Count, StringComparer.Ordinal);
					foreach (object obj2 in parameters)
					{
						string name = (string)obj2;
						nameValueCollection[name] = parameters[name];
					}
					membershipProvider.Initialize(providerSettings.Name, nameValueCollection);
					Membership.s_Providers.Add(membershipProvider);
				}
			}
			Membership.s_UserIsOnlineTimeWindow = (int)settings.UserIsOnlineTimeWindow.TotalMinutes;
			return true;
		}

		// Token: 0x06004C4F RID: 19535 RVA: 0x00104AA8 File Offset: 0x00102CA8
		private static bool InitializeDefaultProvider(bool initializeDefaultProvider, MembershipSection settings)
		{
			if (!initializeDefaultProvider)
			{
				return false;
			}
			Membership.s_Providers.SetReadOnly();
			if (settings.DefaultProvider == null || Membership.s_Providers.Count < 1)
			{
				throw new ProviderException(SR.GetString("Def_membership_provider_not_specified"));
			}
			Membership.s_Provider = Membership.s_Providers[settings.DefaultProvider];
			if (Membership.s_Provider == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("Def_membership_provider_not_found"), settings.ElementInformation.Properties["defaultProvider"].Source, settings.ElementInformation.Properties["defaultProvider"].LineNumber);
			}
			return true;
		}

		// Token: 0x06004C50 RID: 19536 RVA: 0x00104B4C File Offset: 0x00102D4C
		public static MembershipUserCollection FindUsersByName(string usernameToMatch, int pageIndex, int pageSize, out int totalRecords)
		{
			SecUtility.CheckParameter(ref usernameToMatch, true, true, false, 0, "usernameToMatch");
			if (pageIndex < 0)
			{
				throw new ArgumentException(SR.GetString("PageIndex_bad"), "pageIndex");
			}
			if (pageSize < 1)
			{
				throw new ArgumentException(SR.GetString("PageSize_bad"), "pageSize");
			}
			return Membership.Provider.FindUsersByName(usernameToMatch, pageIndex, pageSize, out totalRecords);
		}

		// Token: 0x06004C51 RID: 19537 RVA: 0x00104BAC File Offset: 0x00102DAC
		public static MembershipUserCollection FindUsersByName(string usernameToMatch)
		{
			SecUtility.CheckParameter(ref usernameToMatch, true, true, false, 0, "usernameToMatch");
			int num = 0;
			return Membership.Provider.FindUsersByName(usernameToMatch, 0, int.MaxValue, out num);
		}

		// Token: 0x06004C52 RID: 19538 RVA: 0x00104BE0 File Offset: 0x00102DE0
		public static MembershipUserCollection FindUsersByEmail(string emailToMatch, int pageIndex, int pageSize, out int totalRecords)
		{
			SecUtility.CheckParameter(ref emailToMatch, false, false, false, 0, "emailToMatch");
			if (pageIndex < 0)
			{
				throw new ArgumentException(SR.GetString("PageIndex_bad"), "pageIndex");
			}
			if (pageSize < 1)
			{
				throw new ArgumentException(SR.GetString("PageSize_bad"), "pageSize");
			}
			return Membership.Provider.FindUsersByEmail(emailToMatch, pageIndex, pageSize, out totalRecords);
		}

		// Token: 0x06004C53 RID: 19539 RVA: 0x00104C40 File Offset: 0x00102E40
		public static MembershipUserCollection FindUsersByEmail(string emailToMatch)
		{
			SecUtility.CheckParameter(ref emailToMatch, false, false, false, 0, "emailToMatch");
			int num = 0;
			return Membership.FindUsersByEmail(emailToMatch, 0, int.MaxValue, out num);
		}

		// Token: 0x06004C54 RID: 19540 RVA: 0x00104C70 File Offset: 0x00102E70
		private static string GetCurrentUserName()
		{
			if (HostingEnvironment.IsHosted)
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null)
				{
					return httpContext.User.Identity.Name;
				}
			}
			IPrincipal currentPrincipal = Thread.CurrentPrincipal;
			if (currentPrincipal == null || currentPrincipal.Identity == null)
			{
				return string.Empty;
			}
			return currentPrincipal.Identity.Name;
		}

		// Token: 0x14000129 RID: 297
		// (add) Token: 0x06004C55 RID: 19541 RVA: 0x00104CC0 File Offset: 0x00102EC0
		// (remove) Token: 0x06004C56 RID: 19542 RVA: 0x00104CCD File Offset: 0x00102ECD
		public static event MembershipValidatePasswordEventHandler ValidatingPassword
		{
			add
			{
				Membership.Provider.ValidatingPassword += value;
			}
			remove
			{
				Membership.Provider.ValidatingPassword -= value;
			}
		}

		// Token: 0x040028F8 RID: 10488
		private static char[] punctuations = "!@#$%^&*()_-+=[{]};:>|./?".ToCharArray();

		// Token: 0x040028F9 RID: 10489
		private static MembershipProviderCollection s_Providers;

		// Token: 0x040028FA RID: 10490
		private static MembershipProvider s_Provider;

		// Token: 0x040028FB RID: 10491
		private static int s_UserIsOnlineTimeWindow = 15;

		// Token: 0x040028FC RID: 10492
		private static object s_lock = new object();

		// Token: 0x040028FD RID: 10493
		private static bool s_Initialized = false;

		// Token: 0x040028FE RID: 10494
		private static bool s_InitializedDefaultProvider;

		// Token: 0x040028FF RID: 10495
		private static Exception s_InitializeException = null;

		// Token: 0x04002900 RID: 10496
		private static string s_HashAlgorithmType;

		// Token: 0x04002901 RID: 10497
		private static bool s_HashAlgorithmFromConfig;
	}
}
