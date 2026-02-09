using System;

namespace System.Windows.Forms.Layout
{
	// Token: 0x020004DD RID: 1245
	internal sealed class LayoutTransaction : IDisposable
	{
		// Token: 0x060052C4 RID: 21188 RVA: 0x0015A38B File Offset: 0x0015858B
		public LayoutTransaction(Control controlToLayout, IArrangedElement controlCausingLayout, string property) : this(controlToLayout, controlCausingLayout, property, true)
		{
		}

		// Token: 0x060052C5 RID: 21189 RVA: 0x0015A398 File Offset: 0x00158598
		public LayoutTransaction(Control controlToLayout, IArrangedElement controlCausingLayout, string property, bool resumeLayout)
		{
			CommonProperties.xClearPreferredSizeCache(controlCausingLayout);
			this._controlToLayout = controlToLayout;
			this._resumeLayout = resumeLayout;
			if (this._controlToLayout != null)
			{
				this._controlToLayout.SuspendLayout();
				CommonProperties.xClearPreferredSizeCache(this._controlToLayout);
				if (resumeLayout)
				{
					this._controlToLayout.PerformLayout(new LayoutEventArgs(controlCausingLayout, property));
				}
			}
		}

		// Token: 0x060052C6 RID: 21190 RVA: 0x0015A3F4 File Offset: 0x001585F4
		public void Dispose()
		{
			if (this._controlToLayout != null)
			{
				this._controlToLayout.ResumeLayout(this._resumeLayout);
			}
		}

		// Token: 0x060052C7 RID: 21191 RVA: 0x0015A410 File Offset: 0x00158610
		public static IDisposable CreateTransactionIf(bool condition, Control controlToLayout, IArrangedElement elementCausingLayout, string property)
		{
			if (condition)
			{
				return new LayoutTransaction(controlToLayout, elementCausingLayout, property);
			}
			CommonProperties.xClearPreferredSizeCache(elementCausingLayout);
			return default(NullLayoutTransaction);
		}

		// Token: 0x060052C8 RID: 21192 RVA: 0x0015A43D File Offset: 0x0015863D
		public static void DoLayout(IArrangedElement elementToLayout, IArrangedElement elementCausingLayout, string property)
		{
			if (elementCausingLayout != null)
			{
				CommonProperties.xClearPreferredSizeCache(elementCausingLayout);
				if (elementToLayout != null)
				{
					CommonProperties.xClearPreferredSizeCache(elementToLayout);
					elementToLayout.PerformLayout(elementCausingLayout, property);
				}
			}
		}

		// Token: 0x060052C9 RID: 21193 RVA: 0x0015A459 File Offset: 0x00158659
		public static void DoLayoutIf(bool condition, IArrangedElement elementToLayout, IArrangedElement elementCausingLayout, string property)
		{
			if (!condition)
			{
				if (elementCausingLayout != null)
				{
					CommonProperties.xClearPreferredSizeCache(elementCausingLayout);
					return;
				}
			}
			else
			{
				LayoutTransaction.DoLayout(elementToLayout, elementCausingLayout, property);
			}
		}

		// Token: 0x040034AE RID: 13486
		private Control _controlToLayout;

		// Token: 0x040034AF RID: 13487
		private bool _resumeLayout;
	}
}
