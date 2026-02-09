using System;
using System.Web.ModelBinding;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200047B RID: 1147
	public class ModelMethodContext
	{
		// Token: 0x06003906 RID: 14598 RVA: 0x000B9AFE File Offset: 0x000B7CFE
		public ModelMethodContext(Page page)
		{
			if (page == null)
			{
				throw new ArgumentNullException("page");
			}
			this._page = page;
		}

		// Token: 0x170010A1 RID: 4257
		// (get) Token: 0x06003907 RID: 14599 RVA: 0x000B9B1B File Offset: 0x000B7D1B
		public ModelStateDictionary ModelState
		{
			get
			{
				return this._page.ModelState;
			}
		}

		// Token: 0x170010A2 RID: 4258
		// (get) Token: 0x06003908 RID: 14600 RVA: 0x000B9B28 File Offset: 0x000B7D28
		public static ModelMethodContext Current
		{
			get
			{
				Page page = HttpContext.Current.Handler as Page;
				if (page != null)
				{
					return new ModelMethodContext(page);
				}
				return null;
			}
		}

		// Token: 0x06003909 RID: 14601 RVA: 0x000B9B50 File Offset: 0x000B7D50
		public virtual void UpdateModel<TModel>(TModel model) where TModel : class
		{
			this._page.UpdateModel<TModel>(model);
		}

		// Token: 0x0600390A RID: 14602 RVA: 0x000B9B5E File Offset: 0x000B7D5E
		public virtual void UpdateModel<TModel>(TModel model, IValueProvider valueProvider) where TModel : class
		{
			this._page.UpdateModel<TModel>(model, valueProvider);
		}

		// Token: 0x0600390B RID: 14603 RVA: 0x000B9B6D File Offset: 0x000B7D6D
		public virtual bool TryUpdateModel<TModel>(TModel model) where TModel : class
		{
			return this._page.TryUpdateModel<TModel>(model);
		}

		// Token: 0x0600390C RID: 14604 RVA: 0x000B9B7B File Offset: 0x000B7D7B
		public virtual bool TryUpdateModel<TModel>(TModel model, IValueProvider valueProvider) where TModel : class
		{
			return this._page.TryUpdateModel<TModel>(model, valueProvider);
		}

		// Token: 0x040022A0 RID: 8864
		private Page _page;
	}
}
