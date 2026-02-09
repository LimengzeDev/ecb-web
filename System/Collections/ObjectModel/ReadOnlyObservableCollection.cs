using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace System.Collections.ObjectModel
{
	// Token: 0x020003BA RID: 954
	[TypeForwardedFrom("WindowsBase, Version=3.0.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	[__DynamicallyInvokable]
	[Serializable]
	public class ReadOnlyObservableCollection<T> : ReadOnlyCollection<T>, INotifyCollectionChanged, INotifyPropertyChanged
	{
		// Token: 0x060023F8 RID: 9208 RVA: 0x000A8BC0 File Offset: 0x000A6DC0
		[__DynamicallyInvokable]
		public ReadOnlyObservableCollection(ObservableCollection<T> list) : base(list)
		{
			((INotifyCollectionChanged)base.Items).CollectionChanged += this.HandleCollectionChanged;
			((INotifyPropertyChanged)base.Items).PropertyChanged += this.HandlePropertyChanged;
		}

		// Token: 0x1400002E RID: 46
		// (add) Token: 0x060023F9 RID: 9209 RVA: 0x000A8C0C File Offset: 0x000A6E0C
		// (remove) Token: 0x060023FA RID: 9210 RVA: 0x000A8C15 File Offset: 0x000A6E15
		[__DynamicallyInvokable]
		event NotifyCollectionChangedEventHandler INotifyCollectionChanged.CollectionChanged
		{
			[__DynamicallyInvokable]
			add
			{
				this.CollectionChanged += value;
			}
			[__DynamicallyInvokable]
			remove
			{
				this.CollectionChanged -= value;
			}
		}

		// Token: 0x1400002F RID: 47
		// (add) Token: 0x060023FB RID: 9211 RVA: 0x000A8C20 File Offset: 0x000A6E20
		// (remove) Token: 0x060023FC RID: 9212 RVA: 0x000A8C58 File Offset: 0x000A6E58
		[__DynamicallyInvokable]
		[method: __DynamicallyInvokable]
		[NonSerialized]
		protected virtual event NotifyCollectionChangedEventHandler CollectionChanged;

		// Token: 0x060023FD RID: 9213 RVA: 0x000A8C8D File Offset: 0x000A6E8D
		[__DynamicallyInvokable]
		protected virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs args)
		{
			if (this.CollectionChanged != null)
			{
				this.CollectionChanged(this, args);
			}
		}

		// Token: 0x14000030 RID: 48
		// (add) Token: 0x060023FE RID: 9214 RVA: 0x000A8CA4 File Offset: 0x000A6EA4
		// (remove) Token: 0x060023FF RID: 9215 RVA: 0x000A8CAD File Offset: 0x000A6EAD
		[__DynamicallyInvokable]
		event PropertyChangedEventHandler INotifyPropertyChanged.PropertyChanged
		{
			[__DynamicallyInvokable]
			add
			{
				this.PropertyChanged += value;
			}
			[__DynamicallyInvokable]
			remove
			{
				this.PropertyChanged -= value;
			}
		}

		// Token: 0x14000031 RID: 49
		// (add) Token: 0x06002400 RID: 9216 RVA: 0x000A8CB8 File Offset: 0x000A6EB8
		// (remove) Token: 0x06002401 RID: 9217 RVA: 0x000A8CF0 File Offset: 0x000A6EF0
		[__DynamicallyInvokable]
		[method: __DynamicallyInvokable]
		[NonSerialized]
		protected virtual event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x06002402 RID: 9218 RVA: 0x000A8D25 File Offset: 0x000A6F25
		[__DynamicallyInvokable]
		protected virtual void OnPropertyChanged(PropertyChangedEventArgs args)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, args);
			}
		}

		// Token: 0x06002403 RID: 9219 RVA: 0x000A8D3C File Offset: 0x000A6F3C
		private void HandleCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			this.OnCollectionChanged(e);
		}

		// Token: 0x06002404 RID: 9220 RVA: 0x000A8D45 File Offset: 0x000A6F45
		private void HandlePropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			this.OnPropertyChanged(e);
		}
	}
}
