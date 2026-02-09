using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Windows.Forms.Design;

namespace System.Windows.Forms.PropertyGridInternal
{
	// Token: 0x02000495 RID: 1173
	internal class SingleSelectRootGridEntry : GridEntry, IRootGridEntry
	{
		// Token: 0x06004FB1 RID: 20401 RVA: 0x0014B380 File Offset: 0x00149580
		internal SingleSelectRootGridEntry(PropertyGridView gridEntryHost, object value, GridEntry parent, IServiceProvider baseProvider, IDesignerHost host, PropertyTab tab, PropertySort sortType) : base(gridEntryHost.OwnerGrid, parent)
		{
			this.host = host;
			this.gridEntryHost = gridEntryHost;
			this.baseProvider = baseProvider;
			this.tab = tab;
			this.objValue = value;
			this.objValueClassName = TypeDescriptor.GetClassName(this.objValue);
			this.IsExpandable = true;
			this.PropertySort = sortType;
			this.InternalExpanded = true;
		}

		// Token: 0x06004FB2 RID: 20402 RVA: 0x0014B3E7 File Offset: 0x001495E7
		internal SingleSelectRootGridEntry(PropertyGridView view, object value, IServiceProvider baseProvider, IDesignerHost host, PropertyTab tab, PropertySort sortType) : this(view, value, null, baseProvider, host, tab, sortType)
		{
		}

		// Token: 0x170013B1 RID: 5041
		// (get) Token: 0x06004FB3 RID: 20403 RVA: 0x0014B3F9 File Offset: 0x001495F9
		// (set) Token: 0x06004FB4 RID: 20404 RVA: 0x0014B424 File Offset: 0x00149624
		public override AttributeCollection BrowsableAttributes
		{
			get
			{
				if (this.browsableAttributes == null)
				{
					this.browsableAttributes = new AttributeCollection(new Attribute[]
					{
						BrowsableAttribute.Yes
					});
				}
				return this.browsableAttributes;
			}
			set
			{
				if (value == null)
				{
					this.ResetBrowsableAttributes();
					return;
				}
				bool flag = true;
				if (this.browsableAttributes != null && value != null && this.browsableAttributes.Count == value.Count)
				{
					Attribute[] array = new Attribute[this.browsableAttributes.Count];
					Attribute[] array2 = new Attribute[value.Count];
					this.browsableAttributes.CopyTo(array, 0);
					value.CopyTo(array2, 0);
					Array.Sort(array, GridEntry.AttributeTypeSorter);
					Array.Sort(array2, GridEntry.AttributeTypeSorter);
					for (int i = 0; i < array.Length; i++)
					{
						if (!array[i].Equals(array2[i]))
						{
							flag = false;
							break;
						}
					}
				}
				else
				{
					flag = false;
				}
				this.browsableAttributes = value;
				if (!flag && this.Children != null && this.Children.Count > 0)
				{
					this.DisposeChildren();
				}
			}
		}

		// Token: 0x170013B2 RID: 5042
		// (get) Token: 0x06004FB5 RID: 20405 RVA: 0x0014B4EC File Offset: 0x001496EC
		protected override IComponentChangeService ComponentChangeService
		{
			get
			{
				if (this.changeService == null)
				{
					this.changeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
				}
				return this.changeService;
			}
		}

		// Token: 0x170013B3 RID: 5043
		// (get) Token: 0x06004FB6 RID: 20406 RVA: 0x0000E244 File Offset: 0x0000C444
		internal override bool AlwaysAllowExpand
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170013B4 RID: 5044
		// (get) Token: 0x06004FB7 RID: 20407 RVA: 0x0014B517 File Offset: 0x00149717
		// (set) Token: 0x06004FB8 RID: 20408 RVA: 0x0014B51F File Offset: 0x0014971F
		public override PropertyTab CurrentTab
		{
			get
			{
				return this.tab;
			}
			set
			{
				this.tab = value;
			}
		}

		// Token: 0x170013B5 RID: 5045
		// (get) Token: 0x06004FB9 RID: 20409 RVA: 0x0014B528 File Offset: 0x00149728
		// (set) Token: 0x06004FBA RID: 20410 RVA: 0x0014B530 File Offset: 0x00149730
		internal override GridEntry DefaultChild
		{
			get
			{
				return this.propDefault;
			}
			set
			{
				this.propDefault = value;
			}
		}

