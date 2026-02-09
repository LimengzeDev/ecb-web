using System;
using System.Drawing;
using System.Windows.Forms.VisualStyles;

namespace System.Windows.Forms
{
	// Token: 0x02000318 RID: 792
	public sealed class ProgressBarRenderer
	{
		// Token: 0x0600309B RID: 12443 RVA: 0x000027DB File Offset: 0x000009DB
		private ProgressBarRenderer()
		{
		}

		// Token: 0x17000C19 RID: 3097
		// (get) Token: 0x0600309C RID: 12444 RVA: 0x00023CD7 File Offset: 0x00021ED7
		public static bool IsSupported
		{
			get
			{
				return VisualStyleRenderer.IsSupported;
			}
		}

		// Token: 0x0600309D RID: 12445 RVA: 0x000E3555 File Offset: 0x000E1755
		public static void DrawHorizontalBar(Graphics g, Rectangle bounds)
		{
			ProgressBarRenderer.InitializeRenderer(VisualStyleElement.ProgressBar.Bar.Normal);
			ProgressBarRenderer.visualStyleRenderer.DrawBackground(g, bounds);
		}

		// Token: 0x0600309E RID: 12446 RVA: 0x000E356D File Offset: 0x000E176D
		public static void DrawVerticalBar(Graphics g, Rectangle bounds)
		{
			ProgressBarRenderer.InitializeRenderer(VisualStyleElement.ProgressBar.BarVertical.Normal);
			ProgressBarRenderer.visualStyleRenderer.DrawBackground(g, bounds);
		}

		// Token: 0x0600309F RID: 12447 RVA: 0x000E3585 File Offset: 0x000E1785
		public static void DrawHorizontalChunks(Graphics g, Rectangle bounds)
		{
			ProgressBarRenderer.InitializeRenderer(VisualStyleElement.ProgressBar.Chunk.Normal);
			ProgressBarRenderer.visualStyleRenderer.DrawBackground(g, bounds);
		}

		// Token: 0x060030A0 RID: 12448 RVA: 0x000E359D File Offset: 0x000E179D
		public static void DrawVerticalChunks(Graphics g, Rectangle bounds)
		{
			ProgressBarRenderer.InitializeRenderer(VisualStyleElement.ProgressBar.ChunkVertical.Normal);
			ProgressBarRenderer.visualStyleRenderer.DrawBackground(g, bounds);
		}

		// Token: 0x17000C1A RID: 3098
		// (get) Token: 0x060030A1 RID: 12449 RVA: 0x000E35B5 File Offset: 0x000E17B5
		public static int ChunkThickness
		{
			get
			{
				ProgressBarRenderer.InitializeRenderer(VisualStyleElement.ProgressBar.Chunk.Normal);
				return ProgressBarRenderer.visualStyleRenderer.GetInteger(IntegerProperty.ProgressChunkSize);
			}
		}

		// Token: 0x17000C1B RID: 3099
		// (get) Token: 0x060030A2 RID: 12450 RVA: 0x000E35D0 File Offset: 0x000E17D0
		public static int ChunkSpaceThickness
		{
			get
			{
				ProgressBarRenderer.InitializeRenderer(VisualStyleElement.ProgressBar.Chunk.Normal);
				return ProgressBarRenderer.visualStyleRenderer.GetInteger(IntegerProperty.ProgressSpaceSize);
			}
		}

		// Token: 0x060030A3 RID: 12451 RVA: 0x000E35EB File Offset: 0x000E17EB
		private static void InitializeRenderer(VisualStyleElement element)
		{
			if (ProgressBarRenderer.visualStyleRenderer == null)
			{
				ProgressBarRenderer.visualStyleRenderer = new VisualStyleRenderer(element);
				return;
			}
			ProgressBarRenderer.visualStyleRenderer.SetParameters(element);
		}

		// Token: 0x04001DB7 RID: 7607
		[ThreadStatic]
		private static VisualStyleRenderer visualStyleRenderer;
	}
}
