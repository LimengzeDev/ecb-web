using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x02000124 RID: 292
	[DefaultEvent("CollectionChanged")]
	public class BindingContext : ICollection, IEnumerable
	{
		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060007BB RID: 1979 RVA: 0x0001773C File Offset: 0x0001593C
		int ICollection.Count
		{
			get
			{
				this.ScrubWeakRefs();
				return this.listManagers.Count;
			}
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x0001774F File Offset: 0x0001594F
		void ICollection.CopyTo(Array ar, int index)
		{
			IntSecurity.UnmanagedCode.Demand();
			this.ScrubWeakRefs();
			this.listManagers.CopyTo(ar, index);
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x0001776E File Offset: 0x0001596E
		IEnumerator IEnumerable.GetEnumerator()
		{
			IntSecurity.UnmanagedCode.Demand();
			this.ScrubWeakRefs();
			return this.listManagers.GetEnumerator();
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060007BE RID: 1982 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060007BF RID: 1983 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060007C0 RID: 1984 RVA: 0x0000DE8C File Offset: 0x0000C08C
		object ICollection.SyncRoot
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x0001778B File Offset: 0x0001598B
		public BindingContext()
		{
			this.listManagers = new Hashtable();
		}

		// Token: 0x17000252 RID: 594
		public BindingManagerBase this[object dataSource]
		{
			get
			{
				return this[dataSource, ""];
			}
		}

		// Token: 0x17000253 RID: 595
		public BindingManagerBase this[object dataSource, string dataMember]
		{
			get
			{
				return this.EnsureListManager(dataSource, dataMember);
			}
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x000177B6 File Offset: 0x000159B6
		protected internal void Add(object dataSource, BindingManagerBase listManager)
		{
			this.AddCore(dataSource, listManager);
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Add, dataSource));
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x000177CD File Offset: 0x000159CD
		protected virtual void AddCore(object dataSource, BindingManagerBase listManager)
		{
			if (dataSource == null)
			{
				throw new ArgumentNullException("dataSource");
			}
			if (listManager == null)
			{
				throw new ArgumentNullException("listManager");
			}
			this.listManagers[this.GetKey(dataSource, "")] = new WeakReference(listManager, false);
		}

		// Token: 0x14000034 RID: 52
		// (add) Token: 0x060007C6 RID: 1990 RVA: 0x00017809 File Offset: 0x00015A09
		// (remove) Token: 0x060007C7 RID: 1991 RVA: 0x0000704A File Offset: 0x0000524A
		[SRDescription("collectionChangedEventDescr")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public event CollectionChangeEventHandler CollectionChanged
		{
			add
			{
				throw new NotImplementedException();
			}
			remove
			{
			}
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x00017810 File Offset: 0x00015A10
		protected internal void Clear()
		{
			this.ClearCore();
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Refresh, null));
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x00017825 File Offset: 0x00015A25
		protected virtual void ClearCore()
		{
			this.listManagers.Clear();
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x00017832 File Offset: 0x00015A32
		public bool Contains(object dataSource)
		{
			return this.Contains(dataSource, "");
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x00017840 File Offset: 0x00015A40
		public bool Contains(object dataSource, string dataMember)
		{
			return this.listManagers.ContainsKey(this.GetKey(dataSource, dataMember));
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x00017855 File Offset: 0x00015A55
		internal BindingContext.HashKey GetKey(object dataSource, string dataMember)
		{
			return new BindingContext.HashKey(dataSource, dataMember);
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x0000704A File Offset: 0x0000524A
		protected virtual void OnCollectionChanged(CollectionChangeEventArgs ccevent)
		{
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x0001785E File Offset: 0x00015A5E
		protected internal void Remove(object dataSource)
		{
			this.RemoveCore(dataSource);
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Remove, dataSource));
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x00017874 File Offset: 0x00015A74
		protected virtual void RemoveCore(object dataSource)
		{
			this.listManagers.Remove(this.GetKey(dataSource, ""));
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x00017890 File Offset: 0x00015A90
		internal BindingManagerBase EnsureListManager(object dataSource, string dataMember)
		{
			BindingManagerBase bindingManagerBase = null;
			if (dataMember == null)
			{
				dataMember = "";
			}
			if (dataSource is ICurrencyManagerProvider)
			{
				bindingManagerBase = (dataSource as ICurrencyManagerProvider).GetRelatedCurrencyManager(dataMember);
				if (bindingManagerBase != null)
				{
					return bindingManagerBase;
				}
			}
			BindingContext.HashKey key = this.GetKey(dataSource, dataMember);
			WeakReference weakReference = this.listManagers[key] as WeakReference;
			if (weakReference != null)
			{
				bindingManagerBase = (BindingManagerBase)weakReference.Target;
			}
			if (bindingManagerBase != null)
			{
				return bindingManagerBase;
			}
			if (dataMember.Length == 0)
			{
				if (dataSource is IList || dataSource is IListSource)
				{
					bindingManagerBase = new CurrencyManager(dataSource);
				}
				else
				{
					bindingManagerBase = new PropertyManager(dataSource);
				}
			}
			else
			{
				int num = dataMember.LastIndexOf(".");
				string dataMember2 = (num == -1) ? "" : dataMember.Substring(0, num);
				string text = dataMember.Substring(num + 1);
				BindingManagerBase bindingManagerBase2 = this.EnsureListManager(dataSource, dataMember2);
				PropertyDescriptor propertyDescriptor = bindingManagerBase2.GetItemProperties().Find(text, true);
				if (propertyDescriptor == null)
				{
					throw new ArgumentException(SR.GetString("RelatedListManagerChild", new object[]
					{
						text
					}));
				}
				if (typeof(IList).IsAssignableFrom(propertyDescriptor.PropertyType))
				{
					bindingManagerBase = new RelatedCurrencyManager(bindingManagerBase2, text);
				}
				else
				{
					bindingManagerBase = new RelatedPropertyManager(bindingManagerBase2, text);
				}
			}
			if (weakReference == null)
			{
				this.listManagers.Add(key, new WeakReference(bindingManagerBase, false));
			}
			else
			{
				weakReference.Target = bindingManagerBase;
			}
			IntSecurity.UnmanagedCode.Demand();
			this.ScrubWeakRefs();
			return bindingManagerBase;
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x000179E8 File Offset: 0x00015BE8
		private static void CheckPropertyBindingCycles(BindingContext newBindingContext, Binding propBinding)
		{
			if (newBindingContext == null || propBinding == null)
			{
				return;
			}
			if (newBindingContext.Contains(propBinding.BindableComponent, ""))
			{
				BindingManagerBase bindingManagerBase = newBindingContext.EnsureListManager(propBinding.BindableComponent, "");
				for (int i = 0; i < bindingManagerBase.Bindings.Count; i++)
				{
					Binding binding = bindingManagerBase.Bindings[i];
					if (binding.DataSource == propBinding.BindableComponent)
					{
						if (propBinding.BindToObject.BindingMemberInfo.BindingMember.Equals(binding.PropertyName))
						{
							throw new ArgumentException(SR.GetString("DataBindingCycle", new object[]
							{
								binding.PropertyName
							}), "propBinding");
						}
					}
					else if (propBinding.BindToObject.BindingManagerBase is PropertyManager)
					{
						BindingContext.CheckPropertyBindingCycles(newBindingContext, binding);
					}
				}
			}
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x00017AB8 File Offset: 0x00015CB8
		private void ScrubWeakRefs()
		{
			ArrayList arrayList = null;
			foreach (object obj in this.listManagers)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				WeakReference weakReference = (WeakReference)dictionaryEntry.Value;
				if (weakReference.Target == null)
				{
					if (arrayList == null)
					{
						arrayList = new ArrayList();
					}
					arrayList.Add(dictionaryEntry.Key);
				}
			}
			if (arrayList != null)
			{
				foreach (object key in arrayList)
				{
					this.listManagers.Remove(key);
				}
			}
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x00017B8C File Offset: 0x00015D8C
		public static void UpdateBinding(BindingContext newBindingContext, Binding binding)
		{
			BindingManagerBase bindingManagerBase = binding.BindingManagerBase;
			if (bindingManagerBase != null)
			{
				bindingManagerBase.Bindings.Remove(binding);
			}
			if (newBindingContext != null)
			{
				if (binding.BindToObject.BindingManagerBase is PropertyManager)
				{
					BindingContext.CheckPropertyBindingCycles(newBindingContext, binding);
				}
				BindToObject bindToObject = binding.BindToObject;
				BindingManagerBase bindingManagerBase2 = newBindingContext.EnsureListManager(bindToObject.DataSource, bindToObject.BindingMemberInfo.BindingPath);
				bindingManagerBase2.Bindings.Add(binding);
			}
		}

		// Token: 0x04000608 RID: 1544
		private Hashtable listManagers;

		// Token: 0x0200055E RID: 1374
		internal class HashKey
		{
			// Token: 0x0600562F RID: 22063 RVA: 0x001699EC File Offset: 0x00167BEC
			internal HashKey(object dataSource, string dataMember)
			{
				if (dataSource == null)
				{
					throw new ArgumentNullException("dataSource");
				}
				if (dataMember == null)
				{
					dataMember = "";
				}
				this.wRef = new WeakReference(dataSource, false);
				this.dataSourceHashCode = dataSource.GetHashCode();
				this.dataMember = dataMember.ToLower(CultureInfo.InvariantCulture);
			}

			// Token: 0x06005630 RID: 22064 RVA: 0x00169A41 File Offset: 0x00167C41
			public override int GetHashCode()
			{
				return this.dataSourceHashCode * this.dataMember.GetHashCode();
			}

			// Token: 0x06005631 RID: 22065 RVA: 0x00169A58 File Offset: 0x00167C58
			public override bool Equals(object target)
			{
				if (target is BindingContext.HashKey)
				{
					BindingContext.HashKey hashKey = (BindingContext.HashKey)target;
					return this.wRef.Target == hashKey.wRef.Target && this.dataMember == hashKey.dataMember;
				}
				return false;
			}

			// Token: 0x040037E5 RID: 14309
			private WeakReference wRef;

			// Token: 0x040037E6 RID: 14310
			private int dataSourceHashCode;

			// Token: 0x040037E7 RID: 14311
			private string dataMember;
		}
	}
}
