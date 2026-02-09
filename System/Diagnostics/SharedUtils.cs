using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.AccessControl;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Threading;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

namespace System.Diagnostics
{
	// Token: 0x02000504 RID: 1284
	internal static class SharedUtils
	{
		// Token: 0x17000BF2 RID: 3058
		// (get) Token: 0x060030D9 RID: 12505 RVA: 0x000DD89C File Offset: 0x000DBA9C
		private static object InternalSyncObject
		{
			get
			{
				if (SharedUtils.s_InternalSyncObject == null)
				{
					object value = new object();
					Interlocked.CompareExchange(ref SharedUtils.s_InternalSyncObject, value, null);
				}
				return SharedUtils.s_InternalSyncObject;
			}
		}

		// Token: 0x060030DA RID: 12506 RVA: 0x000DD8C8 File Offset: 0x000DBAC8
		internal static Win32Exception CreateSafeWin32Exception()
		{
			return SharedUtils.CreateSafeWin32Exception(0);
		}

		// Token: 0x060030DB RID: 12507 RVA: 0x000DD8D0 File Offset: 0x000DBAD0
		internal static Win32Exception CreateSafeWin32Exception(int error)
		{
			Win32Exception result = null;
			SecurityPermission securityPermission = new SecurityPermission(PermissionState.Unrestricted);
			securityPermission.Assert();
			try
			{
				if (error == 0)
				{
					result = new Win32Exception();
				}
				else
				{
					result = new Win32Exception(error);
				}
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return result;
		}

		// Token: 0x17000BF3 RID: 3059
		// (get) Token: 0x060030DC RID: 12508 RVA: 0x000DD918 File Offset: 0x000DBB18
		internal static int CurrentEnvironment
		{
			get
			{
				if (SharedUtils.environment == 0)
				{
					object internalSyncObject = SharedUtils.InternalSyncObject;
					lock (internalSyncObject)
					{
						if (SharedUtils.environment == 0)
						{
							if (Environment.OSVersion.Platform == PlatformID.Win32NT)
							{
								if (Environment.OSVersion.Version.Major >= 5)
								{
									SharedUtils.environment = 1;
								}
								else
								{
									SharedUtils.environment = 2;
								}
							}
							else
							{
								SharedUtils.environment = 3;
							}
						}
					}
				}
				return SharedUtils.environment;
			}
		}

		// Token: 0x060030DD RID: 12509 RVA: 0x000DD9A8 File Offset: 0x000DBBA8
		internal static void CheckEnvironment()
		{
			if (SharedUtils.CurrentEnvironment == 3)
			{
				throw new PlatformNotSupportedException(SR.GetString("WinNTRequired"));
			}
		}

		// Token: 0x060030DE RID: 12510 RVA: 0x000DD9C2 File Offset: 0x000DBBC2
		internal static void CheckNtEnvironment()
		{
			if (SharedUtils.CurrentEnvironment == 2)
			{
				throw new PlatformNotSupportedException(SR.GetString("Win2000Required"));
			}
		}

		// Token: 0x060030DF RID: 12511 RVA: 0x000DD9DC File Offset: 0x000DBBDC
		internal static void EnterMutex(string name, ref Mutex mutex)
		{
			string mutexName;
			if (SharedUtils.CurrentEnvironment == 1)
			{
				mutexName = "Global\\" + name;
			}
			else
			{
				mutexName = name;
			}
			SharedUtils.EnterMutexWithoutGlobal(mutexName, ref mutex);
		}

		// Token: 0x060030E0 RID: 12512 RVA: 0x000DDA0C File Offset: 0x000DBC0C
		[SecurityPermission(SecurityAction.Assert, ControlPrincipal = true)]
		internal static void EnterMutexWithoutGlobal(string mutexName, ref Mutex mutex)
		{
			MutexSecurity mutexSecurity = new MutexSecurity();
			SecurityIdentifier identity = new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null);
			mutexSecurity.AddAccessRule(new MutexAccessRule(identity, MutexRights.Modify | MutexRights.Synchronize, AccessControlType.Allow));
			bool flag;
			Mutex mutexIn = new Mutex(false, mutexName, ref flag, mutexSecurity);
			SharedUtils.SafeWaitForMutex(mutexIn, ref mutex);
		}

		// Token: 0x060030E1 RID: 12513 RVA: 0x000DDA4D File Offset: 0x000DBC4D
		private static bool SafeWaitForMutex(Mutex mutexIn, ref Mutex mutexOut)
		{
			while (SharedUtils.SafeWaitForMutexOnce(mutexIn, ref mutexOut))
			{
				if (mutexOut != null)
				{
					return true;
				}
				Thread.Sleep(0);
			}
			return false;
		}

		// Token: 0x060030E2 RID: 12514 RVA: 0x000DDA68 File Offset: 0x000DBC68
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static bool SafeWaitForMutexOnce(Mutex mutexIn, ref Mutex mutexOut)
		{
			RuntimeHelpers.PrepareConstrainedRegions();
			bool result;
			try
			{
			}
			finally
			{
				Thread.BeginCriticalRegion();
				Thread.BeginThreadAffinity();
				int num = SharedUtils.WaitForSingleObjectDontCallThis(mutexIn.SafeWaitHandle, 500);
				if (num != 0 && num != 128)
				{
					result = (num == 258);
				}
				else
				{
					mutexOut = mutexIn;
					result = true;
				}
				if (mutexOut == null)
				{
					Thread.EndThreadAffinity();
					Thread.EndCriticalRegion();
				}
			}
			return result;
		}

