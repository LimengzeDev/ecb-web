using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000541 RID: 1345
	public interface ITrackingPersonalizable
	{
		// Token: 0x17001433 RID: 5171
		// (get) Token: 0x060044C1 RID: 17601
		bool TracksChanges { get; }

		// Token: 0x060044C2 RID: 17602
		void BeginLoad();

		// Token: 0x060044C3 RID: 17603
		void BeginSave();

		// Token: 0x060044C4 RID: 17604
		void EndLoad();

		// Token: 0x060044C5 RID: 17605
		void EndSave();
	}
}
