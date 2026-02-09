using System;
using System.Drawing;

namespace System.Windows.Forms.Layout
{
	// Token: 0x020004DB RID: 1243
	public abstract class LayoutEngine
	{
		// Token: 0x0600528F RID: 21135 RVA: 0x00159744 File Offset: 0x00157944
		internal IArrangedElement CastToArrangedElement(object obj)
		{
			IArrangedElement result = obj as IArrangedElement;
			if (obj == null)
			{
				throw new NotSupportedException(SR.GetString("LayoutEngineUnsupportedType", new object[]
				{
					obj.GetType()
				}));
			}
			return result;
		}

		// Token: 0x06005290 RID: 21136 RVA: 0x000286E9 File Offset: 0x000268E9
		internal virtual Size GetPreferredSize(IArrangedElement container, Size proposedConstraints)
		{
			return Size.Empty;
		}

		// Token: 0x06005291 RID: 21137 RVA: 0x0015977B File Offset: 0x0015797B
		public virtual void InitLayout(object child, BoundsSpecified specified)
		{
			this.InitLayoutCore(this.CastToArrangedElement(child), specified);
		}

		// Token: 0x06005292 RID: 21138 RVA: 0x0000704A File Offset: 0x0000524A
		internal virtual void InitLayoutCore(IArrangedElement element, BoundsSpecified bounds)
		{
		}

		// Token: 0x06005293 RID: 21139 RVA: 0x0000704A File Offset: 0x0000524A
		internal virtual void ProcessSuspendedLayoutEventArgs(IArrangedElement container, LayoutEventArgs args)
		{
		}

		// Token: 0x06005294 RID: 21140 RVA: 0x0015978C File Offset: 0x0015798C
		public virtual bool Layout(object container, LayoutEventArgs layoutEventArgs)
		{
			return this.LayoutCore(this.CastToArrangedElement(container), layoutEventArgs);
		}

		// Token: 0x06005295 RID: 21141 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		internal virtual bool LayoutCore(IArrangedElement container, LayoutEventArgs layoutEventArgs)
		{
			return false;
		}
	}
}
