using System;
using System.Collections;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200053D RID: 1341
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	internal sealed class DelegatingTypeDescriptionProvider : TypeDescriptionProvider
	{
		// Token: 0x0600328A RID: 12938 RVA: 0x000E1ADB File Offset: 0x000DFCDB
		internal DelegatingTypeDescriptionProvider(Type type)
		{
			this._type = type;
		}

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x0600328B RID: 12939 RVA: 0x000E1AEA File Offset: 0x000DFCEA
		internal TypeDescriptionProvider Provider
		{
			get
			{
				return TypeDescriptor.GetProviderRecursive(this._type);
			}
		}

		// Token: 0x0600328C RID: 12940 RVA: 0x000E1AF7 File Offset: 0x000DFCF7
		public override object CreateInstance(IServiceProvider provider, Type objectType, Type[] argTypes, object[] args)
		{
			return this.Provider.CreateInstance(provider, objectType, argTypes, args);
		}

		// Token: 0x0600328D RID: 12941 RVA: 0x000E1B09 File Offset: 0x000DFD09
		public override IDictionary GetCache(object instance)
		{
			return this.Provider.GetCache(instance);
		}

		// Token: 0x0600328E RID: 12942 RVA: 0x000E1B17 File Offset: 0x000DFD17
		public override string GetFullComponentName(object component)
		{
			return this.Provider.GetFullComponentName(component);
		}

		// Token: 0x0600328F RID: 12943 RVA: 0x000E1B25 File Offset: 0x000DFD25
		public override ICustomTypeDescriptor GetExtendedTypeDescriptor(object instance)
		{
			return this.Provider.GetExtendedTypeDescriptor(instance);
		}

		// Token: 0x06003290 RID: 12944 RVA: 0x000E1B33 File Offset: 0x000DFD33
		protected internal override IExtenderProvider[] GetExtenderProviders(object instance)
		{
			return this.Provider.GetExtenderProviders(instance);
		}

		// Token: 0x06003291 RID: 12945 RVA: 0x000E1B41 File Offset: 0x000DFD41
		public override Type GetReflectionType(Type objectType, object instance)
		{
			return this.Provider.GetReflectionType(objectType, instance);
		}

		// Token: 0x06003292 RID: 12946 RVA: 0x000E1B50 File Offset: 0x000DFD50
		public override Type GetRuntimeType(Type objectType)
		{
			return this.Provider.GetRuntimeType(objectType);
		}

		// Token: 0x06003293 RID: 12947 RVA: 0x000E1B5E File Offset: 0x000DFD5E
		public override ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance)
		{
			return this.Provider.GetTypeDescriptor(objectType, instance);
		}

		// Token: 0x06003294 RID: 12948 RVA: 0x000E1B6D File Offset: 0x000DFD6D
		public override bool IsSupportedType(Type type)
		{
			return this.Provider.IsSupportedType(type);
		}

		// Token: 0x04002962 RID: 10594
		private Type _type;
	}
}
