using System;

namespace System.Windows.Forms
{
	// Token: 0x0200027E RID: 638
	public interface IFeatureSupport
	{
		// Token: 0x06002658 RID: 9816
		bool IsPresent(object feature);

		// Token: 0x06002659 RID: 9817
		bool IsPresent(object feature, Version minimumVersion);

		// Token: 0x0600265A RID: 9818
		Version GetVersionPresent(object feature);
	}
}
