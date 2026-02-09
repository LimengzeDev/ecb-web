using System;
using System.Drawing;
using System.Windows.Forms.ButtonInternal;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x020003BC RID: 956
	internal class ToolStripItemInternalLayout
	{
		// Token: 0x06004022 RID: 16418 RVA: 0x00115A57 File Offset: 0x00113C57
		public ToolStripItemInternalLayout(ToolStripItem ownerItem)
		{
			if (ownerItem == null)
			{
				throw new ArgumentNullException("ownerItem");
			}
			this.ownerItem = ownerItem;
		}

		// Token: 0x17001003 RID: 4099
		// (get) Token: 0x06004023 RID: 16419 RVA: 0x00115A7F File Offset: 0x00113C7F
		protected virtual ToolStripItem Owner
		{
			get
			{
				return this.ownerItem;
			}
		}

		// Token: 0x17001004 RID: 4100
		// (get) Token: 0x06004024 RID: 16420 RVA: 0x00115A88 File Offset: 0x00113C88
		public virtual Rectangle ImageRectangle
		{
			get
			{
				Rectangle imageBounds = this.LayoutData.imageBounds;
				imageBounds.Intersect(this.layoutData.field);
				return imageBounds;
			}
		}

		// Token: 0x17001005 RID: 4101
		// (get) Token: 0x06004025 RID: 16421 RVA: 0x00115AB4 File Offset: 0x00113CB4
		internal ButtonBaseAdapter.LayoutData LayoutData
		{
			get
			{
				this.EnsureLayout();
				return this.layoutData;
			}
		}

		// Token: 0x17001006 RID: 4102
		// (get) Token: 0x06004026 RID: 16422 RVA: 0x00115AC3 File Offset: 0x00113CC3
		public Size PreferredImageSize
		{
			get
			{
				return this.Owner.PreferredImageSize;
			}
		}

		// Token: 0x17001007 RID: 4103
		// (get) Token: 0x06004027 RID: 16423 RVA: 0x00115AD0 File Offset: 0x00113CD0
		protected virtual ToolStrip ParentInternal
		{
			get
			{
				if (this.ownerItem == null)
				{
					return null;
				}
				return this.ownerItem.ParentInternal;
			}
		}

		// Token: 0x17001008 RID: 4104
		// (get) Token: 0x06004028 RID: 16424 RVA: 0x00115AE8 File Offset: 0x00113CE8
		public virtual Rectangle TextRectangle
		{
			get
			{
				Rectangle textBounds = this.LayoutData.textBounds;
				textBounds.Intersect(this.layoutData.field);
				return textBounds;
			}
		}

		// Token: 0x17001009 RID: 4105
		// (get) Token: 0x06004029 RID: 16425 RVA: 0x00115B14 File Offset: 0x00113D14
		public virtual Rectangle ContentRectangle
		{
			get
			{
				return this.LayoutData.field;
			}
		}

		// Token: 0x1700100A RID: 4106
		// (get) Token: 0x0600402A RID: 16426 RVA: 0x00115B21 File Offset: 0x00113D21
		public virtual TextFormatFlags TextFormat
		{
			get
			{
				if (this.currentLayoutOptions != null)
				{
					return this.currentLayoutOptions.gdiTextFormatFlags;
				}
				return this.CommonLayoutOptions().gdiTextFormatFlags;
			}
		}

		// Token: 0x0600402B RID: 16427 RVA: 0x00115B44 File Offset: 0x00113D44
		internal static TextFormatFlags ContentAlignToTextFormat(ContentAlignment alignment, bool rightToLeft)
		{
			TextFormatFlags textFormatFlags = TextFormatFlags.Default;
			if (rightToLeft)
			{
				textFormatFlags |= TextFormatFlags.RightToLeft;
			}
			textFormatFlags |= ControlPaint.TranslateAlignmentForGDI(alignment);
			return textFormatFlags | ControlPaint.TranslateLineAlignmentForGDI(alignment);
		}

		// Token: 0x0600402C RID: 16428 RVA: 0x00115B74 File Offset: 0x00113D74
		protected virtual ToolStripItemInternalLayout.ToolStripItemLayoutOptions CommonLayoutOptions()
		{
			ToolStripItemInternalLayout.ToolStripItemLayoutOptions toolStripItemLayoutOptions = new ToolStripItemInternalLayout.ToolStripItemLayoutOptions();
			Rectangle client = new Rectangle(Point.Empty, this.ownerItem.Size);
			toolStripItemLayoutOptions.client = client;
			toolStripItemLayoutOptions.growBorderBy1PxWhenDefault = false;
			toolStripItemLayoutOptions.borderSize = 2;
			toolStripItemLayoutOptions.paddingSize = 0;
			toolStripItemLayoutOptions.maxFocus = true;
			toolStripItemLayoutOptions.focusOddEvenFixup = false;
			toolStripItemLayoutOptions.font = this.ownerItem.Font;
			toolStripItemLayoutOptions.text = (((this.Owner.DisplayStyle & ToolStripItemDisplayStyle.Text) == ToolStripItemDisplayStyle.Text) ? this.Owner.Text : string.Empty);
			toolStripItemLayoutOptions.imageSize = this.PreferredImageSize;
			toolStripItemLayoutOptions.checkSize = 0;
			toolStripItemLayoutOptions.checkPaddingSize = 0;
			toolStripItemLayoutOptions.checkAlign = ContentAlignment.TopLeft;
			toolStripItemLayoutOptions.imageAlign = this.Owner.ImageAlign;
			toolStripItemLayoutOptions.textAlign = this.Owner.TextAlign;
			toolStripItemLayoutOptions.hintTextUp = false;
			toolStripItemLayoutOptions.shadowedText = !this.ownerItem.Enabled;
			toolStripItemLayoutOptions.layoutRTL = (RightToLeft.Yes == this.Owner.RightToLeft);
			toolStripItemLayoutOptions.textImageRelation = this.Owner.TextImageRelation;
			toolStripItemLayoutOptions.textImageInset = 0;
			toolStripItemLayoutOptions.everettButtonCompat = false;
			toolStripItemLayoutOptions.gdiTextFormatFlags = ToolStripItemInternalLayout.ContentAlignToTextFormat(this.Owner.TextAlign, this.Owner.RightToLeft == RightToLeft.Yes);
			toolStripItemLayoutOptions.gdiTextFormatFlags = (this.Owner.ShowKeyboardCues ? toolStripItemLayoutOptions.gdiTextFormatFlags : (toolStripItemLayoutOptions.gdiTextFormatFlags | TextFormatFlags.HidePrefix));
			return toolStripItemLayoutOptions;
		}

		// Token: 0x0600402D RID: 16429 RVA: 0x00115CDE File Offset: 0x00113EDE
		private bool EnsureLayout()
		{
			if (this.layoutData == null || this.parentLayoutData == null || !this.parentLayoutData.IsCurrent(this.ParentInternal))
			{
				this.PerformLayout();
				return true;
			}
			return false;
		}

		// Token: 0x0600402E RID: 16430 RVA: 0x00115D0C File Offset: 0x00113F0C
		private ButtonBaseAdapter.LayoutData GetLayoutData()
		{
			this.currentLayoutOptions = this.CommonLayoutOptions();
			if (this.Owner.TextDirection != ToolStripTextDirection.Horizontal)
			{
				this.currentLayoutOptions.verticalText = true;
			}
			return this.currentLayoutOptions.Layout();
		}

		// Token: 0x0600402F RID: 16431 RVA: 0x00115D4C File Offset: 0x00113F4C
		public virtual Size GetPreferredSize(Size constrainingSize)
		{
			Size empty = Size.Empty;
			this.EnsureLayout();
			if (this.ownerItem != null)
			{
				this.lastPreferredSize = this.currentLayoutOptions.GetPreferredSizeCore(constrainingSize);
				return this.lastPreferredSize;
			}
			return Size.Empty;
		}

		// Token: 0x06004030 RID: 16432 RVA: 0x00115D8C File Offset: 0x00113F8C
		internal void PerformLayout()
		{
			this.layoutData = this.GetLayoutData();
			ToolStrip parentInternal = this.ParentInternal;
			if (parentInternal != null)
			{
				this.parentLayoutData = new ToolStripItemInternalLayout.ToolStripLayoutData(parentInternal);
				return;
			}
			this.parentLayoutData = null;
		}

		// Token: 0x0400248D RID: 9357
		private ToolStripItemInternalLayout.ToolStripItemLayoutOptions currentLayoutOptions;

		// Token: 0x0400248E RID: 9358
		private ToolStripItem ownerItem;

		// Token: 0x0400248F RID: 9359
		private ButtonBaseAdapter.LayoutData layoutData;

		// Token: 0x04002490 RID: 9360
		private const int BORDER_WIDTH = 2;

		// Token: 0x04002491 RID: 9361
		private const int BORDER_HEIGHT = 3;

		// Token: 0x04002492 RID: 9362
		private static readonly Size INVALID_SIZE = new Size(int.MinValue, int.MinValue);

		// Token: 0x04002493 RID: 9363
		private Size lastPreferredSize = ToolStripItemInternalLayout.INVALID_SIZE;

		// Token: 0x04002494 RID: 9364
		private ToolStripItemInternalLayout.ToolStripLayoutData parentLayoutData;

		// Token: 0x02000739 RID: 1849
		internal class ToolStripItemLayoutOptions : ButtonBaseAdapter.LayoutOptions
		{
			// Token: 0x06006149 RID: 24905 RVA: 0x0018E758 File Offset: 0x0018C958
			protected override Size GetTextSize(Size proposedConstraints)
			{
				if (this.cachedSize != LayoutUtils.InvalidSize && (this.cachedProposedConstraints == proposedConstraints || this.cachedSize.Width <= proposedConstraints.Width))
				{
					return this.cachedSize;
				}
				this.cachedSize = base.GetTextSize(proposedConstraints);
				this.cachedProposedConstraints = proposedConstraints;
				return this.cachedSize;
			}

			// Token: 0x04004182 RID: 16770
			private Size cachedSize = LayoutUtils.InvalidSize;

			// Token: 0x04004183 RID: 16771
			private Size cachedProposedConstraints = LayoutUtils.InvalidSize;
		}

		// Token: 0x0200073A RID: 1850
		private class ToolStripLayoutData
		{
			// Token: 0x0600614B RID: 24907 RVA: 0x0018E7D8 File Offset: 0x0018C9D8
			public ToolStripLayoutData(ToolStrip toolStrip)
			{
				this.layoutStyle = toolStrip.LayoutStyle;
				this.autoSize = toolStrip.AutoSize;
				this.size = toolStrip.Size;
			}

			// Token: 0x0600614C RID: 24908 RVA: 0x0018E804 File Offset: 0x0018CA04
			public bool IsCurrent(ToolStrip toolStrip)
			{
				return toolStrip != null && (toolStrip.Size == this.size && toolStrip.LayoutStyle == this.layoutStyle) && toolStrip.AutoSize == this.autoSize;
			}

			// Token: 0x04004184 RID: 16772
			private ToolStripLayoutStyle layoutStyle;

			// Token: 0x04004185 RID: 16773
			private bool autoSize;

			// Token: 0x04004186 RID: 16774
			private Size size;
		}
	}
}
