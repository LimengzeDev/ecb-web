using System;
using System.Globalization;
using System.Reflection;

namespace System.Web.Compilation
{
	// Token: 0x02000837 RID: 2103
	internal class DelayLoadType : Type
	{
		// Token: 0x06006454 RID: 25684 RVA: 0x00160159 File Offset: 0x0015E359
		public DelayLoadType(string assemblyName, string typeName)
		{
			this._assemblyName = assemblyName;
			this._typeName = typeName;
		}

		// Token: 0x17001C3F RID: 7231
		// (get) Token: 0x06006455 RID: 25685 RVA: 0x00144124 File Offset: 0x00142324
		internal static bool Enabled
		{
			get
			{
				return BuildManagerHost.InClientBuildManager;
			}
		}

		// Token: 0x17001C40 RID: 7232
		// (get) Token: 0x06006456 RID: 25686 RVA: 0x00160170 File Offset: 0x0015E370
		public Type Type
		{
			get
			{
				if (this._type == null)
				{
					Assembly assembly = Assembly.Load(this._assemblyName);
					this._type = assembly.GetType(this._typeName);
				}
				return this._type;
			}
		}

		// Token: 0x17001C41 RID: 7233
		// (get) Token: 0x06006457 RID: 25687 RVA: 0x001601AF File Offset: 0x0015E3AF
		public string AssemblyName
		{
			get
			{
				return this._assemblyName;
			}
		}

		// Token: 0x17001C42 RID: 7234
		// (get) Token: 0x06006458 RID: 25688 RVA: 0x001601B7 File Offset: 0x0015E3B7
		public string TypeName
		{
			get
			{
				return this._typeName;
			}
		}

		// Token: 0x17001C43 RID: 7235
		// (get) Token: 0x06006459 RID: 25689 RVA: 0x001601BF File Offset: 0x0015E3BF
		public override Assembly Assembly
		{
			get
			{
				return this.Type.Assembly;
			}
		}

		// Token: 0x17001C44 RID: 7236
		// (get) Token: 0x0600645A RID: 25690 RVA: 0x001601CC File Offset: 0x0015E3CC
		public override string AssemblyQualifiedName
		{
			get
			{
				return this.Type.AssemblyQualifiedName;
			}
		}

		// Token: 0x17001C45 RID: 7237
		// (get) Token: 0x0600645B RID: 25691 RVA: 0x001601D9 File Offset: 0x0015E3D9
		public override Type BaseType
		{
			get
			{
				return this.Type.BaseType;
			}
		}

		// Token: 0x17001C46 RID: 7238
		// (get) Token: 0x0600645C RID: 25692 RVA: 0x001601E6 File Offset: 0x0015E3E6
		public override string FullName
		{
			get
			{
				return this.Type.FullName;
			}
		}

		// Token: 0x17001C47 RID: 7239
		// (get) Token: 0x0600645D RID: 25693 RVA: 0x001601F3 File Offset: 0x0015E3F3
		public override Guid GUID
		{
			get
			{
				return this.Type.GUID;
			}
		}

		// Token: 0x0600645E RID: 25694 RVA: 0x00160200 File Offset: 0x0015E400
		protected override TypeAttributes GetAttributeFlagsImpl()
		{
			return this.Type.Attributes;
		}

		// Token: 0x0600645F RID: 25695 RVA: 0x0016020D File Offset: 0x0015E40D
		protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			return this.Type.GetConstructor(bindingAttr, binder, callConvention, types, modifiers);
		}

