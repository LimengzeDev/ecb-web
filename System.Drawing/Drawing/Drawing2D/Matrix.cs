using System;
using System.Drawing.Internal;
using System.Runtime.InteropServices;

namespace System.Drawing.Drawing2D
{
	// Token: 0x020000CA RID: 202
	public sealed class Matrix : MarshalByRefObject, IDisposable
	{
		// Token: 0x06000B0F RID: 2831 RVA: 0x00028A00 File Offset: 0x00026C00
		public Matrix()
		{
			IntPtr zero = IntPtr.Zero;
			int num = SafeNativeMethods.Gdip.GdipCreateMatrix(out zero);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			this.nativeMatrix = zero;
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x00028A34 File Offset: 0x00026C34
		public Matrix(float m11, float m12, float m21, float m22, float dx, float dy)
		{
			IntPtr zero = IntPtr.Zero;
			int num = SafeNativeMethods.Gdip.GdipCreateMatrix2(m11, m12, m21, m22, dx, dy, out zero);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			this.nativeMatrix = zero;
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x00028A70 File Offset: 0x00026C70
		public Matrix(RectangleF rect, PointF[] plgpts)
		{
			if (plgpts == null)
			{
				throw new ArgumentNullException("plgpts");
			}
			if (plgpts.Length != 3)
			{
				throw SafeNativeMethods.Gdip.StatusException(2);
			}
			IntPtr intPtr = SafeNativeMethods.Gdip.ConvertPointToMemory(plgpts);
			try
			{
				IntPtr zero = IntPtr.Zero;
				GPRECTF gprectf = new GPRECTF(rect);
				int num = SafeNativeMethods.Gdip.GdipCreateMatrix3(ref gprectf, new HandleRef(null, intPtr), out zero);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				this.nativeMatrix = zero;
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x00028AF0 File Offset: 0x00026CF0
		public Matrix(Rectangle rect, Point[] plgpts)
		{
			if (plgpts == null)
			{
				throw new ArgumentNullException("plgpts");
			}
			if (plgpts.Length != 3)
			{
				throw SafeNativeMethods.Gdip.StatusException(2);
			}
			IntPtr intPtr = SafeNativeMethods.Gdip.ConvertPointToMemory(plgpts);
			try
			{
				IntPtr zero = IntPtr.Zero;
				GPRECT gprect = new GPRECT(rect);
				int num = SafeNativeMethods.Gdip.GdipCreateMatrix3I(ref gprect, new HandleRef(null, intPtr), out zero);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				this.nativeMatrix = zero;
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x00028B70 File Offset: 0x00026D70
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x00028B7F File Offset: 0x00026D7F
		private void Dispose(bool disposing)
		{
			if (this.nativeMatrix != IntPtr.Zero)
			{
				SafeNativeMethods.Gdip.GdipDeleteMatrix(new HandleRef(this, this.nativeMatrix));
				this.nativeMatrix = IntPtr.Zero;
			}
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x00028BB0 File Offset: 0x00026DB0
		~Matrix()
		{
			this.Dispose(false);
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x00028BE0 File Offset: 0x00026DE0
		public Matrix Clone()
		{
			IntPtr zero = IntPtr.Zero;
			int num = SafeNativeMethods.Gdip.GdipCloneMatrix(new HandleRef(this, this.nativeMatrix), out zero);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return new Matrix(zero);
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000B17 RID: 2839 RVA: 0x00028C18 File Offset: 0x00026E18
		public float[] Elements
		{
			get
			{
				IntPtr intPtr = Marshal.AllocHGlobal(48);
				float[] array;
				try
				{
					int num = SafeNativeMethods.Gdip.GdipGetMatrixElements(new HandleRef(this, this.nativeMatrix), intPtr);
					if (num != 0)
					{
						throw SafeNativeMethods.Gdip.StatusException(num);
					}
					array = new float[6];
					Marshal.Copy(intPtr, array, 0, 6);
				}
				finally
				{
					Marshal.FreeHGlobal(intPtr);
				}
				return array;
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000B18 RID: 2840 RVA: 0x00028C74 File Offset: 0x00026E74
		public float OffsetX
		{
			get
			{
				return this.Elements[4];
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000B19 RID: 2841 RVA: 0x00028C7E File Offset: 0x00026E7E
		public float OffsetY
		{
			get
			{
				return this.Elements[5];
			}
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x00028C88 File Offset: 0x00026E88
		public void Reset()
		{
			int num = SafeNativeMethods.Gdip.GdipSetMatrixElements(new HandleRef(this, this.nativeMatrix), 1f, 0f, 0f, 1f, 0f, 0f);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x00028CCF File Offset: 0x00026ECF
		public void Multiply(Matrix matrix)
		{
			this.Multiply(matrix, MatrixOrder.Prepend);
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x00028CDC File Offset: 0x00026EDC
		public void Multiply(Matrix matrix, MatrixOrder order)
		{
			if (matrix == null)
			{
				throw new ArgumentNullException("matrix");
			}
			int num = SafeNativeMethods.Gdip.GdipMultiplyMatrix(new HandleRef(this, this.nativeMatrix), new HandleRef(matrix, matrix.nativeMatrix), order);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x00028D20 File Offset: 0x00026F20
		public void Translate(float offsetX, float offsetY)
		{
			this.Translate(offsetX, offsetY, MatrixOrder.Prepend);
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x00028D2C File Offset: 0x00026F2C
		public void Translate(float offsetX, float offsetY, MatrixOrder order)
		{
			int num = SafeNativeMethods.Gdip.GdipTranslateMatrix(new HandleRef(this, this.nativeMatrix), offsetX, offsetY, order);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x00028D58 File Offset: 0x00026F58
		public void Scale(float scaleX, float scaleY)
		{
			this.Scale(scaleX, scaleY, MatrixOrder.Prepend);
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x00028D64 File Offset: 0x00026F64
		public void Scale(float scaleX, float scaleY, MatrixOrder order)
		{
			int num = SafeNativeMethods.Gdip.GdipScaleMatrix(new HandleRef(this, this.nativeMatrix), scaleX, scaleY, order);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x00028D90 File Offset: 0x00026F90
		public void Rotate(float angle)
		{
			this.Rotate(angle, MatrixOrder.Prepend);
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x00028D9C File Offset: 0x00026F9C
		public void Rotate(float angle, MatrixOrder order)
		{
			int num = SafeNativeMethods.Gdip.GdipRotateMatrix(new HandleRef(this, this.nativeMatrix), angle, order);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x00028DC7 File Offset: 0x00026FC7
		public void RotateAt(float angle, PointF point)
		{
			this.RotateAt(angle, point, MatrixOrder.Prepend);
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x00028DD4 File Offset: 0x00026FD4
		public void RotateAt(float angle, PointF point, MatrixOrder order)
		{
			int num;
			if (order == MatrixOrder.Prepend)
			{
				num = SafeNativeMethods.Gdip.GdipTranslateMatrix(new HandleRef(this, this.nativeMatrix), point.X, point.Y, order);
				num |= SafeNativeMethods.Gdip.GdipRotateMatrix(new HandleRef(this, this.nativeMatrix), angle, order);
				num |= SafeNativeMethods.Gdip.GdipTranslateMatrix(new HandleRef(this, this.nativeMatrix), -point.X, -point.Y, order);
			}
			else
			{
				num = SafeNativeMethods.Gdip.GdipTranslateMatrix(new HandleRef(this, this.nativeMatrix), -point.X, -point.Y, order);
				num |= SafeNativeMethods.Gdip.GdipRotateMatrix(new HandleRef(this, this.nativeMatrix), angle, order);
				num |= SafeNativeMethods.Gdip.GdipTranslateMatrix(new HandleRef(this, this.nativeMatrix), point.X, point.Y, order);
			}
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x00028EA8 File Offset: 0x000270A8
		public void Shear(float shearX, float shearY)
		{
			int num = SafeNativeMethods.Gdip.GdipShearMatrix(new HandleRef(this, this.nativeMatrix), shearX, shearY, MatrixOrder.Prepend);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x00028ED4 File Offset: 0x000270D4
		public void Shear(float shearX, float shearY, MatrixOrder order)
		{
			int num = SafeNativeMethods.Gdip.GdipShearMatrix(new HandleRef(this, this.nativeMatrix), shearX, shearY, order);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x06000B27 RID: 2855 RVA: 0x00028F00 File Offset: 0x00027100
		public void Invert()
		{
			int num = SafeNativeMethods.Gdip.GdipInvertMatrix(new HandleRef(this, this.nativeMatrix));
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x00028F2C File Offset: 0x0002712C
		public void TransformPoints(PointF[] pts)
		{
			if (pts == null)
			{
				throw new ArgumentNullException("pts");
			}
			IntPtr intPtr = SafeNativeMethods.Gdip.ConvertPointToMemory(pts);
			try
			{
				int num = SafeNativeMethods.Gdip.GdipTransformMatrixPoints(new HandleRef(this, this.nativeMatrix), new HandleRef(null, intPtr), pts.Length);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				PointF[] array = SafeNativeMethods.Gdip.ConvertGPPOINTFArrayF(intPtr, pts.Length);
				for (int i = 0; i < pts.Length; i++)
				{
					pts[i] = array[i];
				}
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x00028FB4 File Offset: 0x000271B4
		public void TransformPoints(Point[] pts)
		{
			if (pts == null)
			{
				throw new ArgumentNullException("pts");
			}
			IntPtr intPtr = SafeNativeMethods.Gdip.ConvertPointToMemory(pts);
			try
			{
				int num = SafeNativeMethods.Gdip.GdipTransformMatrixPointsI(new HandleRef(this, this.nativeMatrix), new HandleRef(null, intPtr), pts.Length);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				Point[] array = SafeNativeMethods.Gdip.ConvertGPPOINTArray(intPtr, pts.Length);
				for (int i = 0; i < pts.Length; i++)
				{
					pts[i] = array[i];
				}
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x0002903C File Offset: 0x0002723C
		public void TransformVectors(PointF[] pts)
		{
			if (pts == null)
			{
				throw new ArgumentNullException("pts");
			}
			IntPtr intPtr = SafeNativeMethods.Gdip.ConvertPointToMemory(pts);
			try
			{
				int num = SafeNativeMethods.Gdip.GdipVectorTransformMatrixPoints(new HandleRef(this, this.nativeMatrix), new HandleRef(null, intPtr), pts.Length);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				PointF[] array = SafeNativeMethods.Gdip.ConvertGPPOINTFArrayF(intPtr, pts.Length);
				for (int i = 0; i < pts.Length; i++)
				{
					pts[i] = array[i];
				}
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x000290C4 File Offset: 0x000272C4
		public void VectorTransformPoints(Point[] pts)
		{
			this.TransformVectors(pts);
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x000290D0 File Offset: 0x000272D0
		public void TransformVectors(Point[] pts)
		{
			if (pts == null)
			{
				throw new ArgumentNullException("pts");
			}
			IntPtr intPtr = SafeNativeMethods.Gdip.ConvertPointToMemory(pts);
			try
			{
				int num = SafeNativeMethods.Gdip.GdipVectorTransformMatrixPointsI(new HandleRef(this, this.nativeMatrix), new HandleRef(null, intPtr), pts.Length);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				Point[] array = SafeNativeMethods.Gdip.ConvertGPPOINTArray(intPtr, pts.Length);
				for (int i = 0; i < pts.Length; i++)
				{
					pts[i] = array[i];
				}
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000B2D RID: 2861 RVA: 0x00029158 File Offset: 0x00027358
		public bool IsInvertible
		{
			get
			{
				int num2;
				int num = SafeNativeMethods.Gdip.GdipIsMatrixInvertible(new HandleRef(this, this.nativeMatrix), out num2);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return num2 != 0;
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000B2E RID: 2862 RVA: 0x00029188 File Offset: 0x00027388
		public bool IsIdentity
		{
			get
			{
				int num2;
				int num = SafeNativeMethods.Gdip.GdipIsMatrixIdentity(new HandleRef(this, this.nativeMatrix), out num2);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return num2 != 0;
			}
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x000291B8 File Offset: 0x000273B8
		public override bool Equals(object obj)
		{
			Matrix matrix = obj as Matrix;
			if (matrix == null)
			{
				return false;
			}
			int num2;
			int num = SafeNativeMethods.Gdip.GdipIsMatrixEqual(new HandleRef(this, this.nativeMatrix), new HandleRef(matrix, matrix.nativeMatrix), out num2);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return num2 != 0;
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x000291FF File Offset: 0x000273FF
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x00029207 File Offset: 0x00027407
		internal Matrix(IntPtr nativeMatrix)
		{
			this.SetNativeMatrix(nativeMatrix);
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x00029216 File Offset: 0x00027416
		internal void SetNativeMatrix(IntPtr nativeMatrix)
		{
			this.nativeMatrix = nativeMatrix;
		}

		// Token: 0x040009ED RID: 2541
		internal IntPtr nativeMatrix;
	}
}
