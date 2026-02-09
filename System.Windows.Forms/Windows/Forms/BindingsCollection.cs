using System;
using System.Collections;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x0200012A RID: 298
	[DefaultEvent("CollectionChanged")]
	public class BindingsCollection : BaseCollection
	{
		// Token: 0x06000846 RID: 2118 RVA: 0x0001914B File Offset: 0x0001734B
		internal BindingsCollection()
		{
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000847 RID: 2119 RVA: 0x00019153 File Offset: 0x00017353
		public override int Count
		{
			get
			{
				if (this.list == null)
				{
					return 0;
				}
				return base.Count;
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000848 RID: 2120 RVA: 0x00019165 File Offset: 0x00017365
		protected override ArrayList List
		{
			get
			{
				if (this.list == null)
				{
					this.list = new ArrayList();
				}
				return this.list;
			}
		}

		// Token: 0x1700026C RID: 620
		public Binding this[int index]
		{
			get
			{
				return (Binding)this.List[index];
			}
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x00019194 File Offset: 0x00017394
		protected internal void Add(Binding binding)
		{
			CollectionChangeEventArgs collectionChangeEventArgs = new CollectionChangeEventArgs(CollectionChangeAction.Add, binding);
			this.OnCollectionChanging(collectionChangeEventArgs);
			this.AddCore(binding);
			this.OnCollectionChanged(collectionChangeEventArgs);
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x000191BE File Offset: 0x000173BE
		protected virtual void AddCore(Binding dataBinding)
		{
			if (dataBinding == null)
			{
				throw new ArgumentNullException("dataBinding");
			}
			this.List.Add(dataBinding);
		}

		// Token: 0x1400003B RID: 59
		// (add) Token: 0x0600084C RID: 2124 RVA: 0x000191DB File Offset: 0x000173DB
		// (remove) Token: 0x0600084D RID: 2125 RVA: 0x000191F4 File Offset: 0x000173F4
		[SRDescription("collectionChangingEventDescr")]
		public event CollectionChangeEventHandler CollectionChanging
		{
			add
			{
				this.onCollectionChanging = (CollectionChangeEventHandler)Delegate.Combine(this.onCollectionChanging, value);
			}
			remove
			{
				this.onCollectionChanging = (CollectionChangeEventHandler)Delegate.Remove(this.onCollectionChanging, value);
			}
		}

		// Token: 0x1400003C RID: 60
		// (add) Token: 0x0600084E RID: 2126 RVA: 0x0001920D File Offset: 0x0001740D
		// (remove) Token: 0x0600084F RID: 2127 RVA: 0x00019226 File Offset: 0x00017426
		[SRDescription("collectionChangedEventDescr")]
		public event CollectionChangeEventHandler CollectionChanged
		{
			add
			{
				this.onCollectionChanged = (CollectionChangeEventHandler)Delegate.Combine(this.onCollectionChanged, value);
			}
			remove
			{
				this.onCollectionChanged = (CollectionChangeEventHandler)Delegate.Remove(this.onCollectionChanged, value);
			}
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x00019240 File Offset: 0x00017440
		protected internal void Clear()
		{
			CollectionChangeEventArgs collectionChangeEventArgs = new CollectionChangeEventArgs(CollectionChangeAction.Refresh, null);
			this.OnCollectionChanging(collectionChangeEventArgs);
			this.ClearCore();
			this.OnCollectionChanged(collectionChangeEventArgs);
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x00019269 File Offset: 0x00017469
		protected virtual void ClearCore()
		{
			this.List.Clear();
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x00019276 File Offset: 0x00017476
		protected virtual void OnCollectionChanging(CollectionChangeEventArgs e)
		{
			if (this.onCollectionChanging != null)
			{
				this.onCollectionChanging(this, e);
			}
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x0001928D File Offset: 0x0001748D
		protected virtual void OnCollectionChanged(CollectionChangeEventArgs ccevent)
		{
			if (this.onCollectionChanged != null)
			{
				this.onCollectionChanged(this, ccevent);
			}
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x000192A4 File Offset: 0x000174A4
		protected internal void Remove(Binding binding)
		{
			CollectionChangeEventArgs collectionChangeEventArgs = new CollectionChangeEventArgs(CollectionChangeAction.Remove, binding);
			this.OnCollectionChanging(collectionChangeEventArgs);
			this.RemoveCore(binding);
			this.OnCollectionChanged(collectionChangeEventArgs);
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x000192CE File Offset: 0x000174CE
		protected internal void RemoveAt(int index)
		{
			this.Remove(this[index]);
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x000192DD File Offset: 0x000174DD
		protected virtual void RemoveCore(Binding dataBinding)
		{
			this.List.Remove(dataBinding);
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x000192EB File Offset: 0x000174EB
		protected internal bool ShouldSerializeMyAll()
		{
			return this.Count > 0;
		}

		// Token: 0x04000621 RID: 1569
		private ArrayList list;

		// Token: 0x04000622 RID: 1570
		private CollectionChangeEventHandler onCollectionChanging;

		// Token: 0x04000623 RID: 1571
		private CollectionChangeEventHandler onCollectionChanged;
	}
}
