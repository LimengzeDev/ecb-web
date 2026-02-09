using System;
using System.ComponentModel;
using System.Design;
using System.Drawing;
using System.Runtime.InteropServices;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002D7 RID: 727
	[ComVisible(true)]
	public class DesignerOptions
	{
		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06001CE3 RID: 7395 RVA: 0x000AE1C1 File Offset: 0x000AC3C1
		// (set) Token: 0x06001CE4 RID: 7396 RVA: 0x000AE1CC File Offset: 0x000AC3CC
		[SRCategory("DesignerOptions_LayoutSettings")]
		[SRDisplayName("DesignerOptions_GridSizeDisplayName")]
		[SRDescription("DesignerOptions_GridSizeDesc")]
		public virtual Size GridSize
		{
			get
			{
				return this.gridSize;
			}
			set
			{
				if (value.Width < 2)
				{
					value.Width = 2;
				}
				if (value.Height < 2)
				{
					value.Height = 2;
				}
				if (value.Width > 200)
				{
					value.Width = 200;
				}
				if (value.Height > 200)
				{
					value.Height = 200;
				}
				this.gridSize = value;
			}
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06001CE5 RID: 7397 RVA: 0x000AE238 File Offset: 0x000AC438
		// (set) Token: 0x06001CE6 RID: 7398 RVA: 0x000AE240 File Offset: 0x000AC440
		[SRCategory("DesignerOptions_LayoutSettings")]
		[SRDisplayName("DesignerOptions_ShowGridDisplayName")]
		[SRDescription("DesignerOptions_ShowGridDesc")]
		public virtual bool ShowGrid
		{
			get
			{
				return this.showGrid;
			}
			set
			{
				this.showGrid = value;
			}
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x06001CE7 RID: 7399 RVA: 0x000AE249 File Offset: 0x000AC449
		// (set) Token: 0x06001CE8 RID: 7400 RVA: 0x000AE251 File Offset: 0x000AC451
		[SRCategory("DesignerOptions_LayoutSettings")]
		[SRDisplayName("DesignerOptions_SnapToGridDisplayName")]
		[SRDescription("DesignerOptions_SnapToGridDesc")]
		public virtual bool SnapToGrid
		{
			get
			{
				return this.snapToGrid;
			}
			set
			{
				this.snapToGrid = value;
			}
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06001CE9 RID: 7401 RVA: 0x000AE25A File Offset: 0x000AC45A
		// (set) Token: 0x06001CEA RID: 7402 RVA: 0x000AE262 File Offset: 0x000AC462
		[SRCategory("DesignerOptions_LayoutSettings")]
		[SRDescription("DesignerOptions_UseSnapLines")]
		public virtual bool UseSnapLines
		{
			get
			{
				return this.useSnapLines;
			}
			set
			{
				this.useSnapLines = value;
			}
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x06001CEB RID: 7403 RVA: 0x000AE26B File Offset: 0x000AC46B
		// (set) Token: 0x06001CEC RID: 7404 RVA: 0x000AE273 File Offset: 0x000AC473
		[SRCategory("DesignerOptions_LayoutSettings")]
		[SRDescription("DesignerOptions_UseSmartTags")]
		public virtual bool UseSmartTags
		{
			get
			{
				return this.useSmartTags;
			}
			set
			{
				this.useSmartTags = value;
			}
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06001CED RID: 7405 RVA: 0x000AE27C File Offset: 0x000AC47C
		// (set) Token: 0x06001CEE RID: 7406 RVA: 0x000AE284 File Offset: 0x000AC484
		[SRDisplayName("DesignerOptions_ObjectBoundSmartTagAutoShowDisplayName")]
		[SRCategory("DesignerOptions_ObjectBoundSmartTagSettings")]
		[SRDescription("DesignerOptions_ObjectBoundSmartTagAutoShow")]
		public virtual bool ObjectBoundSmartTagAutoShow
		{
			get
			{
				return this.objectBoundSmartTagAutoShow;
			}
			set
			{
				this.objectBoundSmartTagAutoShow = value;
			}
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06001CEF RID: 7407 RVA: 0x000AE28D File Offset: 0x000AC48D
		// (set) Token: 0x06001CF0 RID: 7408 RVA: 0x000AE295 File Offset: 0x000AC495
		[SRDisplayName("DesignerOptions_CodeGenDisplay")]
		[SRCategory("DesignerOptions_CodeGenSettings")]
		[SRDescription("DesignerOptions_OptimizedCodeGen")]
		public virtual bool UseOptimizedCodeGeneration
		{
			get
			{
				return this.enableComponentCache;
			}
			set
			{
				this.enableComponentCache = value;
			}
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06001CF1 RID: 7409 RVA: 0x000AE29E File Offset: 0x000AC49E
		// (set) Token: 0x06001CF2 RID: 7410 RVA: 0x000AE2A6 File Offset: 0x000AC4A6
		[SRDisplayName("DesignerOptions_EnableInSituEditingDisplay")]
		[SRCategory("DesignerOptions_EnableInSituEditingCat")]
		[SRDescription("DesignerOptions_EnableInSituEditingDesc")]
		[Browsable(false)]
		public virtual bool EnableInSituEditing
		{
			get
			{
				return this.enableInSituEditing;
			}
			set
			{
				this.enableInSituEditing = value;
			}
		}

		// Token: 0x0400171A RID: 5914
		private const int minGridSize = 2;

		// Token: 0x0400171B RID: 5915
		private const int maxGridSize = 200;

		// Token: 0x0400171C RID: 5916
		private bool showGrid = true;

		// Token: 0x0400171D RID: 5917
		private bool snapToGrid = true;

		// Token: 0x0400171E RID: 5918
		private Size gridSize = new Size(8, 8);

		// Token: 0x0400171F RID: 5919
		private bool useSnapLines;

		// Token: 0x04001720 RID: 5920
		private bool useSmartTags;

		// Token: 0x04001721 RID: 5921
		private bool objectBoundSmartTagAutoShow = true;

		// Token: 0x04001722 RID: 5922
		private bool enableComponentCache;

		// Token: 0x04001723 RID: 5923
		private bool enableInSituEditing = true;
	}
}
