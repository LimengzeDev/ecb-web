using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020002A3 RID: 675
	public class XmlSchemaObjectCollection : CollectionBase
	{
		// Token: 0x06002752 RID: 10066 RVA: 0x000CFBB2 File Offset: 0x000CDDB2
		public XmlSchemaObjectCollection()
		{
		}

		// Token: 0x06002753 RID: 10067 RVA: 0x000CFBBA File Offset: 0x000CDDBA
		public XmlSchemaObjectCollection(XmlSchemaObject parent)
		{
			this.parent = parent;
		}

		// Token: 0x17000904 RID: 2308
		public virtual XmlSchemaObject this[int index]
		{
			get
			{
				return (XmlSchemaObject)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06002756 RID: 10070 RVA: 0x000CFBEB File Offset: 0x000CDDEB
		public new XmlSchemaObjectEnumerator GetEnumerator()
		{
			return new XmlSchemaObjectEnumerator(base.InnerList.GetEnumerator());
		}

		// Token: 0x06002757 RID: 10071 RVA: 0x000CFBFD File Offset: 0x000CDDFD
		public int Add(XmlSchemaObject item)
		{
			return base.List.Add(item);
		}

		// Token: 0x06002758 RID: 10072 RVA: 0x000CFC0B File Offset: 0x000CDE0B
		public void Insert(int index, XmlSchemaObject item)
		{
			base.List.Insert(index, item);
		}

		// Token: 0x06002759 RID: 10073 RVA: 0x000CFC1A File Offset: 0x000CDE1A
		public int IndexOf(XmlSchemaObject item)
		{
			return base.List.IndexOf(item);
		}

		// Token: 0x0600275A RID: 10074 RVA: 0x000CFC28 File Offset: 0x000CDE28
		public bool Contains(XmlSchemaObject item)
		{
			return base.List.Contains(item);
		}

		// Token: 0x0600275B RID: 10075 RVA: 0x000CFC36 File Offset: 0x000CDE36
		public void Remove(XmlSchemaObject item)
		{
			base.List.Remove(item);
		}

		// Token: 0x0600275C RID: 10076 RVA: 0x000CFC44 File Offset: 0x000CDE44
		public void CopyTo(XmlSchemaObject[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x0600275D RID: 10077 RVA: 0x000CFC53 File Offset: 0x000CDE53
		protected override void OnInsert(int index, object item)
		{
			if (this.parent != null)
			{
				this.parent.OnAdd(this, item);
			}
		}

		// Token: 0x0600275E RID: 10078 RVA: 0x000CFC6A File Offset: 0x000CDE6A
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			if (this.parent != null)
			{
				this.parent.OnRemove(this, oldValue);
				this.parent.OnAdd(this, newValue);
			}
		}

		// Token: 0x0600275F RID: 10079 RVA: 0x000CFC8E File Offset: 0x000CDE8E
		protected override void OnClear()
		{
			if (this.parent != null)
			{
				this.parent.OnClear(this);
			}
		}

		// Token: 0x06002760 RID: 10080 RVA: 0x000CFCA4 File Offset: 0x000CDEA4
		protected override void OnRemove(int index, object item)
		{
			if (this.parent != null)
			{
				this.parent.OnRemove(this, item);
			}
		}

		// Token: 0x06002761 RID: 10081 RVA: 0x000CFCBC File Offset: 0x000CDEBC
		internal XmlSchemaObjectCollection Clone()
		{
			return new XmlSchemaObjectCollection
			{
				this
			};
		}

		// Token: 0x06002762 RID: 10082 RVA: 0x000CFCD7 File Offset: 0x000CDED7
		private void Add(XmlSchemaObjectCollection collToAdd)
		{
			base.InnerList.InsertRange(0, collToAdd);
		}

		// Token: 0x04001124 RID: 4388
		private XmlSchemaObject parent;
	}
}
