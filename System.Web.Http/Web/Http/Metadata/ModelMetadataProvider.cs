using System;
using System.Collections.Generic;

namespace System.Web.Http.Metadata
{
	// Token: 0x020000A3 RID: 163
	public abstract class ModelMetadataProvider
	{
		// Token: 0x060003A3 RID: 931
		public abstract IEnumerable<ModelMetadata> GetMetadataForProperties(object container, Type containerType);

		// Token: 0x060003A4 RID: 932
		public abstract ModelMetadata GetMetadataForProperty(Func<object> modelAccessor, Type containerType, string propertyName);

		// Token: 0x060003A5 RID: 933
		public abstract ModelMetadata GetMetadataForType(Func<object> modelAccessor, Type modelType);
	}
}
