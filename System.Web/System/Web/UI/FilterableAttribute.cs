using System;
using System.Collections;
using System.ComponentModel;

namespace System.Web.UI
{
	// Token: 0x0200028A RID: 650
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property)]
	public sealed class FilterableAttribute : Attribute
	{
		// Token: 0x06001E9F RID: 7839 RVA: 0x000620F5 File Offset: 0x000602F5
		public FilterableAttribute(bool filterable)
		{
			this._filterable = filterable;
		}

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x06001EA0 RID: 7840 RVA: 0x00062104 File Offset: 0x00060304
		public bool Filterable
		{
			get
			{
				return this._filterable;
			}
		}

		// Token: 0x06001EA1 RID: 7841 RVA: 0x0006210C File Offset: 0x0006030C
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			FilterableAttribute filterableAttribute = obj as FilterableAttribute;
			return filterableAttribute != null && filterableAttribute.Filterable == this._filterable;
		}

		// Token: 0x06001EA2 RID: 7842 RVA: 0x00062139 File Offset: 0x00060339
		public override int GetHashCode()
		{
			return this._filterable.GetHashCode();
		}

		// Token: 0x06001EA3 RID: 7843 RVA: 0x00062146 File Offset: 0x00060346
		public override bool IsDefaultAttribute()
		{
			return this.Equals(FilterableAttribute.Default);
		}

		// Token: 0x06001EA4 RID: 7844 RVA: 0x00062153 File Offset: 0x00060353
		public static bool IsObjectFilterable(object instance)
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			return FilterableAttribute.IsTypeFilterable(instance.GetType());
		}

		// Token: 0x06001EA5 RID: 7845 RVA: 0x00062170 File Offset: 0x00060370
		public static bool IsPropertyFilterable(PropertyDescriptor propertyDescriptor)
		{
			FilterableAttribute filterableAttribute = (FilterableAttribute)propertyDescriptor.Attributes[typeof(FilterableAttribute)];
			return filterableAttribute == null || filterableAttribute.Filterable;
		}

		// Token: 0x06001EA6 RID: 7846 RVA: 0x000621A4 File Offset: 0x000603A4
		public static bool IsTypeFilterable(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			object obj = FilterableAttribute._filterableTypes[type];
			if (obj != null)
			{
				return (bool)obj;
			}
			AttributeCollection attributes = TypeDescriptor.GetAttributes(type);
			FilterableAttribute filterableAttribute = (FilterableAttribute)attributes[typeof(FilterableAttribute)];
			obj = (filterableAttribute != null && filterableAttribute.Filterable);
			FilterableAttribute._filterableTypes[type] = obj;
			return (bool)obj;
		}

		// Token: 0x040019A0 RID: 6560
		public static readonly FilterableAttribute Yes = new FilterableAttribute(true);

		// Token: 0x040019A1 RID: 6561
		public static readonly FilterableAttribute No = new FilterableAttribute(false);

		// Token: 0x040019A2 RID: 6562
		public static readonly FilterableAttribute Default = FilterableAttribute.Yes;

		// Token: 0x040019A3 RID: 6563
		private bool _filterable;

		// Token: 0x040019A4 RID: 6564
		private static Hashtable _filterableTypes = Hashtable.Synchronized(new Hashtable());
	}
}
