using System;
using System.Threading;

namespace System.Data.ProviderBase
{
	// Token: 0x020002CC RID: 716
	internal abstract class DbReferenceCollection
	{
		// Token: 0x06002B36 RID: 11062 RVA: 0x0011CF2C File Offset: 0x0011C32C
		protected DbReferenceCollection()
		{
			this._items = new DbReferenceCollection.CollectionEntry[20];
			this._itemLock = new object();
			this._optimisticCount = 0;
			this._lastItemIndex = 0;
		}

		// Token: 0x06002B37 RID: 11063
		public abstract void Add(object value, int tag);

		// Token: 0x06002B38 RID: 11064 RVA: 0x0011CF68 File Offset: 0x0011C368
		protected void AddItem(object value, int tag)
		{
			bool flag = false;
			object itemLock = this._itemLock;
			lock (itemLock)
			{
				for (int i = 0; i <= this._lastItemIndex; i++)
				{
					if (this._items[i].Tag == 0)
					{
						this._items[i].NewTarget(tag, value);
						flag = true;
						break;
					}
				}
				if (!flag && this._lastItemIndex + 1 < this._items.Length)
				{
					this._lastItemIndex++;
					this._items[this._lastItemIndex].NewTarget(tag, value);
					flag = true;
				}
				if (!flag)
				{
					for (int j = 0; j <= this._lastItemIndex; j++)
					{
						if (!this._items[j].HasTarget)
						{
							this._items[j].NewTarget(tag, value);
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					Array.Resize<DbReferenceCollection.CollectionEntry>(ref this._items, this._items.Length * 2);
					this._lastItemIndex++;
					this._items[this._lastItemIndex].NewTarget(tag, value);
				}
				this._optimisticCount++;
			}
		}

		// Token: 0x06002B39 RID: 11065 RVA: 0x0011D0B4 File Offset: 0x0011C4B4
		internal T FindItem<T>(int tag, Func<T, bool> filterMethod) where T : class
		{
			bool flag = false;
			try
			{
				this.TryEnterItemLock(ref flag);
				if (flag && this._optimisticCount > 0)
				{
					for (int i = 0; i <= this._lastItemIndex; i++)
					{
						if (this._items[i].Tag == tag)
						{
							object target = this._items[i].Target;
							if (target != null)
							{
								T t = target as T;
								if (t != null && filterMethod(t))
								{
									return t;
								}
							}
						}
					}
				}
			}
			finally
			{
				this.ExitItemLockIfNeeded(flag);
			}
			return default(T);
		}

		// Token: 0x06002B3A RID: 11066 RVA: 0x0011D168 File Offset: 0x0011C568
		public void Notify(int message)
		{
			bool flag = false;
			try
			{
				this.TryEnterItemLock(ref flag);
				if (flag)
				{
					try
					{
						this._isNotifying = true;
						if (this._optimisticCount > 0)
						{
							for (int i = 0; i <= this._lastItemIndex; i++)
							{
								object target = this._items[i].Target;
								if (target != null)
								{
									this.NotifyItem(message, this._items[i].Tag, target);
									this._items[i].RemoveTarget();
								}
							}
							this._optimisticCount = 0;
						}
						if (this._items.Length > 100)
						{
							this._lastItemIndex = 0;
							this._items = new DbReferenceCollection.CollectionEntry[20];
						}
					}
					finally
					{
						this._isNotifying = false;
					}
				}
			}
			finally
			{
				this.ExitItemLockIfNeeded(flag);
			}
		}

		// Token: 0x06002B3B RID: 11067
		protected abstract void NotifyItem(int message, int tag, object value);

		// Token: 0x06002B3C RID: 11068
		public abstract void Remove(object value);

		// Token: 0x06002B3D RID: 11069 RVA: 0x0011D258 File Offset: 0x0011C658
		protected void RemoveItem(object value)
		{
			bool flag = false;
			try
			{
				this.TryEnterItemLock(ref flag);
				if (flag && this._optimisticCount > 0)
				{
					for (int i = 0; i <= this._lastItemIndex; i++)
					{
						if (value == this._items[i].Target)
						{
							this._items[i].RemoveTarget();
							this._optimisticCount--;
							break;
						}
					}
				}
			}
			finally
			{
				this.ExitItemLockIfNeeded(flag);
			}
		}

		// Token: 0x06002B3E RID: 11070 RVA: 0x0011D2E8 File Offset: 0x0011C6E8
		private void TryEnterItemLock(ref bool lockObtained)
		{
			lockObtained = false;
			while (!this._isNotifying && !lockObtained)
			{
				Monitor.TryEnter(this._itemLock, 100, ref lockObtained);
			}
		}

		// Token: 0x06002B3F RID: 11071 RVA: 0x0011D318 File Offset: 0x0011C718
		private void ExitItemLockIfNeeded(bool lockObtained)
		{
			if (lockObtained)
			{
				Monitor.Exit(this._itemLock);
			}
		}

		// Token: 0x04001BA1 RID: 7073
		private const int LockPollTime = 100;

		// Token: 0x04001BA2 RID: 7074
		private const int DefaultCollectionSize = 20;

		// Token: 0x04001BA3 RID: 7075
		private DbReferenceCollection.CollectionEntry[] _items;

		// Token: 0x04001BA4 RID: 7076
		private readonly object _itemLock;

		// Token: 0x04001BA5 RID: 7077
		private int _optimisticCount;

		// Token: 0x04001BA6 RID: 7078
		private int _lastItemIndex;

		// Token: 0x04001BA7 RID: 7079
		private volatile bool _isNotifying;

		// Token: 0x02000439 RID: 1081
		private struct CollectionEntry
		{
			// Token: 0x06003628 RID: 13864 RVA: 0x0014A180 File Offset: 0x00149580
			public void NewTarget(int tag, object target)
			{
				if (this._weak == null)
				{
					this._weak = new WeakReference(target, false);
				}
				else
				{
					this._weak.Target = target;
				}
				this._tag = tag;
			}

			// Token: 0x06003629 RID: 13865 RVA: 0x0014A1B8 File Offset: 0x001495B8
			public void RemoveTarget()
			{
				this._tag = 0;
			}

			// Token: 0x17000874 RID: 2164
			// (get) Token: 0x0600362A RID: 13866 RVA: 0x0014A1CC File Offset: 0x001495CC
			public bool HasTarget
			{
				get
				{
					return this._tag != 0 && this._weak.IsAlive;
				}
			}

			// Token: 0x17000875 RID: 2165
			// (get) Token: 0x0600362B RID: 13867 RVA: 0x0014A1F0 File Offset: 0x001495F0
			public int Tag
			{
				get
				{
					return this._tag;
				}
			}

			// Token: 0x17000876 RID: 2166
			// (get) Token: 0x0600362C RID: 13868 RVA: 0x0014A204 File Offset: 0x00149604
			public object Target
			{
				get
				{
					if (this._tag != 0)
					{
						return this._weak.Target;
					}
					return null;
				}
			}

			// Token: 0x04002303 RID: 8963
			private int _tag;

			// Token: 0x04002304 RID: 8964
			private WeakReference _weak;
		}
	}
}
