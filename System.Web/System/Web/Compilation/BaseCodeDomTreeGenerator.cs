using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web.Configuration;
using System.Web.Hosting;
using System.Web.Profile;
using System.Web.UI;
using System.Web.Util;
using Microsoft.VisualBasic;

namespace System.Web.Compilation
{
	// Token: 0x020007FA RID: 2042
	internal abstract class BaseCodeDomTreeGenerator
	{
		// Token: 0x17001BB1 RID: 7089
		// (get) Token: 0x06006167 RID: 24935 RVA: 0x00150AFF File Offset: 0x0014ECFF
		private TemplateParser Parser
		{
			get
			{
				return this._parser;
			}
		}

		// Token: 0x06006168 RID: 24936 RVA: 0x00150B07 File Offset: 0x0014ED07
		internal void SetDesignerMode()
		{
			this._designerMode = true;
		}

		// Token: 0x17001BB2 RID: 7090
		// (get) Token: 0x06006169 RID: 24937 RVA: 0x00150B10 File Offset: 0x0014ED10
		internal IDictionary LinePragmasTable
		{
			get
			{
				return this._linePragmasTable;
			}
		}

		// Token: 0x0600616A RID: 24938 RVA: 0x00150B18 File Offset: 0x0014ED18
		static BaseCodeDomTreeGenerator()
		{
			CompilationSection compilationAppConfig = MTConfigUtil.GetCompilationAppConfig();
			BaseCodeDomTreeGenerator._urlLinePragmas = compilationAppConfig.UrlLinePragmas;
		}

		// Token: 0x0600616B RID: 24939 RVA: 0x00150B38 File Offset: 0x0014ED38
		internal CodeCompileUnit GetCodeDomTree(CodeDomProvider codeDomProvider, StringResourceBuilder stringResourceBuilder, VirtualPath virtualPath)
		{
			this._codeDomProvider = codeDomProvider;
			this._stringResourceBuilder = stringResourceBuilder;
			this._virtualPath = virtualPath;
			if (!this.BuildSourceDataTree())
			{
				return null;
			}
			if (this.Parser.RootBuilder != null)
			{
				this.Parser.RootBuilder.OnCodeGenerationComplete();
			}
			return this._codeCompileUnit;
		}

		// Token: 0x17001BB3 RID: 7091
		// (get) Token: 0x0600616C RID: 24940 RVA: 0x00150B87 File Offset: 0x0014ED87
		protected CompilerParameters CompilParams
		{
			get
			{
				return this._compilParams;
			}
		}

		// Token: 0x0600616D RID: 24941 RVA: 0x00150B8F File Offset: 0x0014ED8F
		internal string GetInstantiatableFullTypeName()
		{
			if (this.PrecompilingForUpdatableDeployment)
			{
				return null;
			}
			return Util.MakeFullTypeName(this._sourceDataNamespace.Name, this._sourceDataClass.Name);
		}

		// Token: 0x0600616E RID: 24942 RVA: 0x00150BB6 File Offset: 0x0014EDB6
		internal string GetIntermediateFullTypeName()
		{
			return Util.MakeFullTypeName(this.Parser.BaseTypeNamespace, this._intermediateClass.Name);
		}

		// Token: 0x0600616F RID: 24943 RVA: 0x00150BD3 File Offset: 0x0014EDD3
		protected BaseCodeDomTreeGenerator(TemplateParser parser)
		{
			this._parser = parser;
		}

		// Token: 0x06006170 RID: 24944 RVA: 0x00150BEC File Offset: 0x0014EDEC
		protected void ApplyEditorBrowsableCustomAttribute(CodeTypeMember member)
		{
			CodeAttributeDeclaration codeAttributeDeclaration = new CodeAttributeDeclaration();
			codeAttributeDeclaration.Name = typeof(EditorBrowsableAttribute).FullName;
			codeAttributeDeclaration.Arguments.Add(new CodeAttributeArgument(new CodeFieldReferenceExpression(new CodeTypeReferenceExpression(typeof(EditorBrowsableState)), "Never")));
			member.CustomAttributes.Add(codeAttributeDeclaration);
		}

