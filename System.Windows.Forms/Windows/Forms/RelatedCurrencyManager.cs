using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x0200032E RID: 814
	internal class RelatedCurrencyManager : CurrencyManager
	{
		// Token: 0x06003267 RID: 12903 RVA: 0x000EAD5C File Offset: 0x000E8F5C
		internal RelatedCurrencyManager(BindingManagerBase parentManager, string dataField) : base(null)
		{
			this.Bind(parentManager, dataField);
		}

		// Token: 0x06003268 RID: 12904 RVA: 0x000EAD70 File Offset: 0x000E8F70
		internal void Bind(BindingManagerBase parentManager, string dataField)
		{
			this.UnwireParentManager(this.parentManager);
			this.parentManager = parentManager;
			this.dataField = dataField;
			this.fieldInfo = parentManager.GetItemProperties().Find(dataField, true);
			if (this.fieldInfo == null || !typeof(IList).IsAssignableFrom(this.fieldInfo.PropertyType))
			{
				throw new ArgumentException(SR.GetString("RelatedListManagerChild", new object[]
				{
					dataField
				}));
			}
			this.finalType = this.fieldInfo.PropertyType;
			this.WireParentManager(this.parentManager);
			this.ParentManager_CurrentItemChanged(parentManager, EventArgs.Empty);
		}

		// Token: 0x06003269 RID: 12905 RVA: 0x000EAE11 File Offset: 0x000E9011
		private void UnwireParentManager(BindingManagerBase bmb)
		{
			if (bmb != null)
			{
				bmb.CurrentItemChanged -= this.ParentManager_CurrentItemChanged;
				if (bmb is CurrencyManager)
				{
					(bmb as CurrencyManager).MetaDataChanged -= this.ParentManager_MetaDataChanged;
				}
			}
		}

		// Token: 0x0600326A RID: 12906 RVA: 0x000EAE47 File Offset: 0x000E9047
		private void WireParentManager(BindingManagerBase bmb)
		{
			if (bmb != null)
			{
				bmb.CurrentItemChanged += this.ParentManager_CurrentItemChanged;
				if (bmb is CurrencyManager)
				{
					(bmb as CurrencyManager).MetaDataChanged += this.ParentManager_MetaDataChanged;
				}
			}
		}

		// Token: 0x0600326B RID: 12907 RVA: 0x000EAE80 File Offset: 0x000E9080
		internal override PropertyDescriptorCollection GetItemProperties(PropertyDescriptor[] listAccessors)
		{
			PropertyDescriptor[] array;
			if (listAccessors != null && listAccessors.Length != 0)
			{
				array = new PropertyDescriptor[listAccessors.Length + 1];
				listAccessors.CopyTo(array, 1);
			}
			else
			{
				array = new PropertyDescriptor[1];
			}
			array[0] = this.fieldInfo;
			return this.parentManager.GetItemProperties(array);
		}

		// Token: 0x0600326C RID: 12908 RVA: 0x00017C93 File Offset: 0x00015E93
		public override PropertyDescriptorCollection GetItemProperties()
		{
			return this.GetItemProperties(null);
		}

		// Token: 0x0600326D RID: 12909 RVA: 0x000EAEC8 File Offset: 0x000E90C8
		internal override string GetListName()
		{
			string listName = this.GetListName(new ArrayList());
			if (listName.Length > 0)
			{
				return listName;
			}
			return base.GetListName();
		}

		// Token: 0x0600326E RID: 12910 RVA: 0x000EAEF2 File Offset: 0x000E90F2
		protected internal override string GetListName(ArrayList listAccessors)
		{
			listAccessors.Insert(0, this.fieldInfo);
			return this.parentManager.GetListName(listAccessors);
		}

		// Token: 0x0600326F RID: 12911 RVA: 0x000EAF0D File Offset: 0x000E910D
		private void ParentManager_MetaDataChanged(object sender, EventArgs e)
		{
			base.OnMetaDataChanged(e);
		}

		// Token: 0x06003270 RID: 12912 RVA: 0x000EAF18 File Offset: 0x000E9118
		private void ParentManager_CurrentItemChanged(object sender, EventArgs e)
		{
			if (RelatedCurrencyManager.IgnoreItemChangedTable.Contains(this.parentManager))
			{
				return;
			}
			int listposition = this.listposition;
			try
			{
				base.PullData();
			}
			catch (Exception e2)
			{
				base.OnDataError(e2);
			}
			if (this.parentManager is CurrencyManager)
			{
				CurrencyManager currencyManager = (CurrencyManager)this.parentManager;
				if (currencyManager.Count > 0)
				{
					this.SetDataSource(this.fieldInfo.GetValue(currencyManager.Current));
					this.listposition = ((this.Count > 0) ? 0 : -1);
					goto IL_DC;
				}
				currencyManager.AddNew();
				try
				{
					RelatedCurrencyManager.IgnoreItemChangedTable.Add(currencyManager);
					currencyManager.CancelCurrentEdit();
					goto IL_DC;
				}
				finally
				{
					if (RelatedCurrencyManager.IgnoreItemChangedTable.Contains(currencyManager))
					{
						RelatedCurrencyManager.IgnoreItemChangedTable.Remove(currencyManager);
					}
				}
			}
			this.SetDataSource(this.fieldInfo.GetValue(this.parentManager.Current));
			this.listposition = ((this.Count > 0) ? 0 : -1);
			IL_DC:
			if (listposition != this.listposition)
			{
				this.OnPositionChanged(EventArgs.Empty);
			}
			this.OnCurrentChanged(EventArgs.Empty);
			this.OnCurrentItemChanged(EventArgs.Empty);
		}

		// Token: 0x04001E49 RID: 7753
		private BindingManagerBase parentManager;

		// Token: 0x04001E4A RID: 7754
		private string dataField;

		// Token: 0x04001E4B RID: 7755
		private PropertyDescriptor fieldInfo;

		// Token: 0x04001E4C RID: 7756
		private static List<BindingManagerBase> IgnoreItemChangedTable = new List<BindingManagerBase>();
	}
}