		// Token: 0x170013B6 RID: 5046
		// (get) Token: 0x06004FBB RID: 20411 RVA: 0x0014B539 File Offset: 0x00149739
		// (set) Token: 0x06004FBC RID: 20412 RVA: 0x0014B541 File Offset: 0x00149741
		internal override IDesignerHost DesignerHost
		{
			get
			{
				return this.host;
			}
			set
			{
				this.host = value;
			}
		}

		// Token: 0x170013B7 RID: 5047
		// (get) Token: 0x06004FBD RID: 20413 RVA: 0x0014B54C File Offset: 0x0014974C
		internal override bool ForceReadOnly
		{
			get
			{
				if (!this.forceReadOnlyChecked)
				{
					ReadOnlyAttribute readOnlyAttribute = (ReadOnlyAttribute)TypeDescriptor.GetAttributes(this.objValue)[typeof(ReadOnlyAttribute)];
					if ((readOnlyAttribute != null && !readOnlyAttribute.IsDefaultAttribute()) || TypeDescriptor.GetAttributes(this.objValue).Contains(InheritanceAttribute.InheritedReadOnly))
					{
						this.flags |= 1024;
					}
					this.forceReadOnlyChecked = true;
				}
				return base.ForceReadOnly || (this.GridEntryHost != null && !this.GridEntryHost.Enabled);
			}
		}

		// Token: 0x170013B8 RID: 5048
		// (get) Token: 0x06004FBE RID: 20414 RVA: 0x0014B5DE File Offset: 0x001497DE
		// (set) Token: 0x06004FBF RID: 20415 RVA: 0x0014B5E6 File Offset: 0x001497E6
		internal override PropertyGridView GridEntryHost
		{
			get
			{
				return this.gridEntryHost;
			}
			set
			{
				this.gridEntryHost = value;
			}
		}

		// Token: 0x170013B9 RID: 5049
		// (get) Token: 0x06004FC0 RID: 20416 RVA: 0x0001BC73 File Offset: 0x00019E73
		public override GridItemType GridItemType
		{
			get
			{
				return GridItemType.Root;
			}
		}

		// Token: 0x170013BA RID: 5050
		// (get) Token: 0x06004FC1 RID: 20417 RVA: 0x0014B5F0 File Offset: 0x001497F0
		public override string HelpKeyword
		{
			get
			{
				HelpKeywordAttribute helpKeywordAttribute = (HelpKeywordAttribute)TypeDescriptor.GetAttributes(this.objValue)[typeof(HelpKeywordAttribute)];
				if (helpKeywordAttribute != null && !helpKeywordAttribute.IsDefaultAttribute())
				{
					return helpKeywordAttribute.HelpKeyword;
				}
				return this.objValueClassName;
			}
		}

		// Token: 0x170013BB RID: 5051
		// (get) Token: 0x06004FC2 RID: 20418 RVA: 0x0014B638 File Offset: 0x00149838
		public override string PropertyLabel
		{
			get
			{
				if (this.objValue is IComponent)
				{
					ISite site = ((IComponent)this.objValue).Site;
					if (site == null)
					{
						return this.objValue.GetType().Name;
					}
					return site.Name;
				}
				else
				{
					if (this.objValue != null)
					{
						return this.objValue.ToString();
					}
					return null;
				}
			}
		}

		// Token: 0x170013BC RID: 5052
		// (get) Token: 0x06004FC3 RID: 20419 RVA: 0x0014B693 File Offset: 0x00149893
		// (set) Token: 0x06004FC4 RID: 20420 RVA: 0x0014B69C File Offset: 0x0014989C
		public override object PropertyValue
		{
			get
			{
				return this.objValue;
			}
			set
			{
				object oldObject = this.objValue;
				this.objValue = value;
				this.objValueClassName = TypeDescriptor.GetClassName(this.objValue);
				this.ownerGrid.ReplaceSelectedObject(oldObject, value);
			}
		}

		// Token: 0x06004FC5 RID: 20421 RVA: 0x0014B6D8 File Offset: 0x001498D8
		protected override bool CreateChildren()
		{
			bool result = base.CreateChildren();
			this.CategorizePropEntries();
			return result;
		}

