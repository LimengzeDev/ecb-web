using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;

namespace System.Windows.Forms.Layout
{
	// Token: 0x020004D9 RID: 1241
	internal class FlowLayout : LayoutEngine
	{
		// Token: 0x06005277 RID: 21111 RVA: 0x00159210 File Offset: 0x00157410
		internal static FlowLayoutSettings CreateSettings(IArrangedElement owner)
		{
			return new FlowLayoutSettings(owner);
		}

		// Token: 0x06005278 RID: 21112 RVA: 0x00159218 File Offset: 0x00157418
		internal override bool LayoutCore(IArrangedElement container, LayoutEventArgs args)
		{
			CommonProperties.SetLayoutBounds(container, this.xLayout(container, container.DisplayRectangle, false));
			return CommonProperties.GetAutoSize(container);
		}

		// Token: 0x06005279 RID: 21113 RVA: 0x00159234 File Offset: 0x00157434
		internal override Size GetPreferredSize(IArrangedElement container, Size proposedConstraints)
		{
			Rectangle displayRect = new Rectangle(new Point(0, 0), proposedConstraints);
			Size size = this.xLayout(container, displayRect, true);
			if (size.Width > proposedConstraints.Width || size.Height > proposedConstraints.Height)
			{
				displayRect.Size = size;
				size = this.xLayout(container, displayRect, true);
			}
			return size;
		}

		// Token: 0x0600527A RID: 21114 RVA: 0x0015928D File Offset: 0x0015748D
		private static FlowLayout.ContainerProxy CreateContainerProxy(IArrangedElement container, FlowDirection flowDirection)
		{
			switch (flowDirection)
			{
			case FlowDirection.TopDown:
				return new FlowLayout.TopDownProxy(container);
			case FlowDirection.RightToLeft:
				return new FlowLayout.RightToLeftProxy(container);
			case FlowDirection.BottomUp:
				return new FlowLayout.BottomUpProxy(container);
			}
			return new FlowLayout.ContainerProxy(container);
		}

		// Token: 0x0600527B RID: 21115 RVA: 0x001592C4 File Offset: 0x001574C4
		private Size xLayout(IArrangedElement container, Rectangle displayRect, bool measureOnly)
		{
			FlowDirection flowDirection = FlowLayout.GetFlowDirection(container);
			bool wrapContents = FlowLayout.GetWrapContents(container);
			FlowLayout.ContainerProxy containerProxy = FlowLayout.CreateContainerProxy(container, flowDirection);
			containerProxy.DisplayRect = displayRect;
			displayRect = containerProxy.DisplayRect;
			FlowLayout.ElementProxy elementProxy = containerProxy.ElementProxy;
			Size empty = Size.Empty;
			if (!wrapContents)
			{
				displayRect.Width = int.MaxValue - displayRect.X;
			}
			int num;
			for (int i = 0; i < container.Children.Count; i = num)
			{
				Size size = Size.Empty;
				Rectangle displayRectangle = new Rectangle(displayRect.X, displayRect.Y, displayRect.Width, displayRect.Height - empty.Height);
				size = this.MeasureRow(containerProxy, elementProxy, i, displayRectangle, out num);
				if (!measureOnly)
				{
					Rectangle rowBounds = new Rectangle(displayRect.X, empty.Height + displayRect.Y, size.Width, size.Height);
					this.LayoutRow(containerProxy, elementProxy, i, num, rowBounds);
				}
				empty.Width = Math.Max(empty.Width, size.Width);
				empty.Height += size.Height;
			}
			if (container.Children.Count != 0)
			{
			}
			return LayoutUtils.FlipSizeIf(flowDirection == FlowDirection.TopDown || FlowLayout.GetFlowDirection(container) == FlowDirection.BottomUp, empty);
		}

		// Token: 0x0600527C RID: 21116 RVA: 0x0015940C File Offset: 0x0015760C
		private void LayoutRow(FlowLayout.ContainerProxy containerProxy, FlowLayout.ElementProxy elementProxy, int startIndex, int endIndex, Rectangle rowBounds)
		{
			int num;
			Size size = this.xLayoutRow(containerProxy, elementProxy, startIndex, endIndex, rowBounds, out num, false);
		}

		// Token: 0x0600527D RID: 21117 RVA: 0x0015942A File Offset: 0x0015762A
		private Size MeasureRow(FlowLayout.ContainerProxy containerProxy, FlowLayout.ElementProxy elementProxy, int startIndex, Rectangle displayRectangle, out int breakIndex)
		{
			return this.xLayoutRow(containerProxy, elementProxy, startIndex, containerProxy.Container.Children.Count, displayRectangle, out breakIndex, true);
		}

