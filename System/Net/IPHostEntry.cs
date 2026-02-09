using System;

namespace System.Net
{
	// Token: 0x0200014D RID: 333
	public class IPHostEntry
	{
		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000B9D RID: 2973 RVA: 0x0003F4E7 File Offset: 0x0003D6E7
		// (set) Token: 0x06000B9E RID: 2974 RVA: 0x0003F4EF File Offset: 0x0003D6EF
		public string HostName
		{
			get
			{
				return this.hostName;
			}
			set
			{
				this.hostName = value;
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000B9F RID: 2975 RVA: 0x0003F4F8 File Offset: 0x0003D6F8
		// (set) Token: 0x06000BA0 RID: 2976 RVA: 0x0003F500 File Offset: 0x0003D700
		public string[] Aliases
		{
			get
			{
				return this.aliases;
			}
			set
			{
				this.aliases = value;
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000BA1 RID: 2977 RVA: 0x0003F509 File Offset: 0x0003D709
		// (set) Token: 0x06000BA2 RID: 2978 RVA: 0x0003F511 File Offset: 0x0003D711
		public IPAddress[] AddressList
		{
			get
			{
				return this.addressList;
			}
			set
			{
				this.addressList = value;
			}
		}

		// Token: 0x04001102 RID: 4354
		private string hostName;

		// Token: 0x04001103 RID: 4355
		private string[] aliases;

		// Token: 0x04001104 RID: 4356
		private IPAddress[] addressList;

		// Token: 0x04001105 RID: 4357
		internal bool isTrustedHost = true;
	}
}
