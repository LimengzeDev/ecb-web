using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x0200063E RID: 1598
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeMemberProperty : CodeTypeMember
	{
		// Token: 0x17000DEC RID: 3564
		// (get) Token: 0x06003A15 RID: 14869 RVA: 0x000F2DB3 File Offset: 0x000F0FB3
		// (set) Token: 0x06003A16 RID: 14870 RVA: 0x000F2DBB File Offset: 0x000F0FBB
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

		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x06003A17 RID: 14871 RVA: 0x000F2DC4 File Offset: 0x000F0FC4
		public CodeTypeReferenceCollection ImplementationTypes
		{
			get
			{
				if (this.implementationTypes == null)
				{
					this.implementationTypes = new CodeTypeReferenceCollection();
				}
				return this.implementationTypes;
			}
		}

		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x06003A18 RID: 14872 RVA: 0x000F2DDF File Offset: 0x000F0FDF
		// (set) Token: 0x06003A19 RID: 14873 RVA: 0x000F2DFF File Offset: 0x000F0FFF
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

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x06003A1A RID: 14874 RVA: 0x000F2E08 File Offset: 0x000F1008
		// (set) Token: 0x06003A1B RID: 14875 RVA: 0x000F2E22 File Offset: 0x000F1022
		public bool HasGet
		{
			get
			{
				return this.hasGet || this.getStatements.Count > 0;
			}
			set
			{
				this.hasGet = value;
				if (!value)
				{
					this.getStatements.Clear();
				}
			}
		}

		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x06003A1C RID: 14876 RVA: 0x000F2E39 File Offset: 0x000F1039
		// (set) Token: 0x06003A1D RID: 14877 RVA: 0x000F2E53 File Offset: 0x000F1053
		public bool HasSet
		{
			get
			{
				return this.hasSet || this.setStatements.Count > 0;
			}
			set
			{
				this.hasSet = value;
				if (!value)
				{
					this.setStatements.Clear();
				}
			}
		}

		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x06003A1E RID: 14878 RVA: 0x000F2E6A File Offset: 0x000F106A
		public CodeStatementCollection GetStatements
		{
			get
			{
				return this.getStatements;
			}
		}

		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x06003A1F RID: 14879 RVA: 0x000F2E72 File Offset: 0x000F1072
		public CodeStatementCollection SetStatements
		{
			get
			{
				return this.setStatements;
			}
		}

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x06003A20 RID: 14880 RVA: 0x000F2E7A File Offset: 0x000F107A
		public CodeParameterDeclarationExpressionCollection Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x04002BC7 RID: 11207
		private CodeTypeReference type;

		// Token: 0x04002BC8 RID: 11208
		private CodeParameterDeclarationExpressionCollection parameters = new CodeParameterDeclarationExpressionCollection();

		// Token: 0x04002BC9 RID: 11209
		private bool hasGet;

		// Token: 0x04002BCA RID: 11210
		private bool hasSet;

		// Token: 0x04002BCB RID: 11211
		private CodeStatementCollection getStatements = new CodeStatementCollection();

		// Token: 0x04002BCC RID: 11212
		private CodeStatementCollection setStatements = new CodeStatementCollection();

		// Token: 0x04002BCD RID: 11213
		private CodeTypeReference privateImplements;

		// Token: 0x04002BCE RID: 11214
		private CodeTypeReferenceCollection implementationTypes;
	}
}
