using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x02000165 RID: 357
	public class CurrencyManager : BindingManagerBase
	{
		// Token: 0x140000AF RID: 175
		// (add) Token: 0x06001054 RID: 4180 RVA: 0x00039635 File Offset: 0x00037835
		// (remove) Token: 0x06001055 RID: 4181 RVA: 0x0003964E File Offset: 0x0003784E
		[SRCategory("CatData")]
		public event ItemChangedEventHandler ItemChanged
		{
			add
			{
				this.onItemChanged = (ItemChangedEventHandler)Delegate.Combine(this.onItemChanged, value);
			}
			remove
			{
				this.onItemChanged = (ItemChangedEventHandler)Delegate.Remove(this.onItemChanged, value);
			}
		}

		// Token: 0x140000B0 RID: 176
		// (add) Token: 0x06001056 RID: 4182 RVA: 0x00039667 File Offset: 0x00037867
		// (remove) Token: 0x06001057 RID: 4183 RVA: 0x00039680 File Offset: 0x00037880
		public event ListChangedEventHandler ListChanged
		{
			add
			{
				this.onListChanged = (ListChangedEventHandler)Delegate.Combine(this.onListChanged, value);
			}
			remove
			{
				this.onListChanged = (ListChangedEventHandler)Delegate.Remove(this.onListChanged, value);
			}
		}

		// Token: 0x06001058 RID: 4184 RVA: 0x00039699 File Offset: 0x00037899
		internal CurrencyManager(object dataSource)
		{
			this.SetDataSource(dataSource);
		}

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06001059 RID: 4185 RVA: 0x000396CC File Offset: 0x000378CC
		internal bool AllowAdd
		{
			get
			{
				if (this.list is IBindingList)
				{
					return ((IBindingList)this.list).AllowNew;
				}
				return this.list != null && !this.list.IsReadOnly && !this.list.IsFixedSize;
			}
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x0600105A RID: 4186 RVA: 0x0003971E File Offset: 0x0003791E
		internal bool AllowEdit
		{
			get
			{
				if (this.list is IBindingList)
				{
					return ((IBindingList)this.list).AllowEdit;
				}
				return this.list != null && !this.list.IsReadOnly;
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x0600105B RID: 4187 RVA: 0x00039758 File Offset: 0x00037958
		internal bool AllowRemove
		{
			get
			{
				if (this.list is IBindingList)
				{
					return ((IBindingList)this.list).AllowRemove;
				}
				return this.list != null && !this.list.IsReadOnly && !this.list.IsFixedSize;
			}
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x0600105C RID: 4188 RVA: 0x000397AA File Offset: 0x000379AA
		public override int Count
		{
			get
			{
				if (this.list == null)
				{
					return 0;
				}
				return this.list.Count;
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x0600105D RID: 4189 RVA: 0x000397C1 File Offset: 0x000379C1
		public override object Current
		{
			get
			{
				return this[this.Position];
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x0600105E RID: 4190 RVA: 0x000397CF File Offset: 0x000379CF
		internal override Type BindType
		{
			get
			{
				return ListBindingHelper.GetListItemType(this.List);
			}
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x0600105F RID: 4191 RVA: 0x000397DC File Offset: 0x000379DC
		internal override object DataSource
		{
			get
			{
				return this.dataSource;
			}
		}

		// Token: 0x06001060 RID: 4192 RVA: 0x000397E4 File Offset: 0x000379E4
		internal override void SetDataSource(object dataSource)
		{
			if (this.dataSource == dataSource)
			{
				return;
			}
			this.Release();
			this.dataSource = dataSource;
			this.list = null;
			this.finalType = null;
			object obj = dataSource;
			if (obj is Array)
			{
				this.finalType = obj.GetType();
				obj = (Array)obj;
			}
			if (obj is IListSource)
			{
				obj = ((IListSource)obj).GetList();
			}
			if (obj is IList)
			{
				if (this.finalType == null)
				{
					this.finalType = obj.GetType();
				}
				this.list = (IList)obj;
				this.WireEvents(this.list);
				if (this.list.Count > 0)
				{
					this.listposition = 0;
				}
				else
				{
					this.listposition = -1;
				}
				this.OnItemChanged(this.resetEvent);
				this.OnListChanged(new ListChangedEventArgs(ListChangedType.Reset, -1, -1));
				this.UpdateIsBinding();
				return;
			}
			if (obj == null)
			{
				throw new ArgumentNullException("dataSource");
			}
			throw new ArgumentException(SR.GetString("ListManagerSetDataSource", new object[]
			{
				obj.GetType().FullName
			}), "dataSource");
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06001061 RID: 4193 RVA: 0x000398F9 File Offset: 0x00037AF9
		internal override bool IsBinding
		{
			get
			{
				return this.bound;
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06001062 RID: 4194 RVA: 0x00039901 File Offset: 0x00037B01
		internal bool ShouldBind
		{
			get
			{
				return this.shouldBind;
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06001063 RID: 4195 RVA: 0x00039909 File Offset: 0x00037B09
		public IList List
		{
			get
			{
				return this.list;
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06001064 RID: 4196 RVA: 0x00039911 File Offset: 0x00037B11
		// (set) Token: 0x06001065 RID: 4197 RVA: 0x0003991C File Offset: 0x00037B1C
		public override int Position
		{
			get
			{
				return this.listposition;
			}
			set
			{
				if (this.listposition == -1)
				{
					return;
				}
				if (value < 0)
				{
					value = 0;
				}
				int count = this.list.Count;
				if (value >= count)
				{
					value = count - 1;
				}
				this.ChangeRecordState(value, this.listposition != value, true, true, false);
			}
		}

		// Token: 0x17000404 RID: 1028
		internal object this[int index]
		{
			get
			{
				if (index < 0 || index >= this.list.Count)
				{
					throw new IndexOutOfRangeException(SR.GetString("ListManagerNoValue", new object[]
					{
						index.ToString(CultureInfo.CurrentCulture)
					}));
				}
				return this.list[index];
			}
			set
			{
				if (index < 0 || index >= this.list.Count)
				{
					throw new IndexOutOfRangeException(SR.GetString("ListManagerNoValue", new object[]
					{
						index.ToString(CultureInfo.CurrentCulture)
					}));
				}
				this.list[index] = value;
			}
		}

		// Token: 0x06001068 RID: 4200 RVA: 0x00039A0C File Offset: 0x00037C0C
		public override void AddNew()
		{
			IBindingList bindingList = this.list as IBindingList;
			if (bindingList != null)
			{
				bindingList.AddNew();
				this.ChangeRecordState(this.list.Count - 1, this.Position != this.list.Count - 1, this.Position != this.list.Count - 1, true, true);
				return;
			}
			throw new NotSupportedException(SR.GetString("CurrencyManagerCantAddNew"));
		}

		// Token: 0x06001069 RID: 4201 RVA: 0x00039A88 File Offset: 0x00037C88
		public override void CancelCurrentEdit()
		{
			if (this.Count > 0)
			{
				object obj = (this.Position >= 0 && this.Position < this.list.Count) ? this.list[this.Position] : null;
				IEditableObject editableObject = obj as IEditableObject;
				if (editableObject != null)
				{
					editableObject.CancelEdit();
				}
				ICancelAddNew cancelAddNew = this.list as ICancelAddNew;
				if (cancelAddNew != null)
				{
					cancelAddNew.CancelNew(this.Position);
				}
				this.OnItemChanged(new ItemChangedEventArgs(this.Position));
				if (this.Position != -1)
				{
					this.OnListChanged(new ListChangedEventArgs(ListChangedType.ItemChanged, this.Position));
				}
			}
		}

		// Token: 0x0600106A RID: 4202 RVA: 0x00039B2C File Offset: 0x00037D2C
		private void ChangeRecordState(int newPosition, bool validating, bool endCurrentEdit, bool firePositionChange, bool pullData)
		{
			if (newPosition == -1 && this.list.Count == 0)
			{
				if (this.listposition != -1)
				{
					this.listposition = -1;
					this.OnPositionChanged(EventArgs.Empty);
				}
				return;
			}
			if ((newPosition < 0 || newPosition >= this.Count) && this.IsBinding)
			{
				throw new IndexOutOfRangeException(SR.GetString("ListManagerBadPosition"));
			}
			int num = this.listposition;
			if (endCurrentEdit)
			{
				this.inChangeRecordState = true;
				try
				{
					this.EndCurrentEdit();
				}
				finally
				{
					this.inChangeRecordState = false;
				}
			}
			if (validating && pullData)
			{
				this.CurrencyManager_PullData();
			}
			this.listposition = Math.Min(newPosition, this.Count - 1);
			if (validating)
			{
				this.OnCurrentChanged(EventArgs.Empty);
			}
			bool flag = num != this.listposition;
			if (flag && firePositionChange)
			{
				this.OnPositionChanged(EventArgs.Empty);
			}
		}

		// Token: 0x0600106B RID: 4203 RVA: 0x00039C0C File Offset: 0x00037E0C
		protected void CheckEmpty()
		{
			if (this.dataSource == null || this.list == null || this.list.Count == 0)
			{
				throw new InvalidOperationException(SR.GetString("ListManagerEmptyList"));
			}
		}

		// Token: 0x0600106C RID: 4204 RVA: 0x00039C3C File Offset: 0x00037E3C
		private bool CurrencyManager_PushData()
		{
			if (this.pullingData)
			{
				return false;
			}
			int num = this.listposition;
			if (this.lastGoodKnownRow == -1)
			{
				try
				{
					base.PushData();
				}
				catch (Exception e)
				{
					base.OnDataError(e);
					this.FindGoodRow();
				}
				this.lastGoodKnownRow = this.listposition;
			}
			else
			{
				try
				{
					base.PushData();
				}
				catch (Exception e2)
				{
					base.OnDataError(e2);
					this.listposition = this.lastGoodKnownRow;
					base.PushData();
				}
				this.lastGoodKnownRow = this.listposition;
			}
			return num != this.listposition;
		}

		// Token: 0x0600106D RID: 4205 RVA: 0x00039CE4 File Offset: 0x00037EE4
		private bool CurrencyManager_PullData()
		{
			bool result = true;
			this.pullingData = true;
			try
			{
				base.PullData(out result);
			}
			finally
			{
				this.pullingData = false;
			}
			return result;
		}

		// Token: 0x0600106E RID: 4206 RVA: 0x00039D20 File Offset: 0x00037F20
		public override void RemoveAt(int index)
		{
			this.list.RemoveAt(index);
		}

		// Token: 0x0600106F RID: 4207 RVA: 0x00039D30 File Offset: 0x00037F30
		public override void EndCurrentEdit()
		{
			if (this.Count > 0)
			{
				bool flag = this.CurrencyManager_PullData();
				if (flag)
				{
					object obj = (this.Position >= 0 && this.Position < this.list.Count) ? this.list[this.Position] : null;
					IEditableObject editableObject = obj as IEditableObject;
					if (editableObject != null)
					{
						editableObject.EndEdit();
					}
					ICancelAddNew cancelAddNew = this.list as ICancelAddNew;
					if (cancelAddNew != null)
					{
						cancelAddNew.EndNew(this.Position);
					}
				}
			}
		}

		// Token: 0x06001070 RID: 4208 RVA: 0x00039DAC File Offset: 0x00037FAC
		private void FindGoodRow()
		{
			int count = this.list.Count;
			int i = 0;
			while (i < count)
			{
				this.listposition = i;
				try
				{
					base.PushData();
				}
				catch (Exception e)
				{
					base.OnDataError(e);
					goto IL_31;
				}
				goto IL_29;
				IL_31:
				i++;
				continue;
				IL_29:
				this.listposition = i;
				return;
			}
			this.SuspendBinding();
			throw new InvalidOperationException(SR.GetString("DataBindingPushDataException"));
		}

		// Token: 0x06001071 RID: 4209 RVA: 0x00039E18 File Offset: 0x00038018
		internal void SetSort(PropertyDescriptor property, ListSortDirection sortDirection)
		{
			if (this.list is IBindingList && ((IBindingList)this.list).SupportsSorting)
			{
				((IBindingList)this.list).ApplySort(property, sortDirection);
			}
		}

		// Token: 0x06001072 RID: 4210 RVA: 0x00039E4B File Offset: 0x0003804B
		internal PropertyDescriptor GetSortProperty()
		{
			if (this.list is IBindingList && ((IBindingList)this.list).SupportsSorting)
			{
				return ((IBindingList)this.list).SortProperty;
			}
			return null;
		}

		// Token: 0x06001073 RID: 4211 RVA: 0x00039E7E File Offset: 0x0003807E
		internal ListSortDirection GetSortDirection()
		{
			if (this.list is IBindingList && ((IBindingList)this.list).SupportsSorting)
			{
				return ((IBindingList)this.list).SortDirection;
			}
			return ListSortDirection.Ascending;
		}

		// Token: 0x06001074 RID: 4212 RVA: 0x00039EB4 File Offset: 0x000380B4
		internal int Find(PropertyDescriptor property, object key, bool keepIndex)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (property != null && this.list is IBindingList && ((IBindingList)this.list).SupportsSearching)
			{
				return ((IBindingList)this.list).Find(property, key);
			}
			if (property != null)
			{
				for (int i = 0; i < this.list.Count; i++)
				{
					object value = property.GetValue(this.list[i]);
					if (key.Equals(value))
					{
						return i;
					}
				}
			}
			return -1;
		}

		// Token: 0x06001075 RID: 4213 RVA: 0x00039F3C File Offset: 0x0003813C
		internal override string GetListName()
		{
			if (this.list is ITypedList)
			{
				return ((ITypedList)this.list).GetListName(null);
			}
			return this.finalType.Name;
		}

		// Token: 0x06001076 RID: 4214 RVA: 0x00039F68 File Offset: 0x00038168
		protected internal override string GetListName(ArrayList listAccessors)
		{
			if (this.list is ITypedList)
			{
				PropertyDescriptor[] array = new PropertyDescriptor[listAccessors.Count];
				listAccessors.CopyTo(array, 0);
				return ((ITypedList)this.list).GetListName(array);
			}
			return "";
		}

		// Token: 0x06001077 RID: 4215 RVA: 0x00039FAD File Offset: 0x000381AD
		internal override PropertyDescriptorCollection GetItemProperties(PropertyDescriptor[] listAccessors)
		{
			return ListBindingHelper.GetListItemProperties(this.list, listAccessors);
		}

		// Token: 0x06001078 RID: 4216 RVA: 0x00017C93 File Offset: 0x00015E93
		public override PropertyDescriptorCollection GetItemProperties()
		{
			return this.GetItemProperties(null);
		}

		// Token: 0x06001079 RID: 4217 RVA: 0x00039FBC File Offset: 0x000381BC
		private void List_ListChanged(object sender, ListChangedEventArgs e)
		{
			ListChangedEventArgs listChangedEventArgs;
			if (e.ListChangedType == ListChangedType.ItemMoved && e.OldIndex < 0)
			{
				listChangedEventArgs = new ListChangedEventArgs(ListChangedType.ItemAdded, e.NewIndex, e.OldIndex);
			}
			else if (e.ListChangedType == ListChangedType.ItemMoved && e.NewIndex < 0)
			{
				listChangedEventArgs = new ListChangedEventArgs(ListChangedType.ItemDeleted, e.OldIndex, e.NewIndex);
			}
			else
			{
				listChangedEventArgs = e;
			}
			int num = this.listposition;
			this.UpdateLastGoodKnownRow(listChangedEventArgs);
			this.UpdateIsBinding();
			if (this.list.Count == 0)
			{
				this.listposition = -1;
				if (num != -1)
				{
					this.OnPositionChanged(EventArgs.Empty);
					this.OnCurrentChanged(EventArgs.Empty);
				}
				if (listChangedEventArgs.ListChangedType == ListChangedType.Reset && e.NewIndex == -1)
				{
					this.OnItemChanged(this.resetEvent);
				}
				if (listChangedEventArgs.ListChangedType == ListChangedType.ItemDeleted)
				{
					this.OnItemChanged(this.resetEvent);
				}
				if (e.ListChangedType == ListChangedType.PropertyDescriptorAdded || e.ListChangedType == ListChangedType.PropertyDescriptorDeleted || e.ListChangedType == ListChangedType.PropertyDescriptorChanged)
				{
					this.OnMetaDataChanged(EventArgs.Empty);
				}
				this.OnListChanged(listChangedEventArgs);
				return;
			}
			this.suspendPushDataInCurrentChanged = true;
			try
			{
				switch (listChangedEventArgs.ListChangedType)
				{
				case ListChangedType.Reset:
					if (this.listposition == -1 && this.list.Count > 0)
					{
						this.ChangeRecordState(0, true, false, true, false);
					}
					else
					{
						this.ChangeRecordState(Math.Min(this.listposition, this.list.Count - 1), true, false, true, false);
					}
					this.UpdateIsBinding(false);
					this.OnItemChanged(this.resetEvent);
					break;
				case ListChangedType.ItemAdded:
					if (listChangedEventArgs.NewIndex <= this.listposition && this.listposition < this.list.Count - 1)
					{
						this.ChangeRecordState(this.listposition + 1, true, true, this.listposition != this.list.Count - 2, false);
						this.UpdateIsBinding();
						this.OnItemChanged(this.resetEvent);
						if (this.listposition == this.list.Count - 1)
						{
							this.OnPositionChanged(EventArgs.Empty);
						}
					}
					else
					{
						if (listChangedEventArgs.NewIndex == this.listposition && this.listposition == this.list.Count - 1 && this.listposition != -1)
						{
							this.OnCurrentItemChanged(EventArgs.Empty);
						}
						if (this.listposition == -1)
						{
							this.ChangeRecordState(0, false, false, true, false);
						}
						this.UpdateIsBinding();
						this.OnItemChanged(this.resetEvent);
					}
					break;
				case ListChangedType.ItemDeleted:
					if (listChangedEventArgs.NewIndex == this.listposition)
					{
						this.ChangeRecordState(Math.Min(this.listposition, this.Count - 1), true, false, true, false);
						this.OnItemChanged(this.resetEvent);
					}
					else if (listChangedEventArgs.NewIndex < this.listposition)
					{
						this.ChangeRecordState(this.listposition - 1, true, false, true, false);
						this.OnItemChanged(this.resetEvent);
					}
					else
					{
						this.OnItemChanged(this.resetEvent);
					}
					break;
				case ListChangedType.ItemMoved:
					if (listChangedEventArgs.OldIndex == this.listposition)
					{
						this.ChangeRecordState(listChangedEventArgs.NewIndex, true, this.Position > -1 && this.Position < this.list.Count, true, false);
					}
					else if (listChangedEventArgs.NewIndex == this.listposition)
					{
						this.ChangeRecordState(listChangedEventArgs.OldIndex, true, this.Position > -1 && this.Position < this.list.Count, true, false);
					}
					this.OnItemChanged(this.resetEvent);
					break;
				case ListChangedType.ItemChanged:
					if (listChangedEventArgs.NewIndex == this.listposition)
					{
						this.OnCurrentItemChanged(EventArgs.Empty);
					}
					this.OnItemChanged(new ItemChangedEventArgs(listChangedEventArgs.NewIndex));
					break;
				case ListChangedType.PropertyDescriptorAdded:
				case ListChangedType.PropertyDescriptorDeleted:
				case ListChangedType.PropertyDescriptorChanged:
					this.lastGoodKnownRow = -1;
					if (this.listposition == -1 && this.list.Count > 0)
					{
						this.ChangeRecordState(0, true, false, true, false);
					}
					else if (this.listposition > this.list.Count - 1)
					{
						this.ChangeRecordState(this.list.Count - 1, true, false, true, false);
					}
					this.OnMetaDataChanged(EventArgs.Empty);
					break;
				}
				this.OnListChanged(listChangedEventArgs);
			}
			finally
			{
				this.suspendPushDataInCurrentChanged = false;
			}
		}

		// Token: 0x140000B1 RID: 177
		// (add) Token: 0x0600107A RID: 4218 RVA: 0x0003A404 File Offset: 0x00038604
		// (remove) Token: 0x0600107B RID: 4219 RVA: 0x0003A41D File Offset: 0x0003861D
		[SRCategory("CatData")]
		public event EventHandler MetaDataChanged
		{
			add
			{
				this.onMetaDataChangedHandler = (EventHandler)Delegate.Combine(this.onMetaDataChangedHandler, value);
			}
			remove
			{
				this.onMetaDataChangedHandler = (EventHandler)Delegate.Remove(this.onMetaDataChangedHandler, value);
			}
		}

		// Token: 0x0600107C RID: 4220 RVA: 0x0003A438 File Offset: 0x00038638
		protected internal override void OnCurrentChanged(EventArgs e)
		{
			if (!this.inChangeRecordState)
			{
				int num = this.lastGoodKnownRow;
				bool flag = false;
				if (!this.suspendPushDataInCurrentChanged)
				{
					flag = this.CurrencyManager_PushData();
				}
				if (this.Count > 0)
				{
					object obj = this.list[this.Position];
					if (obj is IEditableObject)
					{
						((IEditableObject)obj).BeginEdit();
					}
				}
				try
				{
					if (!flag || (flag && num != -1))
					{
						if (this.onCurrentChangedHandler != null)
						{
							this.onCurrentChangedHandler(this, e);
						}
						if (this.onCurrentItemChangedHandler != null)
						{
							this.onCurrentItemChangedHandler(this, e);
						}
					}
				}
				catch (Exception e2)
				{
					base.OnDataError(e2);
				}
			}
		}

		// Token: 0x0600107D RID: 4221 RVA: 0x0003A4E8 File Offset: 0x000386E8
		protected internal override void OnCurrentItemChanged(EventArgs e)
		{
			if (this.onCurrentItemChangedHandler != null)
			{
				this.onCurrentItemChangedHandler(this, e);
			}
		}

		// Token: 0x0600107E RID: 4222 RVA: 0x0003A500 File Offset: 0x00038700
		protected virtual void OnItemChanged(ItemChangedEventArgs e)
		{
			bool flag = false;
			if ((e.Index == this.listposition || (e.Index == -1 && this.Position < this.Count)) && !this.inChangeRecordState)
			{
				flag = this.CurrencyManager_PushData();
			}
			try
			{
				if (this.onItemChanged != null)
				{
					this.onItemChanged(this, e);
				}
			}
			catch (Exception e2)
			{
				base.OnDataError(e2);
			}
			if (flag)
			{
				this.OnPositionChanged(EventArgs.Empty);
			}
		}

		// Token: 0x0600107F RID: 4223 RVA: 0x0003A584 File Offset: 0x00038784
		private void OnListChanged(ListChangedEventArgs e)
		{
			if (this.onListChanged != null)
			{
				this.onListChanged(this, e);
			}
		}

		// Token: 0x06001080 RID: 4224 RVA: 0x0003A59B File Offset: 0x0003879B
		protected internal void OnMetaDataChanged(EventArgs e)
		{
			if (this.onMetaDataChangedHandler != null)
			{
				this.onMetaDataChangedHandler(this, e);
			}
		}

		// Token: 0x06001081 RID: 4225 RVA: 0x0003A5B4 File Offset: 0x000387B4
		protected virtual void OnPositionChanged(EventArgs e)
		{
			try
			{
				if (this.onPositionChangedHandler != null)
				{
					this.onPositionChangedHandler(this, e);
				}
			}
			catch (Exception e2)
			{
				base.OnDataError(e2);
			}
		}

		// Token: 0x06001082 RID: 4226 RVA: 0x0003A5F4 File Offset: 0x000387F4
		public void Refresh()
		{
			if (this.list.Count > 0)
			{
				if (this.listposition >= this.list.Count)
				{
					this.lastGoodKnownRow = -1;
					this.listposition = 0;
				}
			}
			else
			{
				this.listposition = -1;
			}
			this.List_ListChanged(this.list, new ListChangedEventArgs(ListChangedType.Reset, -1));
		}

		// Token: 0x06001083 RID: 4227 RVA: 0x0003A64C File Offset: 0x0003884C
		internal void Release()
		{
			this.UnwireEvents(this.list);
		}

		// Token: 0x06001084 RID: 4228 RVA: 0x0003A65C File Offset: 0x0003885C
		public override void ResumeBinding()
		{
			this.lastGoodKnownRow = -1;
			try
			{
				if (!this.shouldBind)
				{
					this.shouldBind = true;
					this.listposition = ((this.list != null && this.list.Count != 0) ? 0 : -1);
					this.UpdateIsBinding();
				}
			}
			catch
			{
				this.shouldBind = false;
				this.UpdateIsBinding();
				throw;
			}
		}

		// Token: 0x06001085 RID: 4229 RVA: 0x0003A6C8 File Offset: 0x000388C8
		public override void SuspendBinding()
		{
			this.lastGoodKnownRow = -1;
			if (this.shouldBind)
			{
				this.shouldBind = false;
				this.UpdateIsBinding();
			}
		}

		// Token: 0x06001086 RID: 4230 RVA: 0x0003A6E6 File Offset: 0x000388E6
		internal void UnwireEvents(IList list)
		{
			if (list is IBindingList && ((IBindingList)list).SupportsChangeNotification)
			{
				((IBindingList)list).ListChanged -= this.List_ListChanged;
			}
		}

		// Token: 0x06001087 RID: 4231 RVA: 0x0003A714 File Offset: 0x00038914
		protected override void UpdateIsBinding()
		{
			this.UpdateIsBinding(true);
		}

		// Token: 0x06001088 RID: 4232 RVA: 0x0003A720 File Offset: 0x00038920
		private void UpdateIsBinding(bool raiseItemChangedEvent)
		{
			bool flag = this.list != null && this.list.Count > 0 && this.shouldBind && this.listposition != -1;
			if (this.list != null && this.bound != flag)
			{
				this.bound = flag;
				int num = flag ? 0 : -1;
				this.ChangeRecordState(num, this.bound, this.Position != num, true, false);
				int count = base.Bindings.Count;
				for (int i = 0; i < count; i++)
				{
					base.Bindings[i].UpdateIsBinding();
				}
				if (raiseItemChangedEvent)
				{
					this.OnItemChanged(this.resetEvent);
				}
			}
		}

		// Token: 0x06001089 RID: 4233 RVA: 0x0003A7D0 File Offset: 0x000389D0
		private void UpdateLastGoodKnownRow(ListChangedEventArgs e)
		{
			switch (e.ListChangedType)
			{
			case ListChangedType.Reset:
				this.lastGoodKnownRow = -1;
				return;
			case ListChangedType.ItemAdded:
				if (e.NewIndex <= this.lastGoodKnownRow && this.lastGoodKnownRow < this.List.Count - 1)
				{
					this.lastGoodKnownRow++;
					return;
				}
				break;
			case ListChangedType.ItemDeleted:
				if (e.NewIndex == this.lastGoodKnownRow)
				{
					this.lastGoodKnownRow = -1;
					return;
				}
				break;
			case ListChangedType.ItemMoved:
				if (e.OldIndex == this.lastGoodKnownRow)
				{
					this.lastGoodKnownRow = e.NewIndex;
					return;
				}
				break;
			case ListChangedType.ItemChanged:
				if (e.NewIndex == this.lastGoodKnownRow)
				{
					this.lastGoodKnownRow = -1;
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x0600108A RID: 4234 RVA: 0x0003A87F File Offset: 0x00038A7F
		internal void WireEvents(IList list)
		{
			if (list is IBindingList && ((IBindingList)list).SupportsChangeNotification)
			{
				((IBindingList)list).ListChanged += this.List_ListChanged;
			}
		}

		// Token: 0x0400088D RID: 2189
		private object dataSource;

		// Token: 0x0400088E RID: 2190
		private IList list;

		// Token: 0x0400088F RID: 2191
		private bool bound;

		// Token: 0x04000890 RID: 2192
		private bool shouldBind = true;

		// Token: 0x04000891 RID: 2193
		protected int listposition = -1;

		// Token: 0x04000892 RID: 2194
		private int lastGoodKnownRow = -1;

		// Token: 0x04000893 RID: 2195
		private bool pullingData;

		// Token: 0x04000894 RID: 2196
		private bool inChangeRecordState;

		// Token: 0x04000895 RID: 2197
		private bool suspendPushDataInCurrentChanged;

		// Token: 0x04000896 RID: 2198
		private ItemChangedEventHandler onItemChanged;

		// Token: 0x04000897 RID: 2199
		private ListChangedEventHandler onListChanged;

		// Token: 0x04000898 RID: 2200
		private ItemChangedEventArgs resetEvent = new ItemChangedEventArgs(-1);

		// Token: 0x04000899 RID: 2201
		private EventHandler onMetaDataChangedHandler;

		// Token: 0x0400089A RID: 2202
		protected Type finalType;
	}
}