		// Token: 0x06006171 RID: 24945 RVA: 0x00150C4C File Offset: 0x0014EE4C
		protected virtual string GetGeneratedClassName()
		{
			if (this.Parser.GeneratedClassName != null)
			{
				return this.Parser.GeneratedClassName;
			}
			string text = this._virtualPath.FileName;
			string appRelativeVirtualPathStringOrNull = this._virtualPath.Parent.AppRelativeVirtualPathStringOrNull;
			if (appRelativeVirtualPathStringOrNull != null)
			{
				text = appRelativeVirtualPathStringOrNull.Substring(2) + text;
			}
			text = Util.MakeValidTypeNameFromString(text);
			text = text.ToLowerInvariant();
			string s = (this.Parser.BaseTypeName != null) ? this.Parser.BaseTypeName : this.Parser.BaseType.Name;
			if (StringUtil.EqualsIgnoreCase(text, s))
			{
				text = "_" + text;
			}
			return text;
		}

		// Token: 0x06006172 RID: 24946 RVA: 0x00150CEF File Offset: 0x0014EEEF
		internal static bool IsAspNetNamespace(string ns)
		{
			return ns == "ASP";
		}

		// Token: 0x17001BB4 RID: 7092
		// (get) Token: 0x06006173 RID: 24947 RVA: 0x00150CFC File Offset: 0x0014EEFC
		private bool PrecompilingForUpdatableDeployment
		{
			get
			{
				return !this.IsGlobalAsaxGenerator && BuildManager.PrecompilingForUpdatableDeployment;
			}
		}

		// Token: 0x06006174 RID: 24948 RVA: 0x00150D10 File Offset: 0x0014EF10
		private bool BuildSourceDataTree()
		{
			this._compilParams = this.Parser.CompilParams;
			this._codeCompileUnit = new CodeCompileUnit();
			this._codeCompileUnit.UserData["AllowLateBound"] = !this.Parser.FStrict;
			this._codeCompileUnit.UserData["RequireVariableDeclaration"] = this.Parser.FExplicit;
			this._usingVJSCompiler = (this._codeDomProvider.FileExtension == ".jsl");
			this._sourceDataNamespace = new CodeNamespace(this.Parser.GeneratedNamespace);
			string generatedClassName = this.GetGeneratedClassName();
			if (this.Parser.BaseTypeName != null)
			{
				CodeNamespace codeNamespace = new CodeNamespace(this.Parser.BaseTypeNamespace);
				this._codeCompileUnit.Namespaces.Add(codeNamespace);
				this._intermediateClass = new CodeTypeDeclaration(this.Parser.BaseTypeName);
				if (this._designerMode)
				{
					this._intermediateClass.UserData["BaseClassDefinition"] = this.Parser.DefaultBaseType;
				}
				else
				{
					this._intermediateClass.UserData["BaseClassDefinition"] = this.Parser.BaseType;
				}
				codeNamespace.Types.Add(this._intermediateClass);
				this._intermediateClass.IsPartial = true;
				if (!this.PrecompilingForUpdatableDeployment)
				{
					this._sourceDataClass = new CodeTypeDeclaration(generatedClassName);
					this._sourceDataClass.BaseTypes.Add(CodeDomUtility.BuildGlobalCodeTypeReference(Util.MakeFullTypeName(this.Parser.BaseTypeNamespace, this.Parser.BaseTypeName)));
					this._sourceDataNamespace.Types.Add(this._sourceDataClass);
				}
			}
			else
			{
				this._intermediateClass = new CodeTypeDeclaration(generatedClassName);
				this._intermediateClass.BaseTypes.Add(CodeDomUtility.BuildGlobalCodeTypeReference(this.Parser.BaseType));
				this._sourceDataNamespace.Types.Add(this._intermediateClass);
				this._sourceDataClass = this._intermediateClass;
			}
			this._codeCompileUnit.Namespaces.Add(this._sourceDataNamespace);
			if (this.PrecompilingForUpdatableDeployment && this.Parser.CodeFileVirtualPath == null)
			{
				return false;
			}
			this.GenerateClassAttributes();
			if (this._codeDomProvider is VBCodeProvider)
			{
				this._sourceDataNamespace.Imports.Add(new CodeNamespaceImport("Microsoft.VisualBasic"));
			}
			if (this.Parser.NamespaceEntries != null)
			{
				foreach (object obj in this.Parser.NamespaceEntries.Values)
				{
					NamespaceEntry namespaceEntry = (NamespaceEntry)obj;
					CodeLinePragma linePragma;
					if (namespaceEntry.VirtualPath != null)
					{
						linePragma = this.CreateCodeLinePragma(namespaceEntry.VirtualPath, namespaceEntry.Line);
					}
					else
					{
						linePragma = null;
					}
					CodeNamespaceImport codeNamespaceImport = new CodeNamespaceImport(namespaceEntry.Namespace);
					codeNamespaceImport.LinePragma = linePragma;
					this._sourceDataNamespace.Imports.Add(codeNamespaceImport);
				}
			}
			if (this._sourceDataClass != null)
			{
				string typeName = Util.MakeFullTypeName(this._sourceDataNamespace.Name, this._sourceDataClass.Name);
				CodeTypeReference type = CodeDomUtility.BuildGlobalCodeTypeReference(typeName);
				this._classTypeExpr = new CodeTypeReferenceExpression(type);
			}
			this.GenerateInterfaces();
			this.BuildMiscClassMembers();
			if (!this._designerMode && this._sourceDataClass != null)
			{
				this._ctor = new CodeConstructor();
				this.AddDebuggerNonUserCodeAttribute(this._ctor);
				this._sourceDataClass.Members.Add(this._ctor);
				this._ctor.Attributes &= (MemberAttributes)(-61441);
				this._ctor.Attributes |= MemberAttributes.Public;
				this.BuildDefaultConstructor();
			}
			return true;
		}