		// Token: 0x0600527E RID: 21118 RVA: 0x0015944C File Offset: 0x0015764C
		private Size xLayoutRow(FlowLayout.ContainerProxy containerProxy, FlowLayout.ElementProxy elementProxy, int startIndex, int endIndex, Rectangle rowBounds, out int breakIndex, bool measureOnly)
		{
			Point location = rowBounds.Location;
			Size empty = Size.Empty;
			int num = 0;
			breakIndex = startIndex;
			bool wrapContents = FlowLayout.GetWrapContents(containerProxy.Container);
			bool flag = false;
			ArrangedElementCollection children = containerProxy.Container.Children;
			int i = startIndex;
			while (i < endIndex)
			{
				elementProxy.Element = children[i];
				if (elementProxy.ParticipatesInLayout)
				{
					Size size2;
					if (elementProxy.AutoSize)
					{
						Size size = new Size(int.MaxValue, rowBounds.Height - elementProxy.Margin.Size.Height);
						if (i == startIndex)
						{
							size.Width = rowBounds.Width - empty.Width - elementProxy.Margin.Size.Width;
						}
						size = LayoutUtils.UnionSizes(new Size(1, 1), size);
						size2 = elementProxy.GetPreferredSize(size);
					}
					else
					{
						size2 = elementProxy.SpecifiedSize;
						if (elementProxy.Stretches)
						{
							size2.Height = 0;
						}
						if (size2.Height < elementProxy.MinimumSize.Height)
						{
							size2.Height = elementProxy.MinimumSize.Height;
						}
					}
					Size size3 = size2 + elementProxy.Margin.Size;
					if (!measureOnly)
					{
						Rectangle rectangle = new Rectangle(location, new Size(size3.Width, rowBounds.Height));
						rectangle = LayoutUtils.DeflateRect(rectangle, elementProxy.Margin);
						AnchorStyles anchorStyles = elementProxy.AnchorStyles;
						containerProxy.Bounds = LayoutUtils.AlignAndStretch(size2, rectangle, anchorStyles);
					}
					location.X += size3.Width;
					if (num > 0 && location.X > rowBounds.Right)
					{
						break;
					}
					empty.Width = location.X - rowBounds.X;
					empty.Height = Math.Max(empty.Height, size3.Height);
					if (wrapContents)
					{
						if (flag)
						{
							break;
						}
						if (i + 1 < endIndex && CommonProperties.GetFlowBreak(elementProxy.Element))
						{
							if (num != 0)
							{
								breakIndex++;
								break;
							}
							flag = true;
						}
					}
					num++;
				}
				i++;
				breakIndex++;
			}
			return empty;
		}

		// Token: 0x0600527F RID: 21119 RVA: 0x00159678 File Offset: 0x00157878
		public static bool GetWrapContents(IArrangedElement container)
		{
			int integer = container.Properties.GetInteger(FlowLayout._wrapContentsProperty);
			return integer == 0;
		}

		// Token: 0x06005280 RID: 21120 RVA: 0x0015969A File Offset: 0x0015789A
		public static void SetWrapContents(IArrangedElement container, bool value)
		{
			container.Properties.SetInteger(FlowLayout._wrapContentsProperty, value ? 0 : 1);
			LayoutTransaction.DoLayout(container, container, PropertyNames.WrapContents);
		}

		// Token: 0x06005281 RID: 21121 RVA: 0x001596BF File Offset: 0x001578BF
		public static FlowDirection GetFlowDirection(IArrangedElement container)
		{
			return (FlowDirection)container.Properties.GetInteger(FlowLayout._flowDirectionProperty);
		}

		// Token: 0x06005282 RID: 21122 RVA: 0x001596D4 File Offset: 0x001578D4
		public static void SetFlowDirection(IArrangedElement container, FlowDirection value)
		{
			if (!ClientUtils.IsEnumValid(value, (int)value, 0, 3))
			{
				throw new InvalidEnumArgumentException("value", (int)value, typeof(FlowDirection));
			}
			container.Properties.SetInteger(FlowLayout._flowDirectionProperty, (int)value);
			LayoutTransaction.DoLayout(container, container, PropertyNames.FlowDirection);
		}

		// Token: 0x06005283 RID: 21123 RVA: 0x0000704A File Offset: 0x0000524A
		[Conditional("DEBUG_VERIFY_ALIGNMENT")]
		private void Debug_VerifyAlignment(IArrangedElement container, FlowDirection flowDirection)
		{
		}

		// Token: 0x0400349E RID: 13470
		internal static readonly FlowLayout Instance = new FlowLayout();

