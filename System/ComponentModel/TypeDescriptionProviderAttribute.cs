using System;

namespace System.ComponentModel
{
	// Token: 0x020005B3 RID: 1459
	[AttributeUsage(AttributeTargets.Class, Inherited = true)]
	public sealed class TypeDescriptionProviderAttribute : Attribute
	{
		// Token: 0x0600366B RID: 13931 RVA: 0x000EC4D7 File Offset: 0x000EA6D7
		public TypeDescriptionProviderAttribute(string typeName)
		{
			if (typeName == null)
			{
				throw new ArgumentNullException("typeName");
			}
			this._typeName = typeName;
		}

		// Token: 0x0600366C RID: 13932 RVA: 0x000EC4F4 File Offset: 0x000EA6F4
		public TypeDescriptionProviderAttribute(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this._typeName = type.AssemblyQualifiedName;
		}

		// Token: 0x17000D31 RID: 3377
		// (get) Token: 0x0600366D RID: 13933 RVA: 0x000EC51C File Offset: 0x000EA71C
		public string TypeName
		{
			get
			{
				return this._typeName;
			}
		}

		// Token: 0x04002A89 RID: 10889
		private string _typeName;
	}
}