		// Token: 0x06006175 RID: 24949 RVA: 0x001510E8 File Offset: 0x0014F2E8
		private void SetInitMethod()
		{
			if (BinaryCompatibility.Current.TargetsAtLeastFramework472)
			{
				if (this.Parser.BaseType.GetConstructors(BindingFlags.Instance | BindingFlags.Public).Any((ConstructorInfo c) => c.GetParameters().Length != 0))
				{
					CodeMemberMethod codeMemberMethod = new CodeMemberMethod();
					this.AddDebuggerNonUserCodeAttribute(codeMemberMethod);
					codeMemberMethod.Name = "__Init";
					codeMemberMethod.Attributes = (MemberAttributes)20482;
					codeMemberMethod.ReturnType = new CodeTypeReference(typeof(void));
					if (this.Parser.BaseType.GetConstructor(Type.EmptyTypes) != null)
					{
						this._ctor.Statements.Add(BaseCodeDomTreeGenerator.CreateInitInvoke());
					}
					else
					{
						this._sourceDataClass.Members.Remove(this._ctor);
					}
					this._sourceDataClass.Members.Add(codeMemberMethod);
					this._initMethod = codeMemberMethod;
				}
			}
		}

		// Token: 0x17001BB5 RID: 7093
		// (get) Token: 0x06006176 RID: 24950 RVA: 0x001511DB File Offset: 0x0014F3DB
		protected CodeMemberMethod InitMethod
		{
			get
			{
				if (!this._initMethodSet)
				{
					this.SetInitMethod();
					this._initMethodSet = true;
				}
				return this._initMethod ?? this._ctor;
			}
		}

		// Token: 0x06006177 RID: 24951 RVA: 0x00151204 File Offset: 0x0014F404
		protected static CodeMethodInvokeExpression CreateInitInvoke()
		{
			return new CodeMethodInvokeExpression
			{
				Method = 
				{
					TargetObject = new CodeThisReferenceExpression(),
					MethodName = "__Init"
				}
			};
		}

		// Token: 0x06006178 RID: 24952 RVA: 0x00151238 File Offset: 0x0014F438
		protected virtual void GenerateClassAttributes()
		{
			if (this.CompilParams.IncludeDebugInformation && this._sourceDataClass != null)
			{
				CodeAttributeDeclaration value = new CodeAttributeDeclaration("System.Runtime.CompilerServices.CompilerGlobalScopeAttribute");
				this._sourceDataClass.CustomAttributes.Add(value);
			}
		}

		// Token: 0x06006179 RID: 24953 RVA: 0x00151278 File Offset: 0x0014F478
		protected virtual void GenerateInterfaces()
		{
			if (this.Parser.ImplementedInterfaces != null)
			{
				foreach (object obj in this.Parser.ImplementedInterfaces)
				{
					Type type = (Type)obj;
					this._intermediateClass.BaseTypes.Add(new CodeTypeReference(type));
				}
			}
		}

