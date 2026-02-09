using System;
using System.Runtime.InteropServices;

namespace System.Drawing.Drawing2D
{
	// Token: 0x020000B2 RID: 178
	public sealed class AdjustableArrowCap : CustomLineCap
	{
		// Token: 0x06000A28 RID: 2600 RVA: 0x00025813 File Offset: 0x00023A13
		internal AdjustableArrowCap(IntPtr nativeCap) : base(nativeCap)
		{
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x0002581C File Offset: 0x00023A1C
		public AdjustableArrowCap(float width, float height) : this(width, height, true)
		{
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x00025828 File Offset: 0x00023A28
		public AdjustableArrowCap(float width, float height, bool isFilled)
		{
			IntPtr zero = IntPtr.Zero;
			int num = SafeNativeMethods.Gdip.GdipCreateAdjustableArrowCap(height, width, isFilled, out zero);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			base.SetNativeLineCap(zero);
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x00025860 File Offset: 0x00023A60
		private void _SetHeight(float height)
		{
			int num = SafeNativeMethods.Gdip.GdipSetAdjustableArrowCapHeight(new HandleRef(this, this.nativeCap), height);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x00025890 File Offset: 0x00023A90
		private float _GetHeight()
		{
			float result;
			int num = SafeNativeMethods.Gdip.GdipGetAdjustableArrowCapHeight(new HandleRef(this, this.nativeCap), out result);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return result;
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000A2D RID: 2605 RVA: 0x000258C1 File Offset: 0x00023AC1
		// (set) Token: 0x06000A2E RID: 2606 RVA: 0x000258C9 File Offset: 0x00023AC9
		public float Height
		{
			get
			{
				return this._GetHeight();
			}
			set
			{
				this._SetHeight(value);
			}
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x000258D4 File Offset: 0x00023AD4
		private void _SetWidth(float width)
		{
			int num = SafeNativeMethods.Gdip.GdipSetAdjustableArrowCapWidth(new HandleRef(this, this.nativeCap), width);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x00025904 File Offset: 0x00023B04
		private float _GetWidth()
		{
			float result;
			int num = SafeNativeMethods.Gdip.GdipGetAdjustableArrowCapWidth(new HandleRef(this, this.nativeCap), out result);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return result;
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06000A31 RID: 2609 RVA: 0x00025935 File Offset: 0x00023B35
		// (set) Token: 0x06000A32 RID: 2610 RVA: 0x0002593D File Offset: 0x00023B3D
		public float Width
		{
			get
			{
				return this._GetWidth();
			}
			set
			{
				this._SetWidth(value);
			}
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x00025948 File Offset: 0x00023B48
		private void _SetMiddleInset(float middleInset)
		{
			int num = SafeNativeMethods.Gdip.GdipSetAdjustableArrowCapMiddleInset(new HandleRef(this, this.nativeCap), middleInset);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x00025978 File Offset: 0x00023B78
		private float _GetMiddleInset()
		{
			float result;
			int num = SafeNativeMethods.Gdip.GdipGetAdjustableArrowCapMiddleInset(new HandleRef(this, this.nativeCap), out result);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return result;
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06000A35 RID: 2613 RVA: 0x000259A9 File Offset: 0x00023BA9
		// (set) Token: 0x06000A36 RID: 2614 RVA: 0x000259B1 File Offset: 0x00023BB1
		public float MiddleInset
		{
			get
			{
				return this._GetMiddleInset();
			}
			set
			{
				this._SetMiddleInset(value);
			}
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x000259BC File Offset: 0x00023BBC
		private void _SetFillState(bool isFilled)
		{
			int num = SafeNativeMethods.Gdip.GdipSetAdjustableArrowCapFillState(new HandleRef(this, this.nativeCap), isFilled);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x000259EC File Offset: 0x00023BEC
		private bool _IsFilled()
		{
			bool result = false;
			int num = SafeNativeMethods.Gdip.GdipGetAdjustableArrowCapFillState(new HandleRef(this, this.nativeCap), out result);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return result;
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x00025A1F File Offset: 0x00023C1F
		// (set) Token: 0x06000A3A RID: 2618 RVA: 0x00025A27 File Offset: 0x00023C27
		public bool Filled
		{
			get
			{
				return this._IsFilled();
			}
			set
			{
				this._SetFillState(value);
			}
		}
	}
}
