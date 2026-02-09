using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000656 RID: 1622
	public static class ModelBinders
	{
		// Token: 0x170016F7 RID: 5879
		// (get) Token: 0x06004FBD RID: 20413 RVA: 0x001147BC File Offset: 0x001129BC
		public static ModelBinderDictionary Binders
		{
			get
			{
				return ModelBinders._binders;
			}
		}

		// Token: 0x06004FBE RID: 20414 RVA: 0x001147C4 File Offset: 0x001129C4
		private static ModelBinderDictionary CreateDefaultBinderDictionary()
		{
			return new ModelBinderDictionary();
		}

		// Token: 0x04002A8D RID: 10893
		private static readonly ModelBinderDictionary _binders = ModelBinders.CreateDefaultBinderDictionary();
	}
}
