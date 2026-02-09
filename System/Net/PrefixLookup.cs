using System;
using System.Collections.Generic;

namespace System.Net
{
	// Token: 0x020001DD RID: 477
	internal class PrefixLookup
	{
		// Token: 0x060012AB RID: 4779 RVA: 0x00063142 File Offset: 0x00061342
		public PrefixLookup() : this(100)
		{
		}

		// Token: 0x060012AC RID: 4780 RVA: 0x0006314C File Offset: 0x0006134C
		public PrefixLookup(int capacity)
		{
			this.capacity = capacity;
		}

		// Token: 0x060012AD RID: 4781 RVA: 0x00063168 File Offset: 0x00061368
		public void Add(string prefix, object value)
		{
			if (this.capacity == 0 || prefix == null || prefix.Length == 0 || value == null)
			{
				return;
			}
			LinkedList<PrefixLookup.PrefixValuePair> obj = this.lruList;
			lock (obj)
			{
				if (this.lruList.First != null && this.lruList.First.Value.prefix.Equals(prefix))
				{
					this.lruList.First.Value.value = value;
				}
				else
				{
					this.lruList.AddFirst(new PrefixLookup.PrefixValuePair(prefix, value));
					while (this.lruList.Count > this.capacity)
					{
						this.lruList.RemoveLast();
					}
				}
			}
		}

		// Token: 0x060012AE RID: 4782 RVA: 0x00063234 File Offset: 0x00061434
		public object Lookup(string lookupKey)
		{
			if (lookupKey == null || lookupKey.Length == 0 || this.lruList.Count == 0)
			{
				return null;
			}
			LinkedListNode<PrefixLookup.PrefixValuePair> linkedListNode = null;
			LinkedList<PrefixLookup.PrefixValuePair> obj = this.lruList;
			lock (obj)
			{
				int num = 0;
				for (LinkedListNode<PrefixLookup.PrefixValuePair> linkedListNode2 = this.lruList.First; linkedListNode2 != null; linkedListNode2 = linkedListNode2.Next)
				{
					string prefix = linkedListNode2.Value.prefix;
					if (prefix.Length > num && lookupKey.StartsWith(prefix))
					{
						num = prefix.Length;
						linkedListNode = linkedListNode2;
						if (num == lookupKey.Length)
						{
							break;
						}
					}
				}
				if (linkedListNode != null && linkedListNode != this.lruList.First)
				{
					this.lruList.Remove(linkedListNode);
					this.lruList.AddFirst(linkedListNode);
				}
			}
			if (linkedListNode == null)
			{
				return null;
			}
			return linkedListNode.Value.value;
		}

		// Token: 0x040014FA RID: 5370
		private const int defaultCapacity = 100;

		// Token: 0x040014FB RID: 5371
		private volatile int capacity;

		// Token: 0x040014FC RID: 5372
		private readonly LinkedList<PrefixLookup.PrefixValuePair> lruList = new LinkedList<PrefixLookup.PrefixValuePair>();

		// Token: 0x02000752 RID: 1874
		private class PrefixValuePair
		{
			// Token: 0x060041DE RID: 16862 RVA: 0x0011143B File Offset: 0x0010F63B
			public PrefixValuePair(string pre, object val)
			{
				this.prefix = pre;
				this.value = val;
			}

			// Token: 0x040031EA RID: 12778
			public string prefix;

			// Token: 0x040031EB RID: 12779
			public object value;
		}
	}
}