		// Token: 0x06004FC6 RID: 20422 RVA: 0x0014B6F4 File Offset: 0x001498F4
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.host = null;
				this.baseProvider = null;
				this.tab = null;
				this.gridEntryHost = null;
				this.changeService = null;
			}
			this.objValue = null;
			this.objValueClassName = null;
			this.propDefault = null;
			base.Dispose(disposing);
		}

		// Token: 0x06004FC7 RID: 20423 RVA: 0x0014B744 File Offset: 0x00149944
		public override object GetService(Type serviceType)
		{
			object obj = null;
			if (this.host != null)
			{
				obj = this.host.GetService(serviceType);
			}
			if (obj == null && this.baseProvider != null)
			{
				obj = this.baseProvider.GetService(serviceType);
			}
			return obj;
		}

		// Token: 0x06004FC8 RID: 20424 RVA: 0x0014B781 File Offset: 0x00149981
		public void ResetBrowsableAttributes()
		{
			this.browsableAttributes = new AttributeCollection(new Attribute[]
			{
				BrowsableAttribute.Yes
			});
		}

		// Token: 0x06004FC9 RID: 20425 RVA: 0x0014B79C File Offset: 0x0014999C
		public virtual void ShowCategories(bool fCategories)
		{
			if ((this.PropertySort &= PropertySort.Categorized) > PropertySort.NoSort != fCategories)
			{
				if (fCategories)
				{
					this.PropertySort |= PropertySort.Categorized;
				}
				else
				{
					this.PropertySort &= (PropertySort)(-3);
				}
				if (this.Expandable && base.ChildCollection != null)
				{
					this.CreateChildren();
				}
			}
		}

		// Token: 0x06004FCA RID: 20426 RVA: 0x0014B7FC File Offset: 0x001499FC
		internal void CategorizePropEntries()
		{
			if (this.Children.Count > 0)
			{
				GridEntry[] array = new GridEntry[this.Children.Count];
				this.Children.CopyTo(array, 0);
				if ((this.PropertySort & PropertySort.Categorized) != PropertySort.NoSort)
				{
					Hashtable hashtable = new Hashtable();
					foreach (GridEntry gridEntry in array)
					{
						if (gridEntry != null)
						{
							string propertyCategory = gridEntry.PropertyCategory;
							ArrayList arrayList = (ArrayList)hashtable[propertyCategory];
							if (arrayList == null)
							{
								arrayList = new ArrayList();
								hashtable[propertyCategory] = arrayList;
							}
							arrayList.Add(gridEntry);
						}
					}
					ArrayList arrayList2 = new ArrayList();
					IDictionaryEnumerator enumerator = hashtable.GetEnumerator();
					while (enumerator.MoveNext())
					{
						ArrayList arrayList3 = (ArrayList)enumerator.Value;
						if (arrayList3 != null)
						{
							string name = (string)enumerator.Key;
							if (arrayList3.Count > 0)
							{
								GridEntry[] array2 = new GridEntry[arrayList3.Count];
								arrayList3.CopyTo(array2, 0);
								try
								{
									arrayList2.Add(new CategoryGridEntry(this.ownerGrid, this, name, array2));
								}
								catch
								{
								}
							}
						}
					}
					array = new GridEntry[arrayList2.Count];
					arrayList2.CopyTo(array, 0);
					StringSorter.Sort(array);
					base.ChildCollection.Clear();
					base.ChildCollection.AddRange(array);
				}
			}
		}

		// Token: 0x040033D5 RID: 13269
		protected object objValue;

		// Token: 0x040033D6 RID: 13270
		protected string objValueClassName;

		// Token: 0x040033D7 RID: 13271
		protected GridEntry propDefault;

		// Token: 0x040033D8 RID: 13272
		protected IDesignerHost host;

		// Token: 0x040033D9 RID: 13273
		protected IServiceProvider baseProvider;

		// Token: 0x040033DA RID: 13274
		protected PropertyTab tab;

		// Token: 0x040033DB RID: 13275
		protected PropertyGridView gridEntryHost;

		// Token: 0x040033DC RID: 13276
		protected AttributeCollection browsableAttributes;

		// Token: 0x040033DD RID: 13277
		private IComponentChangeService changeService;

		// Token: 0x040033DE RID: 13278
		protected bool forceReadOnlyChecked;
	}
}
