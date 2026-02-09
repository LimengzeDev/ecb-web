using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x02000257 RID: 599
	[ComVisible(true)]
	public class GiveFeedbackEventArgs : EventArgs
	{
		// Token: 0x06002442 RID: 9282 RVA: 0x000B0CB8 File Offset: 0x000AEEB8
		public GiveFeedbackEventArgs(DragDropEffects effect, bool useDefaultCursors)
		{
			this.effect = effect;
			this.useDefaultCursors = useDefaultCursors;
		}

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x06002443 RID: 9283 RVA: 0x000B0CCE File Offset: 0x000AEECE
		public DragDropEffects Effect
		{
			get
			{
				return this.effect;
			}
		}

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x06002444 RID: 9284 RVA: 0x000B0CD6 File Offset: 0x000AEED6
		// (set) Token: 0x06002445 RID: 9285 RVA: 0x000B0CDE File Offset: 0x000AEEDE
		public bool UseDefaultCursors
		{
			get
			{
				return this.useDefaultCursors;
			}
			set
			{
				this.useDefaultCursors = value;
			}
		}

		// Token: 0x04000F9C RID: 3996
		private readonly DragDropEffects effect;

		// Token: 0x04000F9D RID: 3997
		private bool useDefaultCursors;
	}
}