		// Token: 0x0400349F RID: 13471
		private static readonly int _wrapContentsProperty = PropertyStore.CreateKey();

		// Token: 0x040034A0 RID: 13472
		private static readonly int _flowDirectionProperty = PropertyStore.CreateKey();

		// Token: 0x0200084D RID: 2125
		private class ContainerProxy
		{
			// Token: 0x06006FBF RID: 28607 RVA: 0x0019AA36 File Offset: 0x00198C36
			public ContainerProxy(IArrangedElement container)
			{
				this._container = container;
				this._isContainerRTL = false;
				if (this._container is Control)
				{
					this._isContainerRTL = (((Control)this._container).RightToLeft == RightToLeft.Yes);
				}
			}

			// Token: 0x1700182B RID: 6187
			// (set) Token: 0x06006FC0 RID: 28608 RVA: 0x0019AA74 File Offset: 0x00198C74
			public virtual Rectangle Bounds
			{
				set
				{
					if (this.IsContainerRTL)
					{
						if (this.IsVertical)
						{
							value.Y = this.DisplayRect.Bottom - value.Bottom;
						}
						else
						{
							value.X = this.DisplayRect.Right - value.Right;
						}
						FlowLayoutPanel flowLayoutPanel = this.Container as FlowLayoutPanel;
						if (flowLayoutPanel != null)
						{
							Point autoScrollPosition = flowLayoutPanel.AutoScrollPosition;
							if (autoScrollPosition != Point.Empty)
							{
								Point location = new Point(value.X, value.Y);
								if (this.IsVertical)
								{
									location.Offset(0, autoScrollPosition.X);
								}
								else
								{
									location.Offset(autoScrollPosition.X, 0);
								}
								value.Location = location;
							}
						}
					}
					this.ElementProxy.Bounds = value;
				}
			}

			// Token: 0x1700182C RID: 6188
			// (get) Token: 0x06006FC1 RID: 28609 RVA: 0x0019AB44 File Offset: 0x00198D44
			public IArrangedElement Container
			{
				get
				{
					return this._container;
				}
			}

			// Token: 0x1700182D RID: 6189
			// (get) Token: 0x06006FC2 RID: 28610 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			protected virtual bool IsVertical
			{
				get
				{
					return false;
				}
			}

			// Token: 0x1700182E RID: 6190
			// (get) Token: 0x06006FC3 RID: 28611 RVA: 0x0019AB4C File Offset: 0x00198D4C
			protected bool IsContainerRTL
			{
				get
				{
					return this._isContainerRTL;
				}
			}

			// Token: 0x1700182F RID: 6191
			// (get) Token: 0x06006FC4 RID: 28612 RVA: 0x0019AB54 File Offset: 0x00198D54
			// (set) Token: 0x06006FC5 RID: 28613 RVA: 0x0019AB5C File Offset: 0x00198D5C
			public Rectangle DisplayRect
			{
				get
				{
					return this._displayRect;
				}
				set
				{
					if (this._displayRect != value)
					{
						this._displayRect = LayoutUtils.FlipRectangleIf(this.IsVertical, value);
					}
				}
			}

			// Token: 0x17001830 RID: 6192
			// (get) Token: 0x06006FC6 RID: 28614 RVA: 0x0019AB7E File Offset: 0x00198D7E
			public FlowLayout.ElementProxy ElementProxy
			{
				get
				{
					if (this._elementProxy == null)
					{
						this._elementProxy = (this.IsVertical ? new FlowLayout.VerticalElementProxy() : new FlowLayout.ElementProxy());
					}
					return this._elementProxy;
				}
			}

			// Token: 0x06006FC7 RID: 28615 RVA: 0x0019ABA8 File Offset: 0x00198DA8
			protected Rectangle RTLTranslateNoMarginSwap(Rectangle bounds)
			{
				Rectangle result = bounds;
				result.X = this.DisplayRect.Right - bounds.X - bounds.Width + this.ElementProxy.Margin.Left - this.ElementProxy.Margin.Right;
				FlowLayoutPanel flowLayoutPanel = this.Container as FlowLayoutPanel;
				if (flowLayoutPanel != null)
				{
					Point autoScrollPosition = flowLayoutPanel.AutoScrollPosition;
					if (autoScrollPosition != Point.Empty)
					{
						Point location = new Point(result.X, result.Y);
						if (this.IsVertical)
						{
							location.Offset(autoScrollPosition.Y, 0);
						}
						else
						{
							location.Offset(autoScrollPosition.X, 0);
						}
						result.Location = location;
					}
				}
				return result;
			}

			// Token: 0x0400432F RID: 17199
			private IArrangedElement _container;

