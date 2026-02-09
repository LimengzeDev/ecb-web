using System;
using System.Globalization;

namespace System.ComponentModel
{
	// Token: 0x02000549 RID: 1353
	[AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = true)]
	public sealed class EditorAttribute : Attribute
	{
		// Token: 0x060032DB RID: 13019 RVA: 0x000E2161 File Offset: 0x000E0361
		public EditorAttribute()
		{
			this.typeName = string.Empty;
			this.baseTypeName = string.Empty;
		}

		// Token: 0x060032DC RID: 13020 RVA: 0x000E2180 File Offset: 0x000E0380
		public EditorAttribute(string typeName, string baseTypeName)
		{
			string text = typeName.ToUpper(CultureInfo.InvariantCulture);
			this.typeName = typeName;
			this.baseTypeName = baseTypeName;
		}

		// Token: 0x060032DD RID: 13021 RVA: 0x000E21B0 File Offset: 0x000E03B0
		public EditorAttribute(string typeName, Type baseType)
		{
			string text = typeName.ToUpper(CultureInfo.InvariantCulture);
			this.typeName = typeName;
			this.baseTypeName = baseType.AssemblyQualifiedName;
		}

		// Token: 0x060032DE RID: 13022 RVA: 0x000E21E2 File Offset: 0x000E03E2
		public EditorAttribute(Type type, Type baseType)
		{
			this.typeName = type.AssemblyQualifiedName;
			this.baseTypeName = baseType.AssemblyQualifiedName;
		}

		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x060032DF RID: 13023 RVA: 0x000E2202 File Offset: 0x000E0402
		public string EditorBaseTypeName
		{
			get
			{
				return this.baseTypeName;
			}
		}

		// Token: 0x17000C6B RID: 3179
		// (get) Token: 0x060032E0 RID: 13024 RVA: 0x000E220A File Offset: 0x000E040A
		public string EditorTypeName
		{
			get
			{
				return this.typeName;
			}
		}

		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x060032E1 RID: 13025 RVA: 0x000E2214 File Offset: 0x000E0414
		public override object TypeId
		{
			get
			{
				if (this.typeId == null)
				{
					string text = this.baseTypeName;
					int num = text.IndexOf(',');
					if (num != -1)
					{
						text = text.Substring(0, num);
					}
					this.typeId = base.GetType().FullName + text;
				}
				return this.typeId;
			}
		}

		// Token: 0x060032E2 RID: 13026 RVA: 0x000E2264 File Offset: 0x000E0464
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			EditorAttribute editorAttribute = obj as EditorAttribute;
			return editorAttribute != null && editorAttribute.typeName == this.typeName && editorAttribute.baseTypeName == this.baseTypeName;
		}

		// Token: 0x060032E3 RID: 13027 RVA: 0x000E22A7 File Offset: 0x000E04A7
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x04002983 RID: 10627
		private string baseTypeName;

		// Token: 0x04002984 RID: 10628
		private string typeName;

		// Token: 0x04002985 RID: 10629
		private string typeId;
	}
}
