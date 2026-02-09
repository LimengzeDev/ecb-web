using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002AD RID: 685
	[__DynamicallyInvokable]
	public class MulticastIPAddressInformationCollection : ICollection<MulticastIPAddressInformation>, IEnumerable<MulticastIPAddressInformation>, IEnumerable
	{
		// Token: 0x06001975 RID: 6517 RVA: 0x0007DAB9 File Offset: 0x0007BCB9
		[__DynamicallyInvokable]
		protected internal MulticastIPAddressInformationCollection()
		{
		}

		// Token: 0x06001976 RID: 6518 RVA: 0x0007DACC File Offset: 0x0007BCCC
		[__DynamicallyInvokable]
		public virtual void CopyTo(MulticastIPAddressInformation[] array, int offset)
		{
			this.addresses.CopyTo(array, offset);
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06001977 RID: 6519 RVA: 0x0007DADB File Offset: 0x0007BCDB
		[__DynamicallyInvokable]
		public virtual int Count
		{
			[__DynamicallyInvokable]
			get
			{
				return this.addresses.Count;
			}
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06001978 RID: 6520 RVA: 0x0007DAE8 File Offset: 0x0007BCE8
		[__DynamicallyInvokable]
		public virtual bool IsReadOnly
		{
			[__DynamicallyInvokable]
			get
			{
				return true;
			}
		}

		// Token: 0x06001979 RID: 6521 RVA: 0x0007DAEB File Offset: 0x0007BCEB
		[__DynamicallyInvokable]
		public virtual void Add(MulticastIPAddressInformation address)
		{
			throw new NotSupportedException(SR.GetString("net_collection_readonly"));
		}

		// Token: 0x0600197A RID: 6522 RVA: 0x0007DAFC File Offset: 0x0007BCFC
		internal void InternalAdd(MulticastIPAddressInformation address)
		{
			this.addresses.Add(address);
		}

		// Token: 0x0600197B RID: 6523 RVA: 0x0007DB0A File Offset: 0x0007BD0A
		[__DynamicallyInvokable]
		public virtual bool Contains(MulticastIPAddressInformation address)
		{
			return this.addresses.Contains(address);
		}

		// Token: 0x0600197C RID: 6524 RVA: 0x0007DB18 File Offset: 0x0007BD18
		[__DynamicallyInvokable]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0600197D RID: 6525 RVA: 0x0007DB20 File Offset: 0x0007BD20
		[__DynamicallyInvokable]
		public virtual IEnumerator<MulticastIPAddressInformation> GetEnumerator()
		{
			return this.addresses.GetEnumerator();
		}

		// Token: 0x170005A5 RID: 1445
		[__DynamicallyInvokable]
		public virtual MulticastIPAddressInformation this[int index]
		{
			[__DynamicallyInvokable]
			get
			{
				return this.addresses[index];
			}
		}

		// Token: 0x0600197F RID: 6527 RVA: 0x0007DB3B File Offset: 0x0007BD3B
		[__DynamicallyInvokable]
		public virtual bool Remove(MulticastIPAddressInformation address)
		{
			throw new NotSupportedException(SR.GetString("net_collection_readonly"));
		}

		// Token: 0x06001980 RID: 6528 RVA: 0x0007DB4C File Offset: 0x0007BD4C
		[__DynamicallyInvokable]
		public virtual void Clear()
		{
			throw new NotSupportedException(SR.GetString("net_collection_readonly"));
		}

		// Token: 0x040018F0 RID: 6384
		private Collection<MulticastIPAddressInformation> addresses = new Collection<MulticastIPAddressInformation>();
	}
}
