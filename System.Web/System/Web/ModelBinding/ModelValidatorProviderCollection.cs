using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace System.Web.ModelBinding
{
	// Token: 0x02000661 RID: 1633
	public class ModelValidatorProviderCollection : Collection<ModelValidatorProvider>
	{
		// Token: 0x06005033 RID: 20531 RVA: 0x0011503C File Offset: 0x0011323C
		public ModelValidatorProviderCollection()
		{
		}

		// Token: 0x06005034 RID: 20532 RVA: 0x00115044 File Offset: 0x00113244
		public ModelValidatorProviderCollection(IList<ModelValidatorProvider> list) : base(list)
		{
		}

		// Token: 0x06005035 RID: 20533 RVA: 0x0011504D File Offset: 0x0011324D
		protected override void InsertItem(int index, ModelValidatorProvider item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			base.InsertItem(index, item);
		}

		// Token: 0x06005036 RID: 20534 RVA: 0x00115065 File Offset: 0x00113265
		protected override void SetItem(int index, ModelValidatorProvider item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			base.SetItem(index, item);
		}

		// Token: 0x06005037 RID: 20535 RVA: 0x00115080 File Offset: 0x00113280
		public IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, ModelBindingExecutionContext context)
		{
			return this.SelectMany((ModelValidatorProvider provider) => provider.GetValidators(metadata, context));
		}
	}
}
