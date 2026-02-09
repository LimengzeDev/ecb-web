using System;
using System.Runtime.CompilerServices;

namespace System.Windows.Markup
{
	// Token: 0x020003A2 RID: 930
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Interface, AllowMultiple = false, Inherited = true)]
	[TypeForwardedFrom("WindowsBase, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public sealed class ValueSerializerAttribute : Attribute
	{
		// Token: 0x0600229D RID: 8861 RVA: 0x000A4A8C File Offset: 0x000A2C8C
		public ValueSerializerAttribute(Type valueSerializerType)
		{
			this._valueSerializerType = valueSerializerType;
		}

		// Token: 0x0600229E RID: 8862 RVA: 0x000A4A9B File Offset: 0x000A2C9B
		public ValueSerializerAttribute(string valueSerializerTypeName)
		{
			this._valueSerializerTypeName = valueSerializerTypeName;
		}

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x0600229F RID: 8863 RVA: 0x000A4AAA File Offset: 0x000A2CAA
		public Type ValueSerializerType
		{
			get
			{
				if (this._valueSerializerType == null && this._valueSerializerTypeName != null)
				{
					this._valueSerializerType = Type.GetType(this._valueSerializerTypeName);
				}
				return this._valueSerializerType;
			}
		}

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x060022A0 RID: 8864 RVA: 0x000A4AD9 File Offset: 0x000A2CD9
		public string ValueSerializerTypeName
		{
			get
			{
				if (this._valueSerializerType != null)
				{
					return this._valueSerializerType.AssemblyQualifiedName;
				}
				return this._valueSerializerTypeName;
			}
		}

		// Token: 0x04001F7E RID: 8062
		private Type _valueSerializerType;

		// Token: 0x04001F7F RID: 8063
		private string _valueSerializerTypeName;
	}
}
