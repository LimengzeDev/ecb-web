using System;
using System.Data.Common;
using System.Globalization;
using System.Security.Permissions;

namespace System.Data.SqlClient
{
	// Token: 0x0200022F RID: 559
	internal sealed class TdsParserStaticMethods
	{
		// Token: 0x060022D8 RID: 8920 RVA: 0x000F2A2C File Offset: 0x000F1E2C
		private TdsParserStaticMethods()
		{
		}

		// Token: 0x060022D9 RID: 8921 RVA: 0x000F2A40 File Offset: 0x000F1E40
		internal static void AliasRegistryLookup(ref string host, ref string protocol)
		{
			if (!ADP.IsEmpty(host))
			{
				string text = (string)ADP.LocalMachineRegistryValue("SOFTWARE\\Microsoft\\MSSQLServer\\Client\\ConnectTo", host);
				if (!ADP.IsEmpty(text))
				{
					int num = text.IndexOf(',');
					if (-1 != num)
					{
						string text2 = text.Substring(0, num).ToLower(CultureInfo.InvariantCulture);
						if (num + 1 < text.Length)
						{
							string text3 = text.Substring(num + 1);
							if ("dbnetlib" == text2)
							{
								num = text3.IndexOf(':');
								if (-1 != num && num + 1 < text3.Length)
								{
									text2 = text3.Substring(0, num);
									if (SqlConnectionString.ValidProtocal(text2))
									{
										protocol = text2;
										host = text3.Substring(num + 1);
										return;
									}
								}
							}
							else
							{
								protocol = (string)SqlConnectionString.NetlibMapping()[text2];
								if (protocol != null)
								{
									host = text3;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060022DA RID: 8922 RVA: 0x000F2B0C File Offset: 0x000F1F0C
		internal static byte[] EncryptPassword(string password)
		{
			byte[] array = new byte[password.Length << 1];
			for (int i = 0; i < password.Length; i++)
			{
				int num = (int)password[i];
				byte b = (byte)(num & 255);
				byte b2 = (byte)(num >> 8 & 255);
				array[i << 1] = (byte)(((int)(b & 15) << 4 | b >> 4) ^ 165);
				array[(i << 1) + 1] = (byte)(((int)(b2 & 15) << 4 | b2 >> 4) ^ 165);
			}
			return array;
		}

		// Token: 0x060022DB RID: 8923 RVA: 0x000F2B88 File Offset: 0x000F1F88
		internal static int GetCurrentProcessIdForTdsLoginOnly()
		{
			return SafeNativeMethods.GetCurrentProcessId();
		}

		// Token: 0x060022DC RID: 8924 RVA: 0x000F2B9C File Offset: 0x000F1F9C
		[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.UnmanagedCode)]
		internal static int GetCurrentThreadIdForTdsLoginOnly()
		{
			return AppDomain.GetCurrentThreadId();
		}

		// Token: 0x060022DD RID: 8925 RVA: 0x000F2BB0 File Offset: 0x000F1FB0
		internal static byte[] GetNetworkPhysicalAddressForTdsLoginOnly()
		{
			int num = 0;
			byte[] array = null;
			object obj = ADP.LocalMachineRegistryValue("SOFTWARE\\Description\\Microsoft\\Rpc\\UuidTemporaryData", "NetworkAddressLocal");
			if (obj is int)
			{
				num = (int)obj;
			}
			if (num <= 0)
			{
				obj = ADP.LocalMachineRegistryValue("SOFTWARE\\Description\\Microsoft\\Rpc\\UuidTemporaryData", "NetworkAddress");
				if (obj is byte[])
				{
					array = (byte[])obj;
				}
			}
			if (array == null)
			{
				array = new byte[6];
				Random random = new Random();
				random.NextBytes(array);
			}
			return array;
		}

		// Token: 0x060022DE RID: 8926 RVA: 0x000F2C1C File Offset: 0x000F201C
		internal static int GetTimeoutMilliseconds(long timeoutTime)
		{
			if (9223372036854775807L == timeoutTime)
			{
				return -1;
			}
			long num = ADP.TimerRemainingMilliseconds(timeoutTime);
			if (num < 0L)
			{
				return 0;
			}
			if (num > 2147483647L)
			{
				return int.MaxValue;
			}
			return (int)num;
		}

		// Token: 0x060022DF RID: 8927 RVA: 0x000F2C58 File Offset: 0x000F2058
		internal static long GetTimeoutSeconds(int timeout)
		{
			return TdsParserStaticMethods.GetTimeout((long)timeout * 1000L);
		}

		// Token: 0x060022E0 RID: 8928 RVA: 0x000F2C74 File Offset: 0x000F2074
		internal static long GetTimeout(long timeoutMilliseconds)
		{
			long result;
			if (timeoutMilliseconds <= 0L)
			{
				result = long.MaxValue;
			}
			else
			{
				try
				{
					result = checked(ADP.TimerCurrent() + ADP.TimerFromMilliseconds(timeoutMilliseconds));
				}
				catch (OverflowException)
				{
					result = long.MaxValue;
				}
			}
			return result;
		}

		// Token: 0x060022E1 RID: 8929 RVA: 0x000F2CCC File Offset: 0x000F20CC
		internal static bool TimeoutHasExpired(long timeoutTime)
		{
			bool result = false;
			if (timeoutTime != 0L && 9223372036854775807L != timeoutTime)
			{
				result = ADP.TimerHasExpired(timeoutTime);
			}
			return result;
		}

		// Token: 0x060022E2 RID: 8930 RVA: 0x000F2CF4 File Offset: 0x000F20F4
		internal static int NullAwareStringLength(string str)
		{
			if (str == null)
			{
				return 0;
			}
			return str.Length;
		}

		// Token: 0x060022E3 RID: 8931 RVA: 0x000F2D0C File Offset: 0x000F210C
		internal static int GetRemainingTimeout(int timeout, long start)
		{
			if (timeout <= 0)
			{
				return timeout;
			}
			long num = ADP.TimerRemainingSeconds(start + ADP.TimerFromSeconds(timeout));
			if (num <= 0L)
			{
				return 1;
			}
			return checked((int)num);
		}
	}
}