		// Token: 0x0600617A RID: 24954 RVA: 0x00003A85 File Offset: 0x00001C85
		protected virtual void BuildInitStatements(CodeStatementCollection trueStatements, CodeStatementCollection topLevelStatements)
		{
		}

		// Token: 0x0600617B RID: 24955 RVA: 0x001512F4 File Offset: 0x0014F4F4
		protected virtual void BuildDefaultConstructor()
		{
			CodeMemberField codeMemberField = new CodeMemberField(typeof(bool), "__initialized");
			codeMemberField.Attributes |= MemberAttributes.Static;
			this._sourceDataClass.Members.Add(codeMemberField);
			CodeConditionStatement codeConditionStatement = new CodeConditionStatement();
			codeConditionStatement.Condition = new CodeBinaryOperatorExpression(new CodeFieldReferenceExpression(this._classTypeExpr, "__initialized"), CodeBinaryOperatorType.ValueEquality, new CodePrimitiveExpression(false));
			this.BuildInitStatements(codeConditionStatement.TrueStatements, this.InitMethod.Statements);
			codeConditionStatement.TrueStatements.Add(new CodeAssignStatement(new CodeFieldReferenceExpression(this._classTypeExpr, "__initialized"), new CodePrimitiveExpression(true)));
			this.InitMethod.Statements.Add(codeConditionStatement);
		}

		// Token: 0x0600617C RID: 24956 RVA: 0x001513B8 File Offset: 0x0014F5B8
		protected virtual void BuildMiscClassMembers()
		{
			if (this.NeedProfileProperty)
			{
				this.BuildProfileProperty();
			}
			if (this._sourceDataClass == null)
			{
				return;
			}
			this.BuildApplicationObjectProperties();
			this.BuildSessionObjectProperties();
			this.BuildPageObjectProperties();
			foreach (object obj in this.Parser.ScriptList)
			{
				ScriptBlockData scriptBlockData = (ScriptBlockData)obj;
				string text = scriptBlockData.Script;
				text = text.PadLeft(text.Length + scriptBlockData.Column - 1);
				CodeSnippetTypeMember codeSnippetTypeMember = new CodeSnippetTypeMember(text);
				codeSnippetTypeMember.LinePragma = this.CreateCodeLinePragma(scriptBlockData.VirtualPath, scriptBlockData.Line, scriptBlockData.Column, scriptBlockData.Column, scriptBlockData.Script.Length, false);
				this._sourceDataClass.Members.Add(codeSnippetTypeMember);
			}
		}

		// Token: 0x0600617D RID: 24957 RVA: 0x001514A4 File Offset: 0x0014F6A4
		private void BuildProfileProperty()
		{
			if (!ProfileManager.Enabled)
			{
				return;
			}
			string profileClassName = ProfileBase.GetProfileClassName();
			CodeMemberProperty codeMemberProperty = new CodeMemberProperty();
			codeMemberProperty.Attributes &= (MemberAttributes)(-61441);
			codeMemberProperty.Attributes &= (MemberAttributes)(-16);
			codeMemberProperty.Attributes |= (MemberAttributes)12290;
			codeMemberProperty.Name = "Profile";
			if (this._designerMode)
			{
				this.ApplyEditorBrowsableCustomAttribute(codeMemberProperty);
			}
			codeMemberProperty.Type = new CodeTypeReference(profileClassName);
			CodePropertyReferenceExpression codePropertyReferenceExpression = new CodePropertyReferenceExpression(new CodeThisReferenceExpression(), "Context");
			codePropertyReferenceExpression = new CodePropertyReferenceExpression(codePropertyReferenceExpression, "Profile");
			codeMemberProperty.GetStatements.Add(new CodeMethodReturnStatement(new CodeCastExpression(profileClassName, codePropertyReferenceExpression)));
			this._intermediateClass.Members.Add(codeMemberProperty);
		}

