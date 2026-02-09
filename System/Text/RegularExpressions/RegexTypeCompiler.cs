using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Reflection.Emit;
using System.Security;
using System.Security.Permissions;
using System.Threading;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000691 RID: 1681
	internal class RegexTypeCompiler : RegexCompiler
	{
		// Token: 0x06003E8D RID: 16013 RVA: 0x0010389C File Offset: 0x00101A9C
		internal RegexTypeCompiler(AssemblyName an, CustomAttributeBuilder[] attribs, string resourceFile)
		{
			new ReflectionPermission(PermissionState.Unrestricted).Assert();
			try
			{
				List<CustomAttributeBuilder> list = new List<CustomAttributeBuilder>();
				ConstructorInfo constructor = typeof(SecurityTransparentAttribute).GetConstructor(Type.EmptyTypes);
				CustomAttributeBuilder item = new CustomAttributeBuilder(constructor, new object[0]);
				list.Add(item);
				ConstructorInfo constructor2 = typeof(SecurityRulesAttribute).GetConstructor(new Type[]
				{
					typeof(SecurityRuleSet)
				});
				CustomAttributeBuilder item2 = new CustomAttributeBuilder(constructor2, new object[]
				{
					SecurityRuleSet.Level2
				});
				list.Add(item2);
				this._assembly = AppDomain.CurrentDomain.DefineDynamicAssembly(an, AssemblyBuilderAccess.RunAndSave, list);
				this._module = this._assembly.DefineDynamicModule(an.Name + ".dll");
				if (attribs != null)
				{
					for (int i = 0; i < attribs.Length; i++)
					{
						this._assembly.SetCustomAttribute(attribs[i]);
					}
				}
				if (resourceFile != null)
				{
					this._assembly.DefineUnmanagedResource(resourceFile);
				}
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x06003E8E RID: 16014 RVA: 0x001039AC File Offset: 0x00101BAC
		internal Type FactoryTypeFromCode(RegexCode code, RegexOptions options, string typeprefix)
		{
			this._code = code;
			this._codes = code._codes;
			this._strings = code._strings;
			this._fcPrefix = code._fcPrefix;
			this._bmPrefix = code._bmPrefix;
			this._anchors = code._anchors;
			this._trackcount = code._trackcount;
			this._options = options;
			string str = Interlocked.Increment(ref RegexTypeCompiler._typeCount).ToString(CultureInfo.InvariantCulture);
			string typename = typeprefix + "Runner" + str;
			string typename2 = typeprefix + "Factory" + str;
			this.DefineType(typename, false, typeof(RegexRunner));
			this.DefineMethod("Go", null);
			base.GenerateGo();
			this.BakeMethod();
			this.DefineMethod("FindFirstChar", typeof(bool));
			base.GenerateFindFirstChar();
			this.BakeMethod();
			this.DefineMethod("InitTrackCount", null);
			base.GenerateInitTrackCount();
			this.BakeMethod();
			Type newtype = this.BakeType();
			this.DefineType(typename2, false, typeof(RegexRunnerFactory));
			this.DefineMethod("CreateInstance", typeof(RegexRunner));
			this.GenerateCreateInstance(newtype);
			this.BakeMethod();
			return this.BakeType();
		}

		// Token: 0x06003E8F RID: 16015 RVA: 0x00103AEC File Offset: 0x00101CEC
		internal void GenerateRegexType(string pattern, RegexOptions opts, string name, bool ispublic, RegexCode code, RegexTree tree, Type factory, TimeSpan matchTimeout)
		{
			FieldInfo ft = this.RegexField("pattern");
			FieldInfo ft2 = this.RegexField("roptions");
			FieldInfo ft3 = this.RegexField("factory");
			FieldInfo field = this.RegexField("caps");
			FieldInfo field2 = this.RegexField("capnames");
			FieldInfo ft4 = this.RegexField("capslist");
			FieldInfo ft5 = this.RegexField("capsize");
			FieldInfo ft6 = this.RegexField("internalMatchTimeout");
			Type[] array = new Type[0];
			this.DefineType(name, ispublic, typeof(Regex));
			this._methbuilder = null;
			MethodAttributes attributes = MethodAttributes.Public;
			ConstructorBuilder constructorBuilder = this._typebuilder.DefineConstructor(attributes, CallingConventions.Standard, array);
			this._ilg = constructorBuilder.GetILGenerator();
			base.Ldthis();
			this._ilg.Emit(OpCodes.Call, typeof(Regex).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[0], new ParameterModifier[0]));
			base.Ldthis();
			base.Ldstr(pattern);
			base.Stfld(ft);
			base.Ldthis();
			base.Ldc((int)opts);
			base.Stfld(ft2);
			base.Ldthis();
			base.LdcI8(matchTimeout.Ticks);
			base.Call(typeof(TimeSpan).GetMethod("FromTicks", BindingFlags.Static | BindingFlags.Public));
			base.Stfld(ft6);
			base.Ldthis();
			base.Newobj(factory.GetConstructor(array));
			base.Stfld(ft3);
			if (code._caps != null)
			{
				this.GenerateCreateHashtable(field, code._caps);
			}
			if (tree._capnames != null)
			{
				this.GenerateCreateHashtable(field2, tree._capnames);
			}
			if (tree._capslist != null)
			{
				base.Ldthis();
				base.Ldc(tree._capslist.Length);
				this._ilg.Emit(OpCodes.Newarr, typeof(string));
				base.Stfld(ft4);
				for (int i = 0; i < tree._capslist.Length; i++)
				{
					base.Ldthisfld(ft4);
					base.Ldc(i);
					base.Ldstr(tree._capslist[i]);
					this._ilg.Emit(OpCodes.Stelem_Ref);
				}
			}
			base.Ldthis();
			base.Ldc(code._capsize);
			base.Stfld(ft5);
			base.Ldthis();
			base.Call(typeof(Regex).GetMethod("InitializeReferences", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic));
			base.Ret();
			this._methbuilder = null;
			attributes = MethodAttributes.Public;
			ConstructorBuilder constructorBuilder2 = this._typebuilder.DefineConstructor(attributes, CallingConventions.Standard, new Type[]
			{
				typeof(TimeSpan)
			});
			this._ilg = constructorBuilder2.GetILGenerator();
			base.Ldthis();
			this._ilg.Emit(OpCodes.Call, constructorBuilder);
			this._ilg.Emit(OpCodes.Ldarg_1);
			base.Call(typeof(Regex).GetMethod("ValidateMatchTimeout", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic));
			base.Ldthis();
			this._ilg.Emit(OpCodes.Ldarg_1);
			base.Stfld(ft6);
			base.Ret();
			this._typebuilder.CreateType();
			this._ilg = null;
			this._typebuilder = null;
		}

		// Token: 0x06003E90 RID: 16016 RVA: 0x00103E0C File Offset: 0x0010200C
		internal void GenerateCreateHashtable(FieldInfo field, Hashtable ht)
		{
			MethodInfo method = typeof(Hashtable).GetMethod("Add", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			base.Ldthis();
			base.Newobj(typeof(Hashtable).GetConstructor(new Type[0]));
			base.Stfld(field);
			IDictionaryEnumerator enumerator = ht.GetEnumerator();
			while (enumerator.MoveNext())
			{
				base.Ldthisfld(field);
				if (enumerator.Key is int)
				{
					base.Ldc((int)enumerator.Key);
					this._ilg.Emit(OpCodes.Box, typeof(int));
				}
				else
				{
					base.Ldstr((string)enumerator.Key);
				}
				base.Ldc((int)enumerator.Value);
				this._ilg.Emit(OpCodes.Box, typeof(int));
				base.Callvirt(method);
			}
		}

		// Token: 0x06003E91 RID: 16017 RVA: 0x00103EF3 File Offset: 0x001020F3
		private FieldInfo RegexField(string fieldname)
		{
			return typeof(Regex).GetField(fieldname, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}

		// Token: 0x06003E92 RID: 16018 RVA: 0x00103F07 File Offset: 0x00102107
		internal void Save()
		{
			this._assembly.Save(this._assembly.GetName().Name + ".dll");
		}

		// Token: 0x06003E93 RID: 16019 RVA: 0x00103F2E File Offset: 0x0010212E
		internal void GenerateCreateInstance(Type newtype)
		{
			base.Newobj(newtype.GetConstructor(new Type[0]));
			base.Ret();
		}

		// Token: 0x06003E94 RID: 16020 RVA: 0x00103F48 File Offset: 0x00102148
		internal void DefineType(string typename, bool ispublic, Type inheritfromclass)
		{
			if (ispublic)
			{
				this._typebuilder = this._module.DefineType(typename, TypeAttributes.Public, inheritfromclass);
				return;
			}
			this._typebuilder = this._module.DefineType(typename, TypeAttributes.NotPublic, inheritfromclass);
		}

		// Token: 0x06003E95 RID: 16021 RVA: 0x00103F78 File Offset: 0x00102178
		internal void DefineMethod(string methname, Type returntype)
		{
			MethodAttributes attributes = MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.Virtual;
			this._methbuilder = this._typebuilder.DefineMethod(methname, attributes, returntype, null);
			this._ilg = this._methbuilder.GetILGenerator();
		}

		// Token: 0x06003E96 RID: 16022 RVA: 0x00103FAE File Offset: 0x001021AE
		internal void BakeMethod()
		{
			this._methbuilder = null;
		}

		// Token: 0x06003E97 RID: 16023 RVA: 0x00103FB8 File Offset: 0x001021B8
		internal Type BakeType()
		{
			Type result = this._typebuilder.CreateType();
			this._typebuilder = null;
			return result;
		}

		// Token: 0x04002D98 RID: 11672
		private static int _typeCount = 0;

		// Token: 0x04002D99 RID: 11673
		private static LocalDataStoreSlot _moduleSlot = Thread.AllocateDataSlot();

		// Token: 0x04002D9A RID: 11674
		private AssemblyBuilder _assembly;

		// Token: 0x04002D9B RID: 11675
		private ModuleBuilder _module;

		// Token: 0x04002D9C RID: 11676
		private TypeBuilder _typebuilder;

		// Token: 0x04002D9D RID: 11677
		private MethodBuilder _methbuilder;
	}
}
