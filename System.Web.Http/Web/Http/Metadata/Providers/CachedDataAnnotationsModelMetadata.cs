using System;
using System.Collections.Generic;
using System.Security;

namespace System.Web.Http.Metadata.Providers
{
	// Token: 0x020000AA RID: 170
	public class CachedDataAnnotationsModelMetadata : CachedModelMetadata<CachedDataAnnotationsMetadataAttributes>
	{
		// Token: 0x060003EF RID: 1007 RVA: 0x0000FA15 File Offset: 0x0000DC15
		public CachedDataAnnotationsModelMetadata(CachedDataAnnotationsModelMetadata prototype, Func<object> modelAccessor) : base(prototype, modelAccessor)
		{
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0000FA1F File Offset: 0x0000DC1F
		public CachedDataAnnotationsModelMetadata(DataAnnotationsModelMetadataProvider provider, Type containerType, Type modelType, string propertyName, IEnumerable<Attribute> attributes) : base(provider, containerType, modelType, propertyName, new CachedDataAnnotationsMetadataAttributes(attributes))
		{
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0000FA33 File Offset: 0x0000DC33
		[SecuritySafeCritical]
		protected override bool ComputeConvertEmptyStringToNull()
		{
			if (base.PrototypeCache.DisplayFormat == null)
			{
				return base.ComputeConvertEmptyStringToNull();
			}
			return base.PrototypeCache.DisplayFormat.ConvertEmptyStringToNull;
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0000FA59 File Offset: 0x0000DC59
		[SecuritySafeCritical]
		protected override string ComputeDescription()
		{
			if (base.PrototypeCache.Display == null)
			{
				return base.ComputeDescription();
			}
			return base.PrototypeCache.Display.GetDescription();
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x0000FA80 File Offset: 0x0000DC80
		[SecuritySafeCritical]
		protected override bool ComputeIsReadOnly()
		{
			if (base.PrototypeCache.Editable != null)
			{
				return !base.PrototypeCache.Editable.AllowEdit;
			}
			if (base.PrototypeCache.ReadOnly != null)
			{
				return base.PrototypeCache.ReadOnly.IsReadOnly;
			}
			return base.ComputeIsReadOnly();
		}
	}
}
