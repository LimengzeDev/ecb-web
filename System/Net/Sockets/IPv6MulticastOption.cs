using System;

namespace System.Net.Sockets
{
	// Token: 0x0200036F RID: 879
	public class IPv6MulticastOption
	{
		// Token: 0x06001FD4 RID: 8148 RVA: 0x00094B4D File Offset: 0x00092D4D
		public IPv6MulticastOption(IPAddress group, long ifindex)
		{
			if (group == null)
			{
				throw new ArgumentNullException("group");
			}
			if (ifindex < 0L || ifindex > (long)((ulong)-1))
			{
				throw new ArgumentOutOfRangeException("ifindex");
			}
			this.Group = group;
			this.InterfaceIndex = ifindex;
		}

		// Token: 0x06001FD5 RID: 8149 RVA: 0x00094B86 File Offset: 0x00092D86
		public IPv6MulticastOption(IPAddress group)
		{
			if (group == null)
			{
				throw new ArgumentNullException("group");
			}
			this.Group = group;
			this.InterfaceIndex = 0L;
		}

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x06001FD6 RID: 8150 RVA: 0x00094BAB File Offset: 0x00092DAB
		// (set) Token: 0x06001FD7 RID: 8151 RVA: 0x00094BB3 File Offset: 0x00092DB3
		public IPAddress Group
		{
			get
			{
				return this.m_Group;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_Group = value;
			}
		}

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x06001FD8 RID: 8152 RVA: 0x00094BCA File Offset: 0x00092DCA
		// (set) Token: 0x06001FD9 RID: 8153 RVA: 0x00094BD2 File Offset: 0x00092DD2
		public long InterfaceIndex
		{
			get
			{
				return this.m_Interface;
			}
			set
			{
				if (value < 0L || value > (long)((ulong)-1))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_Interface = value;
			}
		}

		// Token: 0x04001DC9 RID: 7625
		private IPAddress m_Group;

		// Token: 0x04001DCA RID: 7626
		private long m_Interface;
	}
}
