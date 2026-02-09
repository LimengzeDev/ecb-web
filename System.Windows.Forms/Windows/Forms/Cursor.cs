using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x02000166 RID: 358
	[TypeConverter(typeof(CursorConverter))]
	[Editor("System.Drawing.Design.CursorEditor, System.Drawing.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	[Serializable]
	public sealed class Cursor : IDisposable, ISerializable
	{
		// Token: 0x0600108B RID: 4235 RVA: 0x0003A8B0 File Offset: 0x00038AB0
		internal Cursor(SerializationInfo info, StreamingContext context)
		{
			SerializationInfoEnumerator enumerator = info.GetEnumerator();
			if (enumerator == null)
			{
				return;
			}
			while (enumerator.MoveNext())
			{
				if (string.Equals(enumerator.Name, "CursorData", StringComparison.OrdinalIgnoreCase))
				{
					this.cursorData = (byte[])enumerator.Value;
					if (this.cursorData != null)
					{
						this.LoadPicture(new UnsafeNativeMethods.ComStreamFromDataStream(new MemoryStream(this.cursorData)));
					}
				}
				else if (string.Compare(enumerator.Name, "CursorResourceId", true, CultureInfo.InvariantCulture) == 0)
				{
					this.LoadFromResourceId((int)enumerator.Value);
				}
			}
		}

		// Token: 0x0600108C RID: 4236 RVA: 0x0003A955 File Offset: 0x00038B55
		internal Cursor(int nResourceId, int dummy)
		{
			this.LoadFromResourceId(nResourceId);
		}

		// Token: 0x0600108D RID: 4237 RVA: 0x0003A978 File Offset: 0x00038B78
		internal Cursor(string resource, int dummy)
		{
			Stream manifestResourceStream = typeof(Cursor).Module.Assembly.GetManifestResourceStream(typeof(Cursor), resource);
			this.cursorData = new byte[manifestResourceStream.Length];
			manifestResourceStream.Read(this.cursorData, 0, Convert.ToInt32(manifestResourceStream.Length));
			this.LoadPicture(new UnsafeNativeMethods.ComStreamFromDataStream(new MemoryStream(this.cursorData)));
		}

		// Token: 0x0600108E RID: 4238 RVA: 0x0003AA04 File Offset: 0x00038C04
		public Cursor(IntPtr handle)
		{
			IntSecurity.UnmanagedCode.Demand();
			if (handle == IntPtr.Zero)
			{
				throw new ArgumentException(SR.GetString("InvalidGDIHandle", new object[]
				{
					typeof(Cursor).Name
				}));
			}
			this.handle = handle;
			this.ownHandle = false;
		}

		// Token: 0x0600108F RID: 4239 RVA: 0x0003AA78 File Offset: 0x00038C78
		public Cursor(string fileName)
		{
			FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.Read);
			try
			{
				this.cursorData = new byte[fileStream.Length];
				fileStream.Read(this.cursorData, 0, Convert.ToInt32(fileStream.Length));
			}
			finally
			{
				fileStream.Close();
			}
			this.LoadPicture(new UnsafeNativeMethods.ComStreamFromDataStream(new MemoryStream(this.cursorData)));
		}

		// Token: 0x06001090 RID: 4240 RVA: 0x0003AB04 File Offset: 0x00038D04
		public Cursor(Type type, string resource) : this(type.Module.Assembly.GetManifestResourceStream(type, resource))
		{
		}

		// Token: 0x06001091 RID: 4241 RVA: 0x0003AB20 File Offset: 0x00038D20
		public Cursor(Stream stream)
		{
			this.cursorData = new byte[stream.Length];
			stream.Read(this.cursorData, 0, Convert.ToInt32(stream.Length));
			this.LoadPicture(new UnsafeNativeMethods.ComStreamFromDataStream(new MemoryStream(this.cursorData)));
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06001092 RID: 4242 RVA: 0x0003AB86 File Offset: 0x00038D86
		// (set) Token: 0x06001093 RID: 4243 RVA: 0x0003AB8D File Offset: 0x00038D8D
		public static Rectangle Clip
		{
			get
			{
				return Cursor.ClipInternal;
			}
			set
			{
				if (!value.IsEmpty)
				{
					IntSecurity.AdjustCursorClip.Demand();
				}
				Cursor.ClipInternal = value;
			}
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06001094 RID: 4244 RVA: 0x0003ABA8 File Offset: 0x00038DA8
		// (set) Token: 0x06001095 RID: 4245 RVA: 0x0003ABE4 File Offset: 0x00038DE4
		internal static Rectangle ClipInternal
		{
			get
			{
				NativeMethods.RECT rect = default(NativeMethods.RECT);
				SafeNativeMethods.GetClipCursor(ref rect);
				return Rectangle.FromLTRB(rect.left, rect.top, rect.right, rect.bottom);
			}
			set
			{
				if (value.IsEmpty)
				{
					UnsafeNativeMethods.ClipCursor(null);
					return;
				}
				NativeMethods.RECT rect = NativeMethods.RECT.FromXYWH(value.X, value.Y, value.Width, value.Height);
				UnsafeNativeMethods.ClipCursor(ref rect);
			}
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06001096 RID: 4246 RVA: 0x0003AC2C File Offset: 0x00038E2C
		// (set) Token: 0x06001097 RID: 4247 RVA: 0x0003AC33 File Offset: 0x00038E33
		public static Cursor Current
		{
			get
			{
				return Cursor.CurrentInternal;
			}
			set
			{
				IntSecurity.ModifyCursor.Demand();
				Cursor.CurrentInternal = value;
			}
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06001098 RID: 4248 RVA: 0x0003AC48 File Offset: 0x00038E48
		// (set) Token: 0x06001099 RID: 4249 RVA: 0x0003AC6C File Offset: 0x00038E6C
		internal static Cursor CurrentInternal
		{
			get
			{
				IntPtr cursor = SafeNativeMethods.GetCursor();
				IntSecurity.UnmanagedCode.Assert();
				return Cursors.KnownCursorFromHCursor(cursor);
			}
			set
			{
				IntPtr intPtr = (value == null) ? IntPtr.Zero : value.handle;
				UnsafeNativeMethods.SetCursor(new HandleRef(value, intPtr));
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x0600109A RID: 4250 RVA: 0x0003AC9D File Offset: 0x00038E9D
		public IntPtr Handle
		{
			get
			{
				if (this.handle == IntPtr.Zero)
				{
					throw new ObjectDisposedException(SR.GetString("ObjectDisposed", new object[]
					{
						base.GetType().Name
					}));
				}
				return this.handle;
			}
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x0600109B RID: 4251 RVA: 0x0003ACDC File Offset: 0x00038EDC
		public Point HotSpot
		{
			get
			{
				Point result = Point.Empty;
				NativeMethods.ICONINFO iconinfo = new NativeMethods.ICONINFO();
				Icon icon = null;
				IntSecurity.ObjectFromWin32Handle.Assert();
				try
				{
					icon = Icon.FromHandle(this.Handle);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				try
				{
					SafeNativeMethods.GetIconInfo(new HandleRef(this, icon.Handle), iconinfo);
					result = new Point(iconinfo.xHotspot, iconinfo.yHotspot);
				}
				finally
				{
					if (iconinfo.hbmMask != IntPtr.Zero)
					{
						SafeNativeMethods.ExternalDeleteObject(new HandleRef(null, iconinfo.hbmMask));
						iconinfo.hbmMask = IntPtr.Zero;
					}
					if (iconinfo.hbmColor != IntPtr.Zero)
					{
						SafeNativeMethods.ExternalDeleteObject(new HandleRef(null, iconinfo.hbmColor));
						iconinfo.hbmColor = IntPtr.Zero;
					}
					icon.Dispose();
				}
				return result;
			}
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x0600109C RID: 4252 RVA: 0x0003ADC0 File Offset: 0x00038FC0
		// (set) Token: 0x0600109D RID: 4253 RVA: 0x0003ADEB File Offset: 0x00038FEB
		public static Point Position
		{
			get
			{
				NativeMethods.POINT point = new NativeMethods.POINT();
				UnsafeNativeMethods.GetCursorPos(point);
				return new Point(point.x, point.y);
			}
			set
			{
				IntSecurity.AdjustCursorPosition.Demand();
				UnsafeNativeMethods.SetCursorPos(value.X, value.Y);
			}
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x0600109E RID: 4254 RVA: 0x0003AE0B File Offset: 0x0003900B
		public Size Size
		{
			get
			{
				if (Cursor.cursorSize.IsEmpty)
				{
					Cursor.cursorSize = new Size(UnsafeNativeMethods.GetSystemMetrics(13), UnsafeNativeMethods.GetSystemMetrics(14));
				}
				return Cursor.cursorSize;
			}
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x0600109F RID: 4255 RVA: 0x0003AE36 File Offset: 0x00039036
		// (set) Token: 0x060010A0 RID: 4256 RVA: 0x0003AE3E File Offset: 0x0003903E
		[SRCategory("CatData")]
		[Localizable(false)]
		[Bindable(true)]
		[SRDescription("ControlTagDescr")]
		[DefaultValue(null)]
		[TypeConverter(typeof(StringConverter))]
		public object Tag
		{
			get
			{
				return this.userData;
			}
			set
			{
				this.userData = value;
			}
		}

		// Token: 0x060010A1 RID: 4257 RVA: 0x0003AE48 File Offset: 0x00039048
		public IntPtr CopyHandle()
		{
			Size size = this.Size;
			return SafeNativeMethods.CopyImage(new HandleRef(this, this.Handle), 2, size.Width, size.Height, 0);
		}

		// Token: 0x060010A2 RID: 4258 RVA: 0x0003AE7D File Offset: 0x0003907D
		private void DestroyHandle()
		{
			if (this.ownHandle)
			{
				UnsafeNativeMethods.DestroyCursor(new HandleRef(this, this.handle));
			}
		}

		// Token: 0x060010A3 RID: 4259 RVA: 0x0003AE99 File Offset: 0x00039099
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060010A4 RID: 4260 RVA: 0x0003AEA8 File Offset: 0x000390A8
		private void Dispose(bool disposing)
		{
			if (this.handle != IntPtr.Zero)
			{
				this.DestroyHandle();
				this.handle = IntPtr.Zero;
			}
		}

		// Token: 0x060010A5 RID: 4261 RVA: 0x0003AED0 File Offset: 0x000390D0
		private void DrawImageCore(Graphics graphics, Rectangle imageRect, Rectangle targetRect, bool stretch)
		{
			targetRect.X += (int)graphics.Transform.OffsetX;
			targetRect.Y += (int)graphics.Transform.OffsetY;
			int num = 13369376;
			IntPtr hdc = graphics.GetHdc();
			try
			{
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				Size size = this.Size;
				int width;
				int height;
				if (!imageRect.IsEmpty)
				{
					num2 = imageRect.X;
					num3 = imageRect.Y;
					width = imageRect.Width;
					height = imageRect.Height;
				}
				else
				{
					width = size.Width;
					height = size.Height;
				}
				int width2;
				int height2;
				if (!targetRect.IsEmpty)
				{
					num4 = targetRect.X;
					num5 = targetRect.Y;
					width2 = targetRect.Width;
					height2 = targetRect.Height;
				}
				else
				{
					width2 = size.Width;
					height2 = size.Height;
				}
				int width3;
				int height3;
				int num6;
				int num7;
				if (stretch)
				{
					if (width2 == width && height2 == height && num2 == 0 && num3 == 0 && num == 13369376 && width == size.Width && height == size.Height)
					{
						SafeNativeMethods.DrawIcon(new HandleRef(graphics, hdc), num4, num5, new HandleRef(this, this.handle));
						return;
					}
					width3 = size.Width * width2 / width;
					height3 = size.Height * height2 / height;
					num6 = width2;
					num7 = height2;
				}
				else
				{
					if (num2 == 0 && num3 == 0 && num == 13369376 && size.Width <= width2 && size.Height <= height2 && size.Width == width && size.Height == height)
					{
						SafeNativeMethods.DrawIcon(new HandleRef(graphics, hdc), num4, num5, new HandleRef(this, this.handle));
						return;
					}
					width3 = size.Width;
					height3 = size.Height;
					num6 = ((width2 < width) ? width2 : width);
					num7 = ((height2 < height) ? height2 : height);
				}
				if (num == 13369376)
				{
					SafeNativeMethods.IntersectClipRect(new HandleRef(this, this.Handle), num4, num5, num4 + num6, num5 + num7);
					SafeNativeMethods.DrawIconEx(new HandleRef(graphics, hdc), num4 - num2, num5 - num3, new HandleRef(this, this.handle), width3, height3, 0, NativeMethods.NullHandleRef, 3);
				}
			}
			finally
			{
				graphics.ReleaseHdcInternal(hdc);
			}
		}

		// Token: 0x060010A6 RID: 4262 RVA: 0x0003B13C File Offset: 0x0003933C
		public void Draw(Graphics g, Rectangle targetRect)
		{
			this.DrawImageCore(g, Rectangle.Empty, targetRect, false);
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x0003B14C File Offset: 0x0003934C
		public void DrawStretched(Graphics g, Rectangle targetRect)
		{
			this.DrawImageCore(g, Rectangle.Empty, targetRect, true);
		}

		// Token: 0x060010A8 RID: 4264 RVA: 0x0003B15C File Offset: 0x0003935C
		~Cursor()
		{
			this.Dispose(false);
		}

		// Token: 0x060010A9 RID: 4265 RVA: 0x0003B18C File Offset: 0x0003938C
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		void ISerializable.GetObjectData(SerializationInfo si, StreamingContext context)
		{
			if (this.cursorData != null)
			{
				si.AddValue("CursorData", this.cursorData, typeof(byte[]));
				return;
			}
			if (this.resourceId != 0)
			{
				si.AddValue("CursorResourceId", this.resourceId, typeof(int));
				return;
			}
			throw new SerializationException(SR.GetString("CursorNonSerializableHandle"));
		}

		// Token: 0x060010AA RID: 4266 RVA: 0x0003B1F5 File Offset: 0x000393F5
		public static void Hide()
		{
			IntSecurity.AdjustCursorClip.Demand();
			UnsafeNativeMethods.ShowCursor(false);
		}

		// Token: 0x060010AB RID: 4267 RVA: 0x0003B208 File Offset: 0x00039408
		private void LoadFromResourceId(int nResourceId)
		{
			this.ownHandle = false;
			try
			{
				this.resourceId = nResourceId;
				this.handle = SafeNativeMethods.LoadCursor(NativeMethods.NullHandleRef, nResourceId);
			}
			catch (Exception ex)
			{
				this.handle = IntPtr.Zero;
			}
		}

		// Token: 0x060010AC RID: 4268 RVA: 0x0003B254 File Offset: 0x00039454
		private Size GetIconSize(IntPtr iconHandle)
		{
			Size size = this.Size;
			NativeMethods.ICONINFO iconinfo = new NativeMethods.ICONINFO();
			SafeNativeMethods.GetIconInfo(new HandleRef(this, iconHandle), iconinfo);
			NativeMethods.BITMAP bitmap = new NativeMethods.BITMAP();
			if (iconinfo.hbmColor != IntPtr.Zero)
			{
				UnsafeNativeMethods.GetObject(new HandleRef(null, iconinfo.hbmColor), Marshal.SizeOf(typeof(NativeMethods.BITMAP)), bitmap);
				SafeNativeMethods.IntDeleteObject(new HandleRef(null, iconinfo.hbmColor));
				size = new Size(bitmap.bmWidth, bitmap.bmHeight);
			}
			else if (iconinfo.hbmMask != IntPtr.Zero)
			{
				UnsafeNativeMethods.GetObject(new HandleRef(null, iconinfo.hbmMask), Marshal.SizeOf(typeof(NativeMethods.BITMAP)), bitmap);
				size = new Size(bitmap.bmWidth, bitmap.bmHeight / 2);
			}
			if (iconinfo.hbmMask != IntPtr.Zero)
			{
				SafeNativeMethods.IntDeleteObject(new HandleRef(null, iconinfo.hbmMask));
			}
			return size;
		}

		// Token: 0x060010AD RID: 4269 RVA: 0x0003B34C File Offset: 0x0003954C
		private void LoadPicture(UnsafeNativeMethods.IStream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			try
			{
				Guid guid = typeof(UnsafeNativeMethods.IPicture).GUID;
				UnsafeNativeMethods.IPicture picture = null;
				new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Assert();
				try
				{
					picture = UnsafeNativeMethods.OleCreateIPictureIndirect(null, ref guid, true);
					UnsafeNativeMethods.IPersistStream persistStream = (UnsafeNativeMethods.IPersistStream)picture;
					persistStream.Load(stream);
					if (picture == null || picture.GetPictureType() != 3)
					{
						throw new ArgumentException(SR.GetString("InvalidPictureType", new object[]
						{
							"picture",
							"Cursor"
						}), "picture");
					}
					IntPtr iconHandle = picture.GetHandle();
					Size logicalSize = this.GetIconSize(iconHandle);
					if (DpiHelper.IsScalingRequired)
					{
						logicalSize = DpiHelper.LogicalToDeviceUnits(logicalSize, 0);
					}
					this.handle = SafeNativeMethods.CopyImageAsCursor(new HandleRef(this, iconHandle), 2, logicalSize.Width, logicalSize.Height, 0);
					this.ownHandle = true;
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
					if (picture != null)
					{
						Marshal.ReleaseComObject(picture);
					}
				}
			}
			catch (COMException innerException)
			{
				throw new ArgumentException(SR.GetString("InvalidPictureFormat"), "stream", innerException);
			}
		}

		// Token: 0x060010AE RID: 4270 RVA: 0x0003B46C File Offset: 0x0003966C
		internal void SavePicture(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (this.resourceId != 0)
			{
				throw new FormatException(SR.GetString("CursorCannotCovertToBytes"));
			}
			try
			{
				stream.Write(this.cursorData, 0, this.cursorData.Length);
			}
			catch (SecurityException)
			{
				throw;
			}
			catch (Exception ex)
			{
				throw new InvalidOperationException(SR.GetString("InvalidPictureFormat"));
			}
		}

		// Token: 0x060010AF RID: 4271 RVA: 0x0003B4E8 File Offset: 0x000396E8
		public static void Show()
		{
			UnsafeNativeMethods.ShowCursor(true);
		}

		// Token: 0x060010B0 RID: 4272 RVA: 0x0003B4F4 File Offset: 0x000396F4
		public override string ToString()
		{
			string str;
			if (!this.ownHandle)
			{
				str = TypeDescriptor.GetConverter(typeof(Cursor)).ConvertToString(this);
			}
			else
			{
				str = base.ToString();
			}
			return "[Cursor: " + str + "]";
		}

		// Token: 0x060010B1 RID: 4273 RVA: 0x0003B53A File Offset: 0x0003973A
		public static bool operator ==(Cursor left, Cursor right)
		{
			return left == null == (right == null) && (left == null || left.handle == right.handle);
		}

		// Token: 0x060010B2 RID: 4274 RVA: 0x0003B55E File Offset: 0x0003975E
		public static bool operator !=(Cursor left, Cursor right)
		{
			return !(left == right);
		}

		// Token: 0x060010B3 RID: 4275 RVA: 0x0003B56A File Offset: 0x0003976A
		public override int GetHashCode()
		{
			return (int)this.handle;
		}

		// Token: 0x060010B4 RID: 4276 RVA: 0x0003B577 File Offset: 0x00039777
		public override bool Equals(object obj)
		{
			return obj is Cursor && this == (Cursor)obj;
		}

		// Token: 0x0400089B RID: 2203
		private static Size cursorSize = Size.Empty;

		// Token: 0x0400089C RID: 2204
		private byte[] cursorData;

		// Token: 0x0400089D RID: 2205
		private IntPtr handle = IntPtr.Zero;

		// Token: 0x0400089E RID: 2206
		private bool ownHandle = true;

		// Token: 0x0400089F RID: 2207
		private int resourceId;

		// Token: 0x040008A0 RID: 2208
		private object userData;
	}
}
