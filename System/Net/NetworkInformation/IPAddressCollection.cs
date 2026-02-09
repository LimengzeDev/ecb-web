using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002AE RID: 686
	[__DynamicallyInvokable]
	public class IPAddressCollection : ICollection<IPAddress>, IEnumerable<IPAddress>, IEnumerable
	{
		// Token: 0x06001981 RID: 6529 RVA: 0x0007DB5D File Offset: 0x0007BD5D
		[__DynamicallyInvokable]
		protected internal IPAddressCollection()
		{
		}

		// Token: 0x06001982 RID: 6530 RVA: 0x0007DB70 File Offset: 0x0007BD70
		[__DynamicallyInvokable]
		public virtual void CopyTo(IPAddress[] array, int offset)
		{
			this.addresses.CopyTo(array, offset);
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06001983 RID: 6531 RVA: 0x0007DB7F File Offset: 0x0007BD7F
		[__DynamicallyInvokable]
		public virtual int Count
		{
			[__DynamicallyInvokable]
			get
			{
				return this.addresses.Count;
			}
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06001984 RID: 6532 RVA: 0x0007DB8C File Offset: 0x0007BD8C
		[__DynamicallyInvokable]
		public virtual bool IsReadOnly
		{
			[__DynamicallyInvokable]
			get
			{
				return true;
			}
		}

		// Token: 0x06001985 RID: 6533 RVA: 0x0007DB8F File Offset: 0x0007BD8F
		[__DynamicallyInvokable]
		public virtual void Add(IPAddress address)
		{
			throw new NotSupportedException(SR.GetString("net_collection_readonly"));
		}

		// Token: 0x06001986 RID: 6534 RVA: 0x0007DBA0 File Offset: 0x0007BDA0
		internal void InternalAdd(IPAddress address)
		{
			this.addresses.Add(address);
		}

		// Token: 0x06001987 RID: 6535 RVA: 0x0007DBAE File Offset: 0x0007BDAE
		[__DynamicallyInvokable]
		public virtual bool Contains(IPAddress address)
		{
			return this.addresses.Contains(address);
		}

		// Token: 0x06001988 RID: 6536 RVA: 0x0007DBBC File Offset: 0x0007BDBC
		[__DynamicallyInvokable]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06001989 RID: 6537 RVA: 0x0007DBC4 File Offset: 0x0007BDC4
		[__DynamicallyInvokable]
		public virtual IEnumerator<IPAddress> GetEnumerator()
		{
			return this.addresses.GetEnumerator();
		}

		// Token: 0x170005A8 RID: 1448
		[__DynamicallyInvokable]
		public virtual IPAddress this[int index]
		{
			[__DynamicallyInvokable]
			get
			{
				return this.addresses[index];
			}
		}

		// Token: 0x0600198B RID: 6539 RVA: 0x0007DBDF File Offset: 0x0007BDDF
		[__DynamicallyInvokable]
		public virtual bool Remove(IPAddress address)
		{
			throw new NotSupportedException(SR.GetString("net_collection_readonly"));
		}

		// Token: 0x0600198C RID: 6540 RVA: 0x0007DBF0 File Offset: 0x0007BDF0
		[__DynamicallyInvokable]
		public virtual void Clear()
		{
			throw new NotSupportedException(SR.GetString("net_collection_readonly"));
		}

		// Token: 0x040018F1 RID: 6385
		private Collection<IPAddress> addresses = new Collection<IPAddress>();
	}
}
