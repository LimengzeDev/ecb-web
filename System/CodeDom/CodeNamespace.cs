using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.CodeDom
{
	// Token: 0x02000642 RID: 1602
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeNamespace : CodeObject
	{
		// Token: 0x1400006D RID: 109
		// (add) Token: 0x06003A34 RID: 14900 RVA: 0x000F2FF8 File Offset: 0x000F11F8
		// (remove) Token: 0x06003A35 RID: 14901 RVA: 0x000F3030 File Offset: 0x000F1230
		public event EventHandler PopulateComments;

		// Token: 0x1400006E RID: 110
		// (add) Token: 0x06003A36 RID: 14902 RVA: 0x000F3068 File Offset: 0x000F1268
		// (remove) Token: 0x06003A37 RID: 14903 RVA: 0x000F30A0 File Offset: 0x000F12A0
		public event EventHandler PopulateImports;

		// Token: 0x1400006F RID: 111
		// (add) Token: 0x06003A38 RID: 14904 RVA: 0x000F30D8 File Offset: 0x000F12D8
		// (remove) Token: 0x06003A39 RID: 14905 RVA: 0x000F3110 File Offset: 0x000F1310
		public event EventHandler PopulateTypes;

		// Token: 0x06003A3A RID: 14906 RVA: 0x000F3145 File Offset: 0x000F1345
		public CodeNamespace()
		{
		}

		// Token: 0x06003A3B RID: 14907 RVA: 0x000F3179 File Offset: 0x000F1379
		public CodeNamespace(string name)
		{
			this.Name = name;
		}

		// Token: 0x06003A3C RID: 14908 RVA: 0x000F31B4 File Offset: 0x000F13B4
		private CodeNamespace(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x06003A3D RID: 14909 RVA: 0x000F31E8 File Offset: 0x000F13E8
		public CodeTypeDeclarationCollection Types
		{
			get
			{
				if ((this.populated & 4) == 0)
				{
					this.populated |= 4;
					if (this.PopulateTypes != null)
					{
						this.PopulateTypes(this, EventArgs.Empty);
					}
				}
				return this.classes;
			}
		}

		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x06003A3E RID: 14910 RVA: 0x000F3221 File Offset: 0x000F1421
		public CodeNamespaceImportCollection Imports
		{
			get
			{
				if ((this.populated & 1) == 0)
				{
					this.populated |= 1;
					if (this.PopulateImports != null)
					{
						this.PopulateImports(this, EventArgs.Empty);
					}
				}
				return this.imports;
			}
		}

		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x06003A3F RID: 14911 RVA: 0x000F325A File Offset: 0x000F145A
		// (set) Token: 0x06003A40 RID: 14912 RVA: 0x000F3270 File Offset: 0x000F1470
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

		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x06003A41 RID: 14913 RVA: 0x000F3279 File Offset: 0x000F1479
		public CodeCommentStatementCollection Comments
		{
			get
			{
				if ((this.populated & 2) == 0)
				{
					this.populated |= 2;
					if (this.PopulateComments != null)
					{
						this.PopulateComments(this, EventArgs.Empty);
					}
				}
				return this.comments;
			}
		}

		// Token: 0x04002BD5 RID: 11221
		private string name;

		// Token: 0x04002BD6 RID: 11222
		private CodeNamespaceImportCollection imports = new CodeNamespaceImportCollection();

		// Token: 0x04002BD7 RID: 11223
		private CodeCommentStatementCollection comments = new CodeCommentStatementCollection();

		// Token: 0x04002BD8 RID: 11224
		private CodeTypeDeclarationCollection classes = new CodeTypeDeclarationCollection();

		// Token: 0x04002BD9 RID: 11225
		private CodeNamespaceCollection namespaces = new CodeNamespaceCollection();

		// Token: 0x04002BDA RID: 11226
		private int populated;

		// Token: 0x04002BDB RID: 11227
		private const int ImportsCollection = 1;

		// Token: 0x04002BDC RID: 11228
		private const int CommentsCollection = 2;

		// Token: 0x04002BDD RID: 11229
		private const int TypesCollection = 4;
	}
}
