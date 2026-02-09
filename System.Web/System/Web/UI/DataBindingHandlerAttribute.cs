using System;

namespace System.Web.UI
{
	// Token: 0x02000270 RID: 624
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class DataBindingHandlerAttribute : Attribute
	{
		// Token: 0x06001DBD RID: 7613 RVA: 0x000607D7 File Offset: 0x0005E9D7
		public DataBindingHandlerAttribute()
		{
			this._typeName = string.Empty;
		}

		// Token: 0x06001DBE RID: 7614 RVA: 0x000607EA File Offset: 0x0005E9EA
		public DataBindingHandlerAttribute(Type type)
		{
			this._typeName = type.AssemblyQualifiedName;
		}

		// Token: 0x06001DBF RID: 7615 RVA: 0x000607FE File Offset: 0x0005E9FE
		public DataBindingHandlerAttribute(string typeName)
		{
			this._typeName = typeName;
		}

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x06001DC0 RID: 7616 RVA: 0x0006080D File Offset: 0x0005EA0D
		public string HandlerTypeName
		{
			get
			{
				if (this._typeName == null)
				{
					return string.Empty;
				}
				return this._typeName;
			}
		}

		// Token: 0x06001DC1 RID: 7617 RVA: 0x00060824 File Offset: 0x0005EA24
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DataBindingHandlerAttribute dataBindingHandlerAttribute = obj as DataBindingHandlerAttribute;
			return dataBindingHandlerAttribute != null && string.Compare(this.HandlerTypeName, dataBindingHandlerAttribute.HandlerTypeName, StringComparison.Ordinal) == 0;
		}

		// Token: 0x06001DC2 RID: 7618 RVA: 0x00060858 File Offset: 0x0005EA58
		public override int GetHashCode()
		{
			return this.HandlerTypeName.GetHashCode();
		}

		// Token: 0x04001965 RID: 6501
		private string _typeName;

		// Token: 0x04001966 RID: 6502
		public static readonly DataBindingHandlerAttribute Default = new DataBindingHandlerAttribute();
	}
}
