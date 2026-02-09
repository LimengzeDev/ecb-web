using System;
using System.Runtime.InteropServices;

namespace System.Drawing.Drawing2D
{
	// Token: 0x020000BA RID: 186
	public class CustomLineCap : MarshalByRefObject, ICloneable, IDisposable
	{
		// Token: 0x06000A47 RID: 2631 RVA: 0x000037F8 File Offset: 0x000019F8
		internal CustomLineCap()
		{
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x00025AF4 File Offset: 0x00023CF4
		public CustomLineCap(GraphicsPath fillPath, GraphicsPath strokePath) : this(fillPath, strokePath, LineCap.Flat)
		{
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x00025AFF File Offset: 0x00023CFF
		public CustomLineCap(GraphicsPath fillPath, GraphicsPath strokePath, LineCap baseCap) : this(fillPath, strokePath, baseCap, 0f)
		{
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x00025B10 File Offset: 0x00023D10
		public CustomLineCap(GraphicsPath fillPath, GraphicsPath strokePath, LineCap baseCap, float baseInset)
		{
			IntPtr zero = IntPtr.Zero;
			int num = SafeNativeMethods.Gdip.GdipCreateCustomLineCap(new HandleRef(fillPath, (fillPath == null) ? IntPtr.Zero : fillPath.nativePath), new HandleRef(strokePath, (strokePath == null) ? IntPtr.Zero : strokePath.nativePath), baseCap, baseInset, out zero);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			this.SetNativeLineCap(zero);
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x00025B71 File Offset: 0x00023D71
		internal CustomLineCap(IntPtr nativeLineCap)
		{
			this.SetNativeLineCap(nativeLineCap);
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x00025B80 File Offset: 0x00023D80
		internal void SetNativeLineCap(IntPtr handle)
		{
			if (handle == IntPtr.Zero)
			{
				throw new ArgumentNullException("handle");
			}
			this.nativeCap = new SafeCustomLineCapHandle(handle);
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x00025BA6 File Offset: 0x00023DA6
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x00025BB5 File Offset: 0x00023DB5
		protected virtual void Dispose(bool disposing)
		{
			if (this.disposed)
			{
				return;
			}
			if (disposing && this.nativeCap != null)
			{
				this.nativeCap.Dispose();
			}
			this.disposed = true;
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x00025BE0 File Offset: 0x00023DE0
		~CustomLineCap()
		{
			this.Dispose(false);
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x00025C10 File Offset: 0x00023E10
		public object Clone()
		{
			IntPtr zero = IntPtr.Zero;
			int num = SafeNativeMethods.Gdip.GdipCloneCustomLineCap(new HandleRef(this, this.nativeCap), out zero);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return CustomLineCap.CreateCustomLineCapObject(zero);
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x00025C4C File Offset: 0x00023E4C
		internal static CustomLineCap CreateCustomLineCapObject(IntPtr cap)
		{
			CustomLineCapType customLineCapType = CustomLineCapType.Default;
			int num = SafeNativeMethods.Gdip.GdipGetCustomLineCapType(new HandleRef(null, cap), out customLineCapType);
			if (num != 0)
			{
				SafeNativeMethods.Gdip.GdipDeleteCustomLineCap(new HandleRef(null, cap));
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			if (customLineCapType == CustomLineCapType.Default)
			{
				return new CustomLineCap(cap);
			}
			if (customLineCapType != CustomLineCapType.AdjustableArrowCap)
			{
				SafeNativeMethods.Gdip.GdipDeleteCustomLineCap(new HandleRef(null, cap));
				throw SafeNativeMethods.Gdip.StatusException(6);
			}
			return new AdjustableArrowCap(cap);
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x00025CAC File Offset: 0x00023EAC
		public void SetStrokeCaps(LineCap startCap, LineCap endCap)
		{
			int num = SafeNativeMethods.Gdip.GdipSetCustomLineCapStrokeCaps(new HandleRef(this, this.nativeCap), startCap, endCap);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x00025CDC File Offset: 0x00023EDC
		public void GetStrokeCaps(out LineCap startCap, out LineCap endCap)
		{
			int num = SafeNativeMethods.Gdip.GdipGetCustomLineCapStrokeCaps(new HandleRef(this, this.nativeCap), out startCap, out endCap);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x00025D0C File Offset: 0x00023F0C
		private void _SetStrokeJoin(LineJoin lineJoin)
		{
			int num = SafeNativeMethods.Gdip.GdipSetCustomLineCapStrokeJoin(new HandleRef(this, this.nativeCap), lineJoin);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x00025D3C File Offset: 0x00023F3C
		private LineJoin _GetStrokeJoin()
		{
			LineJoin result;
			int num = SafeNativeMethods.Gdip.GdipGetCustomLineCapStrokeJoin(new HandleRef(this, this.nativeCap), out result);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return result;
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06000A56 RID: 2646 RVA: 0x00025D6D File Offset: 0x00023F6D
		// (set) Token: 0x06000A57 RID: 2647 RVA: 0x00025D75 File Offset: 0x00023F75
		public LineJoin StrokeJoin
		{
			get
			{
				return this._GetStrokeJoin();
			}
			set
			{
				this._SetStrokeJoin(value);
			}
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x00025D80 File Offset: 0x00023F80
		private void _SetBaseCap(LineCap baseCap)
		{
			int num = SafeNativeMethods.Gdip.GdipSetCustomLineCapBaseCap(new HandleRef(this, this.nativeCap), baseCap);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x00025DB0 File Offset: 0x00023FB0
		private LineCap _GetBaseCap()
		{
			LineCap result;
			int num = SafeNativeMethods.Gdip.GdipGetCustomLineCapBaseCap(new HandleRef(this, this.nativeCap), out result);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return result;
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000A5A RID: 2650 RVA: 0x00025DE1 File Offset: 0x00023FE1
		// (set) Token: 0x06000A5B RID: 2651 RVA: 0x00025DE9 File Offset: 0x00023FE9
		public LineCap BaseCap
		{
			get
			{
				return this._GetBaseCap();
			}
			set
			{
				this._SetBaseCap(value);
			}
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x00025DF4 File Offset: 0x00023FF4
		private void _SetBaseInset(float inset)
		{
			int num = SafeNativeMethods.Gdip.GdipSetCustomLineCapBaseInset(new HandleRef(this, this.nativeCap), inset);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x00025E24 File Offset: 0x00024024
		private float _GetBaseInset()
		{
			float result;
			int num = SafeNativeMethods.Gdip.GdipGetCustomLineCapBaseInset(new HandleRef(this, this.nativeCap), out result);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return result;
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000A5E RID: 2654 RVA: 0x00025E55 File Offset: 0x00024055
		// (set) Token: 0x06000A5F RID: 2655 RVA: 0x00025E5D File Offset: 0x0002405D
		public float BaseInset
		{
			get
			{
				return this._GetBaseInset();
			}
			set
			{
				this._SetBaseInset(value);
			}
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x00025E68 File Offset: 0x00024068
		private void _SetWidthScale(float widthScale)
		{
			int num = SafeNativeMethods.Gdip.GdipSetCustomLineCapWidthScale(new HandleRef(this, this.nativeCap), widthScale);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x00025E98 File Offset: 0x00024098
		private float _GetWidthScale()
		{
			float result;
			int num = SafeNativeMethods.Gdip.GdipGetCustomLineCapWidthScale(new HandleRef(this, this.nativeCap), out result);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return result;
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000A62 RID: 2658 RVA: 0x00025EC9 File Offset: 0x000240C9
		// (set) Token: 0x06000A63 RID: 2659 RVA: 0x00025ED1 File Offset: 0x000240D1
		public float WidthScale
		{
			get
			{
				return this._GetWidthScale();
			}
			set
			{
				this._SetWidthScale(value);
			}
		}

		// Token: 0x0400097D RID: 2429
		internal SafeCustomLineCapHandle nativeCap;

		// Token: 0x0400097E RID: 2430
		private bool disposed;
	}
}
