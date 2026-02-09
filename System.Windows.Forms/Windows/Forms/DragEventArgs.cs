using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x02000227 RID: 551
	[ComVisible(true)]
	public class DragEventArgs : EventArgs
	{
		// Token: 0x06002152 RID: 8530 RVA: 0x000A48B0 File Offset: 0x000A2AB0
		public DragEventArgs(IDataObject data, int keyState, int x, int y, DragDropEffects allowedEffect, DragDropEffects effect)
		{
			this.data = data;
			this.keyState = keyState;
			this.x = x;
			this.y = y;
			this.allowedEffect = allowedEffect;
			this.effect = effect;
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06002153 RID: 8531 RVA: 0x000A48E5 File Offset: 0x000A2AE5
		public IDataObject Data
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06002154 RID: 8532 RVA: 0x000A48ED File Offset: 0x000A2AED
		public int KeyState
		{
			get
			{
				return this.keyState;
			}
		}

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x06002155 RID: 8533 RVA: 0x000A48F5 File Offset: 0x000A2AF5
		public int X
		{
			get
			{
				return this.x;
			}
		}

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06002156 RID: 8534 RVA: 0x000A48FD File Offset: 0x000A2AFD
		public int Y
		{
			get
			{
				return this.y;
			}
		}

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x06002157 RID: 8535 RVA: 0x000A4905 File Offset: 0x000A2B05
		public DragDropEffects AllowedEffect
		{
			get
			{
				return this.allowedEffect;
			}
		}

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x06002158 RID: 8536 RVA: 0x000A490D File Offset: 0x000A2B0D
		// (set) Token: 0x06002159 RID: 8537 RVA: 0x000A4915 File Offset: 0x000A2B15
		public DragDropEffects Effect
		{
			get
			{
				return this.effect;
			}
			set
			{
				this.effect = value;
			}
		}

		// Token: 0x04000E68 RID: 3688
		private readonly IDataObject data;

		// Token: 0x04000E69 RID: 3689
		private readonly int keyState;

		// Token: 0x04000E6A RID: 3690
		private readonly int x;

		// Token: 0x04000E6B RID: 3691
		private readonly int y;

		// Token: 0x04000E6C RID: 3692
		private readonly DragDropEffects allowedEffect;

		// Token: 0x04000E6D RID: 3693
		private DragDropEffects effect;
	}
}