		// Token: 0x06006460 RID: 25696 RVA: 0x00160221 File Offset: 0x0015E421
		public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr)
		{
			return this.Type.GetConstructors(bindingAttr);
		}

		// Token: 0x06006461 RID: 25697 RVA: 0x0016022F File Offset: 0x0015E42F
		public override Type GetElementType()
		{
			return this.Type.GetElementType();
		}

		// Token: 0x06006462 RID: 25698 RVA: 0x0016023C File Offset: 0x0015E43C
		public override EventInfo GetEvent(string name, BindingFlags bindingAttr)
		{
			return this.Type.GetEvent(name, bindingAttr);
		}

		// Token: 0x06006463 RID: 25699 RVA: 0x0016024B File Offset: 0x0015E44B
		public override EventInfo[] GetEvents(BindingFlags bindingAttr)
		{
			return this.Type.GetEvents(bindingAttr);
		}

		// Token: 0x06006464 RID: 25700 RVA: 0x00160259 File Offset: 0x0015E459
		public override FieldInfo GetField(string name, BindingFlags bindingAttr)
		{
			return this.Type.GetField(name, bindingAttr);
		}

		// Token: 0x06006465 RID: 25701 RVA: 0x00160268 File Offset: 0x0015E468
		public override FieldInfo[] GetFields(BindingFlags bindingAttr)
		{
			return this.Type.GetFields(bindingAttr);
		}

		// Token: 0x06006466 RID: 25702 RVA: 0x00160276 File Offset: 0x0015E476
		public override Type GetInterface(string name, bool ignoreCase)
		{
			return this.Type.GetInterface(name, ignoreCase);
		}

		// Token: 0x06006467 RID: 25703 RVA: 0x00160285 File Offset: 0x0015E485
		public override Type[] GetInterfaces()
		{
			return this.Type.GetInterfaces();
		}

		// Token: 0x06006468 RID: 25704 RVA: 0x00160292 File Offset: 0x0015E492
		public override MemberInfo[] GetMembers(BindingFlags bindingAttr)
		{
			return this.Type.GetMembers(bindingAttr);
		}

		// Token: 0x06006469 RID: 25705 RVA: 0x001602A0 File Offset: 0x0015E4A0
		protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			return this.Type.GetMethod(name, bindingAttr, binder, callConvention, types, modifiers);
		}

		// Token: 0x0600646A RID: 25706 RVA: 0x001602B6 File Offset: 0x0015E4B6
		public override MethodInfo[] GetMethods(BindingFlags bindingAttr)
		{
			return this.Type.GetMethods(bindingAttr);
		}

		// Token: 0x0600646B RID: 25707 RVA: 0x001602C4 File Offset: 0x0015E4C4
		public override Type GetNestedType(string name, BindingFlags bindingAttr)
		{
			return this.Type.GetNestedType(name, bindingAttr);
		}

		// Token: 0x0600646C RID: 25708 RVA: 0x001602D3 File Offset: 0x0015E4D3
		public override Type[] GetNestedTypes(BindingFlags bindingAttr)
		{
			return this.Type.GetNestedTypes(bindingAttr);
		}

		// Token: 0x0600646D RID: 25709 RVA: 0x001602E1 File Offset: 0x0015E4E1
		public override PropertyInfo[] GetProperties(BindingFlags bindingAttr)
		{
			return this.Type.GetProperties(bindingAttr);
		}

		// Token: 0x0600646E RID: 25710 RVA: 0x001602EF File Offset: 0x0015E4EF
		protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers)
		{
			return this.Type.GetProperty(name, bindingAttr, binder, returnType, types, modifiers);
		}

		// Token: 0x0600646F RID: 25711 RVA: 0x00160305 File Offset: 0x0015E505
		protected override bool HasElementTypeImpl()
		{
			return this.Type.HasElementType;
		}

		// Token: 0x06006470 RID: 25712 RVA: 0x00160314 File Offset: 0x0015E514
		public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters)
		{
			return this.Type.InvokeMember(name, invokeAttr, binder, target, args, modifiers, culture, namedParameters);
		}

		// Token: 0x06006471 RID: 25713 RVA: 0x00160339 File Offset: 0x0015E539
		protected override bool IsArrayImpl()
		{
			return this.Type.IsArray;
		}

		// Token: 0x06006472 RID: 25714 RVA: 0x00160346 File Offset: 0x0015E546
		protected override bool IsByRefImpl()
		{
			return this.Type.IsByRef;
		}

		// Token: 0x06006473 RID: 25715 RVA: 0x00160353 File Offset: 0x0015E553
		protected override bool IsCOMObjectImpl()
		{
			return this.Type.IsCOMObject;
		}

		// Token: 0x06006474 RID: 25716 RVA: 0x00160360 File Offset: 0x0015E560
		protected override bool IsPointerImpl()
		{
			return this.Type.IsPointer;
		}

		// Token: 0x06006475 RID: 25717 RVA: 0x0016036D File Offset: 0x0015E56D
		protected override bool IsPrimitiveImpl()
		{
			return this.Type.IsPrimitive;
		}

		// Token: 0x17001C48 RID: 7240
		// (get) Token: 0x06006476 RID: 25718 RVA: 0x0016037A File Offset: 0x0015E57A
		public override Module Module
		{
			get
			{
				return this.Type.Module;
			}
		}

		// Token: 0x17001C49 RID: 7241
		// (get) Token: 0x06006477 RID: 25719 RVA: 0x00160387 File Offset: 0x0015E587
		public override string Namespace
		{
			get
			{
				return this.Type.Namespace;
			}
		}

		// Token: 0x17001C4A RID: 7242
		// (get) Token: 0x06006478 RID: 25720 RVA: 0x00160394 File Offset: 0x0015E594
		public override Type UnderlyingSystemType
		{
			get
			{
				return this.Type.UnderlyingSystemType;
			}
		}

		// Token: 0x06006479 RID: 25721 RVA: 0x001603A1 File Offset: 0x0015E5A1
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return this.Type.GetCustomAttributes(attributeType, inherit);
		}

		// Token: 0x0600647A RID: 25722 RVA: 0x001603B0 File Offset: 0x0015E5B0
		public override object[] GetCustomAttributes(bool inherit)
		{
			return this.Type.GetCustomAttributes(inherit);
		}

		// Token: 0x0600647B RID: 25723 RVA: 0x001603BE File Offset: 0x0015E5BE
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return this.Type.IsDefined(attributeType, inherit);
		}

		// Token: 0x17001C4B RID: 7243
		// (get) Token: 0x0600647C RID: 25724 RVA: 0x001603CD File Offset: 0x0015E5CD
		public override string Name
		{
			get
			{
				return this.Type.Name;
			}
		}

		// Token: 0x040033DB RID: 13275
		private Type _type;

		// Token: 0x040033DC RID: 13276
		private string _assemblyName;

		// Token: 0x040033DD RID: 13277
		private string _typeName;
	}
}
