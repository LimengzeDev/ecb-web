using System;
using System.Collections;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x020005C4 RID: 1476
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	internal sealed class WeakHashtable : Hashtable
	{
		// Token: 0x06003737 RID: 14135 RVA: 0x000EF62C File Offset: 0x000ED82C
		internal WeakHashtable() : base(WeakHashtable._comparer)
		{
		}

		// Token: 0x06003738 RID: 14136 RVA: 0x000EF639 File Offset: 0x000ED839
		public override void Clear()
		{
			base.Clear();
		}

		// Token: 0x06003739 RID: 14137 RVA: 0x000EF641 File Offset: 0x000ED841
		public override void Remove(object key)
		{
			base.Remove(key);
		}

		// Token: 0x0600373A RID: 14138 RVA: 0x000EF64A File Offset: 0x000ED84A
		public void SetWeak(object key, object value)
		{
			this.ScavengeKeys();
			this[new WeakHashtable.EqualityWeakReference(key)] = value;
		}

		// Token: 0x0600373B RID: 14139 RVA: 0x000EF660 File Offset: 0x000ED860
		private void ScavengeKeys()
		{
			int count = this.Count;
			if (count == 0)
			{
				return;
			}
			if (this._lastHashCount == 0)
			{
				this._lastHashCount = count;
				return;
			}
			long totalMemory = GC.GetTotalMemory(false);
			if (this._lastGlobalMem == 0L)
			{
				this._lastGlobalMem = totalMemory;
				return;
			}
			float num = (float)(totalMemory - this._lastGlobalMem) / (float)this._lastGlobalMem;
			float num2 = (float)(count - this._lastHashCount) / (float)this._lastHashCount;
			if (num < 0f && num2 >= 0f)
			{
				ArrayList arrayList = null;
				foreach (object obj in this.Keys)
				{
					WeakReference weakReference = obj as WeakReference;
					if (weakReference != null && !weakReference.IsAlive)
					{
						if (arrayList == null)
						{
							arrayList = new ArrayList();
						}
						arrayList.Add(weakReference);
					}
				}
				if (arrayList != null)
				{
					foreach (object key in arrayList)
					{
						this.Remove(key);
					}
				}
			}
			this._lastGlobalMem = totalMemory;
			this._lastHashCount = count;
		}

		// Token: 0x04002AC3 RID: 10947
		private static IEqualityComparer _comparer = new WeakHashtable.WeakKeyComparer();

		// Token: 0x04002AC4 RID: 10948
		private long _lastGlobalMem;

		// Token: 0x04002AC5 RID: 10949
		private int _lastHashCount;

		// Token: 0x020008A7 RID: 2215
		private class WeakKeyComparer : IEqualityComparer
		{
			// Token: 0x060045D2 RID: 17874 RVA: 0x00123510 File Offset: 0x00121710
			bool IEqualityComparer.Equals(object x, object y)
			{
				if (x == null)
				{
					return y == null;
				}
				if (y != null && x.GetHashCode() == y.GetHashCode())
				{
					WeakReference weakReference = x as WeakReference;
					WeakReference weakReference2 = y as WeakReference;
					if (weakReference != null)
					{
						if (!weakReference.IsAlive)
						{
							return false;
						}
						x = weakReference.Target;
					}
					if (weakReference2 != null)
					{
						if (!weakReference2.IsAlive)
						{
							return false;
						}
						y = weakReference2.Target;
					}
					return x == y;
				}
				return false;
			}

			// Token: 0x060045D3 RID: 17875 RVA: 0x00123574 File Offset: 0x00121774
			int IEqualityComparer.GetHashCode(object obj)
			{
				return obj.GetHashCode();
			}
		}

		// Token: 0x020008A8 RID: 2216
		private sealed class EqualityWeakReference : WeakReference
		{
			// Token: 0x060045D5 RID: 17877 RVA: 0x00123584 File Offset: 0x00121784
			internal EqualityWeakReference(object o) : base(o)
			{
				this._hashCode = o.GetHashCode();
			}

			// Token: 0x060045D6 RID: 17878 RVA: 0x00123599 File Offset: 0x00121799
			public override bool Equals(object o)
			{
				return o != null && o.GetHashCode() == this._hashCode && (o == this || (this.IsAlive && o == this.Target));
			}

			// Token: 0x060045D7 RID: 17879 RVA: 0x001235C8 File Offset: 0x001217C8
			public override int GetHashCode()
			{
				return this._hashCode;
			}

			// Token: 0x040037DF RID: 14303
			private int _hashCode;
		}
	}
}
