using System;

namespace System.Net.Sockets
{
	// Token: 0x0200036E RID: 878
	public class MulticastOption
	{
		// Token: 0x06001FCB RID: 8139 RVA: 0x00094A60 File Offset: 0x00092C60
		public MulticastOption(IPAddress group, IPAddress mcint)
		{
			if (group == null)
			{
				throw new ArgumentNullException("group");
			}
			if (mcint == null)
			{
				throw new ArgumentNullException("mcint");
			}
			this.Group = group;
			this.LocalAddress = mcint;
		}

		// Token: 0x06001FCC RID: 8140 RVA: 0x00094A92 File Offset: 0x00092C92
		public MulticastOption(IPAddress group, int interfaceIndex)
		{
			if (group == null)
			{
				throw new ArgumentNullException("group");
			}
			if (interfaceIndex < 0 || interfaceIndex > 16777215)
			{
				throw new ArgumentOutOfRangeException("interfaceIndex");
			}
			this.Group = group;
			this.ifIndex = interfaceIndex;
		}

		// Token: 0x06001FCD RID: 8141 RVA: 0x00094ACD File Offset: 0x00092CCD
		public MulticastOption(IPAddress group)
		{
			if (group == null)
			{
				throw new ArgumentNullException("group");
			}
			this.Group = group;
			this.LocalAddress = IPAddress.Any;
		}

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x06001FCE RID: 8142 RVA: 0x00094AF5 File Offset: 0x00092CF5
		// (set) Token: 0x06001FCF RID: 8143 RVA: 0x00094AFD File Offset: 0x00092CFD
		public IPAddress Group
		{
			get
			{
				return this.group;
			}
			set
			{
				this.group = value;
			}
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06001FD0 RID: 8144 RVA: 0x00094B06 File Offset: 0x00092D06
		// (set) Token: 0x06001FD1 RID: 8145 RVA: 0x00094B0E File Offset: 0x00092D0E
		public IPAddress LocalAddress
		{
			get
			{
				return this.localAddress;
			}
			set
			{
				this.ifIndex = 0;
				this.localAddress = value;
			}
		}

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06001FD2 RID: 8146 RVA: 0x00094B1E File Offset: 0x00092D1E
		// (set) Token: 0x06001FD3 RID: 8147 RVA: 0x00094B26 File Offset: 0x00092D26
		public int InterfaceIndex
		{
			get
			{
				return this.ifIndex;
			}
			set
			{
				if (value < 0 || value > 16777215)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.localAddress = null;
				this.ifIndex = value;
			}
		}

		// Token: 0x04001DC6 RID: 7622
		private IPAddress group;

		// Token: 0x04001DC7 RID: 7623
		private IPAddress localAddress;

		// Token: 0x04001DC8 RID: 7624
		private int ifIndex;
	}
}
