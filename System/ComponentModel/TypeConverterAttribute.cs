using System;
using System.Globalization;

namespace System.ComponentModel
{
	// Token: 0x020005B1 RID: 1457
	[AttributeUsage(AttributeTargets.All)]
	public sealed class TypeConverterAttribute : Attribute
	{
		// Token: 0x06003655 RID: 13909 RVA: 0x000EC233 File Offset: 0x000EA433
		public TypeConverterAttribute()
		{
			this.typeName = string.Empty;
		}

		// Token: 0x06003656 RID: 13910 RVA: 0x000EC246 File Offset: 0x000EA446
		public TypeConverterAttribute(Type type)
		{
			this.typeName = type.AssemblyQualifiedName;
		}

		// Token: 0x06003657 RID: 13911 RVA: 0x000EC25C File Offset: 0x000EA45C
		public TypeConverterAttribute(string typeName)
		{
			string text = typeName.ToUpper(CultureInfo.InvariantCulture);
			this.typeName = typeName;
		}

		// Token: 0x17000D30 RID: 3376
		// (get) Token: 0x06003658 RID: 13912 RVA: 0x000EC282 File Offset: 0x000EA482
		public string ConverterTypeName
		{
			get
			{
				return this.typeName;
			}
		}

		// Token: 0x06003659 RID: 13913 RVA: 0x000EC28C File Offset: 0x000EA48C
		public override bool Equals(object obj)
		{
			TypeConverterAttribute typeConverterAttribute = obj as TypeConverterAttribute;
			return typeConverterAttribute != null && typeConverterAttribute.ConverterTypeName == this.typeName;
		}

		// Token: 0x0600365A RID: 13914 RVA: 0x000EC2B6 File Offset: 0x000EA4B6
		public override int GetHashCode()
		{
			return this.typeName.GetHashCode();
		}

		// Token: 0x04002A85 RID: 10885
		private string typeName;

		// Token: 0x04002A86 RID: 10886
		public static readonly TypeConverterAttribute Default = new TypeConverterAttribute();
	}
}
