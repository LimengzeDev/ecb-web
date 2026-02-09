using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002AB RID: 683
	[__DynamicallyInvokable]
	public class UnicastIPAddressInformationCollection : ICollection<UnicastIPAddressInformation>, IEnumerable<UnicastIPAddressInformation>, IEnumerable
	{
		// Token: 0x06001962 RID: 6498 RVA: 0x0007DA0D File Offset: 0x0007BC0D
		[__DynamicallyInvokable]
		protected internal UnicastIPAddressInformationCollection()
		{
		}

		// Token: 0x06001963 RID: 6499 RVA: 0x0007DA20 File Offset: 0x0007BC20
		[__DynamicallyInvokable]
		public virtual void CopyTo(UnicastIPAddressInformation[] array, int offset)
		{
			this.addresses.CopyTo(array, offset);
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06001964 RID: 6500 RVA: 0x0007DA2F File Offset: 0x0007BC2F
		[__DynamicallyInvokable]
		public virtual int Count
		{
			[__DynamicallyInvokable]
			get
			{
				return this.addresses.Count;
			}
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06001965 RID: 6501 RVA: 0x0007DA3C File Offset: 0x0007BC3C
		[__DynamicallyInvokable]
		public virtual bool IsReadOnly
		{
			[__DynamicallyInvokable]
			get
			{
				return true;
			}
		}

		// Token: 0x06001966 RID: 6502 RVA: 0x0007DA3F File Offset: 0x0007BC3F
		[__DynamicallyInvokable]
		public virtual void Add(UnicastIPAddressInformation address)
		{
			throw new NotSupportedException(SR.GetString("net_collection_readonly"));
		}

		// Token: 0x06001967 RID: 6503 RVA: 0x0007DA50 File Offset: 0x0007BC50
		internal void InternalAdd(UnicastIPAddressInformation address)
		{
			this.addresses.Add(address);
		}

		// Token: 0x06001968 RID: 6504 RVA: 0x0007DA5E File Offset: 0x0007BC5E
		[__DynamicallyInvokable]
		public virtual bool Contains(UnicastIPAddressInformation address)
		{
			return this.addresses.Contains(address);
		}

		// Token: 0x06001969 RID: 6505 RVA: 0x0007DA6C File Offset: 0x0007BC6C
		[__DynamicallyInvokable]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0600196A RID: 6506 RVA: 0x0007DA74 File Offset: 0x0007BC74
		[__DynamicallyInvokable]
		public virtual IEnumerator<UnicastIPAddressInformation> GetEnumerator()
		{
			return this.addresses.GetEnumerator();
		}

		// Token: 0x1700059C RID: 1436
		[__DynamicallyInvokable]
		public virtual UnicastIPAddressInformation this[int index]
		{
			[__DynamicallyInvokable]
			get
			{
				return this.addresses[index];
			}
		}

		// Token: 0x0600196C RID: 6508 RVA: 0x0007DA8F File Offset: 0x0007BC8F
		[__DynamicallyInvokable]
		public virtual bool Remove(UnicastIPAddressInformation address)
		{
			throw new NotSupportedException(SR.GetString("net_collection_readonly"));
		}

		// Token: 0x0600196D RID: 6509 RVA: 0x0007DAA0 File Offset: 0x0007BCA0
		[__DynamicallyInvokable]
		public virtual void Clear()
		{
			throw new NotSupportedException(SR.GetString("net_collection_readonly"));
		}

		// Token: 0x040018EF RID: 6383
		private Collection<UnicastIPAddressInformation> addresses = new Collection<UnicastIPAddressInformation>();
	}
}
