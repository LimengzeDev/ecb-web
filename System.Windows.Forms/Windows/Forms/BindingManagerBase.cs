using System;
using System.Collections;
using System.ComponentModel;
using System.Reflection;

namespace System.Windows.Forms
{
	// Token: 0x02000125 RID: 293
	public abstract class BindingManagerBase
	{
		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060007D4 RID: 2004 RVA: 0x00017BFC File Offset: 0x00015DFC
		public BindingsCollection Bindings
		{
			get
			{
				if (this.bindings == null)
				{
					this.bindings = new ListManagerBindingsCollection(this);
					this.bindings.CollectionChanging += this.OnBindingsCollectionChanging;
					this.bindings.CollectionChanged += this.OnBindingsCollectionChanged;
				}
				return this.bindings;
			}
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x00017C51 File Offset: 0x00015E51
		protected internal void OnBindingComplete(BindingCompleteEventArgs args)
		{
			if (this.onBindingCompleteHandler != null)
			{
				this.onBindingCompleteHandler(this, args);
			}
		}

		// Token: 0x060007D6 RID: 2006
		protected internal abstract void OnCurrentChanged(EventArgs e);

		// Token: 0x060007D7 RID: 2007
		protected internal abstract void OnCurrentItemChanged(EventArgs e);

		// Token: 0x060007D8 RID: 2008 RVA: 0x00017C68 File Offset: 0x00015E68
		protected internal void OnDataError(Exception e)
		{
			if (this.onDataErrorHandler != null)
			{
				this.onDataErrorHandler(this, new BindingManagerDataErrorEventArgs(e));
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060007D9 RID: 2009
		public abstract object Current { get; }

		// Token: 0x060007DA RID: 2010
		internal abstract void SetDataSource(object dataSource);

		// Token: 0x060007DB RID: 2011 RVA: 0x000027DB File Offset: 0x000009DB
		public BindingManagerBase()
		{
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x00017C84 File Offset: 0x00015E84
		internal BindingManagerBase(object dataSource)
		{
			this.SetDataSource(dataSource);
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060007DD RID: 2013
		internal abstract Type BindType { get; }

		// Token: 0x060007DE RID: 2014
		internal abstract PropertyDescriptorCollection GetItemProperties(PropertyDescriptor[] listAccessors);

		// Token: 0x060007DF RID: 2015 RVA: 0x00017C93 File Offset: 0x00015E93
		public virtual PropertyDescriptorCollection GetItemProperties()
		{
			return this.GetItemProperties(null);
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x00017C9C File Offset: 0x00015E9C
		protected internal virtual PropertyDescriptorCollection GetItemProperties(ArrayList dataSources, ArrayList listAccessors)
		{
			IList list = null;
			if (this is CurrencyManager)
			{
				list = ((CurrencyManager)this).List;
			}
			if (list is ITypedList)
			{
				PropertyDescriptor[] array = new PropertyDescriptor[listAccessors.Count];
				listAccessors.CopyTo(array, 0);
				return ((ITypedList)list).GetItemProperties(array);
			}
			return this.GetItemProperties(this.BindType, 0, dataSources, listAccessors);
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x00017CF8 File Offset: 0x00015EF8
		protected virtual PropertyDescriptorCollection GetItemProperties(Type listType, int offset, ArrayList dataSources, ArrayList listAccessors)
		{
			if (listAccessors.Count < offset)
			{
				return null;
			}
			if (listAccessors.Count != offset)
			{
				PropertyInfo[] properties = listType.GetProperties();
				if (typeof(IList).IsAssignableFrom(listType))
				{
					PropertyDescriptorCollection propertyDescriptorCollection = null;
					for (int i = 0; i < properties.Length; i++)
					{
						if ("Item".Equals(properties[i].Name) && properties[i].PropertyType != typeof(object))
						{
							propertyDescriptorCollection = TypeDescriptor.GetProperties(properties[i].PropertyType, new Attribute[]
							{
								new BrowsableAttribute(true)
							});
						}
					}
					if (propertyDescriptorCollection == null)
					{
						IList list;
						if (offset == 0)
						{
							list = (this.DataSource as IList);
						}
						else
						{
							list = (dataSources[offset - 1] as IList);
						}
						if (list != null && list.Count > 0)
						{
							propertyDescriptorCollection = TypeDescriptor.GetProperties(list[0]);
						}
					}
					if (propertyDescriptorCollection != null)
					{
						for (int j = 0; j < propertyDescriptorCollection.Count; j++)
						{
							if (propertyDescriptorCollection[j].Equals(listAccessors[offset]))
							{
								return this.GetItemProperties(propertyDescriptorCollection[j].PropertyType, offset + 1, dataSources, listAccessors);
							}
						}
					}
				}
				else
				{
					for (int k = 0; k < properties.Length; k++)
					{
						if (properties[k].Name.Equals(((PropertyDescriptor)listAccessors[offset]).Name))
						{
							return this.GetItemProperties(properties[k].PropertyType, offset + 1, dataSources, listAccessors);
						}
					}
				}
				return null;
			}
			if (!typeof(IList).IsAssignableFrom(listType))
			{
				return TypeDescriptor.GetProperties(listType);
			}
			PropertyInfo[] properties2 = listType.GetProperties();
			for (int l = 0; l < properties2.Length; l++)
			{
				if ("Item".Equals(properties2[l].Name) && properties2[l].PropertyType != typeof(object))
				{
					return TypeDescriptor.GetProperties(properties2[l].PropertyType, new Attribute[]
					{
						new BrowsableAttribute(true)
					});
				}
			}
			IList list2 = dataSources[offset - 1] as IList;
			if (list2 != null && list2.Count > 0)
			{
				return TypeDescriptor.GetProperties(list2[0]);
			}
			return null;
		}

		// Token: 0x14000035 RID: 53
		// (add) Token: 0x060007E2 RID: 2018 RVA: 0x00017F22 File Offset: 0x00016122
		// (remove) Token: 0x060007E3 RID: 2019 RVA: 0x00017F3B File Offset: 0x0001613B
		public event BindingCompleteEventHandler BindingComplete
		{
			add
			{
				this.onBindingCompleteHandler = (BindingCompleteEventHandler)Delegate.Combine(this.onBindingCompleteHandler, value);
			}
			remove
			{
				this.onBindingCompleteHandler = (BindingCompleteEventHandler)Delegate.Remove(this.onBindingCompleteHandler, value);
			}
		}

		// Token: 0x14000036 RID: 54
		// (add) Token: 0x060007E4 RID: 2020 RVA: 0x00017F54 File Offset: 0x00016154
		// (remove) Token: 0x060007E5 RID: 2021 RVA: 0x00017F6D File Offset: 0x0001616D
		public event EventHandler CurrentChanged
		{
			add
			{
				this.onCurrentChangedHandler = (EventHandler)Delegate.Combine(this.onCurrentChangedHandler, value);
			}
			remove
			{
				this.onCurrentChangedHandler = (EventHandler)Delegate.Remove(this.onCurrentChangedHandler, value);
			}
		}

		// Token: 0x14000037 RID: 55
		// (add) Token: 0x060007E6 RID: 2022 RVA: 0x00017F86 File Offset: 0x00016186
		// (remove) Token: 0x060007E7 RID: 2023 RVA: 0x00017F9F File Offset: 0x0001619F
		public event EventHandler CurrentItemChanged
		{
			add
			{
				this.onCurrentItemChangedHandler = (EventHandler)Delegate.Combine(this.onCurrentItemChangedHandler, value);
			}
			remove
			{
				this.onCurrentItemChangedHandler = (EventHandler)Delegate.Remove(this.onCurrentItemChangedHandler, value);
			}
		}

		// Token: 0x14000038 RID: 56
		// (add) Token: 0x060007E8 RID: 2024 RVA: 0x00017FB8 File Offset: 0x000161B8
		// (remove) Token: 0x060007E9 RID: 2025 RVA: 0x00017FD1 File Offset: 0x000161D1
		public event BindingManagerDataErrorEventHandler DataError
		{
			add
			{
				this.onDataErrorHandler = (BindingManagerDataErrorEventHandler)Delegate.Combine(this.onDataErrorHandler, value);
			}
			remove
			{
				this.onDataErrorHandler = (BindingManagerDataErrorEventHandler)Delegate.Remove(this.onDataErrorHandler, value);
			}
		}

		// Token: 0x060007EA RID: 2026
		internal abstract string GetListName();

		// Token: 0x060007EB RID: 2027
		public abstract void CancelCurrentEdit();

		// Token: 0x060007EC RID: 2028
		public abstract void EndCurrentEdit();

		// Token: 0x060007ED RID: 2029
		public abstract void AddNew();

		// Token: 0x060007EE RID: 2030
		public abstract void RemoveAt(int index);

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060007EF RID: 2031
		// (set) Token: 0x060007F0 RID: 2032
		public abstract int Position { get; set; }

		// Token: 0x14000039 RID: 57
		// (add) Token: 0x060007F1 RID: 2033 RVA: 0x00017FEA File Offset: 0x000161EA
		// (remove) Token: 0x060007F2 RID: 2034 RVA: 0x00018003 File Offset: 0x00016203
		public event EventHandler PositionChanged
		{
			add
			{
				this.onPositionChangedHandler = (EventHandler)Delegate.Combine(this.onPositionChangedHandler, value);
			}
			remove
			{
				this.onPositionChangedHandler = (EventHandler)Delegate.Remove(this.onPositionChangedHandler, value);
			}
		}

		// Token: 0x060007F3 RID: 2035
		protected abstract void UpdateIsBinding();

		// Token: 0x060007F4 RID: 2036
		protected internal abstract string GetListName(ArrayList listAccessors);

		// Token: 0x060007F5 RID: 2037
		public abstract void SuspendBinding();

		// Token: 0x060007F6 RID: 2038
		public abstract void ResumeBinding();

		// Token: 0x060007F7 RID: 2039 RVA: 0x0001801C File Offset: 0x0001621C
		protected void PullData()
		{
			bool flag;
			this.PullData(out flag);
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x00018034 File Offset: 0x00016234
		internal void PullData(out bool success)
		{
			success = true;
			this.pullingData = true;
			try
			{
				this.UpdateIsBinding();
				int count = this.Bindings.Count;
				for (int i = 0; i < count; i++)
				{
					if (this.Bindings[i].PullData())
					{
						success = false;
					}
				}
			}
			finally
			{
				this.pullingData = false;
			}
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x0001809C File Offset: 0x0001629C
		protected void PushData()
		{
			bool flag;
			this.PushData(out flag);
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x000180B4 File Offset: 0x000162B4
		internal void PushData(out bool success)
		{
			success = true;
			if (this.pullingData)
			{
				return;
			}
			this.UpdateIsBinding();
			int count = this.Bindings.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.Bindings[i].PushData())
				{
					success = false;
				}
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060007FB RID: 2043
		internal abstract object DataSource { get; }

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060007FC RID: 2044
		internal abstract bool IsBinding { get; }

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060007FD RID: 2045 RVA: 0x00018101 File Offset: 0x00016301
		public bool IsBindingSuspended
		{
			get
			{
				return !this.IsBinding;
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060007FE RID: 2046
		public abstract int Count { get; }

		// Token: 0x060007FF RID: 2047 RVA: 0x0001810C File Offset: 0x0001630C
		private void OnBindingsCollectionChanged(object sender, CollectionChangeEventArgs e)
		{
			Binding binding = e.Element as Binding;
			switch (e.Action)
			{
			case CollectionChangeAction.Add:
				binding.BindingComplete += this.Binding_BindingComplete;
				return;
			case CollectionChangeAction.Remove:
				binding.BindingComplete -= this.Binding_BindingComplete;
				return;
			case CollectionChangeAction.Refresh:
				foreach (object obj in this.bindings)
				{
					Binding binding2 = (Binding)obj;
					binding2.BindingComplete += this.Binding_BindingComplete;
				}
				return;
			default:
				return;
			}
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x000181C4 File Offset: 0x000163C4
		private void OnBindingsCollectionChanging(object sender, CollectionChangeEventArgs e)
		{
			if (e.Action == CollectionChangeAction.Refresh)
			{
				foreach (object obj in this.bindings)
				{
					Binding binding = (Binding)obj;
					binding.BindingComplete -= this.Binding_BindingComplete;
				}
			}
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x00018234 File Offset: 0x00016434
		internal void Binding_BindingComplete(object sender, BindingCompleteEventArgs args)
		{
			this.OnBindingComplete(args);
		}

		// Token: 0x04000609 RID: 1545
		private BindingsCollection bindings;

		// Token: 0x0400060A RID: 1546
		private bool pullingData;

		// Token: 0x0400060B RID: 1547
		protected EventHandler onCurrentChangedHandler;

		// Token: 0x0400060C RID: 1548
		protected EventHandler onPositionChangedHandler;

		// Token: 0x0400060D RID: 1549
		private BindingCompleteEventHandler onBindingCompleteHandler;

		// Token: 0x0400060E RID: 1550
		internal EventHandler onCurrentItemChangedHandler;

		// Token: 0x0400060F RID: 1551
		internal BindingManagerDataErrorEventHandler onDataErrorHandler;
	}
}
