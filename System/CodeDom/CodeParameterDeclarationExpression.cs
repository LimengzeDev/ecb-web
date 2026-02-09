using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000648 RID: 1608
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeParameterDeclarationExpression : CodeExpression
	{
		// Token: 0x06003A77 RID: 14967 RVA: 0x000F3711 File Offset: 0x000F1911
		public CodeParameterDeclarationExpression()
		{
		}

		// Token: 0x06003A78 RID: 14968 RVA: 0x000F3719 File Offset: 0x000F1919
		public CodeParameterDeclarationExpression(CodeTypeReference type, string name)
		{
			this.Type = type;
			this.Name = name;
		}

		// Token: 0x06003A79 RID: 14969 RVA: 0x000F372F File Offset: 0x000F192F
		public CodeParameterDeclarationExpression(string type, string name)
		{
			this.Type = new CodeTypeReference(type);
			this.Name = name;
		}

		// Token: 0x06003A7A RID: 14970 RVA: 0x000F374A File Offset: 0x000F194A
		public CodeParameterDeclarationExpression(Type type, string name)
		{
			this.Type = new CodeTypeReference(type);
			this.Name = name;
		}

		// Token: 0x17000E0C RID: 3596
		// (get) Token: 0x06003A7B RID: 14971 RVA: 0x000F3765 File Offset: 0x000F1965
		// (set) Token: 0x06003A7C RID: 14972 RVA: 0x000F3780 File Offset: 0x000F1980
		public CodeAttributeDeclarationCollection CustomAttributes
		{
			get
			{
				if (this.customAttributes == null)
				{
					this.customAttributes = new CodeAttributeDeclarationCollection();
				}
				return this.customAttributes;
			}
			set
			{
				this.customAttributes = value;
			}
		}

		// Token: 0x17000E0D RID: 3597
		// (get) Token: 0x06003A7D RID: 14973 RVA: 0x000F3789 File Offset: 0x000F1989
		// (set) Token: 0x06003A7E RID: 14974 RVA: 0x000F3791 File Offset: 0x000F1991
		public FieldDirection Direction
		{
			get
			{
				return this.dir;
			}
			set
			{
				this.dir = value;
			}
		}

		// Token: 0x17000E0E RID: 3598
		// (get) Token: 0x06003A7F RID: 14975 RVA: 0x000F379A File Offset: 0x000F199A
		// (set) Token: 0x06003A80 RID: 14976 RVA: 0x000F37BA File Offset: 0x000F19BA
		public CodeTypeReference Type
		{
			get
			{
				if (this.type == null)
				{
					this.type = new CodeTypeReference("");
				}
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		// Token: 0x17000E0F RID: 3599
		// (get) Token: 0x06003A81 RID: 14977 RVA: 0x000F37C3 File Offset: 0x000F19C3
		// (set) Token: 0x06003A82 RID: 14978 RVA: 0x000F37D9 File Offset: 0x000F19D9
		public string Name
		{
			get
			{
				if (this.name != null)
				{
					return this.name;
				}
				return string.Empty;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x04002BE8 RID: 11240
		private CodeTypeReference type;

		// Token: 0x04002BE9 RID: 11241
		private string name;

		// Token: 0x04002BEA RID: 11242
		private CodeAttributeDeclarationCollection customAttributes;

		// Token: 0x04002BEB RID: 11243
		private FieldDirection dir;
	}
}
