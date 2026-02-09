using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Threading;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002F6 RID: 758
	internal class SystemIPGlobalProperties : IPGlobalProperties
	{
		// Token: 0x06001A99 RID: 6809 RVA: 0x000800F9 File Offset: 0x0007E2F9
		internal SystemIPGlobalProperties()
		{
		}

		// Token: 0x06001A9A RID: 6810 RVA: 0x00080104 File Offset: 0x0007E304
		internal static FixedInfo GetFixedInfo()
		{
			uint cb = 0U;
			SafeLocalFree safeLocalFree = null;
			FixedInfo result = default(FixedInfo);
			uint networkParams = UnsafeNetInfoNativeMethods.GetNetworkParams(SafeLocalFree.Zero, ref cb);
			while (networkParams == 111U)
			{
				try
				{
					safeLocalFree = SafeLocalFree.LocalAlloc((int)cb);
					networkParams = UnsafeNetInfoNativeMethods.GetNetworkParams(safeLocalFree, ref cb);
					if (networkParams == 0U)
					{
						result = new FixedInfo((FIXED_INFO)Marshal.PtrToStructure(safeLocalFree.DangerousGetHandle(), typeof(FIXED_INFO)));
					}
				}
				finally
				{
					if (safeLocalFree != null)
					{
						safeLocalFree.Close();
					}
				}
			}
			if (networkParams != 0U)
			{
				throw new NetworkInformationException((int)networkParams);
			}
			return result;
		}

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06001A9B RID: 6811 RVA: 0x0008018C File Offset: 0x0007E38C
		internal FixedInfo FixedInfo
		{
			get
			{
				if (!this.fixedInfoInitialized)
				{
					lock (this)
					{
						if (!this.fixedInfoInitialized)
						{
							this.fixedInfo = SystemIPGlobalProperties.GetFixedInfo();
							this.fixedInfoInitialized = true;
						}
					}
				}
				return this.fixedInfo;
			}
		}

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06001A9C RID: 6812 RVA: 0x000801EC File Offset: 0x0007E3EC
		public override string HostName
		{
			get
			{
				if (SystemIPGlobalProperties.hostName == null)
				{
					object obj = SystemIPGlobalProperties.syncObject;
					lock (obj)
					{
						if (SystemIPGlobalProperties.hostName == null)
						{
							SystemIPGlobalProperties.hostName = this.FixedInfo.HostName;
							SystemIPGlobalProperties.domainName = this.FixedInfo.DomainName;
						}
					}
				}
				return SystemIPGlobalProperties.hostName;
			}
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06001A9D RID: 6813 RVA: 0x00080268 File Offset: 0x0007E468
		public override string DomainName
		{
			get
			{
				if (SystemIPGlobalProperties.domainName == null)
				{
					object obj = SystemIPGlobalProperties.syncObject;
					lock (obj)
					{
						if (SystemIPGlobalProperties.domainName == null)
						{
							SystemIPGlobalProperties.hostName = this.FixedInfo.HostName;
							SystemIPGlobalProperties.domainName = this.FixedInfo.DomainName;
						}
					}
				}
				return SystemIPGlobalProperties.domainName;
			}
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06001A9E RID: 6814 RVA: 0x000802E4 File Offset: 0x0007E4E4
		public override NetBiosNodeType NodeType
		{
			get
			{
				return this.FixedInfo.NodeType;
			}
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06001A9F RID: 6815 RVA: 0x00080300 File Offset: 0x0007E500
		public override string DhcpScopeName
		{
			get
			{
				return this.FixedInfo.ScopeId;
			}
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06001AA0 RID: 6816 RVA: 0x0008031C File Offset: 0x0007E51C
		public override bool IsWinsProxy
		{
			get
			{
				return this.FixedInfo.EnableProxy;
			}
		}

		// Token: 0x06001AA1 RID: 6817 RVA: 0x00080338 File Offset: 0x0007E538
		public override TcpConnectionInformation[] GetActiveTcpConnections()
		{
			List<TcpConnectionInformation> list = new List<TcpConnectionInformation>();
			List<SystemTcpConnectionInformation> allTcpConnections = this.GetAllTcpConnections();
			foreach (TcpConnectionInformation tcpConnectionInformation in allTcpConnections)
			{
				if (tcpConnectionInformation.State != TcpState.Listen)
				{
					list.Add(tcpConnectionInformation);
				}
			}
			return list.ToArray();
		}

		// Token: 0x06001AA2 RID: 6818 RVA: 0x000803A4 File Offset: 0x0007E5A4
		public override IPEndPoint[] GetActiveTcpListeners()
		{
			List<IPEndPoint> list = new List<IPEndPoint>();
			List<SystemTcpConnectionInformation> allTcpConnections = this.GetAllTcpConnections();
			foreach (TcpConnectionInformation tcpConnectionInformation in allTcpConnections)
			{
				if (tcpConnectionInformation.State == TcpState.Listen)
				{
					list.Add(tcpConnectionInformation.LocalEndPoint);
				}
			}
			return list.ToArray();
		}

		// Token: 0x06001AA3 RID: 6819 RVA: 0x00080414 File Offset: 0x0007E614
		private List<SystemTcpConnectionInformation> GetAllTcpConnections()
		{
			uint cb = 0U;
			uint num = 0U;
			SafeLocalFree safeLocalFree = null;
			List<SystemTcpConnectionInformation> list = new List<SystemTcpConnectionInformation>();
			if (Socket.OSSupportsIPv4)
			{
				num = UnsafeNetInfoNativeMethods.GetTcpTable(SafeLocalFree.Zero, ref cb, true);
				while (num == 122U)
				{
					try
					{
						safeLocalFree = SafeLocalFree.LocalAlloc((int)cb);
						num = UnsafeNetInfoNativeMethods.GetTcpTable(safeLocalFree, ref cb, true);
						if (num == 0U)
						{
							IntPtr intPtr = safeLocalFree.DangerousGetHandle();
							MibTcpTable mibTcpTable = (MibTcpTable)Marshal.PtrToStructure(intPtr, typeof(MibTcpTable));
							if (mibTcpTable.numberOfEntries > 0U)
							{
								intPtr = (IntPtr)((long)intPtr + (long)Marshal.SizeOf(mibTcpTable.numberOfEntries));
								int num2 = 0;
								while ((long)num2 < (long)((ulong)mibTcpTable.numberOfEntries))
								{
									MibTcpRow mibTcpRow = (MibTcpRow)Marshal.PtrToStructure(intPtr, typeof(MibTcpRow));
									list.Add(new SystemTcpConnectionInformation(mibTcpRow));
									intPtr = (IntPtr)((long)intPtr + (long)Marshal.SizeOf(mibTcpRow));
									num2++;
								}
							}
						}
					}
					finally
					{
						if (safeLocalFree != null)
						{
							safeLocalFree.Close();
						}
					}
				}
				if (num != 0U && num != 232U)
				{
					throw new NetworkInformationException((int)num);
				}
			}
			if (Socket.OSSupportsIPv6)
			{
				cb = 0U;
				num = UnsafeNetInfoNativeMethods.GetExtendedTcpTable(SafeLocalFree.Zero, ref cb, true, 23U, TcpTableClass.TcpTableOwnerPidAll, 0U);
				while (num == 122U)
				{
					try
					{
						safeLocalFree = SafeLocalFree.LocalAlloc((int)cb);
						num = UnsafeNetInfoNativeMethods.GetExtendedTcpTable(safeLocalFree, ref cb, true, 23U, TcpTableClass.TcpTableOwnerPidAll, 0U);
						if (num == 0U)
						{
							IntPtr intPtr2 = safeLocalFree.DangerousGetHandle();
							MibTcp6TableOwnerPid mibTcp6TableOwnerPid = (MibTcp6TableOwnerPid)Marshal.PtrToStructure(intPtr2, typeof(MibTcp6TableOwnerPid));
							if (mibTcp6TableOwnerPid.numberOfEntries > 0U)
							{
								intPtr2 = (IntPtr)((long)intPtr2 + (long)Marshal.SizeOf(mibTcp6TableOwnerPid.numberOfEntries));
								int num3 = 0;
								while ((long)num3 < (long)((ulong)mibTcp6TableOwnerPid.numberOfEntries))
								{
									MibTcp6RowOwnerPid mibTcp6RowOwnerPid = (MibTcp6RowOwnerPid)Marshal.PtrToStructure(intPtr2, typeof(MibTcp6RowOwnerPid));
									list.Add(new SystemTcpConnectionInformation(mibTcp6RowOwnerPid));
									intPtr2 = (IntPtr)((long)intPtr2 + (long)Marshal.SizeOf(mibTcp6RowOwnerPid));
									num3++;
								}
							}
						}
					}
					finally
					{
						if (safeLocalFree != null)
						{
							safeLocalFree.Close();
						}
					}
				}
				if (num != 0U && num != 232U)
				{
					throw new NetworkInformationException((int)num);
				}
			}
			return list;
		}

		// Token: 0x06001AA4 RID: 6820 RVA: 0x00080654 File Offset: 0x0007E854
		public override IPEndPoint[] GetActiveUdpListeners()
		{
			uint cb = 0U;
			uint num = 0U;
			SafeLocalFree safeLocalFree = null;
			List<IPEndPoint> list = new List<IPEndPoint>();
			if (Socket.OSSupportsIPv4)
			{
				num = UnsafeNetInfoNativeMethods.GetUdpTable(SafeLocalFree.Zero, ref cb, true);
				while (num == 122U)
				{
					try
					{
						safeLocalFree = SafeLocalFree.LocalAlloc((int)cb);
						num = UnsafeNetInfoNativeMethods.GetUdpTable(safeLocalFree, ref cb, true);
						if (num == 0U)
						{
							IntPtr intPtr = safeLocalFree.DangerousGetHandle();
							MibUdpTable mibUdpTable = (MibUdpTable)Marshal.PtrToStructure(intPtr, typeof(MibUdpTable));
							if (mibUdpTable.numberOfEntries > 0U)
							{
								intPtr = (IntPtr)((long)intPtr + (long)Marshal.SizeOf(mibUdpTable.numberOfEntries));
								int num2 = 0;
								while ((long)num2 < (long)((ulong)mibUdpTable.numberOfEntries))
								{
									MibUdpRow mibUdpRow = (MibUdpRow)Marshal.PtrToStructure(intPtr, typeof(MibUdpRow));
									int port = (int)mibUdpRow.localPort1 << 8 | (int)mibUdpRow.localPort2;
									list.Add(new IPEndPoint((long)((ulong)mibUdpRow.localAddr), port));
									intPtr = (IntPtr)((long)intPtr + (long)Marshal.SizeOf(mibUdpRow));
									num2++;
								}
							}
						}
					}
					finally
					{
						if (safeLocalFree != null)
						{
							safeLocalFree.Close();
						}
					}
				}
				if (num != 0U && num != 232U)
				{
					throw new NetworkInformationException((int)num);
				}
			}
			if (Socket.OSSupportsIPv6)
			{
				cb = 0U;
				num = UnsafeNetInfoNativeMethods.GetExtendedUdpTable(SafeLocalFree.Zero, ref cb, true, 23U, UdpTableClass.UdpTableOwnerPid, 0U);
				while (num == 122U)
				{
					try
					{
						safeLocalFree = SafeLocalFree.LocalAlloc((int)cb);
						num = UnsafeNetInfoNativeMethods.GetExtendedUdpTable(safeLocalFree, ref cb, true, 23U, UdpTableClass.UdpTableOwnerPid, 0U);
						if (num == 0U)
						{
							IntPtr intPtr2 = safeLocalFree.DangerousGetHandle();
							MibUdp6TableOwnerPid mibUdp6TableOwnerPid = (MibUdp6TableOwnerPid)Marshal.PtrToStructure(intPtr2, typeof(MibUdp6TableOwnerPid));
							if (mibUdp6TableOwnerPid.numberOfEntries > 0U)
							{
								intPtr2 = (IntPtr)((long)intPtr2 + (long)Marshal.SizeOf(mibUdp6TableOwnerPid.numberOfEntries));
								int num3 = 0;
								while ((long)num3 < (long)((ulong)mibUdp6TableOwnerPid.numberOfEntries))
								{
									MibUdp6RowOwnerPid mibUdp6RowOwnerPid = (MibUdp6RowOwnerPid)Marshal.PtrToStructure(intPtr2, typeof(MibUdp6RowOwnerPid));
									int port2 = (int)mibUdp6RowOwnerPid.localPort1 << 8 | (int)mibUdp6RowOwnerPid.localPort2;
									list.Add(new IPEndPoint(new IPAddress(mibUdp6RowOwnerPid.localAddr, (long)((ulong)mibUdp6RowOwnerPid.localScopeId)), port2));
									intPtr2 = (IntPtr)((long)intPtr2 + (long)Marshal.SizeOf(mibUdp6RowOwnerPid));
									num3++;
								}
							}
						}
					}
					finally
					{
						if (safeLocalFree != null)
						{
							safeLocalFree.Close();
						}
					}
				}
				if (num != 0U && num != 232U)
				{
					throw new NetworkInformationException((int)num);
				}
			}
			return list.ToArray();
		}

		// Token: 0x06001AA5 RID: 6821 RVA: 0x000808E0 File Offset: 0x0007EAE0
		public override IPGlobalStatistics GetIPv4GlobalStatistics()
		{
			return new SystemIPGlobalStatistics(AddressFamily.InterNetwork);
		}

		// Token: 0x06001AA6 RID: 6822 RVA: 0x000808E8 File Offset: 0x0007EAE8
		public override IPGlobalStatistics GetIPv6GlobalStatistics()
		{
			return new SystemIPGlobalStatistics(AddressFamily.InterNetworkV6);
		}

		// Token: 0x06001AA7 RID: 6823 RVA: 0x000808F1 File Offset: 0x0007EAF1
		public override TcpStatistics GetTcpIPv4Statistics()
		{
			return new SystemTcpStatistics(AddressFamily.InterNetwork);
		}

		// Token: 0x06001AA8 RID: 6824 RVA: 0x000808F9 File Offset: 0x0007EAF9
		public override TcpStatistics GetTcpIPv6Statistics()
		{
			return new SystemTcpStatistics(AddressFamily.InterNetworkV6);
		}

		// Token: 0x06001AA9 RID: 6825 RVA: 0x00080902 File Offset: 0x0007EB02
		public override UdpStatistics GetUdpIPv4Statistics()
		{
			return new SystemUdpStatistics(AddressFamily.InterNetwork);
		}

		// Token: 0x06001AAA RID: 6826 RVA: 0x0008090A File Offset: 0x0007EB0A
		public override UdpStatistics GetUdpIPv6Statistics()
		{
			return new SystemUdpStatistics(AddressFamily.InterNetworkV6);
		}

		// Token: 0x06001AAB RID: 6827 RVA: 0x00080913 File Offset: 0x0007EB13
		public override IcmpV4Statistics GetIcmpV4Statistics()
		{
			return new SystemIcmpV4Statistics();
		}

		// Token: 0x06001AAC RID: 6828 RVA: 0x0008091A File Offset: 0x0007EB1A
		public override IcmpV6Statistics GetIcmpV6Statistics()
		{
			return new SystemIcmpV6Statistics();
		}

		// Token: 0x06001AAD RID: 6829 RVA: 0x00080924 File Offset: 0x0007EB24
		public override UnicastIPAddressInformationCollection GetUnicastAddresses()
		{
			using (ManualResetEvent manualResetEvent = new ManualResetEvent(false))
			{
				if (!TeredoHelper.UnsafeNotifyStableUnicastIpAddressTable(new Action<object>(SystemIPGlobalProperties.StableUnicastAddressTableCallback), manualResetEvent))
				{
					manualResetEvent.WaitOne();
				}
			}
			return SystemIPGlobalProperties.GetUnicastAddressTable();
		}

		// Token: 0x06001AAE RID: 6830 RVA: 0x00080974 File Offset: 0x0007EB74
		public override IAsyncResult BeginGetUnicastAddresses(AsyncCallback callback, object state)
		{
			ContextAwareResult contextAwareResult = new ContextAwareResult(false, false, this, state, callback);
			contextAwareResult.StartPostingAsyncOp(false);
			if (TeredoHelper.UnsafeNotifyStableUnicastIpAddressTable(new Action<object>(SystemIPGlobalProperties.StableUnicastAddressTableCallback), contextAwareResult))
			{
				contextAwareResult.InvokeCallback();
			}
			contextAwareResult.FinishPostingAsyncOp();
			return contextAwareResult;
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x000809B8 File Offset: 0x0007EBB8
		public override UnicastIPAddressInformationCollection EndGetUnicastAddresses(IAsyncResult asyncResult)
		{
			if (asyncResult == null)
			{
				throw new ArgumentNullException("asyncResult");
			}
			ContextAwareResult contextAwareResult = asyncResult as ContextAwareResult;
			if (contextAwareResult == null || contextAwareResult.AsyncObject == null || contextAwareResult.AsyncObject.GetType() != typeof(SystemIPGlobalProperties))
			{
				throw new ArgumentException(SR.GetString("net_io_invalidasyncresult"));
			}
			if (contextAwareResult.EndCalled)
			{
				throw new InvalidOperationException(SR.GetString("net_io_invalidendcall", new object[]
				{
					"EndGetStableUnicastAddresses"
				}));
			}
			contextAwareResult.InternalWaitForCompletion();
			contextAwareResult.EndCalled = true;
			return SystemIPGlobalProperties.GetUnicastAddressTable();
		}

		// Token: 0x06001AB0 RID: 6832 RVA: 0x00080A4C File Offset: 0x0007EC4C
		private static void StableUnicastAddressTableCallback(object param)
		{
			EventWaitHandle eventWaitHandle = param as EventWaitHandle;
			if (eventWaitHandle != null)
			{
				eventWaitHandle.Set();
				return;
			}
			LazyAsyncResult lazyAsyncResult = (LazyAsyncResult)param;
			lazyAsyncResult.InvokeCallback();
		}

		// Token: 0x06001AB1 RID: 6833 RVA: 0x00080A78 File Offset: 0x0007EC78
		private static UnicastIPAddressInformationCollection GetUnicastAddressTable()
		{
			UnicastIPAddressInformationCollection unicastIPAddressInformationCollection = new UnicastIPAddressInformationCollection();
			NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			for (int i = 0; i < allNetworkInterfaces.Length; i++)
			{
				UnicastIPAddressInformationCollection unicastAddresses = allNetworkInterfaces[i].GetIPProperties().UnicastAddresses;
				foreach (UnicastIPAddressInformation address in unicastAddresses)
				{
					if (!unicastIPAddressInformationCollection.Contains(address))
					{
						unicastIPAddressInformationCollection.InternalAdd(address);
					}
				}
			}
			return unicastIPAddressInformationCollection;
		}

		// Token: 0x04001A93 RID: 6803
		private FixedInfo fixedInfo;

		// Token: 0x04001A94 RID: 6804
		private bool fixedInfoInitialized;

		// Token: 0x04001A95 RID: 6805
		private static volatile string hostName = null;

		// Token: 0x04001A96 RID: 6806
		private static volatile string domainName = null;

		// Token: 0x04001A97 RID: 6807
		private static object syncObject = new object();
	}
}
