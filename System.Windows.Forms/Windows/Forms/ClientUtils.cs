using System;
using System.Collections;
using System.Security;
using System.Threading;

namespace System.Windows.Forms
{
	// Token: 0x02000100 RID: 256
	internal static class ClientUtils
	{
		// Token: 0x06000413 RID: 1043 RVA: 0x0000CDF6 File Offset: 0x0000AFF6
		public static bool IsCriticalException(Exception ex)
		{
			return ex is NullReferenceException || ex is StackOverflowException || ex is OutOfMemoryException || ex is ThreadAbortException || ex is ExecutionEngineException || ex is IndexOutOfRangeException || ex is AccessViolationException;
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0000CE33 File Offset: 0x0000B033
		public static bool IsSecurityOrCriticalException(Exception ex)
		{
			return ex is SecurityException || ClientUtils.IsCriticalException(ex);
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x0000CE48 File Offset: 0x0000B048
		public static int GetBitCount(uint x)
		{
			int num = 0;
			while (x > 0U)
			{
				x &= x - 1U;
				num++;
			}
			return num;
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0000CE6C File Offset: 0x0000B06C
		public static bool IsEnumValid(Enum enumValue, int value, int minValue, int maxValue)
		{
			return value >= minValue && value <= maxValue;
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0000CE8C File Offset: 0x0000B08C
		public static bool IsEnumValid(Enum enumValue, int value, int minValue, int maxValue, int maxNumberOfBitsOn)
		{
			bool flag = value >= minValue && value <= maxValue;
			return flag && ClientUtils.GetBitCount((uint)value) <= maxNumberOfBitsOn;
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0000CEC0 File Offset: 0x0000B0C0
		public static bool IsEnumValid_Masked(Enum enumValue, int value, uint mask)
		{
			return ((long)value & (long)((ulong)mask)) == (long)value;
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0000CED8 File Offset: 0x0000B0D8
		public static bool IsEnumValid_NotSequential(Enum enumValue, int value, params int[] enumValues)
		{
			for (int i = 0; i < enumValues.Length; i++)
			{
				if (enumValues[i] == value)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0200053F RID: 1343
		internal class WeakRefCollection : IList, ICollection, IEnumerable
		{
			// Token: 0x060054D2 RID: 21714 RVA: 0x00164488 File Offset: 0x00162688
			internal WeakRefCollection()
			{
				this._innerList = new ArrayList(4);
			}

			// Token: 0x060054D3 RID: 21715 RVA: 0x001644A7 File Offset: 0x001626A7
			internal WeakRefCollection(int size)
			{
				this._innerList = new ArrayList(size);
			}

			// Token: 0x1700145D RID: 5213
			// (get) Token: 0x060054D4 RID: 21716 RVA: 0x001644C6 File Offset: 0x001626C6
			internal ArrayList InnerList
			{
				get
				{
					return this._innerList;
				}
			}

			// Token: 0x1700145E RID: 5214
			// (get) Token: 0x060054D5 RID: 21717 RVA: 0x001644CE File Offset: 0x001626CE
			// (set) Token: 0x060054D6 RID: 21718 RVA: 0x001644D6 File Offset: 0x001626D6
			public int RefCheckThreshold
			{
				get
				{
					return this.refCheckThreshold;
				}
				set
				{
					this.refCheckThreshold = value;
				}
			}

			// Token: 0x1700145F RID: 5215
			public object this[int index]
			{
				get
				{
					ClientUtils.WeakRefCollection.WeakRefObject weakRefObject = this.InnerList[index] as ClientUtils.WeakRefCollection.WeakRefObject;
					if (weakRefObject != null && weakRefObject.IsAlive)
					{
						return weakRefObject.Target;
					}
					return null;
				}
				set
				{
					this.InnerList[index] = this.CreateWeakRefObject(value);
				}
			}

			// Token: 0x060054D9 RID: 21721 RVA: 0x00164528 File Offset: 0x00162728
			public void ScavengeReferences()
			{
				int num = 0;
				int count = this.Count;
				for (int i = 0; i < count; i++)
				{
					if (this[num] == null)
					{
						this.InnerList.RemoveAt(num);
					}
					else
					{
						num++;
					}
				}
			}

			// Token: 0x060054DA RID: 21722 RVA: 0x00164568 File Offset: 0x00162768
			public override bool Equals(object obj)
			{
				ClientUtils.WeakRefCollection weakRefCollection = obj as ClientUtils.WeakRefCollection;
				if (weakRefCollection == this)
				{
					return true;
				}
				if (weakRefCollection == null || this.Count != weakRefCollection.Count)
				{
					return false;
				}
				for (int i = 0; i < this.Count; i++)
				{
					if (this.InnerList[i] != weakRefCollection.InnerList[i] && (this.InnerList[i] == null || !this.InnerList[i].Equals(weakRefCollection.InnerList[i])))
					{
						return false;
					}
				}
				return true;
			}

			// Token: 0x060054DB RID: 21723 RVA: 0x001574D9 File Offset: 0x001556D9
			public override int GetHashCode()
			{
				return base.GetHashCode();
			}

			// Token: 0x060054DC RID: 21724 RVA: 0x001645F0 File Offset: 0x001627F0
			private ClientUtils.WeakRefCollection.WeakRefObject CreateWeakRefObject(object value)
			{
				if (value == null)
				{
					return null;
				}
				return new ClientUtils.WeakRefCollection.WeakRefObject(value);
			}

			// Token: 0x060054DD RID: 21725 RVA: 0x00164600 File Offset: 0x00162800
			private static void Copy(ClientUtils.WeakRefCollection sourceList, int sourceIndex, ClientUtils.WeakRefCollection destinationList, int destinationIndex, int length)
			{
				if (sourceIndex < destinationIndex)
				{
					sourceIndex += length;
					destinationIndex += length;
					while (length > 0)
					{
						destinationList.InnerList[--destinationIndex] = sourceList.InnerList[--sourceIndex];
						length--;
					}
					return;
				}
				while (length > 0)
				{
					destinationList.InnerList[destinationIndex++] = sourceList.InnerList[sourceIndex++];
					length--;
				}
			}

			// Token: 0x060054DE RID: 21726 RVA: 0x0016467C File Offset: 0x0016287C
			public void RemoveByHashCode(object value)
			{
				if (value == null)
				{
					return;
				}
				int hashCode = value.GetHashCode();
				for (int i = 0; i < this.InnerList.Count; i++)
				{
					if (this.InnerList[i] != null && this.InnerList[i].GetHashCode() == hashCode)
					{
						this.RemoveAt(i);
						return;
					}
				}
			}

			// Token: 0x060054DF RID: 21727 RVA: 0x001646D4 File Offset: 0x001628D4
			public void Clear()
			{
				this.InnerList.Clear();
			}

			// Token: 0x17001460 RID: 5216
			// (get) Token: 0x060054E0 RID: 21728 RVA: 0x001646E1 File Offset: 0x001628E1
			public bool IsFixedSize
			{
				get
				{
					return this.InnerList.IsFixedSize;
				}
			}

			// Token: 0x060054E1 RID: 21729 RVA: 0x001646EE File Offset: 0x001628EE
			public bool Contains(object value)
			{
				return this.InnerList.Contains(this.CreateWeakRefObject(value));
			}

			// Token: 0x060054E2 RID: 21730 RVA: 0x00164702 File Offset: 0x00162902
			public void RemoveAt(int index)
			{
				this.InnerList.RemoveAt(index);
			}

			// Token: 0x060054E3 RID: 21731 RVA: 0x00164710 File Offset: 0x00162910
			public void Remove(object value)
			{
				this.InnerList.Remove(this.CreateWeakRefObject(value));
			}

			// Token: 0x060054E4 RID: 21732 RVA: 0x00164724 File Offset: 0x00162924
			public int IndexOf(object value)
			{
				return this.InnerList.IndexOf(this.CreateWeakRefObject(value));
			}

			// Token: 0x060054E5 RID: 21733 RVA: 0x00164738 File Offset: 0x00162938
			public void Insert(int index, object value)
			{
				this.InnerList.Insert(index, this.CreateWeakRefObject(value));
			}

			// Token: 0x060054E6 RID: 21734 RVA: 0x0016474D File Offset: 0x0016294D
			public int Add(object value)
			{
				if (this.Count > this.RefCheckThreshold)
				{
					this.ScavengeReferences();
				}
				return this.InnerList.Add(this.CreateWeakRefObject(value));
			}

			// Token: 0x17001461 RID: 5217
			// (get) Token: 0x060054E7 RID: 21735 RVA: 0x00164775 File Offset: 0x00162975
			public int Count
			{
				get
				{
					return this.InnerList.Count;
				}
			}

			// Token: 0x17001462 RID: 5218
			// (get) Token: 0x060054E8 RID: 21736 RVA: 0x00164782 File Offset: 0x00162982
			object ICollection.SyncRoot
			{
				get
				{
					return this.InnerList.SyncRoot;
				}
			}

			// Token: 0x17001463 RID: 5219
			// (get) Token: 0x060054E9 RID: 21737 RVA: 0x0016478F File Offset: 0x0016298F
			public bool IsReadOnly
			{
				get
				{
					return this.InnerList.IsReadOnly;
				}
			}

			// Token: 0x060054EA RID: 21738 RVA: 0x0016479C File Offset: 0x0016299C
			public void CopyTo(Array array, int index)
			{
				this.InnerList.CopyTo(array, index);
			}

			// Token: 0x17001464 RID: 5220
			// (get) Token: 0x060054EB RID: 21739 RVA: 0x001647AB File Offset: 0x001629AB
			bool ICollection.IsSynchronized
			{
				get
				{
					return this.InnerList.IsSynchronized;
				}
			}

			// Token: 0x060054EC RID: 21740 RVA: 0x001647B8 File Offset: 0x001629B8
			public IEnumerator GetEnumerator()
			{
				return this.InnerList.GetEnumerator();
			}

			// Token: 0x04003763 RID: 14179
			private int refCheckThreshold = int.MaxValue;

			// Token: 0x04003764 RID: 14180
			private ArrayList _innerList;

			// Token: 0x02000886 RID: 2182
			internal class WeakRefObject
			{
				// Token: 0x06007078 RID: 28792 RVA: 0x0019BFFB File Offset: 0x0019A1FB
				internal WeakRefObject(object obj)
				{
					this.weakHolder = new WeakReference(obj);
					this.hash = obj.GetHashCode();
				}

				// Token: 0x1700186D RID: 6253
				// (get) Token: 0x06007079 RID: 28793 RVA: 0x0019C01B File Offset: 0x0019A21B
				internal bool IsAlive
				{
					get
					{
						return this.weakHolder.IsAlive;
					}
				}

				// Token: 0x1700186E RID: 6254
				// (get) Token: 0x0600707A RID: 28794 RVA: 0x0019C028 File Offset: 0x0019A228
				internal object Target
				{
					get
					{
						return this.weakHolder.Target;
					}
				}

				// Token: 0x0600707B RID: 28795 RVA: 0x0019C035 File Offset: 0x0019A235
				public override int GetHashCode()
				{
					return this.hash;
				}

				// Token: 0x0600707C RID: 28796 RVA: 0x0019C040 File Offset: 0x0019A240
				public override bool Equals(object obj)
				{
					ClientUtils.WeakRefCollection.WeakRefObject weakRefObject = obj as ClientUtils.WeakRefCollection.WeakRefObject;
					return weakRefObject == this || (weakRefObject != null && (weakRefObject.Target == this.Target || (this.Target != null && this.Target.Equals(weakRefObject.Target))));
				}

				// Token: 0x040043DD RID: 17373
				private int hash;

				// Token: 0x040043DE RID: 17374
				private WeakReference weakHolder;
			}
		}
	}
}
