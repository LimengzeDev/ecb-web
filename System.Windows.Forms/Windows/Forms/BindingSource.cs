using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;
using System.Reflection;
using System.Text;

namespace System.Windows.Forms
{
	// Token: 0x0200012B RID: 299
	[DefaultProperty("DataSource")]
	[DefaultEvent("CurrentChanged")]
	[ComplexBindingProperties("DataSource", "DataMember")]
	[Designer("System.Windows.Forms.Design.BindingSourceDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SRDescription("DescriptionBindingSource")]
	public class BindingSource : Component, IBindingListView, IBindingList, IList, ICollection, IEnumerable, ITypedList, ICancelAddNew, ISupportInitializeNotification, ISupportInitialize, ICurrencyManagerProvider
	{
		// Token: 0x06000858 RID: 2136 RVA: 0x000192F6 File Offset: 0x000174F6
		public BindingSource() : this(null, string.Empty)
		{
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x00019304 File Offset: 0x00017504
		public BindingSource(object dataSource, string dataMember)
		{
			this.dataSource = dataSource;
			this.dataMember = dataMember;
			this._innerList = new ArrayList();
			this.currencyManager = new CurrencyManager(this);
			this.WireCurrencyManager(this.currencyManager);
			this.listItemPropertyChangedHandler = new EventHandler(this.ListItem_PropertyChanged);
			this.ResetList();
			this.WireDataSource();
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x00019386 File Offset: 0x00017586
		public BindingSource(IContainer container) : this()
		{
			if (container == null)
			{
				throw new ArgumentNullException("container");
			}
			container.Add(this);
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x000193A4 File Offset: 0x000175A4
		private bool AllowNewInternal(bool checkconstructor)
		{
			if (this.disposedOrFinalized)
			{
				return false;
			}
			if (this.allowNewIsSet)
			{
				return this.allowNewSetValue;
			}
			if (this.listExtractedFromEnumerable)
			{
				return false;
			}
			if (this.isBindingList)
			{
				return ((IBindingList)this.List).AllowNew;
			}
			return this.IsListWriteable(checkconstructor);
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x000193F4 File Offset: 0x000175F4
		private bool IsListWriteable(bool checkconstructor)
		{
			return !this.List.IsReadOnly && !this.List.IsFixedSize && (!checkconstructor || this.itemConstructor != null);
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x0600085D RID: 2141 RVA: 0x00019423 File Offset: 0x00017623
		[Browsable(false)]
		public virtual CurrencyManager CurrencyManager
		{
			get
			{
				return ((ICurrencyManagerProvider)this).GetRelatedCurrencyManager(null);
			}
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x0001942C File Offset: 0x0001762C
		public virtual CurrencyManager GetRelatedCurrencyManager(string dataMember)
		{
			this.EnsureInnerList();
			if (string.IsNullOrEmpty(dataMember))
			{
				return this.currencyManager;
			}
			if (dataMember.IndexOf(".") != -1)
			{
				return null;
			}
			BindingSource relatedBindingSource = this.GetRelatedBindingSource(dataMember);
			return ((ICurrencyManagerProvider)relatedBindingSource).CurrencyManager;
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x0001946C File Offset: 0x0001766C
		private BindingSource GetRelatedBindingSource(string dataMember)
		{
			if (this.relatedBindingSources == null)
			{
				this.relatedBindingSources = new Dictionary<string, BindingSource>();
			}
			foreach (string text in this.relatedBindingSources.Keys)
			{
				if (string.Equals(text, dataMember, StringComparison.OrdinalIgnoreCase))
				{
					return this.relatedBindingSources[text];
				}
			}
			BindingSource bindingSource = new BindingSource(this, dataMember);
			this.relatedBindingSources[dataMember] = bindingSource;
			return bindingSource;
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000860 RID: 2144 RVA: 0x00019504 File Offset: 0x00017704
		[Browsable(false)]
		public object Current
		{
			get
			{
				if (this.currencyManager.Count <= 0)
				{
					return null;
				}
				return this.currencyManager.Current;
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000861 RID: 2145 RVA: 0x00019521 File Offset: 0x00017721
		// (set) Token: 0x06000862 RID: 2146 RVA: 0x00019529 File Offset: 0x00017729
		[SRCategory("CatData")]
		[DefaultValue("")]
		[RefreshProperties(RefreshProperties.Repaint)]
		[Editor("System.Windows.Forms.Design.DataMemberListEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[SRDescription("BindingSourceDataMemberDescr")]
		public string DataMember
		{
			get
			{
				return this.dataMember;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				if (!this.dataMember.Equals(value))
				{
					this.dataMember = value;
					this.ResetList();
					this.OnDataMemberChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000863 RID: 2147 RVA: 0x0001955B File Offset: 0x0001775B
		// (set) Token: 0x06000864 RID: 2148 RVA: 0x00019563 File Offset: 0x00017763
		[SRCategory("CatData")]
		[DefaultValue(null)]
		[RefreshProperties(RefreshProperties.Repaint)]
		[AttributeProvider(typeof(IListSource))]
		[SRDescription("BindingSourceDataSourceDescr")]
		public object DataSource
		{
			get
			{
				return this.dataSource;
			}
			set
			{
				if (this.dataSource != value)
				{
					this.ThrowIfBindingSourceRecursionDetected(value);
					this.UnwireDataSource();
					this.dataSource = value;
					this.ClearInvalidDataMember();
					this.ResetList();
					this.WireDataSource();
					this.OnDataSourceChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000865 RID: 2149 RVA: 0x000195A0 File Offset: 0x000177A0
		// (set) Token: 0x06000866 RID: 2150 RVA: 0x000195D0 File Offset: 0x000177D0
		private string InnerListFilter
		{
			get
			{
				IBindingListView bindingListView = this.List as IBindingListView;
				if (bindingListView != null && bindingListView.SupportsFiltering)
				{
					return bindingListView.Filter;
				}
				return string.Empty;
			}
			set
			{
				if (this.initializing || base.DesignMode)
				{
					return;
				}
				if (string.Equals(value, this.InnerListFilter, StringComparison.Ordinal))
				{
					return;
				}
				IBindingListView bindingListView = this.List as IBindingListView;
				if (bindingListView != null && bindingListView.SupportsFiltering)
				{
					bindingListView.Filter = value;
				}
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000867 RID: 2151 RVA: 0x0001961C File Offset: 0x0001781C
		// (set) Token: 0x06000868 RID: 2152 RVA: 0x00019694 File Offset: 0x00017894
		private string InnerListSort
		{
			get
			{
				ListSortDescriptionCollection sortsColln = null;
				IBindingListView bindingListView = this.List as IBindingListView;
				IBindingList bindingList = this.List as IBindingList;
				if (bindingListView != null && bindingListView.SupportsAdvancedSorting)
				{
					sortsColln = bindingListView.SortDescriptions;
				}
				else if (bindingList != null && bindingList.SupportsSorting && bindingList.IsSorted)
				{
					sortsColln = new ListSortDescriptionCollection(new ListSortDescription[]
					{
						new ListSortDescription(bindingList.SortProperty, bindingList.SortDirection)
					});
				}
				return BindingSource.BuildSortString(sortsColln);
			}
			set
			{
				if (this.initializing || base.DesignMode)
				{
					return;
				}
				if (string.Compare(value, this.InnerListSort, false, CultureInfo.InvariantCulture) == 0)
				{
					return;
				}
				ListSortDescriptionCollection listSortDescriptionCollection = this.ParseSortString(value);
				IBindingListView bindingListView = this.List as IBindingListView;
				IBindingList bindingList = this.List as IBindingList;
				if (bindingListView == null || !bindingListView.SupportsAdvancedSorting)
				{
					if (bindingList != null && bindingList.SupportsSorting)
					{
						if (listSortDescriptionCollection.Count == 0)
						{
							bindingList.RemoveSort();
							return;
						}
						if (listSortDescriptionCollection.Count == 1)
						{
							bindingList.ApplySort(listSortDescriptionCollection[0].PropertyDescriptor, listSortDescriptionCollection[0].SortDirection);
							return;
						}
					}
					return;
				}
				if (listSortDescriptionCollection.Count == 0)
				{
					bindingListView.RemoveSort();
					return;
				}
				bindingListView.ApplySort(listSortDescriptionCollection);
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000869 RID: 2153 RVA: 0x0001974B File Offset: 0x0001794B
		[Browsable(false)]
		public bool IsBindingSuspended
		{
			get
			{
				return this.currencyManager.IsBindingSuspended;
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x0600086A RID: 2154 RVA: 0x00019758 File Offset: 0x00017958
		[Browsable(false)]
		public IList List
		{
			get
			{
				this.EnsureInnerList();
				return this._innerList;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x0600086B RID: 2155 RVA: 0x00019766 File Offset: 0x00017966
		// (set) Token: 0x0600086C RID: 2156 RVA: 0x00019773 File Offset: 0x00017973
		[DefaultValue(-1)]
		[Browsable(false)]
		public int Position
		{
			get
			{
				return this.currencyManager.Position;
			}
			set
			{
				if (this.currencyManager.Position != value)
				{
					this.currencyManager.Position = value;
				}
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x0001978F File Offset: 0x0001798F
		// (set) Token: 0x0600086E RID: 2158 RVA: 0x00019797 File Offset: 0x00017997
		[DefaultValue(true)]
		[Browsable(false)]
		public bool RaiseListChangedEvents
		{
			get
			{
				return this.raiseListChangedEvents;
			}
			set
			{
				if (this.raiseListChangedEvents != value)
				{
					this.raiseListChangedEvents = value;
				}
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x000197A9 File Offset: 0x000179A9
		// (set) Token: 0x06000870 RID: 2160 RVA: 0x000197B1 File Offset: 0x000179B1
		[SRCategory("CatData")]
		[DefaultValue(null)]
		[SRDescription("BindingSourceSortDescr")]
		public string Sort
		{
			get
			{
				return this.sort;
			}
			set
			{
				this.sort = value;
				this.InnerListSort = value;
			}
		}

		// Token: 0x1400003D RID: 61
		// (add) Token: 0x06000871 RID: 2161 RVA: 0x000197C1 File Offset: 0x000179C1
		// (remove) Token: 0x06000872 RID: 2162 RVA: 0x000197D4 File Offset: 0x000179D4
		[SRCategory("CatData")]
		[SRDescription("BindingSourceAddingNewEventHandlerDescr")]
		public event AddingNewEventHandler AddingNew
		{
			add
			{
				base.Events.AddHandler(BindingSource.EVENT_ADDINGNEW, value);
			}
			remove
			{
				base.Events.RemoveHandler(BindingSource.EVENT_ADDINGNEW, value);
			}
		}

		// Token: 0x1400003E RID: 62
		// (add) Token: 0x06000873 RID: 2163 RVA: 0x000197E7 File Offset: 0x000179E7
		// (remove) Token: 0x06000874 RID: 2164 RVA: 0x000197FA File Offset: 0x000179FA
		[SRCategory("CatData")]
		[SRDescription("BindingSourceBindingCompleteEventHandlerDescr")]
		public event BindingCompleteEventHandler BindingComplete
		{
			add
			{
				base.Events.AddHandler(BindingSource.EVENT_BINDINGCOMPLETE, value);
			}
			remove
			{
				base.Events.RemoveHandler(BindingSource.EVENT_BINDINGCOMPLETE, value);
			}
		}

		// Token: 0x1400003F RID: 63
		// (add) Token: 0x06000875 RID: 2165 RVA: 0x0001980D File Offset: 0x00017A0D
		// (remove) Token: 0x06000876 RID: 2166 RVA: 0x00019820 File Offset: 0x00017A20
		[SRCategory("CatData")]
		[SRDescription("BindingSourceDataErrorEventHandlerDescr")]
		public event BindingManagerDataErrorEventHandler DataError
		{
			add
			{
				base.Events.AddHandler(BindingSource.EVENT_DATAERROR, value);
			}
			remove
			{
				base.Events.RemoveHandler(BindingSource.EVENT_DATAERROR, value);
			}
		}

		// Token: 0x14000040 RID: 64
		// (add) Token: 0x06000877 RID: 2167 RVA: 0x00019833 File Offset: 0x00017A33
		// (remove) Token: 0x06000878 RID: 2168 RVA: 0x00019846 File Offset: 0x00017A46
		[SRCategory("CatData")]
		[SRDescription("BindingSourceDataSourceChangedEventHandlerDescr")]
		public event EventHandler DataSourceChanged
		{
			add
			{
				base.Events.AddHandler(BindingSource.EVENT_DATASOURCECHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(BindingSource.EVENT_DATASOURCECHANGED, value);
			}
		}

		// Token: 0x14000041 RID: 65
		// (add) Token: 0x06000879 RID: 2169 RVA: 0x00019859 File Offset: 0x00017A59
		// (remove) Token: 0x0600087A RID: 2170 RVA: 0x0001986C File Offset: 0x00017A6C
		[SRCategory("CatData")]
		[SRDescription("BindingSourceDataMemberChangedEventHandlerDescr")]
		public event EventHandler DataMemberChanged
		{
			add
			{
				base.Events.AddHandler(BindingSource.EVENT_DATAMEMBERCHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(BindingSource.EVENT_DATAMEMBERCHANGED, value);
			}
		}

		// Token: 0x14000042 RID: 66
		// (add) Token: 0x0600087B RID: 2171 RVA: 0x0001987F File Offset: 0x00017A7F
		// (remove) Token: 0x0600087C RID: 2172 RVA: 0x00019892 File Offset: 0x00017A92
		[SRCategory("CatData")]
		[SRDescription("BindingSourceCurrentChangedEventHandlerDescr")]
		public event EventHandler CurrentChanged
		{
			add
			{
				base.Events.AddHandler(BindingSource.EVENT_CURRENTCHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(BindingSource.EVENT_CURRENTCHANGED, value);
			}
		}

		// Token: 0x14000043 RID: 67
		// (add) Token: 0x0600087D RID: 2173 RVA: 0x000198A5 File Offset: 0x00017AA5
		// (remove) Token: 0x0600087E RID: 2174 RVA: 0x000198B8 File Offset: 0x00017AB8
		[SRCategory("CatData")]
		[SRDescription("BindingSourceCurrentItemChangedEventHandlerDescr")]
		public event EventHandler CurrentItemChanged
		{
			add
			{
				base.Events.AddHandler(BindingSource.EVENT_CURRENTITEMCHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(BindingSource.EVENT_CURRENTITEMCHANGED, value);
			}
		}

		// Token: 0x14000044 RID: 68
		// (add) Token: 0x0600087F RID: 2175 RVA: 0x000198CB File Offset: 0x00017ACB
		// (remove) Token: 0x06000880 RID: 2176 RVA: 0x000198DE File Offset: 0x00017ADE
		[SRCategory("CatData")]
		[SRDescription("BindingSourceListChangedEventHandlerDescr")]
		public event ListChangedEventHandler ListChanged
		{
			add
			{
				base.Events.AddHandler(BindingSource.EVENT_LISTCHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(BindingSource.EVENT_LISTCHANGED, value);
			}
		}

		// Token: 0x14000045 RID: 69
		// (add) Token: 0x06000881 RID: 2177 RVA: 0x000198F1 File Offset: 0x00017AF1
		// (remove) Token: 0x06000882 RID: 2178 RVA: 0x00019904 File Offset: 0x00017B04
		[SRCategory("CatData")]
		[SRDescription("BindingSourcePositionChangedEventHandlerDescr")]
		public event EventHandler PositionChanged
		{
			add
			{
				base.Events.AddHandler(BindingSource.EVENT_POSITIONCHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(BindingSource.EVENT_POSITIONCHANGED, value);
			}
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x00019918 File Offset: 0x00017B18
		private static string BuildSortString(ListSortDescriptionCollection sortsColln)
		{
			if (sortsColln == null)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder(sortsColln.Count);
			for (int i = 0; i < sortsColln.Count; i++)
			{
				stringBuilder.Append(sortsColln[i].PropertyDescriptor.Name + ((sortsColln[i].SortDirection == ListSortDirection.Ascending) ? " ASC" : " DESC") + ((i < sortsColln.Count - 1) ? "," : string.Empty));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x0001999F File Offset: 0x00017B9F
		public void CancelEdit()
		{
			this.currencyManager.CancelCurrentEdit();
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x000199AC File Offset: 0x00017BAC
		private void ThrowIfBindingSourceRecursionDetected(object newDataSource)
		{
			for (BindingSource bindingSource = newDataSource as BindingSource; bindingSource != null; bindingSource = (bindingSource.DataSource as BindingSource))
			{
				if (bindingSource == this)
				{
					throw new InvalidOperationException(SR.GetString("BindingSourceRecursionDetected"));
				}
			}
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x000199E5 File Offset: 0x00017BE5
		private void ClearInvalidDataMember()
		{
			if (!this.IsDataMemberValid())
			{
				this.dataMember = "";
				this.OnDataMemberChanged(EventArgs.Empty);
			}
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x00019A08 File Offset: 0x00017C08
		private static IList CreateBindingList(Type type)
		{
			Type typeFromHandle = typeof(BindingList<>);
			Type type2 = typeFromHandle.MakeGenericType(new Type[]
			{
				type
			});
			return (IList)SecurityUtils.SecureCreateInstance(type2);
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x00019A3C File Offset: 0x00017C3C
		private static object CreateInstanceOfType(Type type)
		{
			object result = null;
			Exception ex = null;
			try
			{
				result = SecurityUtils.SecureCreateInstance(type);
			}
			catch (TargetInvocationException ex2)
			{
				ex = ex2;
			}
			catch (MethodAccessException ex3)
			{
				ex = ex3;
			}
			catch (MissingMethodException ex4)
			{
				ex = ex4;
			}
			if (ex != null)
			{
				throw new NotSupportedException(SR.GetString("BindingSourceInstanceError"), ex);
			}
			return result;
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x00019AA4 File Offset: 0x00017CA4
		private void CurrencyManager_PositionChanged(object sender, EventArgs e)
		{
			this.OnPositionChanged(e);
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x00019AAD File Offset: 0x00017CAD
		private void CurrencyManager_CurrentChanged(object sender, EventArgs e)
		{
			this.OnCurrentChanged(EventArgs.Empty);
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x00019ABA File Offset: 0x00017CBA
		private void CurrencyManager_CurrentItemChanged(object sender, EventArgs e)
		{
			this.OnCurrentItemChanged(EventArgs.Empty);
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x00019AC7 File Offset: 0x00017CC7
		private void CurrencyManager_BindingComplete(object sender, BindingCompleteEventArgs e)
		{
			this.OnBindingComplete(e);
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x00019AD0 File Offset: 0x00017CD0
		private void CurrencyManager_DataError(object sender, BindingManagerDataErrorEventArgs e)
		{
			this.OnDataError(e);
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x00019ADC File Offset: 0x00017CDC
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.UnwireDataSource();
				this.UnwireInnerList();
				this.UnhookItemChangedEventsForOldCurrent();
				this.UnwireCurrencyManager(this.currencyManager);
				this.dataSource = null;
				this.sort = null;
				this.dataMember = null;
				this._innerList = null;
				this.isBindingList = false;
				this.needToSetList = true;
				this.raiseListChangedEvents = false;
			}
			this.disposedOrFinalized = true;
			base.Dispose(disposing);
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x00019B4C File Offset: 0x00017D4C
		public void EndEdit()
		{
			if (this.endingEdit)
			{
				return;
			}
			try
			{
				this.endingEdit = true;
				this.currencyManager.EndCurrentEdit();
			}
			finally
			{
				this.endingEdit = false;
			}
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x00019B90 File Offset: 0x00017D90
		private void EnsureInnerList()
		{
			if (!this.initializing && this.needToSetList)
			{
				this.needToSetList = false;
				this.ResetList();
			}
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x00019BB0 File Offset: 0x00017DB0
		public int Find(string propertyName, object key)
		{
			PropertyDescriptor propertyDescriptor = (this.itemShape == null) ? null : this.itemShape.Find(propertyName, true);
			if (propertyDescriptor == null)
			{
				throw new ArgumentException(SR.GetString("DataSourceDataMemberPropNotFound", new object[]
				{
					propertyName
				}));
			}
			return ((IBindingList)this).Find(propertyDescriptor, key);
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x00019BFC File Offset: 0x00017DFC
		private static IList GetListFromType(Type type)
		{
			IList result;
			if (typeof(ITypedList).IsAssignableFrom(type) && typeof(IList).IsAssignableFrom(type))
			{
				result = (BindingSource.CreateInstanceOfType(type) as IList);
			}
			else if (typeof(IListSource).IsAssignableFrom(type))
			{
				result = (BindingSource.CreateInstanceOfType(type) as IListSource).GetList();
			}
			else
			{
				result = BindingSource.CreateBindingList(ListBindingHelper.GetListItemType(type));
			}
			return result;
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x00019C70 File Offset: 0x00017E70
		private static IList GetListFromEnumerable(IEnumerable enumerable)
		{
			IList list = null;
			foreach (object obj in enumerable)
			{
				if (list == null)
				{
					list = BindingSource.CreateBindingList(obj.GetType());
				}
				list.Add(obj);
			}
			return list;
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x00019CD4 File Offset: 0x00017ED4
		private bool IsDataMemberValid()
		{
			if (this.initializing)
			{
				return true;
			}
			if (string.IsNullOrEmpty(this.dataMember))
			{
				return true;
			}
			PropertyDescriptorCollection listItemProperties = ListBindingHelper.GetListItemProperties(this.dataSource);
			return listItemProperties[this.dataMember] != null;
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x00019D1C File Offset: 0x00017F1C
		private void InnerList_ListChanged(object sender, ListChangedEventArgs e)
		{
			if (!this.innerListChanging)
			{
				try
				{
					this.innerListChanging = true;
					this.OnListChanged(e);
				}
				finally
				{
					this.innerListChanging = false;
				}
			}
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x00019D5C File Offset: 0x00017F5C
		private void ListItem_PropertyChanged(object sender, EventArgs e)
		{
			int newIndex;
			if (sender == this.currentItemHookedForItemChange)
			{
				newIndex = this.Position;
			}
			else
			{
				newIndex = ((IList)this).IndexOf(sender);
			}
			this.OnListChanged(new ListChangedEventArgs(ListChangedType.ItemChanged, newIndex));
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x00019D90 File Offset: 0x00017F90
		public void MoveFirst()
		{
			this.Position = 0;
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x00019D99 File Offset: 0x00017F99
		public void MoveLast()
		{
			this.Position = this.Count - 1;
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x00019DAC File Offset: 0x00017FAC
		public void MoveNext()
		{
			int position = this.Position + 1;
			this.Position = position;
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x00019DCC File Offset: 0x00017FCC
		public void MovePrevious()
		{
			int position = this.Position - 1;
			this.Position = position;
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x00019DE9 File Offset: 0x00017FE9
		private void OnSimpleListChanged(ListChangedType listChangedType, int newIndex)
		{
			if (!this.isBindingList)
			{
				this.OnListChanged(new ListChangedEventArgs(listChangedType, newIndex));
			}
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x00019E00 File Offset: 0x00018000
		protected virtual void OnAddingNew(AddingNewEventArgs e)
		{
			AddingNewEventHandler addingNewEventHandler = (AddingNewEventHandler)base.Events[BindingSource.EVENT_ADDINGNEW];
			if (addingNewEventHandler != null)
			{
				addingNewEventHandler(this, e);
			}
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x00019E30 File Offset: 0x00018030
		protected virtual void OnBindingComplete(BindingCompleteEventArgs e)
		{
			BindingCompleteEventHandler bindingCompleteEventHandler = (BindingCompleteEventHandler)base.Events[BindingSource.EVENT_BINDINGCOMPLETE];
			if (bindingCompleteEventHandler != null)
			{
				bindingCompleteEventHandler(this, e);
			}
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x00019E60 File Offset: 0x00018060
		protected virtual void OnCurrentChanged(EventArgs e)
		{
			this.UnhookItemChangedEventsForOldCurrent();
			this.HookItemChangedEventsForNewCurrent();
			EventHandler eventHandler = (EventHandler)base.Events[BindingSource.EVENT_CURRENTCHANGED];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x00019E9C File Offset: 0x0001809C
		protected virtual void OnCurrentItemChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[BindingSource.EVENT_CURRENTITEMCHANGED];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x00019ECC File Offset: 0x000180CC
		protected virtual void OnDataError(BindingManagerDataErrorEventArgs e)
		{
			BindingManagerDataErrorEventHandler bindingManagerDataErrorEventHandler = base.Events[BindingSource.EVENT_DATAERROR] as BindingManagerDataErrorEventHandler;
			if (bindingManagerDataErrorEventHandler != null)
			{
				bindingManagerDataErrorEventHandler(this, e);
			}
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x00019EFC File Offset: 0x000180FC
		protected virtual void OnDataMemberChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[BindingSource.EVENT_DATAMEMBERCHANGED] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x00019F2C File Offset: 0x0001812C
		protected virtual void OnDataSourceChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[BindingSource.EVENT_DATASOURCECHANGED] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x00019F5C File Offset: 0x0001815C
		protected virtual void OnListChanged(ListChangedEventArgs e)
		{
			if (!this.raiseListChangedEvents || this.initializing)
			{
				return;
			}
			ListChangedEventHandler listChangedEventHandler = (ListChangedEventHandler)base.Events[BindingSource.EVENT_LISTCHANGED];
			if (listChangedEventHandler != null)
			{
				listChangedEventHandler(this, e);
			}
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x00019F9C File Offset: 0x0001819C
		protected virtual void OnPositionChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[BindingSource.EVENT_POSITIONCHANGED];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x00019FCC File Offset: 0x000181CC
		private void ParentCurrencyManager_CurrentItemChanged(object sender, EventArgs e)
		{
			if (this.initializing)
			{
				return;
			}
			if (this.parentsCurrentItemChanging)
			{
				return;
			}
			try
			{
				this.parentsCurrentItemChanging = true;
				bool flag;
				this.currencyManager.PullData(out flag);
			}
			finally
			{
				this.parentsCurrentItemChanging = false;
			}
			CurrencyManager currencyManager = (CurrencyManager)sender;
			if (!string.IsNullOrEmpty(this.dataMember))
			{
				object obj = null;
				IList list = null;
				if (currencyManager.Count > 0)
				{
					PropertyDescriptorCollection itemProperties = currencyManager.GetItemProperties();
					PropertyDescriptor propertyDescriptor = itemProperties[this.dataMember];
					if (propertyDescriptor != null)
					{
						obj = ListBindingHelper.GetList(propertyDescriptor.GetValue(currencyManager.Current));
						list = (obj as IList);
					}
				}
				if (list != null)
				{
					this.SetList(list, false, true);
				}
				else if (obj != null)
				{
					this.SetList(BindingSource.WrapObjectInBindingList(obj), false, false);
				}
				else
				{
					this.SetList(BindingSource.CreateBindingList(this.itemType), false, false);
				}
				bool flag2 = this.lastCurrentItem == null || currencyManager.Count == 0 || this.lastCurrentItem != currencyManager.Current || this.Position >= this.Count;
				this.lastCurrentItem = ((currencyManager.Count > 0) ? currencyManager.Current : null);
				if (flag2)
				{
					this.Position = ((this.Count > 0) ? 0 : -1);
				}
			}
			this.OnCurrentItemChanged(EventArgs.Empty);
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x0001A11C File Offset: 0x0001831C
		private void ParentCurrencyManager_MetaDataChanged(object sender, EventArgs e)
		{
			this.ClearInvalidDataMember();
			this.ResetList();
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x0001A12C File Offset: 0x0001832C
		private ListSortDescriptionCollection ParseSortString(string sortString)
		{
			if (string.IsNullOrEmpty(sortString))
			{
				return new ListSortDescriptionCollection();
			}
			ArrayList arrayList = new ArrayList();
			PropertyDescriptorCollection itemProperties = this.currencyManager.GetItemProperties();
			string[] array = sortString.Split(new char[]
			{
				','
			});
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				int length = text.Length;
				bool flag = true;
				if (length >= 5 && string.Compare(text, length - 4, " ASC", 0, 4, true, CultureInfo.InvariantCulture) == 0)
				{
					text = text.Substring(0, length - 4).Trim();
				}
				else if (length >= 6 && string.Compare(text, length - 5, " DESC", 0, 5, true, CultureInfo.InvariantCulture) == 0)
				{
					flag = false;
					text = text.Substring(0, length - 5).Trim();
				}
				if (text.StartsWith("["))
				{
					if (!text.EndsWith("]"))
					{
						throw new ArgumentException(SR.GetString("BindingSourceBadSortString"));
					}
					text = text.Substring(1, text.Length - 2);
				}
				PropertyDescriptor propertyDescriptor = itemProperties.Find(text, true);
				if (propertyDescriptor == null)
				{
					throw new ArgumentException(SR.GetString("BindingSourceSortStringPropertyNotInIBindingList"));
				}
				arrayList.Add(new ListSortDescription(propertyDescriptor, flag ? ListSortDirection.Ascending : ListSortDirection.Descending));
			}
			ListSortDescription[] array2 = new ListSortDescription[arrayList.Count];
			arrayList.CopyTo(array2);
			return new ListSortDescriptionCollection(array2);
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x0001A294 File Offset: 0x00018494
		public void RemoveCurrent()
		{
			if (!((IBindingList)this).AllowRemove)
			{
				throw new InvalidOperationException(SR.GetString("BindingSourceRemoveCurrentNotAllowed"));
			}
			if (this.Position < 0 || this.Position >= this.Count)
			{
				throw new InvalidOperationException(SR.GetString("BindingSourceRemoveCurrentNoCurrentItem"));
			}
			this.RemoveAt(this.Position);
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x0001A2EC File Offset: 0x000184EC
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public virtual void ResetAllowNew()
		{
			this.allowNewIsSet = false;
			this.allowNewSetValue = true;
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x0001A2FC File Offset: 0x000184FC
		public void ResetBindings(bool metadataChanged)
		{
			if (metadataChanged)
			{
				this.OnListChanged(new ListChangedEventArgs(ListChangedType.PropertyDescriptorChanged, null));
			}
			this.OnListChanged(new ListChangedEventArgs(ListChangedType.Reset, -1));
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x0001A31B File Offset: 0x0001851B
		public void ResetCurrentItem()
		{
			this.OnListChanged(new ListChangedEventArgs(ListChangedType.ItemChanged, this.Position));
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x0001A32F File Offset: 0x0001852F
		public void ResetItem(int itemIndex)
		{
			this.OnListChanged(new ListChangedEventArgs(ListChangedType.ItemChanged, itemIndex));
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x0001A33E File Offset: 0x0001853E
		public void ResumeBinding()
		{
			this.currencyManager.ResumeBinding();
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x0001A34B File Offset: 0x0001854B
		public void SuspendBinding()
		{
			this.currencyManager.SuspendBinding();
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x0001A358 File Offset: 0x00018558
		private void ResetList()
		{
			if (this.initializing)
			{
				this.needToSetList = true;
				return;
			}
			this.needToSetList = false;
			object obj = (this.dataSource is Type) ? BindingSource.GetListFromType(this.dataSource as Type) : this.dataSource;
			object list = ListBindingHelper.GetList(obj, this.dataMember);
			this.listExtractedFromEnumerable = false;
			IList list2 = null;
			if (list is IList)
			{
				list2 = (list as IList);
			}
			else
			{
				if (list is IListSource)
				{
					list2 = (list as IListSource).GetList();
				}
				else if (list is IEnumerable)
				{
					list2 = BindingSource.GetListFromEnumerable(list as IEnumerable);
					if (list2 != null)
					{
						this.listExtractedFromEnumerable = true;
					}
				}
				if (list2 == null)
				{
					if (list != null)
					{
						list2 = BindingSource.WrapObjectInBindingList(list);
					}
					else
					{
						Type listItemType = ListBindingHelper.GetListItemType(this.dataSource, this.dataMember);
						list2 = BindingSource.GetListFromType(listItemType);
						if (list2 == null)
						{
							list2 = BindingSource.CreateBindingList(listItemType);
						}
					}
				}
			}
			this.SetList(list2, true, true);
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x0001A438 File Offset: 0x00018638
		private void SetList(IList list, bool metaDataChanged, bool applySortAndFilter)
		{
			if (list == null)
			{
				list = BindingSource.CreateBindingList(this.itemType);
			}
			this.UnwireInnerList();
			this.UnhookItemChangedEventsForOldCurrent();
			IList list2 = ListBindingHelper.GetList(list) as IList;
			if (list2 == null)
			{
				list2 = list;
			}
			this._innerList = list2;
			this.isBindingList = (list2 is IBindingList);
			if (list2 is IRaiseItemChangedEvents)
			{
				this.listRaisesItemChangedEvents = (list2 as IRaiseItemChangedEvents).RaisesItemChangedEvents;
			}
			else
			{
				this.listRaisesItemChangedEvents = this.isBindingList;
			}
			if (metaDataChanged)
			{
				this.itemType = ListBindingHelper.GetListItemType(this.List);
				this.itemShape = ListBindingHelper.GetListItemProperties(this.List);
				this.itemConstructor = this.itemType.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.CreateInstance, null, new Type[0], null);
			}
			this.WireInnerList();
			this.HookItemChangedEventsForNewCurrent();
			this.ResetBindings(metaDataChanged);
			if (applySortAndFilter)
			{
				if (this.Sort != null)
				{
					this.InnerListSort = this.Sort;
				}
				if (this.Filter != null)
				{
					this.InnerListFilter = this.Filter;
				}
			}
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x0001A530 File Offset: 0x00018730
		private static IList WrapObjectInBindingList(object obj)
		{
			IList list = BindingSource.CreateBindingList(obj.GetType());
			list.Add(obj);
			return list;
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x0001A552 File Offset: 0x00018752
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal virtual bool ShouldSerializeAllowNew()
		{
			return this.allowNewIsSet;
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x0001A55C File Offset: 0x0001875C
		private void HookItemChangedEventsForNewCurrent()
		{
			if (!this.listRaisesItemChangedEvents)
			{
				if (this.Position >= 0 && this.Position <= this.Count - 1)
				{
					this.currentItemHookedForItemChange = this.Current;
					this.WirePropertyChangedEvents(this.currentItemHookedForItemChange);
					return;
				}
				this.currentItemHookedForItemChange = null;
			}
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x0001A5AA File Offset: 0x000187AA
		private void UnhookItemChangedEventsForOldCurrent()
		{
			if (!this.listRaisesItemChangedEvents)
			{
				this.UnwirePropertyChangedEvents(this.currentItemHookedForItemChange);
				this.currentItemHookedForItemChange = null;
			}
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x0001A5C8 File Offset: 0x000187C8
		private void WireCurrencyManager(CurrencyManager cm)
		{
			if (cm != null)
			{
				cm.PositionChanged += this.CurrencyManager_PositionChanged;
				cm.CurrentChanged += this.CurrencyManager_CurrentChanged;
				cm.CurrentItemChanged += this.CurrencyManager_CurrentItemChanged;
				cm.BindingComplete += this.CurrencyManager_BindingComplete;
				cm.DataError += this.CurrencyManager_DataError;
			}
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x0001A634 File Offset: 0x00018834
		private void UnwireCurrencyManager(CurrencyManager cm)
		{
			if (cm != null)
			{
				cm.PositionChanged -= this.CurrencyManager_PositionChanged;
				cm.CurrentChanged -= this.CurrencyManager_CurrentChanged;
				cm.CurrentItemChanged -= this.CurrencyManager_CurrentItemChanged;
				cm.BindingComplete -= this.CurrencyManager_BindingComplete;
				cm.DataError -= this.CurrencyManager_DataError;
			}
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x0001A6A0 File Offset: 0x000188A0
		private void WireDataSource()
		{
			if (this.dataSource is ICurrencyManagerProvider)
			{
				CurrencyManager currencyManager = (this.dataSource as ICurrencyManagerProvider).CurrencyManager;
				currencyManager.CurrentItemChanged += this.ParentCurrencyManager_CurrentItemChanged;
				currencyManager.MetaDataChanged += this.ParentCurrencyManager_MetaDataChanged;
			}
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x0001A6F0 File Offset: 0x000188F0
		private void UnwireDataSource()
		{
			if (this.dataSource is ICurrencyManagerProvider)
			{
				CurrencyManager currencyManager = (this.dataSource as ICurrencyManagerProvider).CurrencyManager;
				currencyManager.CurrentItemChanged -= this.ParentCurrencyManager_CurrentItemChanged;
				currencyManager.MetaDataChanged -= this.ParentCurrencyManager_MetaDataChanged;
			}
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x0001A740 File Offset: 0x00018940
		private void WireInnerList()
		{
			if (this._innerList is IBindingList)
			{
				IBindingList bindingList = this._innerList as IBindingList;
				bindingList.ListChanged += this.InnerList_ListChanged;
			}
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x0001A778 File Offset: 0x00018978
		private void UnwireInnerList()
		{
			if (this._innerList is IBindingList)
			{
				IBindingList bindingList = this._innerList as IBindingList;
				bindingList.ListChanged -= this.InnerList_ListChanged;
			}
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x0001A7B0 File Offset: 0x000189B0
		private void WirePropertyChangedEvents(object item)
		{
			if (item != null && this.itemShape != null)
			{
				for (int i = 0; i < this.itemShape.Count; i++)
				{
					this.itemShape[i].AddValueChanged(item, this.listItemPropertyChangedHandler);
				}
			}
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x0001A7F8 File Offset: 0x000189F8
		private void UnwirePropertyChangedEvents(object item)
		{
			if (item != null && this.itemShape != null)
			{
				for (int i = 0; i < this.itemShape.Count; i++)
				{
					this.itemShape[i].RemoveValueChanged(item, this.listItemPropertyChangedHandler);
				}
			}
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x0001A83E File Offset: 0x00018A3E
		void ISupportInitialize.BeginInit()
		{
			this.initializing = true;
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x0001A847 File Offset: 0x00018A47
		private void EndInitCore()
		{
			this.initializing = false;
			this.EnsureInnerList();
			this.OnInitialized();
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x0001A85C File Offset: 0x00018A5C
		void ISupportInitialize.EndInit()
		{
			ISupportInitializeNotification supportInitializeNotification = this.DataSource as ISupportInitializeNotification;
			if (supportInitializeNotification != null && !supportInitializeNotification.IsInitialized)
			{
				supportInitializeNotification.Initialized += this.DataSource_Initialized;
				return;
			}
			this.EndInitCore();
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x0001A89C File Offset: 0x00018A9C
		private void DataSource_Initialized(object sender, EventArgs e)
		{
			ISupportInitializeNotification supportInitializeNotification = this.DataSource as ISupportInitializeNotification;
			if (supportInitializeNotification != null)
			{
				supportInitializeNotification.Initialized -= this.DataSource_Initialized;
			}
			this.EndInitCore();
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x060008C1 RID: 2241 RVA: 0x0001A8D0 File Offset: 0x00018AD0
		bool ISupportInitializeNotification.IsInitialized
		{
			get
			{
				return !this.initializing;
			}
		}

		// Token: 0x14000046 RID: 70
		// (add) Token: 0x060008C2 RID: 2242 RVA: 0x0001A8DB File Offset: 0x00018ADB
		// (remove) Token: 0x060008C3 RID: 2243 RVA: 0x0001A8EE File Offset: 0x00018AEE
		event EventHandler ISupportInitializeNotification.Initialized
		{
			add
			{
				base.Events.AddHandler(BindingSource.EVENT_INITIALIZED, value);
			}
			remove
			{
				base.Events.RemoveHandler(BindingSource.EVENT_INITIALIZED, value);
			}
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x0001A904 File Offset: 0x00018B04
		private void OnInitialized()
		{
			EventHandler eventHandler = (EventHandler)base.Events[BindingSource.EVENT_INITIALIZED];
			if (eventHandler != null)
			{
				eventHandler(this, EventArgs.Empty);
			}
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x0001A936 File Offset: 0x00018B36
		public virtual IEnumerator GetEnumerator()
		{
			return this.List.GetEnumerator();
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x0001A943 File Offset: 0x00018B43
		public virtual void CopyTo(Array arr, int index)
		{
			this.List.CopyTo(arr, index);
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x060008C7 RID: 2247 RVA: 0x0001A954 File Offset: 0x00018B54
		[Browsable(false)]
		public virtual int Count
		{
			get
			{
				int result;
				try
				{
					if (this.disposedOrFinalized)
					{
						result = 0;
					}
					else
					{
						if (this.recursionDetectionFlag)
						{
							throw new InvalidOperationException(SR.GetString("BindingSourceRecursionDetected"));
						}
						this.recursionDetectionFlag = true;
						result = this.List.Count;
					}
				}
				finally
				{
					this.recursionDetectionFlag = false;
				}
				return result;
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x060008C8 RID: 2248 RVA: 0x0001A9B4 File Offset: 0x00018BB4
		[Browsable(false)]
		public virtual bool IsSynchronized
		{
			get
			{
				return this.List.IsSynchronized;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x060008C9 RID: 2249 RVA: 0x0001A9C1 File Offset: 0x00018BC1
		[Browsable(false)]
		public virtual object SyncRoot
		{
			get
			{
				return this.List.SyncRoot;
			}
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x0001A9D0 File Offset: 0x00018BD0
		public virtual int Add(object value)
		{
			if (this.dataSource == null && this.List.Count == 0)
			{
				this.SetList(BindingSource.CreateBindingList((value == null) ? typeof(object) : value.GetType()), true, true);
			}
			if (value != null && !this.itemType.IsAssignableFrom(value.GetType()))
			{
				throw new InvalidOperationException(SR.GetString("BindingSourceItemTypeMismatchOnAdd"));
			}
			if (value == null && this.itemType.IsValueType)
			{
				throw new InvalidOperationException(SR.GetString("BindingSourceItemTypeIsValueType"));
			}
			int num = this.List.Add(value);
			this.OnSimpleListChanged(ListChangedType.ItemAdded, num);
			return num;
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x0001AA72 File Offset: 0x00018C72
		public virtual void Clear()
		{
			this.UnhookItemChangedEventsForOldCurrent();
			this.List.Clear();
			this.OnSimpleListChanged(ListChangedType.Reset, -1);
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x0001AA8D File Offset: 0x00018C8D
		public virtual bool Contains(object value)
		{
			return this.List.Contains(value);
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x0001AA9B File Offset: 0x00018C9B
		public virtual int IndexOf(object value)
		{
			return this.List.IndexOf(value);
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x0001AAA9 File Offset: 0x00018CA9
		public virtual void Insert(int index, object value)
		{
			this.List.Insert(index, value);
			this.OnSimpleListChanged(ListChangedType.ItemAdded, index);
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x0001AAC0 File Offset: 0x00018CC0
		public virtual void Remove(object value)
		{
			int num = ((IList)this).IndexOf(value);
			this.List.Remove(value);
			if (num != -1)
			{
				this.OnSimpleListChanged(ListChangedType.ItemDeleted, num);
			}
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x0001AAF0 File Offset: 0x00018CF0
		public virtual void RemoveAt(int index)
		{
			object obj = ((IList)this)[index];
			this.List.RemoveAt(index);
			this.OnSimpleListChanged(ListChangedType.ItemDeleted, index);
		}

		// Token: 0x1700027C RID: 636
		[Browsable(false)]
		public virtual object this[int index]
		{
			get
			{
				return this.List[index];
			}
			set
			{
				this.List[index] = value;
				if (!this.isBindingList)
				{
					this.OnSimpleListChanged(ListChangedType.ItemChanged, index);
				}
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x060008D3 RID: 2259 RVA: 0x0001AB46 File Offset: 0x00018D46
		[Browsable(false)]
		public virtual bool IsFixedSize
		{
			get
			{
				return this.List.IsFixedSize;
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x060008D4 RID: 2260 RVA: 0x0001AB53 File Offset: 0x00018D53
		[Browsable(false)]
		public virtual bool IsReadOnly
		{
			get
			{
				return this.List.IsReadOnly;
			}
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x0001AB60 File Offset: 0x00018D60
		public virtual string GetListName(PropertyDescriptor[] listAccessors)
		{
			return ListBindingHelper.GetListName(this.List, listAccessors);
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x0001AB70 File Offset: 0x00018D70
		public virtual PropertyDescriptorCollection GetItemProperties(PropertyDescriptor[] listAccessors)
		{
			object list = ListBindingHelper.GetList(this.dataSource);
			if (list is ITypedList && !string.IsNullOrEmpty(this.dataMember))
			{
				return ListBindingHelper.GetListItemProperties(list, this.dataMember, listAccessors);
			}
			return ListBindingHelper.GetListItemProperties(this.List, listAccessors);
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x0001ABB8 File Offset: 0x00018DB8
		public virtual object AddNew()
		{
			if (!this.AllowNewInternal(false))
			{
				throw new InvalidOperationException(SR.GetString("BindingSourceBindingListWrapperAddToReadOnlyList"));
			}
			if (!this.AllowNewInternal(true))
			{
				throw new InvalidOperationException(SR.GetString("BindingSourceBindingListWrapperNeedToSetAllowNew", new object[]
				{
					(this.itemType == null) ? "(null)" : this.itemType.FullName
				}));
			}
			int num = this.addNewPos;
			this.EndEdit();
			if (num != -1)
			{
				this.OnListChanged(new ListChangedEventArgs(ListChangedType.ItemAdded, num));
			}
			AddingNewEventArgs addingNewEventArgs = new AddingNewEventArgs();
			int count = this.List.Count;
			this.OnAddingNew(addingNewEventArgs);
			object obj = addingNewEventArgs.NewObject;
			if (obj == null)
			{
				if (this.isBindingList)
				{
					obj = (this.List as IBindingList).AddNew();
					this.Position = this.Count - 1;
					return obj;
				}
				if (this.itemConstructor == null)
				{
					throw new InvalidOperationException(SR.GetString("BindingSourceBindingListWrapperNeedAParameterlessConstructor", new object[]
					{
						(this.itemType == null) ? "(null)" : this.itemType.FullName
					}));
				}
				obj = this.itemConstructor.Invoke(null);
			}
			if (this.List.Count > count)
			{
				this.addNewPos = this.Position;
			}
			else
			{
				this.addNewPos = this.Add(obj);
				this.Position = this.addNewPos;
			}
			return obj;
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x060008D8 RID: 2264 RVA: 0x0001AD14 File Offset: 0x00018F14
		[Browsable(false)]
		public virtual bool AllowEdit
		{
			get
			{
				if (this.isBindingList)
				{
					return ((IBindingList)this.List).AllowEdit;
				}
				return !this.List.IsReadOnly;
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x060008D9 RID: 2265 RVA: 0x0001AD3D File Offset: 0x00018F3D
		// (set) Token: 0x060008DA RID: 2266 RVA: 0x0001AD48 File Offset: 0x00018F48
		[SRCategory("CatBehavior")]
		[SRDescription("BindingSourceAllowNewDescr")]
		public virtual bool AllowNew
		{
			get
			{
				return this.AllowNewInternal(true);
			}
			set
			{
				if (this.allowNewIsSet && value == this.allowNewSetValue)
				{
					return;
				}
				if (value && !this.isBindingList && !this.IsListWriteable(false))
				{
					throw new InvalidOperationException(SR.GetString("NoAllowNewOnReadOnlyList"));
				}
				this.allowNewIsSet = true;
				this.allowNewSetValue = value;
				this.OnListChanged(new ListChangedEventArgs(ListChangedType.Reset, -1));
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x060008DB RID: 2267 RVA: 0x0001ADA6 File Offset: 0x00018FA6
		[Browsable(false)]
		public virtual bool AllowRemove
		{
			get
			{
				if (this.isBindingList)
				{
					return ((IBindingList)this.List).AllowRemove;
				}
				return !this.List.IsReadOnly && !this.List.IsFixedSize;
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x060008DC RID: 2268 RVA: 0x0000E244 File Offset: 0x0000C444
		[Browsable(false)]
		public virtual bool SupportsChangeNotification
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x060008DD RID: 2269 RVA: 0x0001ADDE File Offset: 0x00018FDE
		[Browsable(false)]
		public virtual bool SupportsSearching
		{
			get
			{
				return this.isBindingList && ((IBindingList)this.List).SupportsSearching;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x060008DE RID: 2270 RVA: 0x0001ADFA File Offset: 0x00018FFA
		[Browsable(false)]
		public virtual bool SupportsSorting
		{
			get
			{
				return this.isBindingList && ((IBindingList)this.List).SupportsSorting;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x060008DF RID: 2271 RVA: 0x0001AE16 File Offset: 0x00019016
		[Browsable(false)]
		public virtual bool IsSorted
		{
			get
			{
				return this.isBindingList && ((IBindingList)this.List).IsSorted;
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x060008E0 RID: 2272 RVA: 0x0001AE32 File Offset: 0x00019032
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual PropertyDescriptor SortProperty
		{
			get
			{
				if (this.isBindingList)
				{
					return ((IBindingList)this.List).SortProperty;
				}
				return null;
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x060008E1 RID: 2273 RVA: 0x0001AE4E File Offset: 0x0001904E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual ListSortDirection SortDirection
		{
			get
			{
				if (this.isBindingList)
				{
					return ((IBindingList)this.List).SortDirection;
				}
				return ListSortDirection.Ascending;
			}
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x0001AE6A File Offset: 0x0001906A
		void IBindingList.AddIndex(PropertyDescriptor property)
		{
			if (this.isBindingList)
			{
				((IBindingList)this.List).AddIndex(property);
				return;
			}
			throw new NotSupportedException(SR.GetString("OperationRequiresIBindingList"));
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x0001AE95 File Offset: 0x00019095
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual void ApplySort(PropertyDescriptor property, ListSortDirection sort)
		{
			if (this.isBindingList)
			{
				((IBindingList)this.List).ApplySort(property, sort);
				return;
			}
			throw new NotSupportedException(SR.GetString("OperationRequiresIBindingList"));
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x0001AEC1 File Offset: 0x000190C1
		public virtual int Find(PropertyDescriptor prop, object key)
		{
			if (this.isBindingList)
			{
				return ((IBindingList)this.List).Find(prop, key);
			}
			throw new NotSupportedException(SR.GetString("OperationRequiresIBindingList"));
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x0001AEED File Offset: 0x000190ED
		void IBindingList.RemoveIndex(PropertyDescriptor prop)
		{
			if (this.isBindingList)
			{
				((IBindingList)this.List).RemoveIndex(prop);
				return;
			}
			throw new NotSupportedException(SR.GetString("OperationRequiresIBindingList"));
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x0001AF18 File Offset: 0x00019118
		public virtual void RemoveSort()
		{
			this.sort = null;
			if (this.isBindingList)
			{
				((IBindingList)this.List).RemoveSort();
			}
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x0001AF3C File Offset: 0x0001913C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual void ApplySort(ListSortDescriptionCollection sorts)
		{
			IBindingListView bindingListView = this.List as IBindingListView;
			if (bindingListView != null)
			{
				bindingListView.ApplySort(sorts);
				return;
			}
			throw new NotSupportedException(SR.GetString("OperationRequiresIBindingListView"));
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x060008E8 RID: 2280 RVA: 0x0001AF70 File Offset: 0x00019170
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual ListSortDescriptionCollection SortDescriptions
		{
			get
			{
				IBindingListView bindingListView = this.List as IBindingListView;
				if (bindingListView != null)
				{
					return bindingListView.SortDescriptions;
				}
				return null;
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x060008E9 RID: 2281 RVA: 0x0001AF94 File Offset: 0x00019194
		// (set) Token: 0x060008EA RID: 2282 RVA: 0x0001AF9C File Offset: 0x0001919C
		[SRCategory("CatData")]
		[DefaultValue(null)]
		[SRDescription("BindingSourceFilterDescr")]
		public virtual string Filter
		{
			get
			{
				return this.filter;
			}
			set
			{
				this.filter = value;
				this.InnerListFilter = value;
			}
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x0001AFAC File Offset: 0x000191AC
		public virtual void RemoveFilter()
		{
			this.filter = null;
			IBindingListView bindingListView = this.List as IBindingListView;
			if (bindingListView != null)
			{
				bindingListView.RemoveFilter();
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x060008EC RID: 2284 RVA: 0x0001AFD8 File Offset: 0x000191D8
		[Browsable(false)]
		public virtual bool SupportsAdvancedSorting
		{
			get
			{
				IBindingListView bindingListView = this.List as IBindingListView;
				return bindingListView != null && bindingListView.SupportsAdvancedSorting;
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x060008ED RID: 2285 RVA: 0x0001AFFC File Offset: 0x000191FC
		[Browsable(false)]
		public virtual bool SupportsFiltering
		{
			get
			{
				IBindingListView bindingListView = this.List as IBindingListView;
				return bindingListView != null && bindingListView.SupportsFiltering;
			}
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x0001B020 File Offset: 0x00019220
		void ICancelAddNew.CancelNew(int position)
		{
			if (this.addNewPos >= 0 && this.addNewPos == position)
			{
				this.RemoveAt(this.addNewPos);
				this.addNewPos = -1;
				return;
			}
			ICancelAddNew cancelAddNew = this.List as ICancelAddNew;
			if (cancelAddNew != null)
			{
				cancelAddNew.CancelNew(position);
			}
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x0001B06C File Offset: 0x0001926C
		void ICancelAddNew.EndNew(int position)
		{
			if (this.addNewPos >= 0 && this.addNewPos == position)
			{
				this.addNewPos = -1;
				return;
			}
			ICancelAddNew cancelAddNew = this.List as ICancelAddNew;
			if (cancelAddNew != null)
			{
				cancelAddNew.EndNew(position);
			}
		}

		// Token: 0x04000624 RID: 1572
		private static readonly object EVENT_ADDINGNEW = new object();

		// Token: 0x04000625 RID: 1573
		private static readonly object EVENT_BINDINGCOMPLETE = new object();

		// Token: 0x04000626 RID: 1574
		private static readonly object EVENT_CURRENTCHANGED = new object();

		// Token: 0x04000627 RID: 1575
		private static readonly object EVENT_CURRENTITEMCHANGED = new object();

		// Token: 0x04000628 RID: 1576
		private static readonly object EVENT_DATAERROR = new object();

		// Token: 0x04000629 RID: 1577
		private static readonly object EVENT_DATAMEMBERCHANGED = new object();

		// Token: 0x0400062A RID: 1578
		private static readonly object EVENT_DATASOURCECHANGED = new object();

		// Token: 0x0400062B RID: 1579
		private static readonly object EVENT_LISTCHANGED = new object();

		// Token: 0x0400062C RID: 1580
		private static readonly object EVENT_POSITIONCHANGED = new object();

		// Token: 0x0400062D RID: 1581
		private static readonly object EVENT_INITIALIZED = new object();

		// Token: 0x0400062E RID: 1582
		private object dataSource;

		// Token: 0x0400062F RID: 1583
		private string dataMember = string.Empty;

		// Token: 0x04000630 RID: 1584
		private string sort;

		// Token: 0x04000631 RID: 1585
		private string filter;

		// Token: 0x04000632 RID: 1586
		private CurrencyManager currencyManager;

		// Token: 0x04000633 RID: 1587
		private bool raiseListChangedEvents = true;

		// Token: 0x04000634 RID: 1588
		private bool parentsCurrentItemChanging;

		// Token: 0x04000635 RID: 1589
		private bool disposedOrFinalized;

		// Token: 0x04000636 RID: 1590
		private IList _innerList;

		// Token: 0x04000637 RID: 1591
		private bool isBindingList;

		// Token: 0x04000638 RID: 1592
		private bool listRaisesItemChangedEvents;

		// Token: 0x04000639 RID: 1593
		private bool listExtractedFromEnumerable;

		// Token: 0x0400063A RID: 1594
		private Type itemType;

		// Token: 0x0400063B RID: 1595
		private ConstructorInfo itemConstructor;

		// Token: 0x0400063C RID: 1596
		private PropertyDescriptorCollection itemShape;

		// Token: 0x0400063D RID: 1597
		private Dictionary<string, BindingSource> relatedBindingSources;

		// Token: 0x0400063E RID: 1598
		private bool allowNewIsSet;

		// Token: 0x0400063F RID: 1599
		private bool allowNewSetValue = true;

		// Token: 0x04000640 RID: 1600
		private object currentItemHookedForItemChange;

		// Token: 0x04000641 RID: 1601
		private object lastCurrentItem;

		// Token: 0x04000642 RID: 1602
		private EventHandler listItemPropertyChangedHandler;

		// Token: 0x04000643 RID: 1603
		private int addNewPos = -1;

		// Token: 0x04000644 RID: 1604
		private bool initializing;

		// Token: 0x04000645 RID: 1605
		private bool needToSetList;

		// Token: 0x04000646 RID: 1606
		private bool recursionDetectionFlag;

		// Token: 0x04000647 RID: 1607
		private bool innerListChanging;

		// Token: 0x04000648 RID: 1608
		private bool endingEdit;
	}
}