		// Token: 0x17001BB6 RID: 7094
		// (get) Token: 0x0600617E RID: 24958 RVA: 0x000098C3 File Offset: 0x00007AC3
		protected virtual bool NeedProfileProperty
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600617F RID: 24959 RVA: 0x00151564 File Offset: 0x0014F764
		protected void BuildAccessorProperty(string propName, CodeFieldReferenceExpression fieldRef, Type propType, MemberAttributes attributes, CodeAttributeDeclarationCollection attrDeclarations)
		{
			CodeMemberProperty codeMemberProperty = new CodeMemberProperty();
			codeMemberProperty.Attributes = attributes;
			codeMemberProperty.Name = propName;
			codeMemberProperty.Type = new CodeTypeReference(propType);
			codeMemberProperty.GetStatements.Add(new CodeMethodReturnStatement(fieldRef));
			codeMemberProperty.SetStatements.Add(new CodeAssignStatement(fieldRef, new CodePropertySetValueReferenceExpression()));
			if (attrDeclarations != null)
			{
				codeMemberProperty.CustomAttributes = attrDeclarations;
			}
			this._sourceDataClass.Members.Add(codeMemberProperty);
		}

		// Token: 0x06006180 RID: 24960 RVA: 0x001515DC File Offset: 0x0014F7DC
		protected void BuildFieldAndAccessorProperty(string propName, string fieldName, Type propType, bool fStatic, CodeAttributeDeclarationCollection attrDeclarations)
		{
			CodeMemberField codeMemberField = new CodeMemberField(propType, fieldName);
			if (fStatic)
			{
				codeMemberField.Attributes |= MemberAttributes.Static;
			}
			this._sourceDataClass.Members.Add(codeMemberField);
			CodeFieldReferenceExpression fieldRef = new CodeFieldReferenceExpression(new CodeThisReferenceExpression(), fieldName);
			this.BuildAccessorProperty(propName, fieldRef, propType, MemberAttributes.Public, attrDeclarations);
		}

		// Token: 0x06006181 RID: 24961 RVA: 0x00151634 File Offset: 0x0014F834
		private void BuildInjectedGetPropertyMethod(string propName, Type propType, CodeExpression propertyInitExpression, bool fPublicProp)
		{
			string text = "cached" + propName;
			CodeExpression codeExpression = new CodeFieldReferenceExpression(new CodeThisReferenceExpression(), text);
			this._sourceDataClass.Members.Add(new CodeMemberField(propType, text));
			CodeMemberProperty codeMemberProperty = new CodeMemberProperty();
			if (fPublicProp)
			{
				codeMemberProperty.Attributes &= (MemberAttributes)(-61441);
				codeMemberProperty.Attributes |= MemberAttributes.Public;
			}
			codeMemberProperty.Name = propName;
			codeMemberProperty.Type = new CodeTypeReference(propType);
			CodeConditionStatement codeConditionStatement = new CodeConditionStatement();
			codeConditionStatement.Condition = new CodeBinaryOperatorExpression(codeExpression, CodeBinaryOperatorType.IdentityEquality, new CodePrimitiveExpression(null));
			codeConditionStatement.TrueStatements.Add(new CodeAssignStatement(codeExpression, propertyInitExpression));
			codeMemberProperty.GetStatements.Add(codeConditionStatement);
			codeMemberProperty.GetStatements.Add(new CodeMethodReturnStatement(codeExpression));
			this._sourceDataClass.Members.Add(codeMemberProperty);
		}

		// Token: 0x06006182 RID: 24962 RVA: 0x00151710 File Offset: 0x0014F910
		private void BuildObjectPropertiesHelper(IDictionary objects, bool useApplicationState)
		{
			IDictionaryEnumerator enumerator = objects.GetEnumerator();
			while (enumerator.MoveNext())
			{
				HttpStaticObjectsEntry httpStaticObjectsEntry = (HttpStaticObjectsEntry)enumerator.Value;
				CodePropertyReferenceExpression targetObject = new CodePropertyReferenceExpression(new CodePropertyReferenceExpression(new CodeThisReferenceExpression(), useApplicationState ? "Application" : "Session"), "StaticObjects");
				CodeMethodInvokeExpression codeMethodInvokeExpression = new CodeMethodInvokeExpression(targetObject, "GetObject", new CodeExpression[0]);
				codeMethodInvokeExpression.Parameters.Add(new CodePrimitiveExpression(httpStaticObjectsEntry.Name));
				Type declaredType = httpStaticObjectsEntry.DeclaredType;
				if (useApplicationState)
				{
					this.BuildInjectedGetPropertyMethod(httpStaticObjectsEntry.Name, declaredType, new CodeCastExpression(declaredType, codeMethodInvokeExpression), false);
				}
				else
				{
					CodeMemberProperty codeMemberProperty = new CodeMemberProperty();
					codeMemberProperty.Name = httpStaticObjectsEntry.Name;
					codeMemberProperty.Type = new CodeTypeReference(declaredType);
					codeMemberProperty.GetStatements.Add(new CodeMethodReturnStatement(new CodeCastExpression(declaredType, codeMethodInvokeExpression)));
					this._sourceDataClass.Members.Add(codeMemberProperty);
				}
			}
		}

