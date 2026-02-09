using System;

namespace System.Windows.Forms
{
	// Token: 0x02000292 RID: 658
	internal interface ISupportOleDropSource
	{
		// Token: 0x060026E0 RID: 9952
		void OnQueryContinueDrag(QueryContinueDragEventArgs qcdevent);

		// Token: 0x060026E1 RID: 9953
		void OnGiveFeedback(GiveFeedbackEventArgs gfbevent);
	}
}
