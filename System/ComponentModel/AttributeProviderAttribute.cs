using System;

namespace System.ComponentModel
{
	// Token: 0x02000514 RID: 1300
	[AttributeUsage(AttributeTargets.Property)]
	public class AttributeProviderAttribute : Attribute
	{
		// Token: 0x06003140 RID: 12608 RVA: 0x000DEA1A File Offset: 0x000DCC1A
		public AttributeProviderAttribute(string typeName)
		{
			if (typeName == null)
			{
				throw new ArgumentNullException("typeName");
			}
			this._typeName = typeName;
		}

		// Token: 0x06003141 RID: 12609 RVA: 0x000DEA37 File Offset: 0x000DCC37
		public AttributeProviderAttribute(string typeName, string propertyName)
		{
			if (typeName == null)
			{
				throw new ArgumentNullException("typeName");
			}
			if (propertyName == null)
			{
				throw new ArgumentNullException("propertyName");
			}
			this._typeName = typeName;
			this._propertyName = propertyName;
		}

		// Token: 0x06003142 RID: 12610 RVA: 0x000DEA69 File Offset: 0x000DCC69
		public AttributeProviderAttribute(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this._typeName = type.AssemblyQualifiedName;
		}

		// Token: 0x17000C08 RID: 3080
		// (get) Token: 0x06003143 RID: 12611 RVA: 0x000DEA91 File Offset: 0x000DCC91
		public string TypeName
		{
			get
			{
				return this._typeName;
			}
		}

		// Token: 0x17000C09 RID: 3081
		// (get) Token: 0x06003144 RID: 12612 RVA: 0x000DEA99 File Offset: 0x000DCC99
		public string PropertyName
		{
			get
			{
				return this._propertyName;
			}
		}

		// Token: 0x040028F6 RID: 10486
		private string _typeName;

		// Token: 0x040028F7 RID: 10487
		private string _propertyName;
	}
}