		// Token: 0x06006183 RID: 24963 RVA: 0x00151800 File Offset: 0x0014FA00
		private void BuildApplicationObjectProperties()
		{
			if (this.Parser.ApplicationObjects != null)
			{
				this.BuildObjectPropertiesHelper(this.Parser.ApplicationObjects.Objects, true);
			}
		}

		// Token: 0x06006184 RID: 24964 RVA: 0x00151826 File Offset: 0x0014FA26
		private void BuildSessionObjectProperties()
		{
			if (this.Parser.SessionObjects != null)
			{
				this.BuildObjectPropertiesHelper(this.Parser.SessionObjects.Objects, false);
			}
		}

		// Token: 0x17001BB7 RID: 7095
		// (get) Token: 0x06006185 RID: 24965 RVA: 0x0000782E File Offset: 0x00005A2E
		protected virtual bool IsGlobalAsaxGenerator
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06006186 RID: 24966 RVA: 0x0015184C File Offset: 0x0014FA4C
		private void BuildPageObjectProperties()
		{
			if (this.Parser.PageObjectList == null)
			{
				return;
			}
			foreach (object obj in this.Parser.PageObjectList)
			{
				ObjectTagBuilder objectTagBuilder = (ObjectTagBuilder)obj;
				CodeExpression propertyInitExpression;
				if (objectTagBuilder.Progid != null)
				{
					propertyInitExpression = new CodeMethodInvokeExpression
					{
						Method = 
						{
							TargetObject = new CodePropertyReferenceExpression(new CodeThisReferenceExpression(), "Server"),
							MethodName = "CreateObject"
						},
						Parameters = 
						{
							new CodePrimitiveExpression(objectTagBuilder.Progid)
						}
					};
				}
				else if (objectTagBuilder.Clsid != null)
				{
					propertyInitExpression = new CodeMethodInvokeExpression
					{
						Method = 
						{
							TargetObject = new CodePropertyReferenceExpression(new CodeThisReferenceExpression(), "Server"),
							MethodName = "CreateObjectFromClsid"
						},
						Parameters = 
						{
							new CodePrimitiveExpression(objectTagBuilder.Clsid)
						}
					};
				}
				else
				{
					propertyInitExpression = new CodeObjectCreateExpression(objectTagBuilder.ObjectType, new CodeExpression[0]);
				}
				this.BuildInjectedGetPropertyMethod(objectTagBuilder.ID, objectTagBuilder.DeclaredType, propertyInitExpression, this.IsGlobalAsaxGenerator);
			}
		}

		// Token: 0x06006187 RID: 24967 RVA: 0x00151990 File Offset: 0x0014FB90
		protected CodeLinePragma CreateCodeLinePragma(ControlBuilder builder)
		{
			string pageVirtualPath = builder.PageVirtualPath;
			int line = builder.Line;
			int num = 1;
			int generatedColumn = 1;
			int codeLength = -1;
			CodeBlockBuilder codeBlockBuilder = builder as CodeBlockBuilder;
			if (codeBlockBuilder != null)
			{
				num = codeBlockBuilder.Column;
				codeLength = codeBlockBuilder.Content.Length;
				if (codeBlockBuilder.BlockType == CodeBlockType.Code)
				{
					generatedColumn = num;
				}
				else
				{
					generatedColumn = "__o".Length + BaseCodeDomTreeGenerator.GetGeneratedColumnOffset(this._codeDomProvider);
				}
			}
			return this.CreateCodeLinePragma(pageVirtualPath, line, num, generatedColumn, codeLength);
		}

