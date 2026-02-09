using System;

namespace System.Data.Common
{
	// Token: 0x020002FB RID: 763
	[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
	[Serializable]
	public sealed class DbProviderSpecificTypePropertyAttribute : Attribute
	{
		// Token: 0x06003096 RID: 12438 RVA: 0x00130208 File Offset: 0x0012F608
		public DbProviderSpecificTypePropertyAttribute(bool isProviderSpecificTypeProperty)
		{
			this._isProviderSpecificTypeProperty = isProviderSpecificTypeProperty;
		}

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x06003097 RID: 12439 RVA: 0x00130224 File Offset: 0x0012F624
		public bool IsProviderSpecificTypeProperty
		{
			get
			{
				return this._isProviderSpecificTypeProperty;
			}
		}

		// Token: 0x04001D46 RID: 7494
		private bool _isProviderSpecificTypeProperty;
	}
}
