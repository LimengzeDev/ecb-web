using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Reflection;

namespace System.Data.Design
{
	// Token: 0x02000267 RID: 615
	internal sealed class TableAdapterManagerGenerator
	{
		// Token: 0x060017AA RID: 6058 RVA: 0x00081CE1 File Offset: 0x0007FEE1
		internal TableAdapterManagerGenerator(TypedDataSourceCodeGenerator codeGenerator)
		{
			this.dataSourceGenerator = codeGenerator;
		}

		// Token: 0x060017AB RID: 6059 RVA: 0x00081CF0 File Offset: 0x0007FEF0
		internal CodeTypeDeclaration GenerateAdapterManager(DesignDataSource dataSource, CodeTypeDeclaration dataSourceClass)
		{
			TypeAttributes typeAttributes = TypeAttributes.Public;
			foreach (object obj in dataSource.DesignTables)
			{
				DesignTable designTable = (DesignTable)obj;
				if ((designTable.DataAccessorModifier & TypeAttributes.Public) != TypeAttributes.Public)
				{
					typeAttributes = designTable.DataAccessorModifier;
				}
			}
			CodeTypeDeclaration codeTypeDeclaration = CodeGenHelper.Class("TableAdapterManager", true, typeAttributes);
			codeTypeDeclaration.Comments.Add(CodeGenHelper.Comment("TableAdapterManager is used to coordinate TableAdapters in the dataset to enable Hierarchical Update scenarios", true));
			codeTypeDeclaration.BaseTypes.Add(CodeGenHelper.GlobalType(typeof(Component)));
			codeTypeDeclaration.CustomAttributes.Add(CodeGenHelper.AttributeDecl("System.ComponentModel.DesignerCategoryAttribute", CodeGenHelper.Str("code")));
			codeTypeDeclaration.CustomAttributes.Add(CodeGenHelper.AttributeDecl("System.ComponentModel.ToolboxItem", CodeGenHelper.Primitive(true)));
			codeTypeDeclaration.CustomAttributes.Add(CodeGenHelper.AttributeDecl("System.ComponentModel.DesignerAttribute", CodeGenHelper.Str("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")));
			codeTypeDeclaration.CustomAttributes.Add(CodeGenHelper.AttributeDecl(typeof(HelpKeywordAttribute).FullName, CodeGenHelper.Str("vs.data.TableAdapterManager")));
			TableAdapterManagerMethodGenerator tableAdapterManagerMethodGenerator = new TableAdapterManagerMethodGenerator(this.dataSourceGenerator, dataSource, dataSourceClass);
			tableAdapterManagerMethodGenerator.AddEverything(codeTypeDeclaration);
			try
			{
				CodeGenerator.ValidateIdentifiers(codeTypeDeclaration);
			}
			catch (Exception ex)
			{
			}
			return codeTypeDeclaration;
		}

		// Token: 0x04000C09 RID: 3081
		private TypedDataSourceCodeGenerator dataSourceGenerator;

		// Token: 0x04000C0A RID: 3082
		private const string adapterDesigner = "Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerDesigner";

		// Token: 0x04000C0B RID: 3083
		private const string helpKeyword = "vs.data.TableAdapterManager";
	}
}
