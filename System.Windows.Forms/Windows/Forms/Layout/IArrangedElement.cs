using System;
using System.ComponentModel;
using System.Drawing;

namespace System.Windows.Forms.Layout
{
	// Token: 0x020004DA RID: 1242
	internal interface IArrangedElement : IComponent, IDisposable
	{
		// Token: 0x1700141E RID: 5150
		// (get) Token: 0x06005286 RID: 21126
		Rectangle Bounds { get; }

		// Token: 0x06005287 RID: 21127
		void SetBounds(Rectangle bounds, BoundsSpecified specified);

		// Token: 0x06005288 RID: 21128
		Size GetPreferredSize(Size proposedSize);

		// Token: 0x1700141F RID: 5151
		// (get) Token: 0x06005289 RID: 21129
		Rectangle DisplayRectangle { get; }

		// Token: 0x17001420 RID: 5152
		// (get) Token: 0x0600528A RID: 21130
		bool ParticipatesInLayout { get; }

		// Token: 0x17001421 RID: 5153
		// (get) Token: 0x0600528B RID: 21131
		PropertyStore Properties { get; }

		// Token: 0x0600528C RID: 21132
		void PerformLayout(IArrangedElement affectedElement, string propertyName);

		// Token: 0x17001422 RID: 5154
		// (get) Token: 0x0600528D RID: 21133
		IArrangedElement Container { get; }

		// Token: 0x17001423 RID: 5155
		// (get) Token: 0x0600528E RID: 21134
		ArrangedElementCollection Children { get; }
	}
}
