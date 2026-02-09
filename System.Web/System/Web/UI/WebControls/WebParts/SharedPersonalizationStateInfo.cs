using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200056A RID: 1386
	[Serializable]
	public sealed class SharedPersonalizationStateInfo : PersonalizationStateInfo
	{
		// Token: 0x0600465B RID: 18011 RVA: 0x000E7AC1 File Offset: 0x000E5CC1
		public SharedPersonalizationStateInfo(string path, DateTime lastUpdatedDate, int size, int sizeOfPersonalizations, int countOfPersonalizations) : base(path, lastUpdatedDate, size)
		{
			PersonalizationProviderHelper.CheckNegativeInteger(sizeOfPersonalizations, "sizeOfPersonalizations");
			PersonalizationProviderHelper.CheckNegativeInteger(countOfPersonalizations, "countOfPersonalizations");
			this._sizeOfPersonalizations = sizeOfPersonalizations;
			this._countOfPersonalizations = countOfPersonalizations;
		}

		// Token: 0x170014B9 RID: 5305
		// (get) Token: 0x0600465C RID: 18012 RVA: 0x000E7AF4 File Offset: 0x000E5CF4
		public int SizeOfPersonalizations
		{
			get
			{
				return this._sizeOfPersonalizations;
			}
		}

		// Token: 0x170014BA RID: 5306
		// (get) Token: 0x0600465D RID: 18013 RVA: 0x000E7AFC File Offset: 0x000E5CFC
		public int CountOfPersonalizations
		{
			get
			{
				return this._countOfPersonalizations;
			}
		}

		// Token: 0x0400269A RID: 9882
		private int _sizeOfPersonalizations;

		// Token: 0x0400269B RID: 9883
		private int _countOfPersonalizations;
	}
}
