using System;
using System.Collections.Generic;

namespace System.Web.Http.Metadata.Providers
{
	// Token: 0x020000AC RID: 172
	public class EmptyModelMetadataProvider : AssociatedMetadataProvider<ModelMetadata>
	{
		// Token: 0x060003F7 RID: 1015 RVA: 0x0000FAF0 File Offset: 0x0000DCF0
		protected override ModelMetadata CreateMetadataPrototype(IEnumerable<Attribute> attributes, Type containerType, Type modelType, string propertyName)
		{
			return new ModelMetadata(this, containerType, null, modelType, propertyName);
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0000FAFD File Offset: 0x0000DCFD
		protected override ModelMetadata CreateMetadataFromPrototype(ModelMetadata prototype, Func<object> modelAccessor)
		{
			return new ModelMetadata(this, prototype.ContainerType, modelAccessor, prototype.ModelType, prototype.PropertyName);
		}
	}
}
