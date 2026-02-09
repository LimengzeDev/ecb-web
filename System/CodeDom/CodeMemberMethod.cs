using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.CodeDom
{
	// Token: 0x0200063D RID: 1597
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeMemberMethod : CodeTypeMember
	{
		// Token: 0x1400006A RID: 106
		// (add) Token: 0x06003A05 RID: 14853 RVA: 0x000F2B04 File Offset: 0x000F0D04
		// (remove) Token: 0x06003A06 RID: 14854 RVA: 0x000F2B3C File Offset: 0x000F0D3C
		public event EventHandler PopulateParameters;

		// Token: 0x1400006B RID: 107
		// (add) Token: 0x06003A07 RID: 14855 RVA: 0x000F2B74 File Offset: 0x000F0D74
		// (remove) Token: 0x06003A08 RID: 14856 RVA: 0x000F2BAC File Offset: 0x000F0DAC
		public event EventHandler PopulateStatements;

		// Token: 0x1400006C RID: 108
		// (add) Token: 0x06003A09 RID: 14857 RVA: 0x000F2BE4 File Offset: 0x000F0DE4
		// (remove) Token: 0x06003A0A RID: 14858 RVA: 0x000F2C1C File Offset: 0x000F0E1C
		public event EventHandler PopulateImplementationTypes;

		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x06003A0B RID: 14859 RVA: 0x000F2C51 File Offset: 0x000F0E51
		// (set) Token: 0x06003A0C RID: 14860 RVA: 0x000F2C7B File Offset: 0x000F0E7B
		public CodeTypeReference ReturnType
		{
			get
			{
				if (this.returnType == null)
				{
					this.returnType = new CodeTypeReference(typeof(void).FullName);
				}
				return this.returnType;
			}
			set
			{
				this.returnType = value;
			}
		}

		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x06003A0D RID: 14861 RVA: 0x000F2C84 File Offset: 0x000F0E84
		public CodeStatementCollection Statements
		{
			get
			{
				if ((this.populated & 2) == 0)
				{
					this.populated |= 2;
					if (this.PopulateStatements != null)
					{
						this.PopulateStatements(this, EventArgs.Empty);
					}
				}
				return this.statements;
			}
		}

		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x06003A0E RID: 14862 RVA: 0x000F2CBD File Offset: 0x000F0EBD
		public CodeParameterDeclarationExpressionCollection Parameters
		{
			get
			{
				if ((this.populated & 1) == 0)
				{
					this.populated |= 1;
					if (this.PopulateParameters != null)
					{
						this.PopulateParameters(this, EventArgs.Empty);
					}
				}
				return this.parameters;
			}
		}

		// Token: 0x17000DE8 RID: 3560
		// (get) Token: 0x06003A0F RID: 14863 RVA: 0x000F2CF6 File Offset: 0x000F0EF6
		// (set) Token: 0x06003A10 RID: 14864 RVA: 0x000F2CFE File Offset: 0x000F0EFE
		public CodeTypeReference PrivateImplementationType
		{
			get
			{
				return this.privateImplements;
			}
			set
			{
				this.privateImplements = value;
			}
		}

		// Token: 0x17000DE9 RID: 3561
		// (get) Token: 0x06003A11 RID: 14865 RVA: 0x000F2D08 File Offset: 0x000F0F08
		public CodeTypeReferenceCollection ImplementationTypes
		{
			get
			{
				if (this.implementationTypes == null)
				{
					this.implementationTypes = new CodeTypeReferenceCollection();
				}
				if ((this.populated & 4) == 0)
				{
					this.populated |= 4;
					if (this.PopulateImplementationTypes != null)
					{
						this.PopulateImplementationTypes(this, EventArgs.Empty);
					}
				}
				return this.implementationTypes;
			}
		}

		// Token: 0x17000DEA RID: 3562
		// (get) Token: 0x06003A12 RID: 14866 RVA: 0x000F2D5F File Offset: 0x000F0F5F
		public CodeAttributeDeclarationCollection ReturnTypeCustomAttributes
		{
			get
			{
				if (this.returnAttributes == null)
				{
					this.returnAttributes = new CodeAttributeDeclarationCollection();
				}
				return this.returnAttributes;
			}
		}

		// Token: 0x17000DEB RID: 3563
		// (get) Token: 0x06003A13 RID: 14867 RVA: 0x000F2D7A File Offset: 0x000F0F7A
		[ComVisible(false)]
		public CodeTypeParameterCollection TypeParameters
		{
			get
			{
				if (this.typeParameters == null)
				{
					this.typeParameters = new CodeTypeParameterCollection();
				}
				return this.typeParameters;
			}
		}

		// Token: 0x04002BB9 RID: 11193
		private CodeParameterDeclarationExpressionCollection parameters = new CodeParameterDeclarationExpressionCollection();

		// Token: 0x04002BBA RID: 11194
		private CodeStatementCollection statements = new CodeStatementCollection();

		// Token: 0x04002BBB RID: 11195
		private CodeTypeReference returnType;

		// Token: 0x04002BBC RID: 11196
		private CodeTypeReference privateImplements;

		// Token: 0x04002BBD RID: 11197
		private CodeTypeReferenceCollection implementationTypes;

		// Token: 0x04002BBE RID: 11198
		private CodeAttributeDeclarationCollection returnAttributes;

		// Token: 0x04002BBF RID: 11199
		[OptionalField]
		private CodeTypeParameterCollection typeParameters;

		// Token: 0x04002BC0 RID: 11200
		private int populated;

		// Token: 0x04002BC1 RID: 11201
		private const int ParametersCollection = 1;

		// Token: 0x04002BC2 RID: 11202
		private const int StatementsCollection = 2;

		// Token: 0x04002BC3 RID: 11203
		private const int ImplTypesCollection = 4;
	}
}
