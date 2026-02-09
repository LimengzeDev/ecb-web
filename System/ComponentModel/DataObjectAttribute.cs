using System;

namespace System.ComponentModel
{
	// Token: 0x02000532 RID: 1330
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class DataObjectAttribute : Attribute
	{
		// Token: 0x06003240 RID: 12864 RVA: 0x000E0E3F File Offset: 0x000DF03F
		public DataObjectAttribute() : this(true)
		{
		}

		// Token: 0x06003241 RID: 12865 RVA: 0x000E0E48 File Offset: 0x000DF048
		public DataObjectAttribute(bool isDataObject)
		{
			this._isDataObject = isDataObject;
		}

		// Token: 0x17000C4C RID: 3148
		// (get) Token: 0x06003242 RID: 12866 RVA: 0x000E0E57 File Offset: 0x000DF057
		public bool IsDataObject
		{
			get
			{
				return this._isDataObject;
			}
		}

		// Token: 0x06003243 RID: 12867 RVA: 0x000E0E60 File Offset: 0x000DF060
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DataObjectAttribute dataObjectAttribute = obj as DataObjectAttribute;
			return dataObjectAttribute != null && dataObjectAttribute.IsDataObject == this.IsDataObject;
		}

		// Token: 0x06003244 RID: 12868 RVA: 0x000E0E8D File Offset: 0x000DF08D
		public override int GetHashCode()
		{
			return this._isDataObject.GetHashCode();
		}

		// Token: 0x06003245 RID: 12869 RVA: 0x000E0E9A File Offset: 0x000DF09A
		public override bool IsDefaultAttribute()
		{
			return this.Equals(DataObjectAttribute.Default);
		}

		// Token: 0x0400294B RID: 10571
		public static readonly DataObjectAttribute DataObject = new DataObjectAttribute(true);

		// Token: 0x0400294C RID: 10572
		public static readonly DataObjectAttribute NonDataObject = new DataObjectAttribute(false);

		// Token: 0x0400294D RID: 10573
		public static readonly DataObjectAttribute Default = DataObjectAttribute.NonDataObject;

		// Token: 0x0400294E RID: 10574
		private bool _isDataObject;
	}
}
