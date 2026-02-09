using System;
using System.Runtime.InteropServices.ComTypes;

namespace System.Windows.Forms
{
	// Token: 0x02000238 RID: 568
	internal class DropTarget : UnsafeNativeMethods.IOleDropTarget
	{
		// Token: 0x060021C0 RID: 8640 RVA: 0x000A5378 File Offset: 0x000A3578
		public DropTarget(IDropTarget owner)
		{
			this.owner = owner;
		}

		// Token: 0x060021C1 RID: 8641 RVA: 0x000A5388 File Offset: 0x000A3588
		private DragEventArgs CreateDragEventArgs(object pDataObj, int grfKeyState, NativeMethods.POINTL pt, int pdwEffect)
		{
			IDataObject data;
			if (pDataObj == null)
			{
				data = this.lastDataObject;
			}
			else if (pDataObj is IDataObject)
			{
				data = (IDataObject)pDataObj;
			}
			else
			{
				if (!(pDataObj is IDataObject))
				{
					return null;
				}
				data = new DataObject(pDataObj);
			}
			DragEventArgs result = new DragEventArgs(data, grfKeyState, pt.x, pt.y, (DragDropEffects)pdwEffect, this.lastEffect);
			this.lastDataObject = data;
			return result;
		}

		// Token: 0x060021C2 RID: 8642 RVA: 0x000A53EC File Offset: 0x000A35EC
		int UnsafeNativeMethods.IOleDropTarget.OleDragEnter(object pDataObj, int grfKeyState, UnsafeNativeMethods.POINTSTRUCT pt, ref int pdwEffect)
		{
			DragEventArgs dragEventArgs = this.CreateDragEventArgs(pDataObj, grfKeyState, new NativeMethods.POINTL
			{
				x = pt.x,
				y = pt.y
			}, pdwEffect);
			if (dragEventArgs != null)
			{
				this.owner.OnDragEnter(dragEventArgs);
				pdwEffect = (int)dragEventArgs.Effect;
				this.lastEffect = dragEventArgs.Effect;
			}
			else
			{
				pdwEffect = 0;
			}
			return 0;
		}

		// Token: 0x060021C3 RID: 8643 RVA: 0x000A5450 File Offset: 0x000A3650
		int UnsafeNativeMethods.IOleDropTarget.OleDragOver(int grfKeyState, UnsafeNativeMethods.POINTSTRUCT pt, ref int pdwEffect)
		{
			DragEventArgs dragEventArgs = this.CreateDragEventArgs(null, grfKeyState, new NativeMethods.POINTL
			{
				x = pt.x,
				y = pt.y
			}, pdwEffect);
			this.owner.OnDragOver(dragEventArgs);
			pdwEffect = (int)dragEventArgs.Effect;
			this.lastEffect = dragEventArgs.Effect;
			return 0;
		}

		// Token: 0x060021C4 RID: 8644 RVA: 0x000A54A8 File Offset: 0x000A36A8
		int UnsafeNativeMethods.IOleDropTarget.OleDragLeave()
		{
			this.owner.OnDragLeave(EventArgs.Empty);
			return 0;
		}

		// Token: 0x060021C5 RID: 8645 RVA: 0x000A54BC File Offset: 0x000A36BC
		int UnsafeNativeMethods.IOleDropTarget.OleDrop(object pDataObj, int grfKeyState, UnsafeNativeMethods.POINTSTRUCT pt, ref int pdwEffect)
		{
			DragEventArgs dragEventArgs = this.CreateDragEventArgs(pDataObj, grfKeyState, new NativeMethods.POINTL
			{
				x = pt.x,
				y = pt.y
			}, pdwEffect);
			if (dragEventArgs != null)
			{
				this.owner.OnDragDrop(dragEventArgs);
				pdwEffect = (int)dragEventArgs.Effect;
			}
			else
			{
				pdwEffect = 0;
			}
			this.lastEffect = DragDropEffects.None;
			this.lastDataObject = null;
			return 0;
		}

		// Token: 0x04000EAF RID: 3759
		private IDataObject lastDataObject;

		// Token: 0x04000EB0 RID: 3760
		private DragDropEffects lastEffect;

		// Token: 0x04000EB1 RID: 3761
		private IDropTarget owner;
	}
}