		// Token: 0x060030E3 RID: 12515
		[SuppressUnmanagedCodeSecurity]
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		[DllImport("kernel32.dll", EntryPoint = "WaitForSingleObject", ExactSpelling = true, SetLastError = true)]
		private static extern int WaitForSingleObjectDontCallThis(SafeWaitHandle handle, int timeout);

		// Token: 0x060030E4 RID: 12516 RVA: 0x000DDADC File Offset: 0x000DBCDC
		internal static string GetLatestBuildDllDirectory(string machineName)
		{
			string result = "";
			RegistryKey registryKey = null;
			RegistryKey registryKey2 = null;
			RegistryPermission registryPermission = new RegistryPermission(PermissionState.Unrestricted);
			registryPermission.Assert();
			try
			{
				if (machineName.Equals("."))
				{
					return SharedUtils.GetLocalBuildDirectory();
				}
				registryKey = RegistryKey.OpenRemoteBaseKey(RegistryHive.LocalMachine, machineName);
				if (registryKey == null)
				{
					throw new InvalidOperationException(SR.GetString("RegKeyMissingShort", new object[]
					{
						"HKEY_LOCAL_MACHINE",
						machineName
					}));
				}
				registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Microsoft\\.NETFramework");
				if (registryKey2 != null)
				{
					string text = (string)registryKey2.GetValue("InstallRoot");
					if (text != null && text != string.Empty)
					{
						string text2 = string.Concat(new object[]
						{
							"v",
							Environment.Version.Major,
							".",
							Environment.Version.Minor
						});
						RegistryKey registryKey3 = registryKey2.OpenSubKey("policy");
						string text3 = null;
						if (registryKey3 != null)
						{
							try
							{
								RegistryKey registryKey4 = registryKey3.OpenSubKey(text2);
								if (registryKey4 != null)
								{
									try
									{
										text3 = text2 + "." + SharedUtils.GetLargestBuildNumberFromKey(registryKey4);
										goto IL_27E;
									}
									finally
									{
										registryKey4.Close();
									}
								}
								string[] subKeyNames = registryKey3.GetSubKeyNames();
								int[] array = new int[]
								{
									-1,
									-1,
									-1
								};
								foreach (string text4 in subKeyNames)
								{
									if (text4.Length > 1 && text4[0] == 'v' && text4.Contains("."))
									{
										int[] array2 = new int[]
										{
											-1,
											-1,
											-1
										};
										string[] array3 = text4.Substring(1).Split(new char[]
										{
											'.'
										});
										if (array3.Length == 2 && int.TryParse(array3[0], out array2[0]) && int.TryParse(array3[1], out array2[1]))
										{
											RegistryKey registryKey5 = registryKey3.OpenSubKey(text4);
											if (registryKey5 != null)
											{
												try
												{
													array2[2] = SharedUtils.GetLargestBuildNumberFromKey(registryKey5);
													if (array2[0] > array[0] || (array2[0] == array[0] && array2[1] > array[1]))
													{
														array = array2;
													}
												}
												finally
												{
													registryKey5.Close();
												}
											}
										}
									}
								}
								text3 = string.Concat(new object[]
								{
									"v",
									array[0],
									".",
									array[1],
									".",
									array[2]
								});
								IL_27E:;
							}
							finally
							{
								registryKey3.Close();
							}
							if (text3 != null && text3 != string.Empty)
							{
								StringBuilder stringBuilder = new StringBuilder();
								stringBuilder.Append(text);
								if (!text.EndsWith("\\", StringComparison.Ordinal))
								{
									stringBuilder.Append("\\");
								}
								stringBuilder.Append(text3);
								result = stringBuilder.ToString();
							}
						}
					}
				}
			}
			catch
			{
			}
			finally
			{
				if (registryKey2 != null)
				{
					registryKey2.Close();
				}
				if (registryKey != null)
				{
					registryKey.Close();
				}
				CodeAccessPermission.RevertAssert();
			}
			return result;
		}

		// Token: 0x060030E5 RID: 12517 RVA: 0x000DDE60 File Offset: 0x000DC060
		private static int GetLargestBuildNumberFromKey(RegistryKey rootKey)
		{
			int num = -1;
			string[] valueNames = rootKey.GetValueNames();
			for (int i = 0; i < valueNames.Length; i++)
			{
				int num2;
				if (int.TryParse(valueNames[i], out num2))
				{
					num = ((num > num2) ? num : num2);
				}
			}
			return num;
		}

		// Token: 0x060030E6 RID: 12518 RVA: 0x000DDE9A File Offset: 0x000DC09A
		private static string GetLocalBuildDirectory()
		{
			return RuntimeEnvironment.GetRuntimeDirectory();
		}

		// Token: 0x040028B6 RID: 10422
		internal const int UnknownEnvironment = 0;

		// Token: 0x040028B7 RID: 10423
		internal const int W2kEnvironment = 1;

		// Token: 0x040028B8 RID: 10424
		internal const int NtEnvironment = 2;

		// Token: 0x040028B9 RID: 10425
		internal const int NonNtEnvironment = 3;

		// Token: 0x040028BA RID: 10426
		private static volatile int environment;

		// Token: 0x040028BB RID: 10427
		private static object s_InternalSyncObject;
	}
}
