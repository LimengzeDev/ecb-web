using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Design;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x020001ED RID: 493
	[DefaultSerializationProvider(typeof(CodeDomSerializationProvider))]
	public class TypeCodeDomSerializer : CodeDomSerializerBase
	{
		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x0600126C RID: 4716 RVA: 0x0006A6E0 File Offset: 0x000688E0
		internal static TypeCodeDomSerializer Default
		{
			get
			{
				if (TypeCodeDomSerializer._default == null)
				{
					TypeCodeDomSerializer._default = new TypeCodeDomSerializer();
				}
				return TypeCodeDomSerializer._default;
			}
		}

		// Token: 0x0600126D RID: 4717 RVA: 0x0006A6F8 File Offset: 0x000688F8
		public virtual object Deserialize(IDesignerSerializationManager manager, CodeTypeDeclaration declaration)
		{
			if (manager == null)
			{
				throw new ArgumentNullException("manager");
			}
			if (declaration == null)
			{
				throw new ArgumentNullException("declaration");
			}
			object obj = null;
			using (CodeDomSerializerBase.TraceScope("TypeCodeDomSerializer::Deserialize"))
			{
				bool flag = false;
				CodeDomProvider codeDomProvider = manager.GetService(typeof(CodeDomProvider)) as CodeDomProvider;
				if (codeDomProvider != null)
				{
					flag = ((codeDomProvider.LanguageOptions & LanguageOptions.CaseInsensitive) > LanguageOptions.None);
				}
				Type type = null;
				string text = declaration.Name;
				foreach (object obj2 in declaration.BaseTypes)
				{
					CodeTypeReference codeTypeReference = (CodeTypeReference)obj2;
					Type type2 = manager.GetType(CodeDomSerializerBase.GetTypeNameFromCodeTypeReference(manager, codeTypeReference));
					text = codeTypeReference.BaseType;
					if (type2 != null && !type2.IsInterface)
					{
						type = type2;
						break;
					}
				}
				if (type == null)
				{
					CodeDomSerializerBase.Error(manager, SR.GetString("SerializerTypeNotFound", new object[]
					{
						text
					}), "SerializerTypeNotFound");
				}
				if (CodeDomSerializerBase.GetReflectionTypeFromTypeHelper(manager, type).IsAbstract)
				{
					CodeDomSerializerBase.Error(manager, SR.GetString("SerializerTypeAbstract", new object[]
					{
						type.FullName
					}), "SerializerTypeAbstract");
				}
				ResolveNameEventHandler value = new ResolveNameEventHandler(this.OnResolveName);
				manager.ResolveName += value;
				obj = manager.CreateInstance(type, null, declaration.Name, true);
				int count = declaration.Members.Count;
				this._nameTable = new HybridDictionary(count, flag);
				this._statementTable = new Dictionary<string, CodeDomSerializerBase.OrderedCodeStatementCollection>(count);
				Dictionary<string, string> dictionary = new Dictionary<string, string>(count);
				RootContext rootContext = new RootContext(new CodeThisReferenceExpression(), obj);
				manager.Context.Push(rootContext);
				try
				{
					StringComparison comparisonType = flag ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
					foreach (object obj3 in declaration.Members)
					{
						CodeTypeMember codeTypeMember = (CodeTypeMember)obj3;
						CodeMemberField codeMemberField = codeTypeMember as CodeMemberField;
						if (codeMemberField != null && !string.Equals(codeMemberField.Name, declaration.Name, comparisonType))
						{
							this._nameTable[codeMemberField.Name] = codeMemberField;
							if (codeMemberField.Type != null && !string.IsNullOrEmpty(codeMemberField.Type.BaseType))
							{
								dictionary[codeMemberField.Name] = CodeDomSerializerBase.GetTypeNameFromCodeTypeReference(manager, codeMemberField.Type);
							}
						}
					}
					CodeMemberMethod[] initializeMethods = this.GetInitializeMethods(manager, declaration);
					if (initializeMethods == null)
					{
						throw new InvalidOperationException();
					}
					foreach (CodeMemberMethod codeMemberMethod in initializeMethods)
					{
						foreach (object obj4 in codeMemberMethod.Statements)
						{
							CodeStatement codeStatement = (CodeStatement)obj4;
							CodeVariableDeclarationStatement codeVariableDeclarationStatement = codeStatement as CodeVariableDeclarationStatement;
							if (codeVariableDeclarationStatement != null)
							{
								this._nameTable[codeVariableDeclarationStatement.Name] = codeStatement;
							}
						}
					}
					this._nameTable[declaration.Name] = rootContext.Expression;
					foreach (CodeMemberMethod codeMemberMethod2 in initializeMethods)
					{
						CodeDomSerializerBase.FillStatementTable(manager, this._statementTable, dictionary, codeMemberMethod2.Statements, declaration.Name);
					}
					PropertyDescriptor propertyDescriptor = manager.Properties["SupportsStatementGeneration"];
					if (propertyDescriptor != null && propertyDescriptor.PropertyType == typeof(bool) && (bool)propertyDescriptor.GetValue(manager))
					{
						foreach (object obj5 in this._nameTable.Keys)
						{
							string text2 = (string)obj5;
							if (!text2.Equals(declaration.Name) && this._statementTable.ContainsKey(text2))
							{
								CodeStatementCollection codeStatementCollection = this._statementTable[text2];
								bool flag2 = false;
								foreach (object obj6 in codeStatementCollection)
								{
									CodeStatement codeStatement2 = (CodeStatement)obj6;
									object obj7 = codeStatement2.UserData["GeneratedStatement"];
									if (obj7 == null || !(obj7 is bool) || !(bool)obj7)
									{
										flag2 = true;
										break;
									}
								}
								if (!flag2)
								{
									this._statementTable.Remove(text2);
								}
							}
						}
					}
					base.DeserializePropertiesFromResources(manager, obj, TypeCodeDomSerializer._designTimeFilter);
					CodeDomSerializerBase.OrderedCodeStatementCollection[] array3 = new CodeDomSerializerBase.OrderedCodeStatementCollection[this._statementTable.Count];
					this._statementTable.Values.CopyTo(array3, 0);
					Array.Sort(array3, TypeCodeDomSerializer.StatementOrderComparer.Default);
					CodeDomSerializerBase.OrderedCodeStatementCollection orderedCodeStatementCollection = null;
					foreach (CodeDomSerializerBase.OrderedCodeStatementCollection orderedCodeStatementCollection2 in array3)
					{
						if (orderedCodeStatementCollection2.Name.Equals(declaration.Name))
						{
							orderedCodeStatementCollection = orderedCodeStatementCollection2;
						}
						else
						{
							this.DeserializeName(manager, orderedCodeStatementCollection2.Name, orderedCodeStatementCollection2);
						}
					}
					if (orderedCodeStatementCollection != null)
					{
						this.DeserializeName(manager, orderedCodeStatementCollection.Name, orderedCodeStatementCollection);
					}
				}
				finally
				{
					this._nameTable = null;
					this._statementTable = null;
					manager.ResolveName -= value;
					manager.Context.Pop();
				}
			}
			return obj;
		}

		// Token: 0x0600126E RID: 4718 RVA: 0x0006ACF0 File Offset: 0x00068EF0
		private object DeserializeName(IDesignerSerializationManager manager, string name, CodeStatementCollection statements)
		{
			object obj = null;
			using (CodeDomSerializerBase.TraceScope("RootCodeDomSerializer::DeserializeName"))
			{
				obj = this._nameTable[name];
				CodeObject codeObject = obj as CodeObject;
				string text = null;
				CodeMemberField codeMemberField = null;
				if (codeObject != null)
				{
					obj = null;
					this._nameTable[name] = null;
					CodeVariableDeclarationStatement codeVariableDeclarationStatement = codeObject as CodeVariableDeclarationStatement;
					if (codeVariableDeclarationStatement != null)
					{
						text = CodeDomSerializerBase.GetTypeNameFromCodeTypeReference(manager, codeVariableDeclarationStatement.Type);
					}
					else
					{
						codeMemberField = (codeObject as CodeMemberField);
						if (codeMemberField != null)
						{
							text = CodeDomSerializerBase.GetTypeNameFromCodeTypeReference(manager, codeMemberField.Type);
						}
						else
						{
							CodeExpression codeExpression = codeObject as CodeExpression;
							RootContext rootContext = manager.Context[typeof(RootContext)] as RootContext;
							if (rootContext != null && codeExpression != null && rootContext.Expression == codeExpression)
							{
								obj = rootContext.Value;
								text = TypeDescriptor.GetClassName(obj);
							}
						}
					}
				}
				else if (obj == null)
				{
					IContainer container = (IContainer)manager.GetService(typeof(IContainer));
					if (container != null)
					{
						IComponent component = container.Components[name];
						if (component != null)
						{
							text = component.GetType().FullName;
							this._nameTable[name] = component;
						}
					}
				}
				if (text != null)
				{
					Type type = manager.GetType(text);
					if (type == null)
					{
						manager.ReportError(new CodeDomSerializerException(SR.GetString("SerializerTypeNotFound", new object[]
						{
							text
						}), manager));
					}
					else
					{
						if (statements == null && this._statementTable.ContainsKey(name))
						{
							statements = this._statementTable[name];
						}
						if (statements != null && statements.Count > 0)
						{
							CodeDomSerializer serializer = base.GetSerializer(manager, type);
							if (serializer == null)
							{
								manager.ReportError(new CodeDomSerializerException(SR.GetString("SerializerNoSerializerForComponent", new object[]
								{
									type.FullName
								}), manager));
							}
							else
							{
								try
								{
									obj = serializer.Deserialize(manager, statements);
									if (obj != null && codeMemberField != null)
									{
										PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(obj)["Modifiers"];
										if (propertyDescriptor != null && propertyDescriptor.PropertyType == typeof(MemberAttributes))
										{
											MemberAttributes memberAttributes = codeMemberField.Attributes & MemberAttributes.AccessMask;
											propertyDescriptor.SetValue(obj, memberAttributes);
										}
									}
									this._nameTable[name] = obj;
								}
								catch (Exception errorInformation)
								{
									manager.ReportError(errorInformation);
								}
							}
						}
					}
				}
			}
			return obj;
		}

		// Token: 0x0600126F RID: 4719 RVA: 0x0006AF70 File Offset: 0x00069170
		protected virtual CodeMemberMethod GetInitializeMethod(IDesignerSerializationManager manager, CodeTypeDeclaration declaration, object value)
		{
			if (manager == null)
			{
				throw new ArgumentNullException("manager");
			}
			if (declaration == null)
			{
				throw new ArgumentNullException("declaration");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			CodeConstructor codeConstructor = declaration.UserData[TypeCodeDomSerializer._initMethodKey] as CodeConstructor;
			if (codeConstructor == null)
			{
				codeConstructor = new CodeConstructor();
				declaration.UserData[TypeCodeDomSerializer._initMethodKey] = codeConstructor;
			}
			return codeConstructor;
		}

		// Token: 0x06001270 RID: 4720 RVA: 0x0006AFD8 File Offset: 0x000691D8
		protected virtual CodeMemberMethod[] GetInitializeMethods(IDesignerSerializationManager manager, CodeTypeDeclaration declaration)
		{
			if (manager == null)
			{
				throw new ArgumentNullException("manager");
			}
			if (declaration == null)
			{
				throw new ArgumentNullException("declaration");
			}
			foreach (object obj in declaration.Members)
			{
				CodeTypeMember codeTypeMember = (CodeTypeMember)obj;
				CodeConstructor codeConstructor = codeTypeMember as CodeConstructor;
				if (codeConstructor != null && codeConstructor.Parameters.Count == 0)
				{
					return new CodeMemberMethod[]
					{
						codeConstructor
					};
				}
			}
			return new CodeMemberMethod[0];
		}

		// Token: 0x06001271 RID: 4721 RVA: 0x0006B078 File Offset: 0x00069278
		private void OnResolveName(object sender, ResolveNameEventArgs e)
		{
			using (CodeDomSerializerBase.TraceScope("RootCodeDomSerializer::OnResolveName"))
			{
				if (e.Value == null)
				{
					IDesignerSerializationManager manager = (IDesignerSerializationManager)sender;
					e.Value = this.DeserializeName(manager, e.Name, null);
				}
			}
		}

		// Token: 0x06001272 RID: 4722 RVA: 0x0006B0D4 File Offset: 0x000692D4
		public virtual CodeTypeDeclaration Serialize(IDesignerSerializationManager manager, object root, ICollection members)
		{
			if (manager == null)
			{
				throw new ArgumentNullException("manager");
			}
			if (root == null)
			{
				throw new ArgumentNullException("root");
			}
			CodeTypeDeclaration codeTypeDeclaration = new CodeTypeDeclaration(manager.GetName(root));
			CodeThisReferenceExpression expression = new CodeThisReferenceExpression();
			RootContext context = new RootContext(expression, root);
			StatementContext statementContext = new StatementContext();
			statementContext.StatementCollection.Populate(root);
			if (members != null)
			{
				statementContext.StatementCollection.Populate(members);
			}
			codeTypeDeclaration.BaseTypes.Add(root.GetType());
			manager.Context.Push(codeTypeDeclaration);
			manager.Context.Push(context);
			manager.Context.Push(statementContext);
			try
			{
				if (members != null)
				{
					foreach (object obj in members)
					{
						if (obj != root)
						{
							base.SerializeToExpression(manager, obj);
						}
					}
				}
				base.SerializeToExpression(manager, root);
				this.IntegrateStatements(manager, root, members, statementContext, codeTypeDeclaration);
			}
			finally
			{
				manager.Context.Pop();
				manager.Context.Pop();
				manager.Context.Pop();
			}
			return codeTypeDeclaration;
		}

		// Token: 0x06001273 RID: 4723 RVA: 0x0006B20C File Offset: 0x0006940C
		private void IntegrateStatements(IDesignerSerializationManager manager, object root, ICollection members, StatementContext statementCxt, CodeTypeDeclaration typeDecl)
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			List<CodeMethodMap> list = new List<CodeMethodMap>();
			if (members != null)
			{
				foreach (object obj in members)
				{
					if (obj != root)
					{
						CodeStatementCollection codeStatementCollection = statementCxt.StatementCollection[obj];
						if (codeStatementCollection != null)
						{
							CodeMemberMethod initializeMethod = this.GetInitializeMethod(manager, typeDecl, obj);
							if (initializeMethod == null)
							{
								throw new InvalidOperationException();
							}
							int index;
							CodeMethodMap codeMethodMap;
							if (dictionary.TryGetValue(initializeMethod.Name, out index))
							{
								codeMethodMap = list[index];
							}
							else
							{
								codeMethodMap = new CodeMethodMap(initializeMethod);
								list.Add(codeMethodMap);
								dictionary[initializeMethod.Name] = list.Count - 1;
							}
							if (codeStatementCollection.Count > 0)
							{
								codeMethodMap.Add(codeStatementCollection);
							}
						}
					}
				}
			}
			CodeStatementCollection codeStatementCollection2 = statementCxt.StatementCollection[root];
			if (codeStatementCollection2 != null)
			{
				CodeMemberMethod initializeMethod2 = this.GetInitializeMethod(manager, typeDecl, root);
				if (initializeMethod2 == null)
				{
					throw new InvalidOperationException();
				}
				int index2;
				CodeMethodMap codeMethodMap2;
				if (dictionary.TryGetValue(initializeMethod2.Name, out index2))
				{
					codeMethodMap2 = list[index2];
				}
				else
				{
					codeMethodMap2 = new CodeMethodMap(initializeMethod2);
					list.Add(codeMethodMap2);
					dictionary[initializeMethod2.Name] = list.Count - 1;
				}
				if (codeStatementCollection2.Count > 0)
				{
					codeMethodMap2.Add(codeStatementCollection2);
				}
			}
			foreach (CodeMethodMap codeMethodMap3 in list)
			{
				codeMethodMap3.Combine();
				typeDecl.Members.Add(codeMethodMap3.Method);
			}
		}

		// Token: 0x04000A09 RID: 2569
		private IDictionary _nameTable;

		// Token: 0x04000A0A RID: 2570
		private Dictionary<string, CodeDomSerializerBase.OrderedCodeStatementCollection> _statementTable;

		// Token: 0x04000A0B RID: 2571
		private static readonly Attribute[] _designTimeFilter = new Attribute[]
		{
			DesignOnlyAttribute.Yes
		};

		// Token: 0x04000A0C RID: 2572
		private static readonly Attribute[] _runTimeFilter = new Attribute[]
		{
			DesignOnlyAttribute.No
		};

		// Token: 0x04000A0D RID: 2573
		private static object _initMethodKey = new object();

		// Token: 0x04000A0E RID: 2574
		private static TypeCodeDomSerializer _default;

		// Token: 0x020004AF RID: 1199
		private class StatementOrderComparer : IComparer
		{
			// Token: 0x06002BE0 RID: 11232 RVA: 0x0000362F File Offset: 0x0000182F
			private StatementOrderComparer()
			{
			}

			// Token: 0x06002BE1 RID: 11233 RVA: 0x001059FC File Offset: 0x00103BFC
			public int Compare(object left, object right)
			{
				CodeDomSerializerBase.OrderedCodeStatementCollection orderedCodeStatementCollection = left as CodeDomSerializerBase.OrderedCodeStatementCollection;
				CodeDomSerializerBase.OrderedCodeStatementCollection orderedCodeStatementCollection2 = right as CodeDomSerializerBase.OrderedCodeStatementCollection;
				if (left == null)
				{
					return 1;
				}
				if (right == null)
				{
					return -1;
				}
				if (right == left)
				{
					return 0;
				}
				return orderedCodeStatementCollection.Order - orderedCodeStatementCollection2.Order;
			}

			// Token: 0x04001E6B RID: 7787
			public static readonly TypeCodeDomSerializer.StatementOrderComparer Default = new TypeCodeDomSerializer.StatementOrderComparer();
		}
	}
}
