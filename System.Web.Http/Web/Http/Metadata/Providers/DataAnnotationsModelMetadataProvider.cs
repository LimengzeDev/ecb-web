using System;
using System.Collections.Generic;

namespace System.Web.Http.Metadata.Providers
{
	// Token: 0x020000AB RID: 171
	public class DataAnnotationsModelMetadataProvider : AssociatedMetadataProvider<CachedDataAnnotationsModelMetadata>
	{
		// Token: 0x060003F4 RID: 1012 RVA: 0x0000FAD2 File Offset: 0x0000DCD2
		protected override CachedDataAnnotationsModelMetadata CreateMetadataPrototype(IEnumerable<Attribute> attributes, Type containerType, Type modelType, string propertyName)
		{
			return new CachedDataAnnotationsModelMetadata(this, containerType, modelType, propertyName, attributes);
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x0000FADF File Offset: 0x0000DCDF
		protected override CachedDataAnnotationsModelMetadata CreateMetadataFromPrototype(CachedDataAnnotationsModelMetadata prototype, Func<object> modelAccessor)
		{
			return new CachedDataAnnotationsModelMetadata(prototype, modelAccessor);
		}
	}
}
