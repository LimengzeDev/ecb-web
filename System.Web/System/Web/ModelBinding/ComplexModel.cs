using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace System.Web.ModelBinding
{
	// Token: 0x02000634 RID: 1588
	public class ComplexModel
	{
		// Token: 0x06004EF4 RID: 20212 RVA: 0x00112A20 File Offset: 0x00110C20
		public ComplexModel(ModelMetadata modelMetadata, IEnumerable<ModelMetadata> propertyMetadata)
		{
			if (modelMetadata == null)
			{
				throw new ArgumentNullException("modelMetadata");
			}
			if (propertyMetadata == null)
			{
				throw new ArgumentNullException("propertyMetadata");
			}
			this.ModelMetadata = modelMetadata;
			this.PropertyMetadata = new ReadOnlyCollection<ModelMetadata>(propertyMetadata.ToList<ModelMetadata>());
			this.Results = new Dictionary<ModelMetadata, ComplexModelResult>();
		}

		// Token: 0x170016CF RID: 5839
		// (get) Token: 0x06004EF5 RID: 20213 RVA: 0x00112A72 File Offset: 0x00110C72
		// (set) Token: 0x06004EF6 RID: 20214 RVA: 0x00112A7A File Offset: 0x00110C7A
		public ModelMetadata ModelMetadata { get; private set; }

		// Token: 0x170016D0 RID: 5840
		// (get) Token: 0x06004EF7 RID: 20215 RVA: 0x00112A83 File Offset: 0x00110C83
		// (set) Token: 0x06004EF8 RID: 20216 RVA: 0x00112A8B File Offset: 0x00110C8B
		public ReadOnlyCollection<ModelMetadata> PropertyMetadata { get; private set; }

		// Token: 0x170016D1 RID: 5841
		// (get) Token: 0x06004EF9 RID: 20217 RVA: 0x00112A94 File Offset: 0x00110C94
		// (set) Token: 0x06004EFA RID: 20218 RVA: 0x00112A9C File Offset: 0x00110C9C
		public IDictionary<ModelMetadata, ComplexModelResult> Results { get; private set; }
	}
}
