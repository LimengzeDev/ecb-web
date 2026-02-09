using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Web.Http.Metadata;

namespace System.Web.Http.ModelBinding.Binders
{
	// Token: 0x020000B2 RID: 178
	public class ComplexModelDto
	{
		// Token: 0x06000408 RID: 1032 RVA: 0x0000FE80 File Offset: 0x0000E080
		public ComplexModelDto(ModelMetadata modelMetadata, IEnumerable<ModelMetadata> propertyMetadata)
		{
			if (modelMetadata == null)
			{
				throw Error.ArgumentNull("modelMetadata");
			}
			if (propertyMetadata == null)
			{
				throw Error.ArgumentNull("propertyMetadata");
			}
			this.ModelMetadata = modelMetadata;
			this.PropertyMetadata = new Collection<ModelMetadata>(propertyMetadata.ToList<ModelMetadata>());
			this.Results = new Dictionary<ModelMetadata, ComplexModelDtoResult>();
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x0000FED2 File Offset: 0x0000E0D2
		// (set) Token: 0x0600040A RID: 1034 RVA: 0x0000FEDA File Offset: 0x0000E0DA
		public ModelMetadata ModelMetadata { get; private set; }

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x0000FEE3 File Offset: 0x0000E0E3
		// (set) Token: 0x0600040C RID: 1036 RVA: 0x0000FEEB File Offset: 0x0000E0EB
		public Collection<ModelMetadata> PropertyMetadata { get; private set; }

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x0000FEF4 File Offset: 0x0000E0F4
		// (set) Token: 0x0600040E RID: 1038 RVA: 0x0000FEFC File Offset: 0x0000E0FC
		public IDictionary<ModelMetadata, ComplexModelDtoResult> Results { get; private set; }
	}
}