			// Token: 0x04004330 RID: 17200
			private FlowLayout.ElementProxy _elementProxy;

			// Token: 0x04004331 RID: 17201
			private Rectangle _displayRect;

			// Token: 0x04004332 RID: 17202
			private bool _isContainerRTL;
		}

		// Token: 0x0200084E RID: 2126
		private class RightToLeftProxy : FlowLayout.ContainerProxy
		{
			// Token: 0x06006FC8 RID: 28616 RVA: 0x0019AC70 File Offset: 0x00198E70
			public RightToLeftProxy(IArrangedElement container) : base(container)
			{
			}

			// Token: 0x17001831 RID: 6193
			// (set) Token: 0x06006FC9 RID: 28617 RVA: 0x0019AC79 File Offset: 0x00198E79
			public override Rectangle Bounds
			{
				set
				{
					base.Bounds = base.RTLTranslateNoMarginSwap(value);
				}
			}
		}

		// Token: 0x0200084F RID: 2127
		private class TopDownProxy : FlowLayout.ContainerProxy
		{
			// Token: 0x06006FCA RID: 28618 RVA: 0x0019AC70 File Offset: 0x00198E70
			public TopDownProxy(IArrangedElement container) : base(container)
			{
			}

			// Token: 0x17001832 RID: 6194
			// (get) Token: 0x06006FCB RID: 28619 RVA: 0x0000E244 File Offset: 0x0000C444
			protected override bool IsVertical
			{
				get
				{
					return true;
				}
			}
		}

		// Token: 0x02000850 RID: 2128
		private class BottomUpProxy : FlowLayout.ContainerProxy
		{
			// Token: 0x06006FCC RID: 28620 RVA: 0x0019AC70 File Offset: 0x00198E70
			public BottomUpProxy(IArrangedElement container) : base(container)
			{
			}

			// Token: 0x17001833 RID: 6195
			// (get) Token: 0x06006FCD RID: 28621 RVA: 0x0000E244 File Offset: 0x0000C444
			protected override bool IsVertical
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17001834 RID: 6196
			// (set) Token: 0x06006FCE RID: 28622 RVA: 0x0019AC79 File Offset: 0x00198E79
			public override Rectangle Bounds
			{
				set
				{
					base.Bounds = base.RTLTranslateNoMarginSwap(value);
				}
			}
		}

		// Token: 0x02000851 RID: 2129
		private class ElementProxy
		{
			// Token: 0x17001835 RID: 6197
			// (get) Token: 0x06006FCF RID: 28623 RVA: 0x0019AC88 File Offset: 0x00198E88
			public virtual AnchorStyles AnchorStyles
			{
				get
				{
					AnchorStyles unifiedAnchor = LayoutUtils.GetUnifiedAnchor(this.Element);
					bool flag = (unifiedAnchor & (AnchorStyles.Top | AnchorStyles.Bottom)) == (AnchorStyles.Top | AnchorStyles.Bottom);
					bool flag2 = (unifiedAnchor & AnchorStyles.Top) > AnchorStyles.None;
					bool flag3 = (unifiedAnchor & AnchorStyles.Bottom) > AnchorStyles.None;
					if (flag)
					{
						return AnchorStyles.Top | AnchorStyles.Bottom;
					}
					if (flag2)
					{
						return AnchorStyles.Top;
					}
					if (flag3)
					{
						return AnchorStyles.Bottom;
					}
					return AnchorStyles.None;
				}
			}

			// Token: 0x17001836 RID: 6198
			// (get) Token: 0x06006FD0 RID: 28624 RVA: 0x0019ACC6 File Offset: 0x00198EC6
			public bool AutoSize
			{
				get
				{
					return CommonProperties.GetAutoSize(this._element);
				}
			}

			// Token: 0x17001837 RID: 6199
			// (set) Token: 0x06006FD1 RID: 28625 RVA: 0x0019ACD3 File Offset: 0x00198ED3
			public virtual Rectangle Bounds
			{
				set
				{
					this._element.SetBounds(value, BoundsSpecified.None);
				}
			}

			// Token: 0x17001838 RID: 6200
			// (get) Token: 0x06006FD2 RID: 28626 RVA: 0x0019ACE2 File Offset: 0x00198EE2
			// (set) Token: 0x06006FD3 RID: 28627 RVA: 0x0019ACEA File Offset: 0x00198EEA
			public IArrangedElement Element
			{
				get
				{
					return this._element;
				}
				set
				{
					this._element = value;
				}
			}

