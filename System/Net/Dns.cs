using System;
using System.Collections;
using System.Globalization;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net
{
	// Token: 0x020000DF RID: 223
	public static class Dns
	{
		// Token: 0x0600078D RID: 1933 RVA: 0x00029F14 File Offset: 0x00028114
		private static IPHostEntry NativeToHostEntry(IntPtr nativePointer)
		{
			hostent hostent = (hostent)Marshal.PtrToStructure(nativePointer, typeof(hostent));
			IPHostEntry iphostEntry = new IPHostEntry();
			if (hostent.h_name != IntPtr.Zero)
			{
				iphostEntry.HostName = Marshal.PtrToStringAnsi(hostent.h_name);
			}
			ArrayList arrayList = new ArrayList();
			IntPtr intPtr = hostent.h_addr_list;
			nativePointer = Marshal.ReadIntPtr(intPtr);
			while (nativePointer != IntPtr.Zero)
			{
				int newAddress = Marshal.ReadInt32(nativePointer);
				arrayList.Add(new IPAddress(newAddress));
				intPtr = IntPtrHelper.Add(intPtr, IntPtr.Size);
				nativePointer = Marshal.ReadIntPtr(intPtr);
			}
			iphostEntry.AddressList = new IPAddress[arrayList.Count];
			arrayList.CopyTo(iphostEntry.AddressList, 0);
			arrayList.Clear();
			intPtr = hostent.h_aliases;
			nativePointer = Marshal.ReadIntPtr(intPtr);
			while (nativePointer != IntPtr.Zero)
			{
				string value = Marshal.PtrToStringAnsi(nativePointer);
				arrayList.Add(value);
				intPtr = IntPtrHelper.Add(intPtr, IntPtr.Size);
				nativePointer = Marshal.ReadIntPtr(intPtr);
			}
			iphostEntry.Aliases = new string[arrayList.Count];
			arrayList.CopyTo(iphostEntry.Aliases, 0);
			return iphostEntry;
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x0002A03C File Offset: 0x0002823C
		[Obsolete("GetHostByName is obsoleted for this type, please use GetHostEntry instead. http://go.microsoft.com/fwlink/?linkid=14202")]
		public static IPHostEntry GetHostByName(string hostName)
		{
			if (hostName == null)
			{
				throw new ArgumentNullException("hostName");
			}
			Dns.s_DnsPermission.Demand();
			IPAddress address;
			if (IPAddress.TryParse(hostName, out address))
			{
				return Dns.GetUnresolveAnswer(address);
			}
			return Dns.InternalGetHostByName(hostName, false);
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x0002A079 File Offset: 0x00028279
		internal static IPHostEntry InternalGetHostByName(string hostName)
		{
			return Dns.InternalGetHostByName(hostName, true);
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x0002A084 File Offset: 0x00028284
		internal static IPHostEntry InternalGetHostByName(string hostName, bool includeIPv6)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Sockets, "DNS", "GetHostByName", hostName);
			}
			if (hostName.Length > 255 || (hostName.Length == 255 && hostName[254] != '.'))
			{
				throw new ArgumentOutOfRangeException("hostName", SR.GetString("net_toolong", new object[]
				{
					"hostName",
					255.ToString(NumberFormatInfo.CurrentInfo)
				}));
			}
			IPHostEntry iphostEntry;
			if (Socket.LegacySupportsIPv6 || includeIPv6)
			{
				iphostEntry = Dns.GetAddrInfo(hostName);
			}
			else
			{
				IntPtr intPtr = UnsafeNclNativeMethods.OSSOCK.gethostbyname(hostName);
				if (intPtr == IntPtr.Zero)
				{
					SocketException ex = new SocketException();
					IPAddress address;
					if (IPAddress.TryParse(hostName, out address))
					{
						iphostEntry = Dns.GetUnresolveAnswer(address);
						if (Logging.On)
						{
							Logging.Exit(Logging.Sockets, "DNS", "GetHostByName", iphostEntry);
						}
						return iphostEntry;
					}
					throw ex;
				}
				else
				{
					iphostEntry = Dns.NativeToHostEntry(intPtr);
				}
			}
			if (Logging.On)
			{
				Logging.Exit(Logging.Sockets, "DNS", "GetHostByName", iphostEntry);
			}
			return iphostEntry;
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x0002A194 File Offset: 0x00028394
		[Obsolete("GetHostByAddress is obsoleted for this type, please use GetHostEntry instead. http://go.microsoft.com/fwlink/?linkid=14202")]
		public static IPHostEntry GetHostByAddress(string address)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Sockets, "DNS", "GetHostByAddress", address);
			}
			Dns.s_DnsPermission.Demand();
			if (address == null)
			{
				throw new ArgumentNullException("address");
			}
			IPHostEntry iphostEntry = Dns.InternalGetHostByAddress(IPAddress.Parse(address), false);
			if (Logging.On)
			{
				Logging.Exit(Logging.Sockets, "DNS", "GetHostByAddress", iphostEntry);
			}
			return iphostEntry;
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x0002A200 File Offset: 0x00028400
		[Obsolete("GetHostByAddress is obsoleted for this type, please use GetHostEntry instead. http://go.microsoft.com/fwlink/?linkid=14202")]
		public static IPHostEntry GetHostByAddress(IPAddress address)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Sockets, "DNS", "GetHostByAddress", "");
			}
			Dns.s_DnsPermission.Demand();
			if (address == null)
			{
				throw new ArgumentNullException("address");
			}
			IPHostEntry iphostEntry = Dns.InternalGetHostByAddress(address, false);
			if (Logging.On)
			{
				Logging.Exit(Logging.Sockets, "DNS", "GetHostByAddress", iphostEntry);
			}
			return iphostEntry;
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x0002A26C File Offset: 0x0002846C
		internal static IPHostEntry InternalGetHostByAddress(IPAddress address, bool includeIPv6)
		{
			SocketError socketError = SocketError.Success;
			Exception ex;
			if (Socket.LegacySupportsIPv6 || includeIPv6)
			{
				string name = Dns.TryGetNameInfo(address, out socketError);
				if (socketError == SocketError.Success)
				{
					IPHostEntry result;
					socketError = Dns.TryGetAddrInfo(name, out result);
					if (socketError == SocketError.Success)
					{
						return result;
					}
					if (Logging.On)
					{
						Logging.Exception(Logging.Sockets, "DNS", "InternalGetHostByAddress", new SocketException(socketError));
					}
					return result;
				}
				else
				{
					ex = new SocketException(socketError);
				}
			}
			else
			{
				if (address.AddressFamily == AddressFamily.InterNetworkV6)
				{
					throw new SocketException(SocketError.ProtocolNotSupported);
				}
				int num = (int)address.m_Address;
				IntPtr intPtr = UnsafeNclNativeMethods.OSSOCK.gethostbyaddr(ref num, Marshal.SizeOf(typeof(int)), ProtocolFamily.InterNetwork);
				if (intPtr != IntPtr.Zero)
				{
					return Dns.NativeToHostEntry(intPtr);
				}
				ex = new SocketException();
			}
			if (Logging.On)
			{
				Logging.Exception(Logging.Sockets, "DNS", "InternalGetHostByAddress", ex);
			}
			throw ex;
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x0002A33C File Offset: 0x0002853C
		public static string GetHostName()
		{
			Dns.s_DnsPermission.Demand();
			Socket.InitializeSockets();
			StringBuilder stringBuilder = new StringBuilder(256);
			SocketError socketError = UnsafeNclNativeMethods.OSSOCK.gethostname(stringBuilder, 256);
			if (socketError != SocketError.Success)
			{
				throw new SocketException();
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x0002A380 File Offset: 0x00028580
		[Obsolete("Resolve is obsoleted for this type, please use GetHostEntry instead. http://go.microsoft.com/fwlink/?linkid=14202")]
		public static IPHostEntry Resolve(string hostName)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Sockets, "DNS", "Resolve", hostName);
			}
			Dns.s_DnsPermission.Demand();
			if (hostName == null)
			{
				throw new ArgumentNullException("hostName");
			}
			IPAddress ipaddress;
			IPHostEntry iphostEntry;
			if (IPAddress.TryParse(hostName, out ipaddress) && (ipaddress.AddressFamily != AddressFamily.InterNetworkV6 || Socket.LegacySupportsIPv6))
			{
				try
				{
					iphostEntry = Dns.InternalGetHostByAddress(ipaddress, false);
					goto IL_8D;
				}
				catch (SocketException ex)
				{
					if (Logging.On)
					{
						Logging.PrintWarning(Logging.Sockets, "DNS", "DNS.Resolve", ex.Message);
					}
					iphostEntry = Dns.GetUnresolveAnswer(ipaddress);
					goto IL_8D;
				}
			}
			iphostEntry = Dns.InternalGetHostByName(hostName, false);
			IL_8D:
			if (Logging.On)
			{
				Logging.Exit(Logging.Sockets, "DNS", "Resolve", iphostEntry);
			}
			return iphostEntry;
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x0002A448 File Offset: 0x00028648
		private static IPHostEntry GetUnresolveAnswer(IPAddress address)
		{
			return new IPHostEntry
			{
				HostName = address.ToString(),
				Aliases = new string[0],
				AddressList = new IPAddress[]
				{
					address
				}
			};
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x0002A484 File Offset: 0x00028684
		internal static bool TryInternalResolve(string hostName, out IPHostEntry result)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Sockets, "DNS", "TryInternalResolve", hostName);
			}
			if (string.IsNullOrEmpty(hostName) || hostName.Length > 255)
			{
				result = null;
				return false;
			}
			IPAddress address;
			if (IPAddress.TryParse(hostName, out address))
			{
				result = Dns.GetUnresolveAnswer(address);
				return true;
			}
			IPHostEntry iphostEntry;
			if (Dns.TryGetAddrInfo(hostName, AddressInfoHints.AI_CANONNAME, out iphostEntry) != SocketError.Success)
			{
				result = null;
				return false;
			}
			result = iphostEntry;
			if (!ComNetOS.IsWin7Sp1orLater)
			{
				return true;
			}
			if (Dns.CompareHosts(hostName, iphostEntry.HostName))
			{
				return true;
			}
			IPHostEntry iphostEntry2;
			if (Dns.TryGetAddrInfo(hostName, AddressInfoHints.AI_FQDN, out iphostEntry2) != SocketError.Success)
			{
				return true;
			}
			if (Dns.CompareHosts(iphostEntry.HostName, iphostEntry2.HostName))
			{
				return true;
			}
			iphostEntry.isTrustedHost = false;
			return true;
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x0002A538 File Offset: 0x00028738
		private static bool CompareHosts(string host1, string host2)
		{
			string text;
			string value;
			if (Dns.TryNormalizeHost(host1, out text) && Dns.TryNormalizeHost(host2, out value))
			{
				return text.Equals(value, StringComparison.OrdinalIgnoreCase);
			}
			return host1.Equals(host2, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x0002A56C File Offset: 0x0002876C
		private static bool TryNormalizeHost(string host, out string result)
		{
			Uri uri;
			if (Uri.TryCreate(Uri.UriSchemeHttp + Uri.SchemeDelimiter + host, UriKind.Absolute, out uri))
			{
				result = uri.GetComponents(UriComponents.NormalizedHost, UriFormat.SafeUnescaped);
				return true;
			}
			result = null;
			return false;
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x0002A5A8 File Offset: 0x000287A8
		private static void ResolveCallback(object context)
		{
			Dns.ResolveAsyncResult resolveAsyncResult = (Dns.ResolveAsyncResult)context;
			IPHostEntry result;
			try
			{
				if (resolveAsyncResult.address != null)
				{
					result = Dns.InternalGetHostByAddress(resolveAsyncResult.address, resolveAsyncResult.includeIPv6);
				}
				else
				{
					result = Dns.InternalGetHostByName(resolveAsyncResult.hostName, resolveAsyncResult.includeIPv6);
				}
			}
			catch (Exception ex)
			{
				if (ex is OutOfMemoryException || ex is ThreadAbortException || ex is StackOverflowException)
				{
					throw;
				}
				resolveAsyncResult.InvokeCallback(ex);
				return;
			}
			resolveAsyncResult.InvokeCallback(result);
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x0002A628 File Offset: 0x00028828
		private static IAsyncResult HostResolutionBeginHelper(string hostName, bool justReturnParsedIp, bool flowContext, bool includeIPv6, bool throwOnIPAny, AsyncCallback requestCallback, object state)
		{
			Dns.s_DnsPermission.Demand();
			if (hostName == null)
			{
				throw new ArgumentNullException("hostName");
			}
			IPAddress ipaddress;
			Dns.ResolveAsyncResult resolveAsyncResult;
			if (IPAddress.TryParse(hostName, out ipaddress))
			{
				if (throwOnIPAny && (ipaddress.Equals(IPAddress.Any) || ipaddress.Equals(IPAddress.IPv6Any)))
				{
					throw new ArgumentException(SR.GetString("net_invalid_ip_addr"), "hostNameOrAddress");
				}
				resolveAsyncResult = new Dns.ResolveAsyncResult(ipaddress, null, includeIPv6, state, requestCallback);
				if (justReturnParsedIp)
				{
					IPHostEntry unresolveAnswer = Dns.GetUnresolveAnswer(ipaddress);
					resolveAsyncResult.StartPostingAsyncOp(false);
					resolveAsyncResult.InvokeCallback(unresolveAnswer);
					resolveAsyncResult.FinishPostingAsyncOp();
					return resolveAsyncResult;
				}
			}
			else
			{
				resolveAsyncResult = new Dns.ResolveAsyncResult(hostName, null, includeIPv6, state, requestCallback);
			}
			if (flowContext)
			{
				resolveAsyncResult.StartPostingAsyncOp(false);
			}
			ThreadPool.UnsafeQueueUserWorkItem(Dns.resolveCallback, resolveAsyncResult);
			resolveAsyncResult.FinishPostingAsyncOp();
			return resolveAsyncResult;
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x0002A6E8 File Offset: 0x000288E8
		private static IAsyncResult HostResolutionBeginHelper(IPAddress address, bool flowContext, bool includeIPv6, AsyncCallback requestCallback, object state)
		{
			Dns.s_DnsPermission.Demand();
			if (address == null)
			{
				throw new ArgumentNullException("address");
			}
			if (address.Equals(IPAddress.Any) || address.Equals(IPAddress.IPv6Any))
			{
				throw new ArgumentException(SR.GetString("net_invalid_ip_addr"), "address");
			}
			Dns.ResolveAsyncResult resolveAsyncResult = new Dns.ResolveAsyncResult(address, null, includeIPv6, state, requestCallback);
			if (flowContext)
			{
				resolveAsyncResult.StartPostingAsyncOp(false);
			}
			ThreadPool.UnsafeQueueUserWorkItem(Dns.resolveCallback, resolveAsyncResult);
			resolveAsyncResult.FinishPostingAsyncOp();
			return resolveAsyncResult;
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x0002A768 File Offset: 0x00028968
		private static IPHostEntry HostResolutionEndHelper(IAsyncResult asyncResult)
		{
			if (asyncResult == null)
			{
				throw new ArgumentNullException("asyncResult");
			}
			Dns.ResolveAsyncResult resolveAsyncResult = asyncResult as Dns.ResolveAsyncResult;
			if (resolveAsyncResult == null)
			{
				throw new ArgumentException(SR.GetString("net_io_invalidasyncresult"), "asyncResult");
			}
			if (resolveAsyncResult.EndCalled)
			{
				throw new InvalidOperationException(SR.GetString("net_io_invalidendcall", new object[]
				{
					"EndResolve"
				}));
			}
			resolveAsyncResult.InternalWaitForCompletion();
			resolveAsyncResult.EndCalled = true;
			Exception ex = resolveAsyncResult.Result as Exception;
			if (ex != null)
			{
				throw ex;
			}
			return (IPHostEntry)resolveAsyncResult.Result;
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x0002A7F4 File Offset: 0x000289F4
		[Obsolete("BeginGetHostByName is obsoleted for this type, please use BeginGetHostEntry instead. http://go.microsoft.com/fwlink/?linkid=14202")]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public static IAsyncResult BeginGetHostByName(string hostName, AsyncCallback requestCallback, object stateObject)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Sockets, "DNS", "BeginGetHostByName", hostName);
			}
			IAsyncResult asyncResult = Dns.HostResolutionBeginHelper(hostName, true, true, false, false, requestCallback, stateObject);
			if (Logging.On)
			{
				Logging.Exit(Logging.Sockets, "DNS", "BeginGetHostByName", asyncResult);
			}
			return asyncResult;
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x0002A848 File Offset: 0x00028A48
		[Obsolete("EndGetHostByName is obsoleted for this type, please use EndGetHostEntry instead. http://go.microsoft.com/fwlink/?linkid=14202")]
		public static IPHostEntry EndGetHostByName(IAsyncResult asyncResult)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Sockets, "DNS", "EndGetHostByName", asyncResult);
			}
			IPHostEntry iphostEntry = Dns.HostResolutionEndHelper(asyncResult);
			if (Logging.On)
			{
				Logging.Exit(Logging.Sockets, "DNS", "EndGetHostByName", iphostEntry);
			}
			return iphostEntry;
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x0002A898 File Offset: 0x00028A98
		public static IPHostEntry GetHostEntry(string hostNameOrAddress)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Sockets, "DNS", "GetHostEntry", hostNameOrAddress);
			}
			Dns.s_DnsPermission.Demand();
			if (hostNameOrAddress == null)
			{
				throw new ArgumentNullException("hostNameOrAddress");
			}
			IPAddress ipaddress;
			IPHostEntry iphostEntry;
			if (IPAddress.TryParse(hostNameOrAddress, out ipaddress))
			{
				if (ipaddress.Equals(IPAddress.Any) || ipaddress.Equals(IPAddress.IPv6Any))
				{
					throw new ArgumentException(SR.GetString("net_invalid_ip_addr"), "hostNameOrAddress");
				}
				iphostEntry = Dns.InternalGetHostByAddress(ipaddress, true);
			}
			else
			{
				iphostEntry = Dns.InternalGetHostByName(hostNameOrAddress, true);
			}
			if (Logging.On)
			{
				Logging.Exit(Logging.Sockets, "DNS", "GetHostEntry", iphostEntry);
			}
			return iphostEntry;
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x0002A944 File Offset: 0x00028B44
		public static IPHostEntry GetHostEntry(IPAddress address)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Sockets, "DNS", "GetHostEntry", "");
			}
			Dns.s_DnsPermission.Demand();
			if (address == null)
			{
				throw new ArgumentNullException("address");
			}
			if (address.Equals(IPAddress.Any) || address.Equals(IPAddress.IPv6Any))
			{
				throw new ArgumentException(SR.GetString("net_invalid_ip_addr"), "address");
			}
			IPHostEntry iphostEntry = Dns.InternalGetHostByAddress(address, true);
			if (Logging.On)
			{
				Logging.Exit(Logging.Sockets, "DNS", "GetHostEntry", iphostEntry);
			}
			return iphostEntry;
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x0002A9E0 File Offset: 0x00028BE0
		public static IPAddress[] GetHostAddresses(string hostNameOrAddress)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Sockets, "DNS", "GetHostAddresses", hostNameOrAddress);
			}
			Dns.s_DnsPermission.Demand();
			if (hostNameOrAddress == null)
			{
				throw new ArgumentNullException("hostNameOrAddress");
			}
			IPAddress ipaddress;
			IPAddress[] array;
			if (IPAddress.TryParse(hostNameOrAddress, out ipaddress))
			{
				if (ipaddress.Equals(IPAddress.Any) || ipaddress.Equals(IPAddress.IPv6Any))
				{
					throw new ArgumentException(SR.GetString("net_invalid_ip_addr"), "hostNameOrAddress");
				}
				array = new IPAddress[]
				{
					ipaddress
				};
			}
			else
			{
				array = Dns.InternalGetHostByName(hostNameOrAddress, true).AddressList;
			}
			if (Logging.On)
			{
				Logging.Exit(Logging.Sockets, "DNS", "GetHostAddresses", array);
			}
			return array;
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x0002AA94 File Offset: 0x00028C94
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public static IAsyncResult BeginGetHostEntry(string hostNameOrAddress, AsyncCallback requestCallback, object stateObject)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Sockets, "DNS", "BeginGetHostEntry", hostNameOrAddress);
			}
			IAsyncResult asyncResult = Dns.HostResolutionBeginHelper(hostNameOrAddress, false, true, true, true, requestCallback, stateObject);
			if (Logging.On)
			{
				Logging.Exit(Logging.Sockets, "DNS", "BeginGetHostEntry", asyncResult);
			}
			return asyncResult;
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x0002AAE8 File Offset: 0x00028CE8
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public static IAsyncResult BeginGetHostEntry(IPAddress address, AsyncCallback requestCallback, object stateObject)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Sockets, "DNS", "BeginGetHostEntry", address);
			}
			IAsyncResult asyncResult = Dns.HostResolutionBeginHelper(address, true, true, requestCallback, stateObject);
			if (Logging.On)
			{
				Logging.Exit(Logging.Sockets, "DNS", "BeginGetHostEntry", asyncResult);
			}
			return asyncResult;
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x0002AB3C File Offset: 0x00028D3C
		public static IPHostEntry EndGetHostEntry(IAsyncResult asyncResult)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Sockets, "DNS", "EndGetHostEntry", asyncResult);
			}
			IPHostEntry iphostEntry = Dns.HostResolutionEndHelper(asyncResult);
			if (Logging.On)
			{
				Logging.Exit(Logging.Sockets, "DNS", "EndGetHostEntry", iphostEntry);
			}
			return iphostEntry;
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x0002AB8C File Offset: 0x00028D8C
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public static IAsyncResult BeginGetHostAddresses(string hostNameOrAddress, AsyncCallback requestCallback, object state)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Sockets, "DNS", "BeginGetHostAddresses", hostNameOrAddress);
			}
			IAsyncResult asyncResult = Dns.HostResolutionBeginHelper(hostNameOrAddress, true, true, true, true, requestCallback, state);
			if (Logging.On)
			{
				Logging.Exit(Logging.Sockets, "DNS", "BeginGetHostAddresses", asyncResult);
			}
			return asyncResult;
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x0002ABE0 File Offset: 0x00028DE0
		public static IPAddress[] EndGetHostAddresses(IAsyncResult asyncResult)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Sockets, "DNS", "EndGetHostAddresses", asyncResult);
			}
			IPHostEntry iphostEntry = Dns.HostResolutionEndHelper(asyncResult);
			if (Logging.On)
			{
				Logging.Exit(Logging.Sockets, "DNS", "EndGetHostAddresses", iphostEntry);
			}
			return iphostEntry.AddressList;
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x0002AC34 File Offset: 0x00028E34
		internal static IAsyncResult UnsafeBeginGetHostAddresses(string hostName, AsyncCallback requestCallback, object state)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Sockets, "DNS", "UnsafeBeginGetHostAddresses", hostName);
			}
			IAsyncResult asyncResult = Dns.HostResolutionBeginHelper(hostName, true, false, true, true, requestCallback, state);
			if (Logging.On)
			{
				Logging.Exit(Logging.Sockets, "DNS", "UnsafeBeginGetHostAddresses", asyncResult);
			}
			return asyncResult;
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x0002AC88 File Offset: 0x00028E88
		[Obsolete("BeginResolve is obsoleted for this type, please use BeginGetHostEntry instead. http://go.microsoft.com/fwlink/?linkid=14202")]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public static IAsyncResult BeginResolve(string hostName, AsyncCallback requestCallback, object stateObject)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Sockets, "DNS", "BeginResolve", hostName);
			}
			IAsyncResult asyncResult = Dns.HostResolutionBeginHelper(hostName, false, true, false, false, requestCallback, stateObject);
			if (Logging.On)
			{
				Logging.Exit(Logging.Sockets, "DNS", "BeginResolve", asyncResult);
			}
			return asyncResult;
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x0002ACDC File Offset: 0x00028EDC
		[Obsolete("EndResolve is obsoleted for this type, please use EndGetHostEntry instead. http://go.microsoft.com/fwlink/?linkid=14202")]
		public static IPHostEntry EndResolve(IAsyncResult asyncResult)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Sockets, "DNS", "EndResolve", asyncResult);
			}
			IPHostEntry iphostEntry;
			try
			{
				iphostEntry = Dns.HostResolutionEndHelper(asyncResult);
			}
			catch (SocketException ex)
			{
				IPAddress address = ((Dns.ResolveAsyncResult)asyncResult).address;
				if (address == null)
				{
					throw;
				}
				if (Logging.On)
				{
					Logging.PrintWarning(Logging.Sockets, "DNS", "DNS.EndResolve", ex.Message);
				}
				iphostEntry = Dns.GetUnresolveAnswer(address);
			}
			if (Logging.On)
			{
				Logging.Exit(Logging.Sockets, "DNS", "EndResolve", iphostEntry);
			}
			return iphostEntry;
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x0002AD78 File Offset: 0x00028F78
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public static Task<IPAddress[]> GetHostAddressesAsync(string hostNameOrAddress)
		{
			return Task<IPAddress[]>.Factory.FromAsync<string>(new Func<string, AsyncCallback, object, IAsyncResult>(Dns.BeginGetHostAddresses), new Func<IAsyncResult, IPAddress[]>(Dns.EndGetHostAddresses), hostNameOrAddress, null);
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x0002AD9E File Offset: 0x00028F9E
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public static Task<IPHostEntry> GetHostEntryAsync(IPAddress address)
		{
			return Task<IPHostEntry>.Factory.FromAsync<IPAddress>(new Func<IPAddress, AsyncCallback, object, IAsyncResult>(Dns.BeginGetHostEntry), new Func<IAsyncResult, IPHostEntry>(Dns.EndGetHostEntry), address, null);
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x0002ADC4 File Offset: 0x00028FC4
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public static Task<IPHostEntry> GetHostEntryAsync(string hostNameOrAddress)
		{
			return Task<IPHostEntry>.Factory.FromAsync<string>(new Func<string, AsyncCallback, object, IAsyncResult>(Dns.BeginGetHostEntry), new Func<IAsyncResult, IPHostEntry>(Dns.EndGetHostEntry), hostNameOrAddress, null);
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x0002ADEC File Offset: 0x00028FEC
		private static IPHostEntry GetAddrInfo(string name)
		{
			IPHostEntry result;
			SocketError socketError = Dns.TryGetAddrInfo(name, out result);
			if (socketError != SocketError.Success)
			{
				throw new SocketException(socketError);
			}
			return result;
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x0002AE0D File Offset: 0x0002900D
		private static SocketError TryGetAddrInfo(string name, out IPHostEntry hostinfo)
		{
			return Dns.TryGetAddrInfo(name, AddressInfoHints.AI_CANONNAME, out hostinfo);
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x0002AE18 File Offset: 0x00029018
		private unsafe static SocketError TryGetAddrInfo(string name, AddressInfoHints flags, out IPHostEntry hostinfo)
		{
			SafeFreeAddrInfo safeFreeAddrInfo = null;
			ArrayList arrayList = new ArrayList();
			string text = null;
			AddressInfo addressInfo = default(AddressInfo);
			addressInfo.ai_flags = flags;
			addressInfo.ai_family = AddressFamily.Unspecified;
			try
			{
				SocketError addrInfo = (SocketError)SafeFreeAddrInfo.GetAddrInfo(name, null, ref addressInfo, out safeFreeAddrInfo);
				if (addrInfo != SocketError.Success)
				{
					hostinfo = new IPHostEntry();
					hostinfo.HostName = name;
					hostinfo.Aliases = new string[0];
					hostinfo.AddressList = new IPAddress[0];
					return addrInfo;
				}
				for (AddressInfo* ptr = (AddressInfo*)((void*)safeFreeAddrInfo.DangerousGetHandle()); ptr != null; ptr = ptr->ai_next)
				{
					if (text == null && ptr->ai_canonname != null)
					{
						text = Marshal.PtrToStringUni((IntPtr)((void*)ptr->ai_canonname));
					}
					if (ptr->ai_family == AddressFamily.InterNetwork || (ptr->ai_family == AddressFamily.InterNetworkV6 && Socket.OSSupportsIPv6))
					{
						SocketAddress socketAddress = new SocketAddress(ptr->ai_family, ptr->ai_addrlen);
						for (int i = 0; i < ptr->ai_addrlen; i++)
						{
							socketAddress.m_Buffer[i] = ptr->ai_addr[i];
						}
						if (ptr->ai_family == AddressFamily.InterNetwork)
						{
							arrayList.Add(((IPEndPoint)IPEndPoint.Any.Create(socketAddress)).Address);
						}
						else
						{
							arrayList.Add(((IPEndPoint)IPEndPoint.IPv6Any.Create(socketAddress)).Address);
						}
					}
				}
			}
			finally
			{
				if (safeFreeAddrInfo != null)
				{
					safeFreeAddrInfo.Close();
				}
			}
			hostinfo = new IPHostEntry();
			hostinfo.HostName = ((text != null) ? text : name);
			hostinfo.Aliases = new string[0];
			hostinfo.AddressList = new IPAddress[arrayList.Count];
			arrayList.CopyTo(hostinfo.AddressList);
			return SocketError.Success;
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x0002AFE4 File Offset: 0x000291E4
		internal static string TryGetNameInfo(IPAddress addr, out SocketError errorCode)
		{
			SocketAddress socketAddress = new IPEndPoint(addr, 0).Serialize();
			StringBuilder stringBuilder = new StringBuilder(1025);
			int flags = 4;
			Socket.InitializeSockets();
			errorCode = UnsafeNclNativeMethods.OSSOCK.GetNameInfoW(socketAddress.m_Buffer, socketAddress.m_Size, stringBuilder, stringBuilder.Capacity, null, 0, flags);
			if (errorCode != SocketError.Success)
			{
				return null;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000D23 RID: 3363
		private const int HostNameBufferLength = 256;

		// Token: 0x04000D24 RID: 3364
		private static DnsPermission s_DnsPermission = new DnsPermission(PermissionState.Unrestricted);

		// Token: 0x04000D25 RID: 3365
		private const int MaxHostName = 255;

		// Token: 0x04000D26 RID: 3366
		private static WaitCallback resolveCallback = new WaitCallback(Dns.ResolveCallback);

		// Token: 0x020006F5 RID: 1781
		private class ResolveAsyncResult : ContextAwareResult
		{
			// Token: 0x06004060 RID: 16480 RVA: 0x0010DAB1 File Offset: 0x0010BCB1
			internal ResolveAsyncResult(string hostName, object myObject, bool includeIPv6, object myState, AsyncCallback myCallBack) : base(myObject, myState, myCallBack)
			{
				this.hostName = hostName;
				this.includeIPv6 = includeIPv6;
			}

			// Token: 0x06004061 RID: 16481 RVA: 0x0010DACC File Offset: 0x0010BCCC
			internal ResolveAsyncResult(IPAddress address, object myObject, bool includeIPv6, object myState, AsyncCallback myCallBack) : base(myObject, myState, myCallBack)
			{
				this.includeIPv6 = includeIPv6;
				this.address = address;
			}

			// Token: 0x0400307D RID: 12413
			internal readonly string hostName;

			// Token: 0x0400307E RID: 12414
			internal bool includeIPv6;

			// Token: 0x0400307F RID: 12415
			internal IPAddress address;
		}
	}
}
