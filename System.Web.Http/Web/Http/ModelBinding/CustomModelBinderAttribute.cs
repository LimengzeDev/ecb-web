using System;

namespace System.Web.Http.ModelBinding
{
	// Token: 0x020000B9 RID: 185
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface | AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
	public abstract class CustomModelBinderAttribute : Attribute
	{
		// Token: 0x0600042D RID: 1069
		public abstract IModelBinder GetBinder();

		// Token: 0x04000147 RID: 327
		internal const AttributeTargets ValidTargets = AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface | AttributeTargets.Parameter;
	}
}
