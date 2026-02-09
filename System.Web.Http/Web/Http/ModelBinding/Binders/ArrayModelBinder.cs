using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Controllers;

namespace System.Web.Http.ModelBinding.Binders
{
	// Token: 0x020000AF RID: 175
	public class ArrayModelBinder<TElement> : CollectionModelBinder<TElement>
	{
		// Token: 0x06000403 RID: 1027 RVA: 0x0000FE21 File Offset: 0x0000E021
		public override bool BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext)
		{
			return !bindingContext.ModelMetadata.IsReadOnly && base.BindModel(actionContext, bindingContext);
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0000FE3A File Offset: 0x0000E03A
		protected override bool CreateOrReplaceCollection(HttpActionContext actionContext, ModelBindingContext bindingContext, IList<TElement> newCollection)
		{
			bindingContext.Model = newCollection.ToArray<TElement>();
			return true;
		}
	}
}
