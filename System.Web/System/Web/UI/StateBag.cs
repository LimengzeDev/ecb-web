using System;
using System.Collections;
using System.Collections.Specialized;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x020002FF RID: 767
	public sealed class StateBag : IStateManager, IDictionary, ICollection, IEnumerable
	{
		// Token: 0x06002363 RID: 9059 RVA: 0x00073724 File Offset: 0x00071924
		public StateBag() : this(false)
		{
		}

		// Token: 0x06002364 RID: 9060 RVA: 0x0007372D File Offset: 0x0007192D
		public StateBag(bool ignoreCase)
		{
			this.marked = false;
			this.ignoreCase = ignoreCase;
			this.bag = this.CreateBag();
		}

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x06002365 RID: 9061 RVA: 0x0007374F File Offset: 0x0007194F
		public int Count
		{
			get
			{
				return this.bag.Count;
			}
		}

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x06002366 RID: 9062 RVA: 0x0007375C File Offset: 0x0007195C
		public ICollection Keys
		{
			get
			{
				return this.bag.Keys;
			}
		}

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x06002367 RID: 9063 RVA: 0x00073769 File Offset: 0x00071969
		public ICollection Values
		{
			get
			{
				return this.bag.Values;
			}
		}

		// Token: 0x170009E8 RID: 2536
		public object this[string key]
		{
			get
			{
				if (string.IsNullOrEmpty(key))
				{
					throw ExceptionUtil.ParameterNullOrEmpty("key");
				}
				StateItem stateItem = this.bag[key] as StateItem;
				if (stateItem != null)
				{
					return stateItem.Value;
				}
				return null;
			}
			set
			{
				this.Add(key, value);
			}
		}

		// Token: 0x170009E9 RID: 2537
		object IDictionary.this[object key]
		{
			get
			{
				return this[(string)key];
			}
			set
			{
				this[(string)key] = value;
			}
		}

		// Token: 0x0600236C RID: 9068 RVA: 0x000737DD File Offset: 0x000719DD
		private IDictionary CreateBag()
		{
			return new HybridDictionary(this.ignoreCase);
		}

		// Token: 0x0600236D RID: 9069 RVA: 0x000737EC File Offset: 0x000719EC
		public StateItem Add(string key, object value)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("key");
			}
			StateItem stateItem = this.bag[key] as StateItem;
			if (stateItem == null)
			{
				if (value != null || this.marked)
				{
					stateItem = new StateItem(value);
					this.bag.Add(key, stateItem);
				}
			}
			else if (value == null && !this.marked)
			{
				this.bag.Remove(key);
			}
			else
			{
				stateItem.Value = value;
			}
			if (stateItem != null && this.marked)
			{
				stateItem.IsDirty = true;
			}
			return stateItem;
		}

		// Token: 0x0600236E RID: 9070 RVA: 0x00073875 File Offset: 0x00071A75
		void IDictionary.Add(object key, object value)
		{
			this.Add((string)key, value);
		}

		// Token: 0x0600236F RID: 9071 RVA: 0x00073885 File Offset: 0x00071A85
		public void Clear()
		{
			this.bag.Clear();
		}

		// Token: 0x06002370 RID: 9072 RVA: 0x00073892 File Offset: 0x00071A92
		public IDictionaryEnumerator GetEnumerator()
		{
			return this.bag.GetEnumerator();
		}

		// Token: 0x06002371 RID: 9073 RVA: 0x000738A0 File Offset: 0x00071AA0
		public bool IsItemDirty(string key)
		{
			StateItem stateItem = this.bag[key] as StateItem;
			return stateItem != null && stateItem.IsDirty;
		}

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x06002372 RID: 9074 RVA: 0x000738CA File Offset: 0x00071ACA
		internal bool IsTrackingViewState
		{
			get
			{
				return this.marked;
			}
		}

		// Token: 0x06002373 RID: 9075 RVA: 0x000738D4 File Offset: 0x00071AD4
		internal void LoadViewState(object state)
		{
			if (state != null)
			{
				ArrayList arrayList = (ArrayList)state;
				for (int i = 0; i < arrayList.Count; i += 2)
				{
					string value = ((IndexedString)arrayList[i]).Value;
					object value2 = arrayList[i + 1];
					this.Add(value, value2);
				}
			}
		}

		// Token: 0x06002374 RID: 9076 RVA: 0x00073921 File Offset: 0x00071B21
		internal void TrackViewState()
		{
			this.marked = true;
		}

		// Token: 0x06002375 RID: 9077 RVA: 0x0007392A File Offset: 0x00071B2A
		public void Remove(string key)
		{
			this.bag.Remove(key);
		}

		// Token: 0x06002376 RID: 9078 RVA: 0x00073938 File Offset: 0x00071B38
		void IDictionary.Remove(object key)
		{
			this.Remove((string)key);
		}

		// Token: 0x06002377 RID: 9079 RVA: 0x00073948 File Offset: 0x00071B48
		internal object SaveViewState()
		{
			ArrayList arrayList = null;
			if (this.bag.Count != 0)
			{
				IDictionaryEnumerator enumerator = this.bag.GetEnumerator();
				while (enumerator.MoveNext())
				{
					StateItem stateItem = (StateItem)enumerator.Value;
					if (stateItem.IsDirty)
					{
						if (arrayList == null)
						{
							arrayList = new ArrayList();
						}
						arrayList.Add(new IndexedString((string)enumerator.Key));
						arrayList.Add(stateItem.Value);
					}
				}
			}
			return arrayList;
		}

		// Token: 0x06002378 RID: 9080 RVA: 0x000739BC File Offset: 0x00071BBC
		public void SetDirty(bool dirty)
		{
			if (this.bag.Count != 0)
			{
				foreach (object obj in this.bag.Values)
				{
					StateItem stateItem = (StateItem)obj;
					stateItem.IsDirty = dirty;
				}
			}
		}

		// Token: 0x06002379 RID: 9081 RVA: 0x00073A28 File Offset: 0x00071C28
		public void SetItemDirty(string key, bool dirty)
		{
			StateItem stateItem = this.bag[key] as StateItem;
			if (stateItem != null)
			{
				stateItem.IsDirty = dirty;
			}
		}

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x0600237A RID: 9082 RVA: 0x0000782E File Offset: 0x00005A2E
		bool IDictionary.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x0600237B RID: 9083 RVA: 0x0000782E File Offset: 0x00005A2E
		bool IDictionary.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x0600237C RID: 9084 RVA: 0x0000782E File Offset: 0x00005A2E
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x0600237D RID: 9085 RVA: 0x00004441 File Offset: 0x00002641
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x0600237E RID: 9086 RVA: 0x00073A51 File Offset: 0x00071C51
		bool IDictionary.Contains(object key)
		{
			return this.bag.Contains((string)key);
		}

		// Token: 0x0600237F RID: 9087 RVA: 0x00073A64 File Offset: 0x00071C64
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IDictionary)this).GetEnumerator();
		}

		// Token: 0x06002380 RID: 9088 RVA: 0x00073A6C File Offset: 0x00071C6C
		void ICollection.CopyTo(Array array, int index)
		{
			this.Values.CopyTo(array, index);
		}

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x06002381 RID: 9089 RVA: 0x00073A7B File Offset: 0x00071C7B
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.IsTrackingViewState;
			}
		}

		// Token: 0x06002382 RID: 9090 RVA: 0x00073A83 File Offset: 0x00071C83
		void IStateManager.LoadViewState(object state)
		{
			this.LoadViewState(state);
		}

		// Token: 0x06002383 RID: 9091 RVA: 0x00073A8C File Offset: 0x00071C8C
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		// Token: 0x06002384 RID: 9092 RVA: 0x00073A94 File Offset: 0x00071C94
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		// Token: 0x04001CBC RID: 7356
		private IDictionary bag;

		// Token: 0x04001CBD RID: 7357
		private bool marked;

		// Token: 0x04001CBE RID: 7358
		private bool ignoreCase;
	}
}
