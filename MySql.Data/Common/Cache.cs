using System;
using System.Collections.Generic;

namespace MySql.Data.Common
{
	// Token: 0x02000002 RID: 2
	internal class Cache<KeyType, ValueType>
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000010D0
		public Cache(int initialCapacity, int capacity)
		{
			this._capacity = capacity;
			this._contents = new Dictionary<KeyType, ValueType>(initialCapacity);
			if (capacity > 0)
			{
				this._keyQ = new Queue<KeyType>(initialCapacity);
			}
		}

		// Token: 0x17000001 RID: 1
		public ValueType this[KeyType key]
		{
			get
			{
				ValueType result;
				if (this._contents.TryGetValue(key, out result))
				{
					return result;
				}
				return default(ValueType);
			}
			set
			{
				this.InternalAdd(key, value);
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000212E File Offset: 0x0000112E
		public void Add(KeyType key, ValueType value)
		{
			this.InternalAdd(key, value);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002138 File Offset: 0x00001138
		private void InternalAdd(KeyType key, ValueType value)
		{
			if (!this._contents.ContainsKey(key) && this._capacity > 0)
			{
				this._keyQ.Enqueue(key);
				if (this._keyQ.Count > this._capacity)
				{
					this._contents.Remove(this._keyQ.Dequeue());
				}
			}
			this._contents[key] = value;
		}

		// Token: 0x04000001 RID: 1
		private int _capacity;

		// Token: 0x04000002 RID: 2
		private Queue<KeyType> _keyQ;

		// Token: 0x04000003 RID: 3
		private Dictionary<KeyType, ValueType> _contents;
	}
}
