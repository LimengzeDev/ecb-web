using System;

namespace System.Web.ModelBinding
{
	// Token: 0x0200065B RID: 1627
	public static class ModelMetadataProviders
	{
		// Token: 0x17001716 RID: 5910
		// (get) Token: 0x06005003 RID: 20483 RVA: 0x00114C93 File Offset: 0x00112E93
		// (set) Token: 0x06005004 RID: 20484 RVA: 0x00114C9A File Offset: 0x00112E9A
		public static ModelMetadataProvider Current
		{
			get
			{
				return ModelMetadataProviders._current;
			}
			set
			{
				ModelMetadataProviders._current = (value ?? new EmptyModelMetadataProvider());
			}
		}

		// Token: 0x04002AAC RID: 10924
		private static ModelMetadataProvider _current = new DataAnnotationsModelMetadataProvider();
	}
}