		// Token: 0x06006188 RID: 24968 RVA: 0x00151A04 File Offset: 0x0014FC04
		internal static int GetGeneratedColumnOffset(CodeDomProvider codeDomProvider)
		{
			object obj = null;
			if (BaseCodeDomTreeGenerator._generatedColumnOffsetDictionary == null)
			{
				BaseCodeDomTreeGenerator._generatedColumnOffsetDictionary = new ListDictionary();
			}
			else
			{
				obj = BaseCodeDomTreeGenerator._generatedColumnOffsetDictionary[codeDomProvider.GetType()];
			}
			if (obj == null)
			{
				CodeCompileUnit codeCompileUnit = new CodeCompileUnit();
				CodeNamespace codeNamespace = new CodeNamespace("ASP");
				codeCompileUnit.Namespaces.Add(codeNamespace);
				CodeTypeDeclaration codeTypeDeclaration = new CodeTypeDeclaration("ColumnOffsetCalculator");
				codeTypeDeclaration.IsClass = true;
				codeNamespace.Types.Add(codeTypeDeclaration);
				CodeMemberMethod codeMemberMethod = new CodeMemberMethod();
				codeMemberMethod.ReturnType = new CodeTypeReference(typeof(void));
				codeMemberMethod.Name = "GenerateMethod";
				codeTypeDeclaration.Members.Add(codeMemberMethod);
				CodeStatement value = new CodeAssignStatement(new CodeVariableReferenceExpression("__o"), new CodeSnippetExpression("__dummyVar"));
				codeMemberMethod.Statements.Add(value);
				StringBuilder stringBuilder = new StringBuilder();
				StringWriter writer = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
				codeDomProvider.GenerateCodeFromCompileUnit(codeCompileUnit, writer, null);
				StringReader stringReader = new StringReader(stringBuilder.ToString());
				int num = 4;
				string text;
				while ((text = stringReader.ReadLine()) != null)
				{
					text = text.TrimStart(new char[0]);
					int num2;
					if ((num2 = text.IndexOf("__dummyVar", StringComparison.Ordinal)) != -1)
					{
						num = num2 - "__o".Length + 1;
					}
				}
				BaseCodeDomTreeGenerator._generatedColumnOffsetDictionary[codeDomProvider.GetType()] = num;
				return num;
			}
			return (int)obj;
		}

		// Token: 0x06006189 RID: 24969 RVA: 0x00151B72 File Offset: 0x0014FD72
		protected CodeLinePragma CreateCodeLinePragma(string virtualPath, int lineNumber)
		{
			return this.CreateCodeLinePragma(virtualPath, lineNumber, 1, 1, -1, true);
		}

		// Token: 0x0600618A RID: 24970 RVA: 0x00151B80 File Offset: 0x0014FD80
		protected CodeLinePragma CreateCodeLinePragma(string virtualPath, int lineNumber, int column, int generatedColumn, int codeLength)
		{
			return this.CreateCodeLinePragma(virtualPath, lineNumber, column, generatedColumn, codeLength, true);
		}

		// Token: 0x0600618B RID: 24971 RVA: 0x00151B90 File Offset: 0x0014FD90
		protected CodeLinePragma CreateCodeLinePragma(string virtualPath, int lineNumber, int column, int generatedColumn, int codeLength, bool isCodeNugget)
		{
			if (!this.Parser.FLinePragmas)
			{
				return null;
			}
			if (string.IsNullOrEmpty(virtualPath))
			{
				return null;
			}
			if (this._designerMode)
			{
				if (codeLength < 0)
				{
					return null;
				}
				LinePragmaCodeInfo linePragmaCodeInfo = new LinePragmaCodeInfo();
				linePragmaCodeInfo._startLine = lineNumber;
				linePragmaCodeInfo._startColumn = column;
				linePragmaCodeInfo._startGeneratedColumn = generatedColumn;
				linePragmaCodeInfo._codeLength = codeLength;
				linePragmaCodeInfo._isCodeNugget = isCodeNugget;
				int pragmaIdGenerator = this._pragmaIdGenerator;
				this._pragmaIdGenerator = pragmaIdGenerator + 1;
				lineNumber = pragmaIdGenerator;
				if (this._linePragmasTable == null)
				{
					this._linePragmasTable = new Hashtable();
				}
				this._linePragmasTable[lineNumber] = linePragmaCodeInfo;
			}
			return BaseCodeDomTreeGenerator.CreateCodeLinePragmaHelper(virtualPath, lineNumber);
		}

