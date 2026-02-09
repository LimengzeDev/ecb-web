using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002B1 RID: 689
	[__DynamicallyInvokable]
	public class GatewayIPAddressInformationCollection : ICollection<GatewayIPAddressInformation>, IEnumerable<GatewayIPAddressInformation>, IEnumerable
	{
		// Token: 0x06001992 RID: 6546 RVA: 0x0007DC74 File Offset: 0x0007BE74
		[__DynamicallyInvokable]
		protected internal GatewayIPAddressInformationCollection()
		{
		}

		// Token: 0x06001993 RID: 6547 RVA: 0x0007DC87 File Offset: 0x0007BE87
		[__DynamicallyInvokable]
		public virtual void CopyTo(GatewayIPAddressInformation[] array, int offset)
		{
			this.addresses.CopyTo(array, offset);
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06001994 RID: 6548 RVA: 0x0007DC96 File Offset: 0x0007BE96
		[__DynamicallyInvokable]
		public virtual int Count
		{
			[__DynamicallyInvokable]
			get
			{
				return this.addresses.Count;
			}
		}

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x06001995 RID: 6549 RVA: 0x0007DCA3 File Offset: 0x0007BEA3
		[__DynamicallyInvokable]
		public virtual bool IsReadOnly
		{
			[__DynamicallyInvokable]
			get
			{
				return true;
			}
		}

		// Token: 0x170005AD RID: 1453
		[__DynamicallyInvokable]
		public virtual GatewayIPAddressInformation this[int index]
		{
			[__DynamicallyInvokable]
			get
			{
				return this.addresses[index];
			}
		}

		// Token: 0x06001997 RID: 6551 RVA: 0x0007DCB4 File Offset: 0x0007BEB4
		[__DynamicallyInvokable]
		public virtual void Add(GatewayIPAddressInformation address)
		{
			throw new NotSupportedException(SR.GetString("net_collection_readonly"));
		}

		// Token: 0x06001998 RID: 6552 RVA: 0x0007DCC5 File Offset: 0x0007BEC5
		internal void InternalAdd(GatewayIPAddressInformation address)
		{
			this.addresses.Add(address);
		}

		// Token: 0x06001999 RID: 6553 RVA: 0x0007DCD3 File Offset: 0x0007BED3
		[__DynamicallyInvokable]
		public virtual bool Contains(GatewayIPAddressInformation address)
		{
			return this.addresses.Contains(address);
		}

		// Token: 0x0600199A RID: 6554 RVA: 0x0007DCE1 File Offset: 0x0007BEE1
		[__DynamicallyInvokable]
		public virtual IEnumerator<GatewayIPAddressInformation> GetEnumerator()
		{
			return this.addresses.GetEnumerator();
		}

		// Token: 0x0600199B RID: 6555 RVA: 0x0007DCEE File Offset: 0x0007BEEE
		[__DynamicallyInvokable]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0600199C RID: 6556 RVA: 0x0007DCF6 File Offset: 0x0007BEF6
		[__DynamicallyInvokable]
		public virtual bool Remove(GatewayIPAddressInformation address)
		{
			throw new NotSupportedException(SR.GetString("net_collection_readonly"));
		}

		// Token: 0x0600199D RID: 6557 RVA: 0x0007DD07 File Offset: 0x0007BF07
		[__DynamicallyInvokable]
		public virtual void Clear()
		{
			throw new NotSupportedException(SR.GetString("net_collection_readonly"));
		}

		// Token: 0x040018F3 RID: 6387
		private Collection<GatewayIPAddressInformation> addresses = new Collection<GatewayIPAddressInformation>();
	}
}
