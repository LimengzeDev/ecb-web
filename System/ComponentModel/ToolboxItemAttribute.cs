using System;
using System.Globalization;

namespace System.ComponentModel
{
	// Token: 0x020005C3 RID: 1475
	[AttributeUsage(AttributeTargets.All)]
	public class ToolboxItemAttribute : Attribute
	{
		// Token: 0x0600372E RID: 14126 RVA: 0x000EF4D3 File Offset: 0x000ED6D3
		public override bool IsDefaultAttribute()
		{
			return this.Equals(ToolboxItemAttribute.Default);
		}

		// Token: 0x0600372F RID: 14127 RVA: 0x000EF4E0 File Offset: 0x000ED6E0
		public ToolboxItemAttribute(bool defaultType)
		{
			if (defaultType)
			{
				this.toolboxItemTypeName = "System.Drawing.Design.ToolboxItem, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";
			}
		}

		// Token: 0x06003730 RID: 14128 RVA: 0x000EF4F8 File Offset: 0x000ED6F8
		public ToolboxItemAttribute(string toolboxItemTypeName)
		{
			string text = toolboxItemTypeName.ToUpper(CultureInfo.InvariantCulture);
			this.toolboxItemTypeName = toolboxItemTypeName;
		}

		// Token: 0x06003731 RID: 14129 RVA: 0x000EF51E File Offset: 0x000ED71E
		public ToolboxItemAttribute(Type toolboxItemType)
		{
			this.toolboxItemType = toolboxItemType;
			this.toolboxItemTypeName = toolboxItemType.AssemblyQualifiedName;
		}

		// Token: 0x17000D43 RID: 3395
		// (get) Token: 0x06003732 RID: 14130 RVA: 0x000EF53C File Offset: 0x000ED73C
		public Type ToolboxItemType
		{
			get
			{
				if (this.toolboxItemType == null && this.toolboxItemTypeName != null)
				{
					try
					{
						this.toolboxItemType = Type.GetType(this.toolboxItemTypeName, true);
					}
					catch (Exception innerException)
					{
						throw new ArgumentException(SR.GetString("ToolboxItemAttributeFailedGetType", new object[]
						{
							this.toolboxItemTypeName
						}), innerException);
					}
				}
				return this.toolboxItemType;
			}
		}

		// Token: 0x17000D44 RID: 3396
		// (get) Token: 0x06003733 RID: 14131 RVA: 0x000EF5AC File Offset: 0x000ED7AC
		public string ToolboxItemTypeName
		{
			get
			{
				if (this.toolboxItemTypeName == null)
				{
					return string.Empty;
				}
				return this.toolboxItemTypeName;
			}
		}

		// Token: 0x06003734 RID: 14132 RVA: 0x000EF5C4 File Offset: 0x000ED7C4
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ToolboxItemAttribute toolboxItemAttribute = obj as ToolboxItemAttribute;
			return toolboxItemAttribute != null && toolboxItemAttribute.ToolboxItemTypeName == this.ToolboxItemTypeName;
		}

		// Token: 0x06003735 RID: 14133 RVA: 0x000EF5F4 File Offset: 0x000ED7F4
		public override int GetHashCode()
		{
			if (this.toolboxItemTypeName != null)
			{
				return this.toolboxItemTypeName.GetHashCode();
			}
			return base.GetHashCode();
		}

		// Token: 0x04002ABF RID: 10943
		private Type toolboxItemType;

		// Token: 0x04002AC0 RID: 10944
		private string toolboxItemTypeName;

		// Token: 0x04002AC1 RID: 10945
		public static readonly ToolboxItemAttribute Default = new ToolboxItemAttribute("System.Drawing.Design.ToolboxItem, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a");

		// Token: 0x04002AC2 RID: 10946
		public static readonly ToolboxItemAttribute None = new ToolboxItemAttribute(false);
	}
}
