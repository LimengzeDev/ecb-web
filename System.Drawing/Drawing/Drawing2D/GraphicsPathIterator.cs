using System;
using System.Drawing.Internal;
using System.Runtime.InteropServices;

namespace System.Drawing.Drawing2D
{
	// Token: 0x020000C1 RID: 193
	public sealed class GraphicsPathIterator : MarshalByRefObject, IDisposable
	{
		// Token: 0x06000AC9 RID: 2761 RVA: 0x000277A0 File Offset: 0x000259A0
		public GraphicsPathIterator(GraphicsPath path)
		{
			IntPtr zero = IntPtr.Zero;
			int num = SafeNativeMethods.Gdip.GdipCreatePathIter(out zero, new HandleRef(path, (path == null) ? IntPtr.Zero : path.nativePath));
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			this.nativeIter = zero;
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x000277E8 File Offset: 0x000259E8
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x000277F8 File Offset: 0x000259F8
		private void Dispose(bool disposing)
		{
			if (this.nativeIter != IntPtr.Zero)
			{
				try
				{
					SafeNativeMethods.Gdip.GdipDeletePathIter(new HandleRef(this, this.nativeIter));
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
					this.nativeIter = IntPtr.Zero;
				}
			}
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x00027860 File Offset: 0x00025A60
		~GraphicsPathIterator()
		{
			this.Dispose(false);
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x00027890 File Offset: 0x00025A90
		public int NextSubpath(out int startIndex, out int endIndex, out bool isClosed)
		{
			int result = 0;
			int num = 0;
			int num2 = 0;
			int num3 = SafeNativeMethods.Gdip.GdipPathIterNextSubpath(new HandleRef(this, this.nativeIter), out result, out num, out num2, out isClosed);
			if (num3 != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num3);
			}
			startIndex = num;
			endIndex = num2;
			return result;
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x000278D0 File Offset: 0x00025AD0
		public int NextSubpath(GraphicsPath path, out bool isClosed)
		{
			int result = 0;
			int num = SafeNativeMethods.Gdip.GdipPathIterNextSubpathPath(new HandleRef(this, this.nativeIter), out result, new HandleRef(path, (path == null) ? IntPtr.Zero : path.nativePath), out isClosed);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return result;
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x00027918 File Offset: 0x00025B18
		public int NextPathType(out byte pathType, out int startIndex, out int endIndex)
		{
			int result = 0;
			int num = SafeNativeMethods.Gdip.GdipPathIterNextPathType(new HandleRef(this, this.nativeIter), out result, out pathType, out startIndex, out endIndex);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return result;
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x0002794C File Offset: 0x00025B4C
		public int NextMarker(out int startIndex, out int endIndex)
		{
			int result = 0;
			int num = SafeNativeMethods.Gdip.GdipPathIterNextMarker(new HandleRef(this, this.nativeIter), out result, out startIndex, out endIndex);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return result;
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x0002797C File Offset: 0x00025B7C
		public int NextMarker(GraphicsPath path)
		{
			int result = 0;
			int num = SafeNativeMethods.Gdip.GdipPathIterNextMarkerPath(new HandleRef(this, this.nativeIter), out result, new HandleRef(path, (path == null) ? IntPtr.Zero : path.nativePath));
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return result;
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000AD2 RID: 2770 RVA: 0x000279C0 File Offset: 0x00025BC0
		public int Count
		{
			get
			{
				int result = 0;
				int num = SafeNativeMethods.Gdip.GdipPathIterGetCount(new HandleRef(this, this.nativeIter), out result);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return result;
			}
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000AD3 RID: 2771 RVA: 0x000279F0 File Offset: 0x00025BF0
		public int SubpathCount
		{
			get
			{
				int result = 0;
				int num = SafeNativeMethods.Gdip.GdipPathIterGetSubpathCount(new HandleRef(this, this.nativeIter), out result);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return result;
			}
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x00027A20 File Offset: 0x00025C20
		public bool HasCurve()
		{
			bool result = false;
			int num = SafeNativeMethods.Gdip.GdipPathIterHasCurve(new HandleRef(this, this.nativeIter), out result);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return result;
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x00027A50 File Offset: 0x00025C50
		public void Rewind()
		{
			int num = SafeNativeMethods.Gdip.GdipPathIterRewind(new HandleRef(this, this.nativeIter));
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x00027A7C File Offset: 0x00025C7C
		public int Enumerate(ref PointF[] points, ref byte[] types)
		{
			if (points.Length != types.Length)
			{
				throw SafeNativeMethods.Gdip.StatusException(2);
			}
			int num = 0;
			int num2 = Marshal.SizeOf(typeof(GPPOINTF));
			int num3 = points.Length;
			byte[] array = new byte[num3];
			IntPtr intPtr = Marshal.AllocHGlobal(checked(num3 * num2));
			try
			{
				int num4 = SafeNativeMethods.Gdip.GdipPathIterEnumerate(new HandleRef(this, this.nativeIter), out num, intPtr, array, num3);
				if (num4 != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num4);
				}
				if (num < num3)
				{
					SafeNativeMethods.ZeroMemory((IntPtr)(checked((long)intPtr + unchecked((long)(checked(num * num2))))), (UIntPtr)((ulong)((long)((num3 - num) * num2))));
				}
				points = SafeNativeMethods.Gdip.ConvertGPPOINTFArrayF(intPtr, num3);
				array.CopyTo(types, 0);
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
			return num;
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x00027B3C File Offset: 0x00025D3C
		public int CopyData(ref PointF[] points, ref byte[] types, int startIndex, int endIndex)
		{
			if (points.Length != types.Length || endIndex - startIndex + 1 > points.Length)
			{
				throw SafeNativeMethods.Gdip.StatusException(2);
			}
			int num = 0;
			int num2 = Marshal.SizeOf(typeof(GPPOINTF));
			int num3 = points.Length;
			byte[] array = new byte[num3];
			IntPtr intPtr = Marshal.AllocHGlobal(checked(num3 * num2));
			try
			{
				int num4 = SafeNativeMethods.Gdip.GdipPathIterCopyData(new HandleRef(this, this.nativeIter), out num, intPtr, array, startIndex, endIndex);
				if (num4 != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num4);
				}
				if (num < num3)
				{
					SafeNativeMethods.ZeroMemory((IntPtr)(checked((long)intPtr + unchecked((long)(checked(num * num2))))), (UIntPtr)((ulong)((long)((num3 - num) * num2))));
				}
				points = SafeNativeMethods.Gdip.ConvertGPPOINTFArrayF(intPtr, num3);
				array.CopyTo(types, 0);
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
			return num;
		}

		// Token: 0x04000991 RID: 2449
		internal IntPtr nativeIter;
	}
}