		// Token: 0x0600618C RID: 24972 RVA: 0x00151C30 File Offset: 0x0014FE30
		internal static CodeLinePragma CreateCodeLinePragmaHelper(string virtualPath, int lineNumber)
		{
			string text = null;
			if (UrlPath.IsAbsolutePhysicalPath(virtualPath))
			{
				text = virtualPath;
			}
			else if (BaseCodeDomTreeGenerator._urlLinePragmas)
			{
				text = ErrorFormatter.MakeHttpLinePragma(virtualPath);
			}
			else
			{
				try
				{
					text = HostingEnvironment.MapPathInternal(virtualPath);
					if (!File.Exists(text))
					{
						text = ErrorFormatter.MakeHttpLinePragma(virtualPath);
					}
				}
				catch
				{
					text = ErrorFormatter.MakeHttpLinePragma(virtualPath);
				}
			}
			return new CodeLinePragma(text, lineNumber);
		}

		// Token: 0x0600618D RID: 24973 RVA: 0x00151C98 File Offset: 0x0014FE98
		protected void AddDebuggerNonUserCodeAttribute(CodeMemberMethod method)
		{
			if (method == null)
			{
				return;
			}
			if (!this.Parser.FLinePragmas)
			{
				return;
			}
			CodeAttributeDeclaration value = new CodeAttributeDeclaration(new CodeTypeReference(typeof(DebuggerNonUserCodeAttribute)));
			method.CustomAttributes.Add(value);
		}

		// Token: 0x0400329C RID: 12956
		protected CodeDomProvider _codeDomProvider;

		// Token: 0x0400329D RID: 12957
		protected CodeCompileUnit _codeCompileUnit;

		// Token: 0x0400329E RID: 12958
		private CodeNamespace _sourceDataNamespace;

		// Token: 0x0400329F RID: 12959
		protected CodeTypeDeclaration _sourceDataClass;

		// Token: 0x040032A0 RID: 12960
		protected CodeTypeDeclaration _intermediateClass;

		// Token: 0x040032A1 RID: 12961
		private CompilerParameters _compilParams;

		// Token: 0x040032A2 RID: 12962
		protected StringResourceBuilder _stringResourceBuilder;

		// Token: 0x040032A3 RID: 12963
		protected bool _usingVJSCompiler;

		// Token: 0x040032A4 RID: 12964
		private static IDictionary _generatedColumnOffsetDictionary;

		// Token: 0x040032A5 RID: 12965
		private CodeMemberMethod _initMethod;

		// Token: 0x040032A6 RID: 12966
		private VirtualPath _virtualPath;

		// Token: 0x040032A7 RID: 12967
		private CodeConstructor _ctor;

		// Token: 0x040032A8 RID: 12968
		protected CodeTypeReferenceExpression _classTypeExpr;

		// Token: 0x040032A9 RID: 12969
		internal const string defaultNamespace = "ASP";

		// Token: 0x040032AA RID: 12970
		internal const string internalAspNamespace = "__ASP";

		// Token: 0x040032AB RID: 12971
		private const string initializedFieldName = "__initialized";

		// Token: 0x040032AC RID: 12972
		private const string _dummyVariable = "__dummyVar";

		// Token: 0x040032AD RID: 12973
		private const int _defaultColumnOffset = 4;

		// Token: 0x040032AE RID: 12974
		private const string InitMethodName = "__Init";

		// Token: 0x040032AF RID: 12975
		private TemplateParser _parser;

		// Token: 0x040032B0 RID: 12976
		protected bool _designerMode;

		// Token: 0x040032B1 RID: 12977
		private IDictionary _linePragmasTable;

		// Token: 0x040032B2 RID: 12978
		private int _pragmaIdGenerator = 1;

		// Token: 0x040032B3 RID: 12979
		private static bool _urlLinePragmas;

		// Token: 0x040032B4 RID: 12980
		private bool _initMethodSet;
	}
}
