using System;
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Internal;
using System.Runtime.InteropServices;

namespace System.Drawing
{
	// Token: 0x02000028 RID: 40
	public sealed class Pen : MarshalByRefObject, ISystemColorTracker, ICloneable, IDisposable
	{
		// Token: 0x06000381 RID: 897 RVA: 0x00011536 File Offset: 0x0000F736
		private Pen(IntPtr nativePen)
		{
			this.SetNativePen(nativePen);
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00011545 File Offset: 0x0000F745
		internal Pen(Color color, bool immutable) : this(color)
		{
			this.immutable = immutable;
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00011555 File Offset: 0x0000F755
		public Pen(Color color) : this(color, 1f)
		{
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00011564 File Offset: 0x0000F764
		public Pen(Color color, float width)
		{
			this.color = color;
			IntPtr zero = IntPtr.Zero;
			int num = SafeNativeMethods.Gdip.GdipCreatePen1(color.ToArgb(), width, 0, out zero);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			this.SetNativePen(zero);
			if (this.color.IsSystemColor)
			{
				SystemColorTracker.Add(this);
			}
		}

		// Token: 0x06000385 RID: 901 RVA: 0x000115B9 File Offset: 0x0000F7B9
		public Pen(Brush brush) : this(brush, 1f)
		{
		}

		// Token: 0x06000386 RID: 902 RVA: 0x000115C8 File Offset: 0x0000F7C8
		public Pen(Brush brush, float width)
		{
			IntPtr zero = IntPtr.Zero;
			if (brush == null)
			{
				throw new ArgumentNullException("brush");
			}
			int num = SafeNativeMethods.Gdip.GdipCreatePen2(new HandleRef(brush, brush.NativeBrush), width, 0, out zero);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			this.SetNativePen(zero);
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00011616 File Offset: 0x0000F816
		internal void SetNativePen(IntPtr nativePen)
		{
			if (nativePen == IntPtr.Zero)
			{
				throw new ArgumentNullException("nativePen");
			}
			this.nativePen = nativePen;
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000388 RID: 904 RVA: 0x00011637 File Offset: 0x0000F837
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal IntPtr NativePen
		{
			get
			{
				return this.nativePen;
			}
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00011640 File Offset: 0x0000F840
		public object Clone()
		{
			IntPtr zero = IntPtr.Zero;
			int num = SafeNativeMethods.Gdip.GdipClonePen(new HandleRef(this, this.NativePen), out zero);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return new Pen(zero);
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00011677 File Offset: 0x0000F877
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00011688 File Offset: 0x0000F888
		private void Dispose(bool disposing)
		{
			if (!disposing)
			{
				this.immutable = false;
			}
			else if (this.immutable)
			{
				throw new ArgumentException(SR.GetString("CantChangeImmutableObjects", new object[]
				{
					"Brush"
				}));
			}
			if (this.nativePen != IntPtr.Zero)
			{
				try
				{
					SafeNativeMethods.Gdip.GdipDeletePen(new HandleRef(this, this.NativePen));
				}
				catch (Exception ex)
				{
					if (ClientUtils.IsSecurityOrCriticalException(ex))
					{
						throw;
					}
				}
				finally
				{
					this.nativePen = IntPtr.Zero;
				}
			}
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00011724 File Offset: 0x0000F924
		~Pen()
		{
			this.Dispose(false);
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x0600038D RID: 909 RVA: 0x00011754 File Offset: 0x0000F954
		// (set) Token: 0x0600038E RID: 910 RVA: 0x00011788 File Offset: 0x0000F988
		public float Width
		{
			get
			{
				float[] array = new float[1];
				int num = SafeNativeMethods.Gdip.GdipGetPenWidth(new HandleRef(this, this.NativePen), array);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return array[0];
			}
			set
			{
				if (this.immutable)
				{
					throw new ArgumentException(SR.GetString("CantChangeImmutableObjects", new object[]
					{
						"Pen"
					}));
				}
				int num = SafeNativeMethods.Gdip.GdipSetPenWidth(new HandleRef(this, this.NativePen), value);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
			}
		}

		// Token: 0x0600038F RID: 911 RVA: 0x000117D8 File Offset: 0x0000F9D8
		public void SetLineCap(LineCap startCap, LineCap endCap, DashCap dashCap)
		{
			if (this.immutable)
			{
				throw new ArgumentException(SR.GetString("CantChangeImmutableObjects", new object[]
				{
					"Pen"
				}));
			}
			int num = SafeNativeMethods.Gdip.GdipSetPenLineCap197819(new HandleRef(this, this.NativePen), (int)startCap, (int)endCap, (int)dashCap);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000390 RID: 912 RVA: 0x0001182C File Offset: 0x0000FA2C
		// (set) Token: 0x06000391 RID: 913 RVA: 0x0001185C File Offset: 0x0000FA5C
		public LineCap StartCap
		{
			get
			{
				int result = 0;
				int num = SafeNativeMethods.Gdip.GdipGetPenStartCap(new HandleRef(this, this.NativePen), out result);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return (LineCap)result;
			}
			set
			{
				if (value <= LineCap.ArrowAnchor)
				{
					if (value <= LineCap.Triangle || value - LineCap.NoAnchor <= 4)
					{
						goto IL_38;
					}
				}
				else if (value == LineCap.AnchorMask || value == LineCap.Custom)
				{
					goto IL_38;
				}
				throw new InvalidEnumArgumentException("value", (int)value, typeof(LineCap));
				IL_38:
				if (this.immutable)
				{
					throw new ArgumentException(SR.GetString("CantChangeImmutableObjects", new object[]
					{
						"Pen"
					}));
				}
				int num = SafeNativeMethods.Gdip.GdipSetPenStartCap(new HandleRef(this, this.NativePen), (int)value);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000392 RID: 914 RVA: 0x000118E4 File Offset: 0x0000FAE4
		// (set) Token: 0x06000393 RID: 915 RVA: 0x00011914 File Offset: 0x0000FB14
		public LineCap EndCap
		{
			get
			{
				int result = 0;
				int num = SafeNativeMethods.Gdip.GdipGetPenEndCap(new HandleRef(this, this.NativePen), out result);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return (LineCap)result;
			}
			set
			{
				if (value <= LineCap.ArrowAnchor)
				{
					if (value <= LineCap.Triangle || value - LineCap.NoAnchor <= 4)
					{
						goto IL_38;
					}
				}
				else if (value == LineCap.AnchorMask || value == LineCap.Custom)
				{
					goto IL_38;
				}
				throw new InvalidEnumArgumentException("value", (int)value, typeof(LineCap));
				IL_38:
				if (this.immutable)
				{
					throw new ArgumentException(SR.GetString("CantChangeImmutableObjects", new object[]
					{
						"Pen"
					}));
				}
				int num = SafeNativeMethods.Gdip.GdipSetPenEndCap(new HandleRef(this, this.NativePen), (int)value);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000394 RID: 916 RVA: 0x0001199C File Offset: 0x0000FB9C
		// (set) Token: 0x06000395 RID: 917 RVA: 0x000119CC File Offset: 0x0000FBCC
		public DashCap DashCap
		{
			get
			{
				int result = 0;
				int num = SafeNativeMethods.Gdip.GdipGetPenDashCap197819(new HandleRef(this, this.NativePen), out result);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return (DashCap)result;
			}
			set
			{
				if (!ClientUtils.IsEnumValid_NotSequential(value, (int)value, new int[]
				{
					0,
					2,
					3
				}))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(DashCap));
				}
				if (this.immutable)
				{
					throw new ArgumentException(SR.GetString("CantChangeImmutableObjects", new object[]
					{
						"Pen"
					}));
				}
				int num = SafeNativeMethods.Gdip.GdipSetPenDashCap197819(new HandleRef(this, this.NativePen), (int)value);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000396 RID: 918 RVA: 0x00011A50 File Offset: 0x0000FC50
		// (set) Token: 0x06000397 RID: 919 RVA: 0x00011A80 File Offset: 0x0000FC80
		public LineJoin LineJoin
		{
			get
			{
				int result = 0;
				int num = SafeNativeMethods.Gdip.GdipGetPenLineJoin(new HandleRef(this, this.NativePen), out result);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return (LineJoin)result;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 3))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(LineJoin));
				}
				if (this.immutable)
				{
					throw new ArgumentException(SR.GetString("CantChangeImmutableObjects", new object[]
					{
						"Pen"
					}));
				}
				int num = SafeNativeMethods.Gdip.GdipSetPenLineJoin(new HandleRef(this, this.NativePen), (int)value);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000398 RID: 920 RVA: 0x00011AF8 File Offset: 0x0000FCF8
		// (set) Token: 0x06000399 RID: 921 RVA: 0x00011B30 File Offset: 0x0000FD30
		public CustomLineCap CustomStartCap
		{
			get
			{
				IntPtr zero = IntPtr.Zero;
				int num = SafeNativeMethods.Gdip.GdipGetPenCustomStartCap(new HandleRef(this, this.NativePen), out zero);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return CustomLineCap.CreateCustomLineCapObject(zero);
			}
			set
			{
				if (this.immutable)
				{
					throw new ArgumentException(SR.GetString("CantChangeImmutableObjects", new object[]
					{
						"Pen"
					}));
				}
				int num = SafeNativeMethods.Gdip.GdipSetPenCustomStartCap(new HandleRef(this, this.NativePen), new HandleRef(value, (value == null) ? IntPtr.Zero : value.nativeCap));
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x0600039A RID: 922 RVA: 0x00011B9C File Offset: 0x0000FD9C
		// (set) Token: 0x0600039B RID: 923 RVA: 0x00011BD4 File Offset: 0x0000FDD4
		public CustomLineCap CustomEndCap
		{
			get
			{
				IntPtr zero = IntPtr.Zero;
				int num = SafeNativeMethods.Gdip.GdipGetPenCustomEndCap(new HandleRef(this, this.NativePen), out zero);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return CustomLineCap.CreateCustomLineCapObject(zero);
			}
			set
			{
				if (this.immutable)
				{
					throw new ArgumentException(SR.GetString("CantChangeImmutableObjects", new object[]
					{
						"Pen"
					}));
				}
				int num = SafeNativeMethods.Gdip.GdipSetPenCustomEndCap(new HandleRef(this, this.NativePen), new HandleRef(value, (value == null) ? IntPtr.Zero : value.nativeCap));
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x0600039C RID: 924 RVA: 0x00011C40 File Offset: 0x0000FE40
		// (set) Token: 0x0600039D RID: 925 RVA: 0x00011C74 File Offset: 0x0000FE74
		public float MiterLimit
		{
			get
			{
				float[] array = new float[1];
				int num = SafeNativeMethods.Gdip.GdipGetPenMiterLimit(new HandleRef(this, this.NativePen), array);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return array[0];
			}
			set
			{
				if (this.immutable)
				{
					throw new ArgumentException(SR.GetString("CantChangeImmutableObjects", new object[]
					{
						"Pen"
					}));
				}
				int num = SafeNativeMethods.Gdip.GdipSetPenMiterLimit(new HandleRef(this, this.NativePen), value);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x0600039E RID: 926 RVA: 0x00011CC4 File Offset: 0x0000FEC4
		// (set) Token: 0x0600039F RID: 927 RVA: 0x00011CF4 File Offset: 0x0000FEF4
		public PenAlignment Alignment
		{
			get
			{
				PenAlignment result = PenAlignment.Center;
				int num = SafeNativeMethods.Gdip.GdipGetPenMode(new HandleRef(this, this.NativePen), out result);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return result;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 4))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(PenAlignment));
				}
				if (this.immutable)
				{
					throw new ArgumentException(SR.GetString("CantChangeImmutableObjects", new object[]
					{
						"Pen"
					}));
				}
				int num = SafeNativeMethods.Gdip.GdipSetPenMode(new HandleRef(this, this.NativePen), value);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x00011D6C File Offset: 0x0000FF6C
		// (set) Token: 0x060003A1 RID: 929 RVA: 0x00011DA8 File Offset: 0x0000FFA8
		public Matrix Transform
		{
			get
			{
				Matrix matrix = new Matrix();
				int num = SafeNativeMethods.Gdip.GdipGetPenTransform(new HandleRef(this, this.NativePen), new HandleRef(matrix, matrix.nativeMatrix));
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return matrix;
			}
			set
			{
				if (this.immutable)
				{
					throw new ArgumentException(SR.GetString("CantChangeImmutableObjects", new object[]
					{
						"Pen"
					}));
				}
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				int num = SafeNativeMethods.Gdip.GdipSetPenTransform(new HandleRef(this, this.NativePen), new HandleRef(value, value.nativeMatrix));
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
			}
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00011E14 File Offset: 0x00010014
		public void ResetTransform()
		{
			int num = SafeNativeMethods.Gdip.GdipResetPenTransform(new HandleRef(this, this.NativePen));
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00011E3D File Offset: 0x0001003D
		public void MultiplyTransform(Matrix matrix)
		{
			this.MultiplyTransform(matrix, MatrixOrder.Prepend);
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00011E48 File Offset: 0x00010048
		public void MultiplyTransform(Matrix matrix, MatrixOrder order)
		{
			int num = SafeNativeMethods.Gdip.GdipMultiplyPenTransform(new HandleRef(this, this.NativePen), new HandleRef(matrix, matrix.nativeMatrix), order);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00011E7E File Offset: 0x0001007E
		public void TranslateTransform(float dx, float dy)
		{
			this.TranslateTransform(dx, dy, MatrixOrder.Prepend);
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00011E8C File Offset: 0x0001008C
		public void TranslateTransform(float dx, float dy, MatrixOrder order)
		{
			int num = SafeNativeMethods.Gdip.GdipTranslatePenTransform(new HandleRef(this, this.NativePen), dx, dy, order);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00011EB8 File Offset: 0x000100B8
		public void ScaleTransform(float sx, float sy)
		{
			this.ScaleTransform(sx, sy, MatrixOrder.Prepend);
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00011EC4 File Offset: 0x000100C4
		public void ScaleTransform(float sx, float sy, MatrixOrder order)
		{
			int num = SafeNativeMethods.Gdip.GdipScalePenTransform(new HandleRef(this, this.NativePen), sx, sy, order);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x00011EF0 File Offset: 0x000100F0
		public void RotateTransform(float angle)
		{
			this.RotateTransform(angle, MatrixOrder.Prepend);
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00011EFC File Offset: 0x000100FC
		public void RotateTransform(float angle, MatrixOrder order)
		{
			int num = SafeNativeMethods.Gdip.GdipRotatePenTransform(new HandleRef(this, this.NativePen), angle, order);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00011F28 File Offset: 0x00010128
		private void InternalSetColor(Color value)
		{
			int num = SafeNativeMethods.Gdip.GdipSetPenColor(new HandleRef(this, this.NativePen), this.color.ToArgb());
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			this.color = value;
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060003AC RID: 940 RVA: 0x00011F64 File Offset: 0x00010164
		public PenType PenType
		{
			get
			{
				int result = -1;
				int num = SafeNativeMethods.Gdip.GdipGetPenFillType(new HandleRef(this, this.NativePen), out result);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return (PenType)result;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060003AD RID: 941 RVA: 0x00011F94 File Offset: 0x00010194
		// (set) Token: 0x060003AE RID: 942 RVA: 0x00011FE8 File Offset: 0x000101E8
		public Color Color
		{
			get
			{
				if (this.color == Color.Empty)
				{
					int argb = 0;
					int num = SafeNativeMethods.Gdip.GdipGetPenColor(new HandleRef(this, this.NativePen), out argb);
					if (num != 0)
					{
						throw SafeNativeMethods.Gdip.StatusException(num);
					}
					this.color = Color.FromArgb(argb);
				}
				return this.color;
			}
			set
			{
				if (this.immutable)
				{
					throw new ArgumentException(SR.GetString("CantChangeImmutableObjects", new object[]
					{
						"Pen"
					}));
				}
				if (value != this.color)
				{
					Color color = this.color;
					this.color = value;
					this.InternalSetColor(value);
					if (value.IsSystemColor && !color.IsSystemColor)
					{
						SystemColorTracker.Add(this);
					}
				}
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060003AF RID: 943 RVA: 0x00012058 File Offset: 0x00010258
		// (set) Token: 0x060003B0 RID: 944 RVA: 0x000120D0 File Offset: 0x000102D0
		public Brush Brush
		{
			get
			{
				Brush result = null;
				switch (this.PenType)
				{
				case PenType.SolidColor:
					result = new SolidBrush(this.GetNativeBrush());
					break;
				case PenType.HatchFill:
					result = new HatchBrush(this.GetNativeBrush());
					break;
				case PenType.TextureFill:
					result = new TextureBrush(this.GetNativeBrush());
					break;
				case PenType.PathGradient:
					result = new PathGradientBrush(this.GetNativeBrush());
					break;
				case PenType.LinearGradient:
					result = new LinearGradientBrush(this.GetNativeBrush());
					break;
				}
				return result;
			}
			set
			{
				if (this.immutable)
				{
					throw new ArgumentException(SR.GetString("CantChangeImmutableObjects", new object[]
					{
						"Pen"
					}));
				}
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				int num = SafeNativeMethods.Gdip.GdipSetPenBrushFill(new HandleRef(this, this.NativePen), new HandleRef(value, value.NativeBrush));
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
			}
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0001213C File Offset: 0x0001033C
		private IntPtr GetNativeBrush()
		{
			IntPtr zero = IntPtr.Zero;
			int num = SafeNativeMethods.Gdip.GdipGetPenBrushFill(new HandleRef(this, this.NativePen), out zero);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return zero;
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x00012170 File Offset: 0x00010370
		// (set) Token: 0x060003B3 RID: 947 RVA: 0x000121A0 File Offset: 0x000103A0
		public DashStyle DashStyle
		{
			get
			{
				int result = 0;
				int num = SafeNativeMethods.Gdip.GdipGetPenDashStyle(new HandleRef(this, this.NativePen), out result);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return (DashStyle)result;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 5))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(DashStyle));
				}
				if (this.immutable)
				{
					throw new ArgumentException(SR.GetString("CantChangeImmutableObjects", new object[]
					{
						"Pen"
					}));
				}
				int num = SafeNativeMethods.Gdip.GdipSetPenDashStyle(new HandleRef(this, this.NativePen), (int)value);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				if (value == DashStyle.Custom)
				{
					this.EnsureValidDashPattern();
				}
			}
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00012220 File Offset: 0x00010420
		private void EnsureValidDashPattern()
		{
			int num = 0;
			int num2 = SafeNativeMethods.Gdip.GdipGetPenDashCount(new HandleRef(this, this.NativePen), out num);
			if (num2 != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num2);
			}
			if (num == 0)
			{
				this.DashPattern = new float[]
				{
					1f
				};
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x00012264 File Offset: 0x00010464
		// (set) Token: 0x060003B6 RID: 950 RVA: 0x00012298 File Offset: 0x00010498
		public float DashOffset
		{
			get
			{
				float[] array = new float[1];
				int num = SafeNativeMethods.Gdip.GdipGetPenDashOffset(new HandleRef(this, this.NativePen), array);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return array[0];
			}
			set
			{
				if (this.immutable)
				{
					throw new ArgumentException(SR.GetString("CantChangeImmutableObjects", new object[]
					{
						"Pen"
					}));
				}
				int num = SafeNativeMethods.Gdip.GdipSetPenDashOffset(new HandleRef(this, this.NativePen), value);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x000122E8 File Offset: 0x000104E8
		// (set) Token: 0x060003B8 RID: 952 RVA: 0x0001236C File Offset: 0x0001056C
		public float[] DashPattern
		{
			get
			{
				int num = 0;
				int num2 = SafeNativeMethods.Gdip.GdipGetPenDashCount(new HandleRef(this, this.NativePen), out num);
				if (num2 != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num2);
				}
				int num3 = num;
				IntPtr intPtr = Marshal.AllocHGlobal(checked(4 * num3));
				num2 = SafeNativeMethods.Gdip.GdipGetPenDashArray(new HandleRef(this, this.NativePen), intPtr, num3);
				float[] array;
				try
				{
					if (num2 != 0)
					{
						throw SafeNativeMethods.Gdip.StatusException(num2);
					}
					array = new float[num3];
					Marshal.Copy(intPtr, array, 0, num3);
				}
				finally
				{
					Marshal.FreeHGlobal(intPtr);
				}
				return array;
			}
			set
			{
				if (this.immutable)
				{
					throw new ArgumentException(SR.GetString("CantChangeImmutableObjects", new object[]
					{
						"Pen"
					}));
				}
				if (value == null || value.Length == 0)
				{
					throw new ArgumentException(SR.GetString("InvalidDashPattern"));
				}
				int num = value.Length;
				IntPtr intPtr = Marshal.AllocHGlobal(checked(4 * num));
				try
				{
					Marshal.Copy(value, 0, intPtr, num);
					int num2 = SafeNativeMethods.Gdip.GdipSetPenDashArray(new HandleRef(this, this.NativePen), new HandleRef(intPtr, intPtr), num);
					if (num2 != 0)
					{
						throw SafeNativeMethods.Gdip.StatusException(num2);
					}
				}
				finally
				{
					Marshal.FreeHGlobal(intPtr);
				}
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x00012410 File Offset: 0x00010610
		// (set) Token: 0x060003BA RID: 954 RVA: 0x00012464 File Offset: 0x00010664
		public float[] CompoundArray
		{
			get
			{
				int num = 0;
				int num2 = SafeNativeMethods.Gdip.GdipGetPenCompoundCount(new HandleRef(this, this.NativePen), out num);
				if (num2 != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num2);
				}
				float[] array = new float[num];
				num2 = SafeNativeMethods.Gdip.GdipGetPenCompoundArray(new HandleRef(this, this.NativePen), array, num);
				if (num2 != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num2);
				}
				return array;
			}
			set
			{
				if (this.immutable)
				{
					throw new ArgumentException(SR.GetString("CantChangeImmutableObjects", new object[]
					{
						"Pen"
					}));
				}
				int num = SafeNativeMethods.Gdip.GdipSetPenCompoundArray(new HandleRef(this, this.NativePen), value, value.Length);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
			}
		}

		// Token: 0x060003BB RID: 955 RVA: 0x000124B7 File Offset: 0x000106B7
		void ISystemColorTracker.OnSystemColorChanged()
		{
			if (this.NativePen != IntPtr.Zero)
			{
				this.InternalSetColor(this.color);
			}
		}

		// Token: 0x0400026C RID: 620
		private IntPtr nativePen;

		// Token: 0x0400026D RID: 621
		private Color color;

		// Token: 0x0400026E RID: 622
		private bool immutable;
	}
}
