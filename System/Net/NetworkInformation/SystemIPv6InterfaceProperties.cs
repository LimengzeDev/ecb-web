using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002FF RID: 767
	internal class SystemIPv6InterfaceProperties : IPv6InterfaceProperties
	{
		// Token: 0x06001B1E RID: 6942 RVA: 0x0008141C File Offset: 0x0007F61C
		internal SystemIPv6InterfaceProperties(uint index, uint mtu, uint[] zoneIndices)
		{
			this.index = index;
			this.mtu = mtu;
			this.zoneIndices = zoneIndices;
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x06001B1F RID: 6943 RVA: 0x00081439 File Offset: 0x0007F639
		public override int Index
		{
			get
			{
				return (int)this.index;
			}
		}

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x06001B20 RID: 6944 RVA: 0x00081441 File Offset: 0x0007F641
		public override int Mtu
		{
			get
			{
				return (int)this.mtu;
			}
		}

		// Token: 0x06001B21 RID: 6945 RVA: 0x00081449 File Offset: 0x0007F649
		public override long GetScopeId(ScopeLevel scopeLevel)
		{
			if (scopeLevel < ScopeLevel.None || scopeLevel >= (ScopeLevel)this.zoneIndices.Length)
			{
				throw new ArgumentOutOfRangeException("scopeLevel");
			}
			return (long)((ulong)this.zoneIndices[(int)scopeLevel]);
		}

		// Token: 0x04001ABA RID: 6842
		private uint index;

		// Token: 0x04001ABB RID: 6843
		private uint mtu;

		// Token: 0x04001ABC RID: 6844
		private uint[] zoneIndices;
	}
}
