using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections;
using System.Globalization;
using System.IO;

namespace System.Data.Design
{
	// Token: 0x02000250 RID: 592
	public class MethodSignatureGenerator
	{
		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x060016C6 RID: 5830 RVA: 0x0007D1DE File Offset: 0x0007B3DE
		// (set) Token: 0x060016C7 RID: 5831 RVA: 0x0007D1E6 File Offset: 0x0007B3E6
		public CodeDomProvider CodeProvider
		{
			get
			{
				return this.codeProvider;
			}
			set
			{
				this.codeProvider = value;
			}
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x060016C8 RID: 5832 RVA: 0x0007D1EF File Offset: 0x0007B3EF
		// (set) Token: 0x060016C9 RID: 5833 RVA: 0x0007D1F7 File Offset: 0x0007B3F7
		public Type ContainerParameterType
		{
			get
			{
				return this.containerParameterType;
			}
			set
			{
				if (value != typeof(DataSet) && value != typeof(DataTable))
				{
					throw new InternalException("Unsupported container parameter type.");
				}
				this.containerParameterType = value;
			}
		}

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x060016CA RID: 5834 RVA: 0x0007D22F File Offset: 0x0007B42F
		// (set) Token: 0x060016CB RID: 5835 RVA: 0x0007D237 File Offset: 0x0007B437
		public bool IsGetMethod
		{
			get
			{
				return this.getMethod;
			}
			set
			{
				this.getMethod = value;
			}
		}

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x060016CC RID: 5836 RVA: 0x0007D240 File Offset: 0x0007B440
		// (set) Token: 0x060016CD RID: 5837 RVA: 0x0007D248 File Offset: 0x0007B448
		public bool PagingMethod
		{
			get
			{
				return this.pagingMethod;
			}
			set
			{
				this.pagingMethod = value;
			}
		}

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x060016CE RID: 5838 RVA: 0x0007D251 File Offset: 0x0007B451
		// (set) Token: 0x060016CF RID: 5839 RVA: 0x0007D259 File Offset: 0x0007B459
		public ParameterGenerationOption ParameterOption
		{
			get
			{
				return this.parameterOption;
			}
			set
			{
				this.parameterOption = value;
			}
		}

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x060016D0 RID: 5840 RVA: 0x0007D262 File Offset: 0x0007B462
		// (set) Token: 0x060016D1 RID: 5841 RVA: 0x0007D26A File Offset: 0x0007B46A
		public string TableClassName
		{
			get
			{
				return this.tableClassName;
			}
			set
			{
				this.tableClassName = value;
			}
		}

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x060016D2 RID: 5842 RVA: 0x0007D273 File Offset: 0x0007B473
		// (set) Token: 0x060016D3 RID: 5843 RVA: 0x0007D27B File Offset: 0x0007B47B
		public string DataSetClassName
		{
			get
			{
				return this.datasetClassName;
			}
			set
			{
				this.datasetClassName = value;
			}
		}

		// Token: 0x060016D4 RID: 5844 RVA: 0x0007D284 File Offset: 0x0007B484
		public void SetDesignTableContent(string designTableContent)
		{
			DesignDataSource designDataSource = new DesignDataSource();
			StringReader textReader = new StringReader(designTableContent);
			designDataSource.ReadXmlSchema(textReader, null);
			if (designDataSource.DesignTables == null || designDataSource.DesignTables.Count != 1)
			{
				throw new InternalException("Unexpected number of sources in deserialized DataSource.");
			}
			IEnumerator enumerator = designDataSource.DesignTables.GetEnumerator();
			enumerator.MoveNext();
			this.designTable = (DesignTable)enumerator.Current;
		}

		// Token: 0x060016D5 RID: 5845 RVA: 0x0007D2EC File Offset: 0x0007B4EC
		public void SetMethodSourceContent(string methodSourceContent)
		{
			DesignDataSource designDataSource = new DesignDataSource();
			StringReader textReader = new StringReader(methodSourceContent);
			designDataSource.ReadXmlSchema(textReader, null);
			if (designDataSource.Sources == null || designDataSource.Sources.Count != 1)
			{
				throw new InternalException("Unexpected number of sources in deserialized DataSource.");
			}
			IEnumerator enumerator = designDataSource.Sources.GetEnumerator();
			enumerator.MoveNext();
			this.methodSource = (DbSource)enumerator.Current;
		}

		// Token: 0x060016D6 RID: 5846 RVA: 0x0007D354 File Offset: 0x0007B554
		public string GenerateMethodSignature()
		{
			if (this.codeProvider == null)
			{
				throw new ArgumentException("codeProvider");
			}
			if (this.methodSource == null)
			{
				throw new ArgumentException("MethodSource");
			}
			string value = null;
			CodeTypeDeclaration codeType = this.GenerateMethodWrapper(out value);
			StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
			this.codeProvider.GenerateCodeFromType(codeType, stringWriter, null);
			string text = stringWriter.GetStringBuilder().ToString();
			string[] array = text.Split(Environment.NewLine.ToCharArray());
			foreach (string text2 in array)
			{
				if (text2.Contains(value))
				{
					return text2.Trim().TrimEnd(new char[]
					{
						MethodSignatureGenerator.endOfStatement
					});
				}
			}
			return null;
		}

		// Token: 0x060016D7 RID: 5847 RVA: 0x0007D410 File Offset: 0x0007B610
		private CodeTypeDeclaration GenerateMethodWrapper(out string methodName)
		{
			CodeTypeDeclaration codeTypeDeclaration = new CodeTypeDeclaration("Wrapper");
			codeTypeDeclaration.IsInterface = true;
			CodeMemberMethod codeMemberMethod = this.GenerateMethod();
			codeTypeDeclaration.Members.Add(codeMemberMethod);
			methodName = codeMemberMethod.Name;
			return codeTypeDeclaration;
		}

		// Token: 0x060016D8 RID: 5848 RVA: 0x0007D44C File Offset: 0x0007B64C
		public CodeMemberMethod GenerateMethod()
		{
			if (this.codeProvider == null)
			{
				throw new ArgumentException("codeProvider");
			}
			if (this.methodSource == null)
			{
				throw new ArgumentException("MethodSource");
			}
			QueryGeneratorBase queryGeneratorBase;
			if (this.methodSource.QueryType == QueryType.Rowset && this.methodSource.CommandOperation == CommandOperation.Select)
			{
				queryGeneratorBase = new QueryGenerator(null);
				queryGeneratorBase.ContainerParameterTypeName = this.GetParameterTypeName();
				queryGeneratorBase.ContainerParameterName = this.GetParameterName();
				queryGeneratorBase.ContainerParameterType = this.containerParameterType;
			}
			else
			{
				queryGeneratorBase = new FunctionGenerator(null);
			}
			queryGeneratorBase.DeclarationOnly = true;
			queryGeneratorBase.CodeProvider = this.codeProvider;
			queryGeneratorBase.MethodSource = this.methodSource;
			queryGeneratorBase.MethodName = this.GetMethodName();
			queryGeneratorBase.ParameterOption = this.parameterOption;
			queryGeneratorBase.GeneratePagingMethod = this.pagingMethod;
			queryGeneratorBase.GenerateGetMethod = this.getMethod;
			return queryGeneratorBase.Generate();
		}

		// Token: 0x060016D9 RID: 5849 RVA: 0x0007D528 File Offset: 0x0007B728
		public CodeTypeDeclaration GenerateUpdatingMethods()
		{
			if (this.designTable == null)
			{
				throw new InternalException("DesignTable should not be null.");
			}
			if (StringUtil.Empty(this.datasetClassName))
			{
				throw new InternalException("DatasetClassName should not be empty.");
			}
			CodeTypeDeclaration codeTypeDeclaration = new CodeTypeDeclaration("wrapper");
			codeTypeDeclaration.IsInterface = true;
			new QueryHandler(this.codeProvider, this.designTable)
			{
				DeclarationsOnly = true
			}.AddUpdateQueriesToDataComponent(codeTypeDeclaration, this.datasetClassName, this.codeProvider);
			return codeTypeDeclaration;
		}

		// Token: 0x060016DA RID: 5850 RVA: 0x0007D59F File Offset: 0x0007B79F
		private string GetParameterName()
		{
			if (this.containerParameterType == typeof(DataTable))
			{
				return "dataTable";
			}
			return "dataSet";
		}

		// Token: 0x060016DB RID: 5851 RVA: 0x0007D5C4 File Offset: 0x0007B7C4
		private string GetParameterTypeName()
		{
			if (StringUtil.Empty(this.datasetClassName))
			{
				throw new InternalException("DatasetClassName should not be empty.");
			}
			if (!(this.containerParameterType == typeof(DataTable)))
			{
				return this.datasetClassName;
			}
			if (StringUtil.Empty(this.tableClassName))
			{
				throw new InternalException("TableClassName should not be empty.");
			}
			return CodeGenHelper.GetTypeName(this.codeProvider, this.datasetClassName, this.tableClassName);
		}

		// Token: 0x060016DC RID: 5852 RVA: 0x0007D638 File Offset: 0x0007B838
		private string GetMethodName()
		{
			if (this.methodSource.QueryType == QueryType.Rowset)
			{
				if (this.getMethod)
				{
					if (this.pagingMethod)
					{
						if (this.methodSource.GeneratorGetMethodNameForPaging != null)
						{
							return this.methodSource.GeneratorGetMethodNameForPaging;
						}
						return this.methodSource.GetMethodName + DataComponentNameHandler.PagingMethodSuffix;
					}
					else
					{
						if (this.methodSource.GeneratorGetMethodName != null)
						{
							return this.methodSource.GeneratorGetMethodName;
						}
						return this.methodSource.GetMethodName;
					}
				}
				else if (this.pagingMethod)
				{
					if (this.methodSource.GeneratorSourceNameForPaging != null)
					{
						return this.methodSource.GeneratorSourceNameForPaging;
					}
					return this.methodSource.Name + DataComponentNameHandler.PagingMethodSuffix;
				}
				else
				{
					if (this.methodSource.GeneratorSourceName != null)
					{
						return this.methodSource.GeneratorSourceName;
					}
					return this.methodSource.Name;
				}
			}
			else
			{
				if (this.methodSource.GeneratorSourceName != null)
				{
					return this.methodSource.GeneratorSourceName;
				}
				return this.methodSource.Name;
			}
		}

		// Token: 0x04000BA1 RID: 2977
		private static readonly char endOfStatement = ';';

		// Token: 0x04000BA2 RID: 2978
		private CodeDomProvider codeProvider;

		// Token: 0x04000BA3 RID: 2979
		private DbSource methodSource;

		// Token: 0x04000BA4 RID: 2980
		private Type containerParameterType = typeof(DataSet);

		// Token: 0x04000BA5 RID: 2981
		private bool pagingMethod;

		// Token: 0x04000BA6 RID: 2982
		private bool getMethod;

		// Token: 0x04000BA7 RID: 2983
		private ParameterGenerationOption parameterOption;

		// Token: 0x04000BA8 RID: 2984
		private string tableClassName;

		// Token: 0x04000BA9 RID: 2985
		private string datasetClassName;

		// Token: 0x04000BAA RID: 2986
		private DesignTable designTable;
	}
}
