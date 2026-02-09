using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002A0 RID: 672
	[__DynamicallyInvokable]
	public class IPAddressInformationCollection : ICollection<IPAddressInformation>, IEnumerable<IPAddressInformation>, IEnumerable
	{
		// Token: 0x060018F8 RID: 6392 RVA: 0x0007D8DD File Offset: 0x0007BADD
		internal IPAddressInformationCollection()
		{
		}

		// Token: 0x060018F9 RID: 6393 RVA: 0x0007D8F0 File Offset: 0x0007BAF0
		[__DynamicallyInvokable]
		public virtual void CopyTo(IPAddressInformation[] array, int offset)
		{
			this.addresses.CopyTo(array, offset);
		}

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x060018FA RID: 6394 RVA: 0x0007D8FF File Offset: 0x0007BAFF
		[__DynamicallyInvokable]
		public virtual int Count
		{
			[__DynamicallyInvokable]
			get
			{
				return this.addresses.Count;
			}
		}

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x060018FB RID: 6395 RVA: 0x0007D90C File Offset: 0x0007BB0C
		[__DynamicallyInvokable]
		public virtual bool IsReadOnly
		{
			[__DynamicallyInvokable]
			get
			{
				return true;
			}
		}

		// Token: 0x060018FC RID: 6396 RVA: 0x0007D90F File Offset: 0x0007BB0F
		[__DynamicallyInvokable]
		public virtual void Add(IPAddressInformation address)
		{
			throw new NotSupportedException(SR.GetString("net_collection_readonly"));
		}

		// Token: 0x060018FD RID: 6397 RVA: 0x0007D920 File Offset: 0x0007BB20
		internal void InternalAdd(IPAddressInformation address)
		{
			this.addresses.Add(address);
		}

		// Token: 0x060018FE RID: 6398 RVA: 0x0007D92E File Offset: 0x0007BB2E
		[__DynamicallyInvokable]
		public virtual bool Contains(IPAddressInformation address)
		{
			return this.addresses.Contains(address);
		}

		// Token: 0x060018FF RID: 6399 RVA: 0x0007D93C File Offset: 0x0007BB3C
		[__DynamicallyInvokable]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06001900 RID: 6400 RVA: 0x0007D944 File Offset: 0x0007BB44
		[__DynamicallyInvokable]
		public virtual IEnumerator<IPAddressInformation> GetEnumerator()
		{
			return this.addresses.GetEnumerator();
		}

		// Token: 0x17000554 RID: 1364
		[__DynamicallyInvokable]
		public virtual IPAddressInformation this[int index]
		{
			[__DynamicallyInvokable]
			get
			{
				return this.addresses[index];
			}
		}

		// Token: 0x06001902 RID: 6402 RVA: 0x0007D95F File Offset: 0x0007BB5F
		[__DynamicallyInvokable]
		public virtual bool Remove(IPAddressInformation address)
		{
			throw new NotSupportedException(SR.GetString("net_collection_readonly"));
		}

		// Token: 0x06001903 RID: 6403 RVA: 0x0007D970 File Offset: 0x0007BB70
		[__DynamicallyInvokable]
		public virtual void Clear()
		{
			throw new NotSupportedException(SR.GetString("net_collection_readonly"));
		}

		// Token: 0x040018AF RID: 6319
		private Collection<IPAddressInformation> addresses = new Collection<IPAddressInformation>();
	}
}
