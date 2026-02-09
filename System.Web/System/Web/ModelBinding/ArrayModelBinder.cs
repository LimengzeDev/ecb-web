using System;
using System.Collections.Generic;
using System.Linq;

namespace System.Web.ModelBinding
{
	// Token: 0x0200062B RID: 1579
	public class ArrayModelBinder<TElement> : CollectionModelBinder<TElement>
	{
		// Token: 0x06004EDA RID: 20186 RVA: 0x00112401 File Offset: 0x00110601
		protected override bool CreateOrReplaceCollection(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext, IList<TElement> newCollection)
		{
			bindingContext.Model = newCollection.ToArray<TElement>();
			return true;
		}
	}
}