			// Token: 0x17001839 RID: 6201
			// (get) Token: 0x06006FD4 RID: 28628 RVA: 0x0019ACF4 File Offset: 0x00198EF4
			public bool Stretches
			{
				get
				{
					AnchorStyles anchorStyles = this.AnchorStyles;
					return ((AnchorStyles.Top | AnchorStyles.Bottom) & anchorStyles) == (AnchorStyles.Top | AnchorStyles.Bottom);
				}
			}

			// Token: 0x1700183A RID: 6202
			// (get) Token: 0x06006FD5 RID: 28629 RVA: 0x0019AD11 File Offset: 0x00198F11
			public virtual Padding Margin
			{
				get
				{
					return CommonProperties.GetMargin(this.Element);
				}
			}

			// Token: 0x1700183B RID: 6203
			// (get) Token: 0x06006FD6 RID: 28630 RVA: 0x0019AD1E File Offset: 0x00198F1E
			public virtual Size MinimumSize
			{
				get
				{
					return CommonProperties.GetMinimumSize(this.Element, Size.Empty);
				}
			}

			// Token: 0x1700183C RID: 6204
			// (get) Token: 0x06006FD7 RID: 28631 RVA: 0x0019AD30 File Offset: 0x00198F30
			public bool ParticipatesInLayout
			{
				get
				{
					return this._element.ParticipatesInLayout;
				}
			}

			// Token: 0x1700183D RID: 6205
			// (get) Token: 0x06006FD8 RID: 28632 RVA: 0x0019AD40 File Offset: 0x00198F40
			public virtual Size SpecifiedSize
			{
				get
				{
					return CommonProperties.GetSpecifiedBounds(this._element).Size;
				}
			}

			// Token: 0x06006FD9 RID: 28633 RVA: 0x0019AD60 File Offset: 0x00198F60
			public virtual Size GetPreferredSize(Size proposedSize)
			{
				return this._element.GetPreferredSize(proposedSize);
			}

			// Token: 0x04004333 RID: 17203
			private IArrangedElement _element;
		}

		// Token: 0x02000852 RID: 2130
		private class VerticalElementProxy : FlowLayout.ElementProxy
		{
			// Token: 0x1700183E RID: 6206
			// (get) Token: 0x06006FDB RID: 28635 RVA: 0x0019AD70 File Offset: 0x00198F70
			public override AnchorStyles AnchorStyles
			{
				get
				{
					AnchorStyles unifiedAnchor = LayoutUtils.GetUnifiedAnchor(base.Element);
					bool flag = (unifiedAnchor & (AnchorStyles.Left | AnchorStyles.Right)) == (AnchorStyles.Left | AnchorStyles.Right);
					bool flag2 = (unifiedAnchor & AnchorStyles.Left) > AnchorStyles.None;
					bool flag3 = (unifiedAnchor & AnchorStyles.Right) > AnchorStyles.None;
					if (flag)
					{
						return AnchorStyles.Top | AnchorStyles.Bottom;
					}
					if (flag2)
					{
						return AnchorStyles.Top;
					}
					if (flag3)
					{
						return AnchorStyles.Bottom;
					}
					return AnchorStyles.None;
				}
			}

			// Token: 0x1700183F RID: 6207
			// (set) Token: 0x06006FDC RID: 28636 RVA: 0x0019ADB0 File Offset: 0x00198FB0
			public override Rectangle Bounds
			{
				set
				{
					base.Bounds = LayoutUtils.FlipRectangle(value);
				}
			}

			// Token: 0x17001840 RID: 6208
			// (get) Token: 0x06006FDD RID: 28637 RVA: 0x0019ADBE File Offset: 0x00198FBE
			public override Padding Margin
			{
				get
				{
					return LayoutUtils.FlipPadding(base.Margin);
				}
			}

			// Token: 0x17001841 RID: 6209
			// (get) Token: 0x06006FDE RID: 28638 RVA: 0x0019ADCB File Offset: 0x00198FCB
			public override Size MinimumSize
			{
				get
				{
					return LayoutUtils.FlipSize(base.MinimumSize);
				}
			}

			// Token: 0x17001842 RID: 6210
			// (get) Token: 0x06006FDF RID: 28639 RVA: 0x0019ADD8 File Offset: 0x00198FD8
			public override Size SpecifiedSize
			{
				get
				{
					return LayoutUtils.FlipSize(base.SpecifiedSize);
				}
			}

			// Token: 0x06006FE0 RID: 28640 RVA: 0x0019ADE5 File Offset: 0x00198FE5
			public override Size GetPreferredSize(Size proposedSize)
			{
				return LayoutUtils.FlipSize(base.GetPreferredSize(LayoutUtils.FlipSize(proposedSize)));
			}
		}
	}
}
