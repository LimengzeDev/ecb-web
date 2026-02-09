using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Specialized;
using System.Design;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Text;
using Microsoft.Internal.Performance;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x020001F0 RID: 496
	[SecurityCritical]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public abstract class CodeDomDesignerLoader : BasicDesignerLoader, INameCreationService, IDesignerSerializationService
	{
		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x060012A9 RID: 4777
		protected abstract CodeDomProvider CodeDomProvider { get; }

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x060012AA RID: 4778
		protected abstract ITypeResolutionService TypeResolutionService { get; }

		// Token: 0x060012AB RID: 4779 RVA: 0x0006C500 File Offset: 0x0006A700
		private void ClearDocument()
		{
			if (this._documentType != null)
			{
				base.LoaderHost.RemoveService(typeof(CodeTypeDeclaration));
				this._documentType = null;
				this._documentNamespace = null;
				this._documentCompileUnit = null;
				this._rootSerializer = null;
				this._typeSerializer = null;
			}
		}

		// Token: 0x060012AC RID: 4780 RVA: 0x0006C550 File Offset: 0x0006A750
		public override void Dispose()
		{
			IDesignerHost designerHost = base.GetService(typeof(IDesignerHost)) as IDesignerHost;
			IComponentChangeService componentChangeService = base.GetService(typeof(IComponentChangeService)) as IComponentChangeService;
			if (componentChangeService != null)
			{
				componentChangeService.ComponentRemoved -= this.OnComponentRemoved;
				componentChangeService.ComponentRename -= this.OnComponentRename;
			}
			if (designerHost != null)
			{
				designerHost.RemoveService(typeof(INameCreationService));
				designerHost.RemoveService(typeof(IDesignerSerializationService));
				designerHost.RemoveService(typeof(ComponentSerializationService));
				if (this._state[CodeDomDesignerLoader.StateOwnTypeResolution])
				{
					designerHost.RemoveService(typeof(ITypeResolutionService));
					this._state[CodeDomDesignerLoader.StateOwnTypeResolution] = false;
				}
			}
			if (this._extenderProviderService != null)
			{
				foreach (IExtenderProvider provider in this._extenderProviders)
				{
					this._extenderProviderService.RemoveExtenderProvider(provider);
				}
			}
			base.Dispose();
		}

		// Token: 0x060012AD RID: 4781 RVA: 0x0006C64C File Offset: 0x0006A84C
		private bool HasRootDesignerAttribute(Type t)
		{
			AttributeCollection attributes = TypeDescriptor.GetAttributes(t);
			for (int i = 0; i < attributes.Count; i++)
			{
				DesignerAttribute designerAttribute = attributes[i] as DesignerAttribute;
				if (designerAttribute != null)
				{
					Type type = Type.GetType(designerAttribute.DesignerBaseTypeName);
					if (type != null && type == typeof(IRootDesigner))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060012AE RID: 4782 RVA: 0x0006C6AC File Offset: 0x0006A8AC
		private void EnsureDocument(IDesignerSerializationManager manager)
		{
			if (this._documentCompileUnit == null)
			{
				this._documentCompileUnit = this.Parse();
				if (this._documentCompileUnit == null)
				{
					throw new NotSupportedException(SR.GetString("CodeDomDesignerLoaderNoLanguageSupport"))
					{
						HelpLink = "CodeDomDesignerLoaderNoLanguageSupport"
					};
				}
			}
			if (this._documentType == null)
			{
				ArrayList arrayList = null;
				bool flag = true;
				if (this._documentCompileUnit.UserData[typeof(InvalidOperationException)] != null)
				{
					InvalidOperationException ex = this._documentCompileUnit.UserData[typeof(InvalidOperationException)] as InvalidOperationException;
					if (ex != null)
					{
						this._documentCompileUnit = null;
						throw ex;
					}
				}
				foreach (object obj in this._documentCompileUnit.Namespaces)
				{
					CodeNamespace codeNamespace = (CodeNamespace)obj;
					foreach (object obj2 in codeNamespace.Types)
					{
						CodeTypeDeclaration codeTypeDeclaration = (CodeTypeDeclaration)obj2;
						Type type = null;
						foreach (object obj3 in codeTypeDeclaration.BaseTypes)
						{
							CodeTypeReference codeTypeReference = (CodeTypeReference)obj3;
							Type type2 = base.LoaderHost.GetType(CodeDomSerializerBase.GetTypeNameFromCodeTypeReference(manager, codeTypeReference));
							if (type2 != null && !type2.IsInterface)
							{
								type = type2;
								break;
							}
							if (type2 == null)
							{
								if (arrayList == null)
								{
									arrayList = new ArrayList();
								}
								arrayList.Add(SR.GetString("CodeDomDesignerLoaderDocumentFailureTypeNotFound", new object[]
								{
									codeTypeDeclaration.Name,
									codeTypeReference.BaseType
								}));
							}
						}
						if (type != null)
						{
							bool flag2 = false;
							AttributeCollection attributes = TypeDescriptor.GetAttributes(type);
							foreach (object obj4 in attributes)
							{
								Attribute attribute = (Attribute)obj4;
								if (attribute is RootDesignerSerializerAttribute)
								{
									RootDesignerSerializerAttribute rootDesignerSerializerAttribute = (RootDesignerSerializerAttribute)attribute;
									string serializerBaseTypeName = rootDesignerSerializerAttribute.SerializerBaseTypeName;
									if (serializerBaseTypeName != null && base.LoaderHost.GetType(serializerBaseTypeName) == typeof(CodeDomSerializer))
									{
										Type type3 = base.LoaderHost.GetType(rootDesignerSerializerAttribute.SerializerTypeName);
										if (type3 != null && type3 != typeof(RootCodeDomSerializer))
										{
											flag2 = true;
											if (flag)
											{
												this._rootSerializer = (CodeDomSerializer)Activator.CreateInstance(type3, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.CreateInstance, null, null, null);
												break;
											}
											throw new InvalidOperationException(SR.GetString("CodeDomDesignerLoaderSerializerTypeNotFirstType", new object[]
											{
												codeTypeDeclaration.Name
											}));
										}
									}
								}
							}
							if (this._rootSerializer == null && this.HasRootDesignerAttribute(type))
							{
								this._typeSerializer = (manager.GetSerializer(type, typeof(TypeCodeDomSerializer)) as TypeCodeDomSerializer);
								if (!flag && this._typeSerializer != null)
								{
									this._typeSerializer = null;
									this._documentCompileUnit = null;
									throw new InvalidOperationException(SR.GetString("CodeDomDesignerLoaderSerializerTypeNotFirstType", new object[]
									{
										codeTypeDeclaration.Name
									}));
								}
							}
							if (this._rootSerializer == null && this._typeSerializer == null)
							{
								if (arrayList == null)
								{
									arrayList = new ArrayList();
								}
								if (flag2)
								{
									arrayList.Add(SR.GetString("CodeDomDesignerLoaderDocumentFailureTypeDesignerNotInstalled", new object[]
									{
										codeTypeDeclaration.Name,
										type.FullName
									}));
								}
								else
								{
									arrayList.Add(SR.GetString("CodeDomDesignerLoaderDocumentFailureTypeNotDesignable", new object[]
									{
										codeTypeDeclaration.Name,
										type.FullName
									}));
								}
							}
						}
						if (this._rootSerializer != null || this._typeSerializer != null)
						{
							this._documentNamespace = codeNamespace;
							this._documentType = codeTypeDeclaration;
							break;
						}
						flag = false;
					}
					if (this._documentType != null)
					{
						break;
					}
				}
				if (this._documentType == null)
				{
					this._documentCompileUnit = null;
					Exception ex2;
					if (arrayList != null)
					{
						StringBuilder stringBuilder = new StringBuilder();
						foreach (object obj5 in arrayList)
						{
							string value = (string)obj5;
							stringBuilder.Append("\r\n");
							stringBuilder.Append(value);
						}
						ex2 = new InvalidOperationException(SR.GetString("CodeDomDesignerLoaderNoRootSerializerWithFailures", new object[]
						{
							stringBuilder.ToString()
						}));
						ex2.HelpLink = "CodeDomDesignerLoaderNoRootSerializer";
					}
					else
					{
						ex2 = new InvalidOperationException(SR.GetString("CodeDomDesignerLoaderNoRootSerializer"));
						ex2.HelpLink = "CodeDomDesignerLoaderNoRootSerializer";
					}
					throw ex2;
				}
				base.LoaderHost.AddService(typeof(CodeTypeDeclaration), this._documentType);
			}
			CodeDomDesignerLoader.codemarkers.CodeMarker(7526);
		}

		// Token: 0x060012AF RID: 4783 RVA: 0x0006CC04 File Offset: 0x0006AE04
		private bool IntegrateSerializedTree(IDesignerSerializationManager manager, CodeTypeDeclaration newDecl)
		{
			this.EnsureDocument(manager);
			CodeTypeDeclaration documentType = this._documentType;
			bool flag = false;
			bool result = false;
			CodeDomProvider codeDomProvider = this.CodeDomProvider;
			if (codeDomProvider != null)
			{
				flag = ((codeDomProvider.LanguageOptions & LanguageOptions.CaseInsensitive) > LanguageOptions.None);
			}
			if (!string.Equals(documentType.Name, newDecl.Name, flag ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
			{
				documentType.Name = newDecl.Name;
				result = true;
			}
			if (!documentType.Attributes.Equals(newDecl.Attributes))
			{
				documentType.Attributes = newDecl.Attributes;
				result = true;
			}
			int num = 0;
			bool flag2 = false;
			int num2 = 0;
			bool flag3 = false;
			IDictionary dictionary = new HybridDictionary(documentType.Members.Count, flag);
			int count = documentType.Members.Count;
			for (int i = 0; i < count; i++)
			{
				CodeTypeMember codeTypeMember = documentType.Members[i];
				string key;
				if (codeTypeMember is CodeConstructor)
				{
					key = ".ctor";
				}
				else if (codeTypeMember is CodeTypeConstructor)
				{
					key = ".cctor";
				}
				else
				{
					key = codeTypeMember.Name;
				}
				dictionary[key] = i;
				if (codeTypeMember is CodeMemberField)
				{
					if (!flag2)
					{
						num = i;
					}
				}
				else if (num > 0)
				{
					flag2 = true;
				}
				if (codeTypeMember is CodeMemberMethod)
				{
					if (!flag3)
					{
						num2 = i;
					}
				}
				else if (num2 > 0)
				{
					flag3 = true;
				}
			}
			ArrayList arrayList = new ArrayList();
			foreach (object obj in newDecl.Members)
			{
				CodeTypeMember codeTypeMember2 = (CodeTypeMember)obj;
				string key2;
				if (codeTypeMember2 is CodeConstructor)
				{
					key2 = ".ctor";
				}
				else
				{
					key2 = codeTypeMember2.Name;
				}
				object obj2 = dictionary[key2];
				if (obj2 != null)
				{
					int index = (int)obj2;
					CodeTypeMember codeTypeMember3 = documentType.Members[index];
					if (codeTypeMember3 != codeTypeMember2)
					{
						if (codeTypeMember2 is CodeMemberField)
						{
							if (codeTypeMember3 is CodeMemberField)
							{
								CodeMemberField codeMemberField = (CodeMemberField)codeTypeMember3;
								CodeMemberField codeMemberField2 = (CodeMemberField)codeTypeMember2;
								if (string.Equals(codeMemberField2.Name, codeMemberField.Name) && codeMemberField2.Attributes == codeMemberField.Attributes && CodeDomDesignerLoader.TypesEqual(codeMemberField2.Type, codeMemberField.Type))
								{
									continue;
								}
								documentType.Members[index] = codeTypeMember2;
							}
							else
							{
								arrayList.Add(codeTypeMember2);
							}
						}
						else if (codeTypeMember2 is CodeMemberMethod)
						{
							if (codeTypeMember3 is CodeMemberMethod && !(codeTypeMember3 is CodeConstructor))
							{
								CodeMemberMethod codeMemberMethod = (CodeMemberMethod)codeTypeMember3;
								CodeMemberMethod codeMemberMethod2 = (CodeMemberMethod)codeTypeMember2;
								codeMemberMethod.Statements.Clear();
								codeMemberMethod.Statements.AddRange(codeMemberMethod2.Statements);
							}
						}
						else
						{
							documentType.Members[index] = codeTypeMember2;
						}
						result = true;
					}
				}
				else
				{
					arrayList.Add(codeTypeMember2);
				}
			}
			foreach (object obj3 in arrayList)
			{
				CodeTypeMember codeTypeMember4 = (CodeTypeMember)obj3;
				if (codeTypeMember4 is CodeMemberField)
				{
					if (num >= documentType.Members.Count)
					{
						documentType.Members.Add(codeTypeMember4);
					}
					else
					{
						documentType.Members.Insert(num, codeTypeMember4);
					}
					num++;
					num2++;
					result = true;
				}
				else if (codeTypeMember4 is CodeMemberMethod)
				{
					if (num2 >= documentType.Members.Count)
					{
						documentType.Members.Add(codeTypeMember4);
					}
					else
					{
						documentType.Members.Insert(num2, codeTypeMember4);
					}
					num2++;
					result = true;
				}
				else
				{
					documentType.Members.Add(codeTypeMember4);
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x0006CFE4 File Offset: 0x0006B1E4
		protected override void Initialize()
		{
			base.Initialize();
			ServiceCreatorCallback callback = new ServiceCreatorCallback(this.OnCreateService);
			base.LoaderHost.AddService(typeof(ComponentSerializationService), callback);
			base.LoaderHost.AddService(typeof(INameCreationService), this);
			base.LoaderHost.AddService(typeof(IDesignerSerializationService), this);
			if (base.GetService(typeof(ITypeResolutionService)) == null)
			{
				ITypeResolutionService typeResolutionService = this.TypeResolutionService;
				if (typeResolutionService == null)
				{
					throw new InvalidOperationException(SR.GetString("CodeDomDesignerLoaderNoTypeResolution"));
				}
				base.LoaderHost.AddService(typeof(ITypeResolutionService), typeResolutionService);
				this._state[CodeDomDesignerLoader.StateOwnTypeResolution] = true;
			}
			this._extenderProviderService = (base.GetService(typeof(IExtenderProviderService)) as IExtenderProviderService);
			if (this._extenderProviderService != null)
			{
				this._extenderProviders = new IExtenderProvider[]
				{
					new CodeDomDesignerLoader.ModifiersExtenderProvider(),
					new CodeDomDesignerLoader.ModifiersInheritedExtenderProvider()
				};
				foreach (IExtenderProvider provider in this._extenderProviders)
				{
					this._extenderProviderService.AddExtenderProvider(provider);
				}
			}
		}

		// Token: 0x060012B1 RID: 4785 RVA: 0x0006D100 File Offset: 0x0006B300
		protected override bool IsReloadNeeded()
		{
			if (!base.IsReloadNeeded())
			{
				return false;
			}
			if (this._documentType == null)
			{
				return true;
			}
			ICodeDomDesignerReload codeDomDesignerReload = this.CodeDomProvider as ICodeDomDesignerReload;
			if (codeDomDesignerReload == null)
			{
				return true;
			}
			bool flag = true;
			string name = this._documentType.Name;
			try
			{
				this.ClearDocument();
				this.EnsureDocument(base.GetService(typeof(IDesignerSerializationManager)) as IDesignerSerializationManager);
			}
			catch
			{
			}
			if (this._documentCompileUnit != null)
			{
				flag = codeDomDesignerReload.ShouldReloadDesigner(this._documentCompileUnit);
				flag |= (this._documentType == null || !this._documentType.Name.Equals(name));
			}
			return flag;
		}

		// Token: 0x060012B2 RID: 4786 RVA: 0x0006D1B0 File Offset: 0x0006B3B0
		protected override void OnBeginLoad()
		{
			IComponentChangeService componentChangeService = (IComponentChangeService)base.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				componentChangeService.ComponentRemoved -= this.OnComponentRemoved;
				componentChangeService.ComponentRename -= this.OnComponentRename;
			}
			base.OnBeginLoad();
		}

		// Token: 0x060012B3 RID: 4787 RVA: 0x0006D200 File Offset: 0x0006B400
		protected override void OnBeginUnload()
		{
			base.OnBeginUnload();
			this.ClearDocument();
		}

		// Token: 0x060012B4 RID: 4788 RVA: 0x0006D210 File Offset: 0x0006B410
		private void OnComponentRemoved(object sender, ComponentEventArgs e)
		{
			string name = e.Component.Site.Name;
			this.RemoveDeclaration(name);
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x0006D235 File Offset: 0x0006B435
		private void OnComponentRename(object sender, ComponentRenameEventArgs e)
		{
			this.OnComponentRename(e.Component, e.OldName, e.NewName);
		}

		// Token: 0x060012B6 RID: 4790 RVA: 0x0006D24F File Offset: 0x0006B44F
		private object OnCreateService(IServiceContainer container, Type serviceType)
		{
			if (serviceType == typeof(ComponentSerializationService))
			{
				return new CodeDomComponentSerializationService(base.LoaderHost);
			}
			return null;
		}

		// Token: 0x060012B7 RID: 4791 RVA: 0x0006D270 File Offset: 0x0006B470
		protected override void OnEndLoad(bool successful, ICollection errors)
		{
			base.OnEndLoad(successful, errors);
			if (successful)
			{
				IComponentChangeService componentChangeService = (IComponentChangeService)base.GetService(typeof(IComponentChangeService));
				if (componentChangeService != null)
				{
					componentChangeService.ComponentRemoved += this.OnComponentRemoved;
					componentChangeService.ComponentRename += this.OnComponentRename;
				}
			}
		}

		// Token: 0x060012B8 RID: 4792
		protected abstract CodeCompileUnit Parse();

		// Token: 0x060012B9 RID: 4793 RVA: 0x0006D2C8 File Offset: 0x0006B4C8
		protected override void PerformFlush(IDesignerSerializationManager manager)
		{
			CodeTypeDeclaration codeTypeDeclaration = null;
			if (this._rootSerializer != null)
			{
				codeTypeDeclaration = (this._rootSerializer.Serialize(manager, base.LoaderHost.RootComponent) as CodeTypeDeclaration);
			}
			else if (this._typeSerializer != null)
			{
				codeTypeDeclaration = this._typeSerializer.Serialize(manager, base.LoaderHost.RootComponent, base.LoaderHost.Container.Components);
			}
			CodeDomDesignerLoader.codemarkers.CodeMarker(7513);
			if (codeTypeDeclaration != null && this.IntegrateSerializedTree(manager, codeTypeDeclaration))
			{
				CodeDomDesignerLoader.codemarkers.CodeMarker(7515);
				this.Write(this._documentCompileUnit);
			}
		}

		// Token: 0x060012BA RID: 4794 RVA: 0x0006D368 File Offset: 0x0006B568
		protected override void PerformLoad(IDesignerSerializationManager manager)
		{
			this.EnsureDocument(manager);
			CodeDomDesignerLoader.codemarkers.CodeMarker(7527);
			if (this._rootSerializer != null)
			{
				this._rootSerializer.Deserialize(manager, this._documentType);
			}
			else
			{
				this._typeSerializer.Deserialize(manager, this._documentType);
			}
			CodeDomDesignerLoader.codemarkers.CodeMarker(7528);
			string baseComponentClassName = string.Format(CultureInfo.CurrentCulture, "{0}.{1}", new object[]
			{
				this._documentNamespace.Name,
				this._documentType.Name
			});
			base.SetBaseComponentClassName(baseComponentClassName);
		}

		// Token: 0x060012BB RID: 4795 RVA: 0x0006D408 File Offset: 0x0006B608
		protected virtual void OnComponentRename(object component, string oldName, string newName)
		{
			if (base.LoaderHost.RootComponent == component)
			{
				if (this._documentType != null)
				{
					this._documentType.Name = newName;
					return;
				}
			}
			else if (this._documentType != null)
			{
				CodeTypeMemberCollection members = this._documentType.Members;
				for (int i = 0; i < members.Count; i++)
				{
					if (members[i] is CodeMemberField && members[i].Name.Equals(oldName) && ((CodeMemberField)members[i]).Type.BaseType.Equals(TypeDescriptor.GetClassName(component)))
					{
						members[i].Name = newName;
						return;
					}
				}
			}
		}

		// Token: 0x060012BC RID: 4796 RVA: 0x0006D4B4 File Offset: 0x0006B6B4
		private void RemoveDeclaration(string name)
		{
			if (this._documentType != null)
			{
				CodeTypeMemberCollection members = this._documentType.Members;
				for (int i = 0; i < members.Count; i++)
				{
					if (members[i] is CodeMemberField && members[i].Name.Equals(name))
					{
						((IList)members).RemoveAt(i);
						return;
					}
				}
			}
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x0006D510 File Offset: 0x0006B710
		private void ThrowMissingService(Type serviceType)
		{
			throw new InvalidOperationException(SR.GetString("BasicDesignerLoaderMissingService", new object[]
			{
				serviceType.Name
			}))
			{
				HelpLink = "BasicDesignerLoaderMissingService"
			};
		}

		// Token: 0x060012BE RID: 4798 RVA: 0x0006D548 File Offset: 0x0006B748
		private static bool TypesEqual(CodeTypeReference typeLeft, CodeTypeReference typeRight)
		{
			if (typeLeft.ArrayRank != typeRight.ArrayRank)
			{
				return false;
			}
			if (!typeLeft.BaseType.Equals(typeRight.BaseType))
			{
				return false;
			}
			if (typeLeft.TypeArguments != null && typeRight.TypeArguments == null)
			{
				return false;
			}
			if (typeLeft.TypeArguments == null && typeRight.TypeArguments != null)
			{
				return false;
			}
			if (typeLeft.TypeArguments != null && typeRight.TypeArguments != null)
			{
				if (typeLeft.TypeArguments.Count != typeRight.TypeArguments.Count)
				{
					return false;
				}
				for (int i = 0; i < typeLeft.TypeArguments.Count; i++)
				{
					if (!CodeDomDesignerLoader.TypesEqual(typeLeft.TypeArguments[i], typeRight.TypeArguments[i]))
					{
						return false;
					}
				}
			}
			return typeLeft.ArrayRank <= 0 || CodeDomDesignerLoader.TypesEqual(typeLeft.ArrayElementType, typeRight.ArrayElementType);
		}

		// Token: 0x060012BF RID: 4799
		protected abstract void Write(CodeCompileUnit unit);

		// Token: 0x060012C0 RID: 4800 RVA: 0x0006D61C File Offset: 0x0006B81C
		ICollection IDesignerSerializationService.Deserialize(object serializationData)
		{
			if (!(serializationData is SerializationStore))
			{
				throw new ArgumentException(SR.GetString("CodeDomDesignerLoaderBadSerializationObject"))
				{
					HelpLink = "CodeDomDesignerLoaderBadSerializationObject"
				};
			}
			ComponentSerializationService componentSerializationService = base.GetService(typeof(ComponentSerializationService)) as ComponentSerializationService;
			if (componentSerializationService == null)
			{
				this.ThrowMissingService(typeof(ComponentSerializationService));
			}
			return componentSerializationService.Deserialize((SerializationStore)serializationData, base.LoaderHost.Container);
		}

		// Token: 0x060012C1 RID: 4801 RVA: 0x0006D690 File Offset: 0x0006B890
		object IDesignerSerializationService.Serialize(ICollection objects)
		{
			if (objects == null)
			{
				objects = new object[0];
			}
			ComponentSerializationService componentSerializationService = base.GetService(typeof(ComponentSerializationService)) as ComponentSerializationService;
			if (componentSerializationService == null)
			{
				this.ThrowMissingService(typeof(ComponentSerializationService));
			}
			SerializationStore serializationStore = componentSerializationService.CreateStore();
			using (serializationStore)
			{
				foreach (object value in objects)
				{
					componentSerializationService.Serialize(serializationStore, value);
				}
			}
			return serializationStore;
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x0006D73C File Offset: 0x0006B93C
		string INameCreationService.CreateName(IContainer container, Type dataType)
		{
			if (dataType == null)
			{
				throw new ArgumentNullException("dataType");
			}
			string text = dataType.Name;
			StringBuilder stringBuilder = new StringBuilder(text.Length);
			for (int i = 0; i < text.Length; i++)
			{
				if (!char.IsUpper(text[i]) || (i != 0 && i != text.Length - 1 && !char.IsUpper(text[i + 1])))
				{
					stringBuilder.Append(text.Substring(i));
					break;
				}
				stringBuilder.Append(char.ToLower(text[i], CultureInfo.CurrentCulture));
			}
			stringBuilder.Replace('`', '_');
			text = stringBuilder.ToString();
			CodeTypeDeclaration documentType = this._documentType;
			Hashtable hashtable = new Hashtable(StringComparer.CurrentCultureIgnoreCase);
			if (documentType != null)
			{
				foreach (object obj in documentType.Members)
				{
					CodeTypeMember codeTypeMember = (CodeTypeMember)obj;
					hashtable[codeTypeMember.Name] = codeTypeMember;
				}
			}
			string text2;
			if (container != null)
			{
				int num = 0;
				bool flag;
				do
				{
					num++;
					flag = false;
					text2 = string.Format(CultureInfo.CurrentCulture, "{0}{1}", new object[]
					{
						text,
						num.ToString(CultureInfo.InvariantCulture)
					});
					if (container != null && container.Components[text2] != null)
					{
						flag = true;
					}
					if (!flag && hashtable[text2] != null)
					{
						flag = true;
					}
				}
				while (flag);
			}
			else
			{
				text2 = text;
			}
			if (this._codeGenerator == null)
			{
				CodeDomProvider codeDomProvider = this.CodeDomProvider;
				if (codeDomProvider != null)
				{
					this._codeGenerator = codeDomProvider.CreateGenerator();
				}
			}
			if (this._codeGenerator != null)
			{
				text2 = this._codeGenerator.CreateValidIdentifier(text2);
			}
			return text2;
		}

		// Token: 0x060012C3 RID: 4803 RVA: 0x0006D904 File Offset: 0x0006BB04
		bool INameCreationService.IsValidName(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				return false;
			}
			if (this._codeGenerator == null)
			{
				CodeDomProvider codeDomProvider = this.CodeDomProvider;
				if (codeDomProvider != null)
				{
					this._codeGenerator = codeDomProvider.CreateGenerator();
				}
			}
			if (this._codeGenerator != null)
			{
				if (!this._codeGenerator.IsValidIdentifier(name))
				{
					return false;
				}
				if (!this._codeGenerator.IsValidIdentifier(name + "Handler"))
				{
					return false;
				}
			}
			if (!this.Loading)
			{
				CodeTypeDeclaration documentType = this._documentType;
				if (documentType != null)
				{
					foreach (object obj in documentType.Members)
					{
						CodeTypeMember codeTypeMember = (CodeTypeMember)obj;
						if (string.Equals(codeTypeMember.Name, name, StringComparison.OrdinalIgnoreCase))
						{
							return false;
						}
					}
				}
				if (this.Modified && base.LoaderHost.Container.Components[name] != null)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060012C4 RID: 4804 RVA: 0x0006DA10 File Offset: 0x0006BC10
		void INameCreationService.ValidateName(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				throw new ArgumentException(SR.GetString("CodeDomDesignerLoaderInvalidBlankIdentifier"))
				{
					HelpLink = "CodeDomDesignerLoaderInvalidIdentifier"
				};
			}
			if (this._codeGenerator == null)
			{
				CodeDomProvider codeDomProvider = this.CodeDomProvider;
				if (codeDomProvider != null)
				{
					this._codeGenerator = codeDomProvider.CreateGenerator();
				}
			}
			if (this._codeGenerator != null)
			{
				this._codeGenerator.ValidateIdentifier(name);
				try
				{
					this._codeGenerator.ValidateIdentifier(name + "_");
				}
				catch
				{
					throw new ArgumentException(SR.GetString("CodeDomDesignerLoaderInvalidIdentifier", new object[]
					{
						name
					}))
					{
						HelpLink = "CodeDomDesignerLoaderInvalidIdentifier"
					};
				}
			}
			if (!this.Loading)
			{
				bool flag = false;
				CodeTypeDeclaration documentType = this._documentType;
				if (documentType != null)
				{
					foreach (object obj in documentType.Members)
					{
						CodeTypeMember codeTypeMember = (CodeTypeMember)obj;
						if (string.Equals(codeTypeMember.Name, name, StringComparison.OrdinalIgnoreCase))
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag && this.Modified && base.LoaderHost.Container.Components[name] != null)
				{
					flag = true;
				}
				if (flag)
				{
					throw new ArgumentException(SR.GetString("CodeDomDesignerLoaderDupComponentName", new object[]
					{
						name
					}))
					{
						HelpLink = "CodeDomDesignerLoaderDupComponentName"
					};
				}
			}
		}

		// Token: 0x04000A24 RID: 2596
		private static TraceSwitch traceCDLoader = new TraceSwitch("CodeDomDesignerLoader", "Trace CodeDomDesignerLoader");

		// Token: 0x04000A25 RID: 2597
		private static CodeMarkers codemarkers = CodeMarkers.Instance;

		// Token: 0x04000A26 RID: 2598
		private static readonly int StateCodeDomDirty = BitVector32.CreateMask();

		// Token: 0x04000A27 RID: 2599
		private static readonly int StateCodeParserChecked = BitVector32.CreateMask(CodeDomDesignerLoader.StateCodeDomDirty);

		// Token: 0x04000A28 RID: 2600
		private static readonly int StateOwnTypeResolution = BitVector32.CreateMask(CodeDomDesignerLoader.StateCodeParserChecked);

		// Token: 0x04000A29 RID: 2601
		private BitVector32 _state;

		// Token: 0x04000A2A RID: 2602
		private IExtenderProvider[] _extenderProviders;

		// Token: 0x04000A2B RID: 2603
		private IExtenderProviderService _extenderProviderService;

		// Token: 0x04000A2C RID: 2604
		private ICodeGenerator _codeGenerator;

		// Token: 0x04000A2D RID: 2605
		private CodeDomSerializer _rootSerializer;

		// Token: 0x04000A2E RID: 2606
		private TypeCodeDomSerializer _typeSerializer;

		// Token: 0x04000A2F RID: 2607
		private CodeCompileUnit _documentCompileUnit;

		// Token: 0x04000A30 RID: 2608
		private CodeNamespace _documentNamespace;

		// Token: 0x04000A31 RID: 2609
		private CodeTypeDeclaration _documentType;

		// Token: 0x020004B2 RID: 1202
		[ProvideProperty("Modifiers", typeof(IComponent))]
		[ProvideProperty("GenerateMember", typeof(IComponent))]
		private class ModifiersExtenderProvider : IExtenderProvider
		{
			// Token: 0x06002BF4 RID: 11252 RVA: 0x001062F4 File Offset: 0x001044F4
			public bool CanExtend(object o)
			{
				IComponent component = o as IComponent;
				if (component == null)
				{
					return false;
				}
				IComponent baseComponent = this.GetBaseComponent(component);
				return o != baseComponent && TypeDescriptor.GetAttributes(o)[typeof(InheritanceAttribute)].Equals(InheritanceAttribute.NotInherited);
			}

			// Token: 0x06002BF5 RID: 11253 RVA: 0x00106340 File Offset: 0x00104540
			private IComponent GetBaseComponent(IComponent c)
			{
				IComponent result = null;
				if (c == null)
				{
					return null;
				}
				if (this._host == null)
				{
					ISite site = c.Site;
					if (site != null)
					{
						this._host = (IDesignerHost)site.GetService(typeof(IDesignerHost));
					}
				}
				if (this._host != null)
				{
					result = this._host.RootComponent;
				}
				return result;
			}

			// Token: 0x06002BF6 RID: 11254 RVA: 0x00106398 File Offset: 0x00104598
			[DesignOnly(true)]
			[DefaultValue(true)]
			[SRDescription("CodeDomDesignerLoaderPropGenerateMember")]
			[Category("Design")]
			[HelpKeyword("Designer_GenerateMember")]
			public bool GetGenerateMember(IComponent comp)
			{
				ISite site = comp.Site;
				if (site != null)
				{
					IDictionaryService dictionaryService = (IDictionaryService)site.GetService(typeof(IDictionaryService));
					if (dictionaryService != null)
					{
						object value = dictionaryService.GetValue("GenerateMember");
						if (value is bool)
						{
							return (bool)value;
						}
					}
				}
				return true;
			}

			// Token: 0x06002BF7 RID: 11255 RVA: 0x001063E4 File Offset: 0x001045E4
			[DesignOnly(true)]
			[TypeConverter(typeof(CodeDomDesignerLoader.ModifierConverter))]
			[DefaultValue(MemberAttributes.Private)]
			[SRDescription("CodeDomDesignerLoaderPropModifiers")]
			[Category("Design")]
			[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
			[HelpKeyword("Designer_Modifiers")]
			public MemberAttributes GetModifiers(IComponent comp)
			{
				ISite site = comp.Site;
				if (site != null)
				{
					IDictionaryService dictionaryService = (IDictionaryService)site.GetService(typeof(IDictionaryService));
					if (dictionaryService != null)
					{
						object value = dictionaryService.GetValue("Modifiers");
						if (value is MemberAttributes)
						{
							return (MemberAttributes)value;
						}
					}
				}
				PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(comp);
				PropertyDescriptor propertyDescriptor = properties["DefaultModifiers"];
				if (propertyDescriptor != null && propertyDescriptor.PropertyType == typeof(MemberAttributes))
				{
					return (MemberAttributes)propertyDescriptor.GetValue(comp);
				}
				return MemberAttributes.Private;
			}

			// Token: 0x06002BF8 RID: 11256 RVA: 0x00106474 File Offset: 0x00104674
			public void SetGenerateMember(IComponent comp, bool generate)
			{
				ISite site = comp.Site;
				if (site != null)
				{
					IDictionaryService dictionaryService = (IDictionaryService)site.GetService(typeof(IDictionaryService));
					bool generateMember = this.GetGenerateMember(comp);
					if (dictionaryService != null)
					{
						dictionaryService.SetValue("GenerateMember", generate);
					}
					if (generateMember && !generate)
					{
						CodeTypeDeclaration codeTypeDeclaration = site.GetService(typeof(CodeTypeDeclaration)) as CodeTypeDeclaration;
						string name = site.Name;
						if (codeTypeDeclaration != null && name != null)
						{
							foreach (object obj in codeTypeDeclaration.Members)
							{
								CodeTypeMember codeTypeMember = (CodeTypeMember)obj;
								CodeMemberField codeMemberField = codeTypeMember as CodeMemberField;
								if (codeMemberField != null && codeMemberField.Name.Equals(name))
								{
									codeTypeDeclaration.Members.Remove(codeMemberField);
									break;
								}
							}
						}
					}
				}
			}

			// Token: 0x06002BF9 RID: 11257 RVA: 0x0010656C File Offset: 0x0010476C
			public void SetModifiers(IComponent comp, MemberAttributes modifiers)
			{
				ISite site = comp.Site;
				if (site != null)
				{
					IDictionaryService dictionaryService = (IDictionaryService)site.GetService(typeof(IDictionaryService));
					if (dictionaryService != null)
					{
						dictionaryService.SetValue("Modifiers", modifiers);
					}
				}
			}

			// Token: 0x04001E85 RID: 7813
			private IDesignerHost _host;
		}

		// Token: 0x020004B3 RID: 1203
		[ProvideProperty("Modifiers", typeof(IComponent))]
		private class ModifiersInheritedExtenderProvider : IExtenderProvider
		{
			// Token: 0x06002BFB RID: 11259 RVA: 0x001065B0 File Offset: 0x001047B0
			public bool CanExtend(object o)
			{
				IComponent component = o as IComponent;
				if (component == null)
				{
					return false;
				}
				IComponent baseComponent = this.GetBaseComponent(component);
				if (o == baseComponent)
				{
					return false;
				}
				AttributeCollection attributes = TypeDescriptor.GetAttributes(o);
				return !attributes[typeof(InheritanceAttribute)].Equals(InheritanceAttribute.NotInherited);
			}

			// Token: 0x06002BFC RID: 11260 RVA: 0x00106600 File Offset: 0x00104800
			private IComponent GetBaseComponent(IComponent c)
			{
				IComponent result = null;
				if (c == null)
				{
					return null;
				}
				if (this._host == null)
				{
					ISite site = c.Site;
					if (site != null)
					{
						this._host = (IDesignerHost)site.GetService(typeof(IDesignerHost));
					}
				}
				if (this._host != null)
				{
					result = this._host.RootComponent;
				}
				return result;
			}

			// Token: 0x06002BFD RID: 11261 RVA: 0x00106658 File Offset: 0x00104858
			[DesignOnly(true)]
			[TypeConverter(typeof(CodeDomDesignerLoader.ModifierConverter))]
			[DefaultValue(MemberAttributes.Private)]
			[SRDescription("CodeDomDesignerLoaderPropModifiers")]
			[Category("Design")]
			[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
			public MemberAttributes GetModifiers(IComponent comp)
			{
				IComponent baseComponent = this.GetBaseComponent(comp);
				Type type = baseComponent.GetType();
				ISite site = comp.Site;
				if (site != null)
				{
					string name = site.Name;
					if (name != null)
					{
						FieldInfo field = TypeDescriptor.GetReflectionType(type).GetField(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
						if (field != null)
						{
							if (field.IsPrivate)
							{
								return MemberAttributes.Private;
							}
							if (field.IsPublic)
							{
								return MemberAttributes.Public;
							}
							if (field.IsFamily)
							{
								return MemberAttributes.Family;
							}
							if (field.IsAssembly)
							{
								return MemberAttributes.Assembly;
							}
							if (field.IsFamilyOrAssembly)
							{
								return MemberAttributes.FamilyOrAssembly;
							}
							if (field.IsFamilyAndAssembly)
							{
								return MemberAttributes.FamilyAndAssembly;
							}
						}
						else
						{
							PropertyInfo property = TypeDescriptor.GetReflectionType(type).GetProperty(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
							if (property != null)
							{
								MethodInfo[] accessors = property.GetAccessors(true);
								if (accessors != null && accessors.Length != 0)
								{
									MethodInfo methodInfo = accessors[0];
									if (methodInfo != null)
									{
										if (methodInfo.IsPrivate)
										{
											return MemberAttributes.Private;
										}
										if (methodInfo.IsPublic)
										{
											return MemberAttributes.Public;
										}
										if (methodInfo.IsFamily)
										{
											return MemberAttributes.Family;
										}
										if (methodInfo.IsAssembly)
										{
											return MemberAttributes.Assembly;
										}
										if (methodInfo.IsFamilyOrAssembly)
										{
											return MemberAttributes.FamilyOrAssembly;
										}
										if (methodInfo.IsFamilyAndAssembly)
										{
											return MemberAttributes.FamilyAndAssembly;
										}
									}
								}
							}
						}
					}
				}
				return MemberAttributes.Private;
			}

			// Token: 0x04001E86 RID: 7814
			private IDesignerHost _host;
		}

		// Token: 0x020004B4 RID: 1204
		private class ModifierConverter : TypeConverter
		{
			// Token: 0x06002BFF RID: 11263 RVA: 0x001067A1 File Offset: 0x001049A1
			public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
			{
				return this.GetConverter(context).CanConvertFrom(context, sourceType);
			}

			// Token: 0x06002C00 RID: 11264 RVA: 0x001067B1 File Offset: 0x001049B1
			public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
			{
				return this.GetConverter(context).CanConvertTo(context, destinationType);
			}

			// Token: 0x06002C01 RID: 11265 RVA: 0x001067C1 File Offset: 0x001049C1
			public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
			{
				return this.GetConverter(context).ConvertFrom(context, culture, value);
			}

			// Token: 0x06002C02 RID: 11266 RVA: 0x001067D2 File Offset: 0x001049D2
			public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
			{
				return this.GetConverter(context).ConvertTo(context, culture, value, destinationType);
			}

			// Token: 0x06002C03 RID: 11267 RVA: 0x001067E5 File Offset: 0x001049E5
			public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
			{
				return this.GetConverter(context).CreateInstance(context, propertyValues);
			}

			// Token: 0x06002C04 RID: 11268 RVA: 0x001067F8 File Offset: 0x001049F8
			private TypeConverter GetConverter(ITypeDescriptorContext context)
			{
				TypeConverter typeConverter = null;
				if (context != null)
				{
					CodeDomProvider codeDomProvider = (CodeDomProvider)context.GetService(typeof(CodeDomProvider));
					if (codeDomProvider != null)
					{
						typeConverter = codeDomProvider.GetConverter(typeof(MemberAttributes));
					}
				}
				if (typeConverter == null)
				{
					typeConverter = TypeDescriptor.GetConverter(typeof(MemberAttributes));
				}
				return typeConverter;
			}

			// Token: 0x06002C05 RID: 11269 RVA: 0x00106848 File Offset: 0x00104A48
			public override bool GetCreateInstanceSupported(ITypeDescriptorContext context)
			{
				return this.GetConverter(context).GetCreateInstanceSupported(context);
			}

			// Token: 0x06002C06 RID: 11270 RVA: 0x00106857 File Offset: 0x00104A57
			public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
			{
				return this.GetConverter(context).GetProperties(context, value, attributes);
			}

			// Token: 0x06002C07 RID: 11271 RVA: 0x00106868 File Offset: 0x00104A68
			public override bool GetPropertiesSupported(ITypeDescriptorContext context)
			{
				return this.GetConverter(context).GetPropertiesSupported(context);
			}

			// Token: 0x06002C08 RID: 11272 RVA: 0x00106878 File Offset: 0x00104A78
			public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
			{
				TypeConverter.StandardValuesCollection standardValuesCollection = this.GetConverter(context).GetStandardValues(context);
				if (standardValuesCollection != null && standardValuesCollection.Count > 0)
				{
					bool flag = false;
					foreach (object obj in standardValuesCollection)
					{
						MemberAttributes memberAttributes = (MemberAttributes)obj;
						if ((memberAttributes & MemberAttributes.AccessMask) == (MemberAttributes)0)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						ArrayList arrayList = new ArrayList(standardValuesCollection.Count);
						foreach (object obj2 in standardValuesCollection)
						{
							MemberAttributes memberAttributes2 = (MemberAttributes)obj2;
							if ((memberAttributes2 & MemberAttributes.AccessMask) != (MemberAttributes)0 && memberAttributes2 != MemberAttributes.AccessMask)
							{
								arrayList.Add(memberAttributes2);
							}
						}
						standardValuesCollection = new TypeConverter.StandardValuesCollection(arrayList);
					}
				}
				return standardValuesCollection;
			}

			// Token: 0x06002C09 RID: 11273 RVA: 0x00106978 File Offset: 0x00104B78
			public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
			{
				return this.GetConverter(context).GetStandardValuesExclusive(context);
			}

			// Token: 0x06002C0A RID: 11274 RVA: 0x00106987 File Offset: 0x00104B87
			public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
			{
				return this.GetConverter(context).GetStandardValuesSupported(context);
			}

			// Token: 0x06002C0B RID: 11275 RVA: 0x00106996 File Offset: 0x00104B96
			public override bool IsValid(ITypeDescriptorContext context, object value)
			{
				return this.GetConverter(context).IsValid(context, value);
			}
		}
	}
}
