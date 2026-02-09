using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Imaging;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Windows.Forms
{
	// Token: 0x02000284 RID: 644
	[Designer("System.Windows.Forms.Design.ImageListDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ToolboxItemFilter("System.Windows.Forms")]
	[DefaultProperty("Images")]
	[TypeConverter(typeof(ImageListConverter))]
	[DesignerSerializer("System.Windows.Forms.Design.ImageListCodeDomSerializer, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.ComponentModel.Design.Serialization.CodeDomSerializer, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SRDescription("DescriptionImageList")]
	public sealed class ImageList : Component
	{
		// Token: 0x0600267C RID: 9852 RVA: 0x000B6004 File Offset: 0x000B4204
		public ImageList()
		{
			if (!ImageList.isScalingInitialized)
			{
				if (DpiHelper.IsScalingRequired)
				{
					ImageList.maxImageWidth = DpiHelper.LogicalToDeviceUnitsX(256);
					ImageList.maxImageHeight = DpiHelper.LogicalToDeviceUnitsY(256);
				}
				ImageList.isScalingInitialized = true;
			}
		}

		// Token: 0x0600267D RID: 9853 RVA: 0x000B6071 File Offset: 0x000B4271
		public ImageList(IContainer container) : this()
		{
			if (container == null)
			{
				throw new ArgumentNullException("container");
			}
			container.Add(this);
		}

		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x0600267E RID: 9854 RVA: 0x000B608E File Offset: 0x000B428E
		// (set) Token: 0x0600267F RID: 9855 RVA: 0x000B6098 File Offset: 0x000B4298
		[SRCategory("CatAppearance")]
		[SRDescription("ImageListColorDepthDescr")]
		public ColorDepth ColorDepth
		{
			get
			{
				return this.colorDepth;
			}
			set
			{
				if (!ClientUtils.IsEnumValid_NotSequential(value, (int)value, new int[]
				{
					4,
					8,
					16,
					24,
					32
				}))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(ColorDepth));
				}
				if (this.colorDepth != value)
				{
					this.colorDepth = value;
					this.PerformRecreateHandle("ColorDepth");
				}
			}
		}

		// Token: 0x06002680 RID: 9856 RVA: 0x000B60F5 File Offset: 0x000B42F5
		private bool ShouldSerializeColorDepth()
		{
			return this.Images.Count == 0;
		}

		// Token: 0x06002681 RID: 9857 RVA: 0x000B6105 File Offset: 0x000B4305
		private void ResetColorDepth()
		{
			this.ColorDepth = ColorDepth.Depth8Bit;
		}

		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x06002682 RID: 9858 RVA: 0x000B610E File Offset: 0x000B430E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ImageListHandleDescr")]
		public IntPtr Handle
		{
			get
			{
				if (this.nativeImageList == null)
				{
					this.CreateHandle();
				}
				return this.nativeImageList.Handle;
			}
		}

		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x06002683 RID: 9859 RVA: 0x000B6129 File Offset: 0x000B4329
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ImageListHandleCreatedDescr")]
		public bool HandleCreated
		{
			get
			{
				return this.nativeImageList != null;
			}
		}

		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x06002684 RID: 9860 RVA: 0x000B6134 File Offset: 0x000B4334
		[SRCategory("CatAppearance")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ImageListImagesDescr")]
		[MergableProperty(false)]
		public ImageList.ImageCollection Images
		{
			get
			{
				if (this.imageCollection == null)
				{
					this.imageCollection = new ImageList.ImageCollection(this);
				}
				return this.imageCollection;
			}
		}

		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x06002685 RID: 9861 RVA: 0x000B6150 File Offset: 0x000B4350
		// (set) Token: 0x06002686 RID: 9862 RVA: 0x000B6158 File Offset: 0x000B4358
		[SRCategory("CatBehavior")]
		[Localizable(true)]
		[SRDescription("ImageListSizeDescr")]
		public Size ImageSize
		{
			get
			{
				return this.imageSize;
			}
			set
			{
				if (value.IsEmpty)
				{
					throw new ArgumentException(SR.GetString("InvalidArgument", new object[]
					{
						"ImageSize",
						"Size.Empty"
					}));
				}
				if (value.Width <= 0 || value.Width > ImageList.maxImageWidth)
				{
					throw new ArgumentOutOfRangeException("ImageSize", SR.GetString("InvalidBoundArgument", new object[]
					{
						"ImageSize.Width",
						value.Width.ToString(CultureInfo.CurrentCulture),
						1.ToString(CultureInfo.CurrentCulture),
						ImageList.maxImageWidth.ToString()
					}));
				}
				if (value.Height <= 0 || value.Height > ImageList.maxImageHeight)
				{
					throw new ArgumentOutOfRangeException("ImageSize", SR.GetString("InvalidBoundArgument", new object[]
					{
						"ImageSize.Height",
						value.Height.ToString(CultureInfo.CurrentCulture),
						1.ToString(CultureInfo.CurrentCulture),
						ImageList.maxImageHeight.ToString()
					}));
				}
				if (this.imageSize.Width != value.Width || this.imageSize.Height != value.Height)
				{
					this.imageSize = new Size(value.Width, value.Height);
					this.PerformRecreateHandle("ImageSize");
				}
			}
		}

		// Token: 0x06002687 RID: 9863 RVA: 0x000B60F5 File Offset: 0x000B42F5
		private bool ShouldSerializeImageSize()
		{
			return this.Images.Count == 0;
		}

		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x06002688 RID: 9864 RVA: 0x000B62C0 File Offset: 0x000B44C0
		// (set) Token: 0x06002689 RID: 9865 RVA: 0x000B62D8 File Offset: 0x000B44D8
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[DefaultValue(null)]
		[SRDescription("ImageListImageStreamDescr")]
		public ImageListStreamer ImageStream
		{
			get
			{
				if (this.Images.Empty)
				{
					return null;
				}
				return new ImageListStreamer(this);
			}
			set
			{
				if (value != null)
				{
					ImageList.NativeImageList nativeImageList = value.GetNativeImageList();
					if (nativeImageList != null && nativeImageList != this.nativeImageList)
					{
						bool handleCreated = this.HandleCreated;
						this.DestroyHandle();
						this.originals = null;
						this.nativeImageList = new ImageList.NativeImageList(SafeNativeMethods.ImageList_Duplicate(new HandleRef(nativeImageList, nativeImageList.Handle)));
						int width;
						int height;
						if (SafeNativeMethods.ImageList_GetIconSize(new HandleRef(this, this.nativeImageList.Handle), out width, out height))
						{
							this.imageSize = new Size(width, height);
						}
						NativeMethods.IMAGEINFO imageinfo = new NativeMethods.IMAGEINFO();
						if (SafeNativeMethods.ImageList_GetImageInfo(new HandleRef(this, this.nativeImageList.Handle), 0, imageinfo))
						{
							NativeMethods.BITMAP bitmap = new NativeMethods.BITMAP();
							UnsafeNativeMethods.GetObject(new HandleRef(null, imageinfo.hbmImage), Marshal.SizeOf(bitmap), bitmap);
							short bmBitsPixel = bitmap.bmBitsPixel;
							if (bmBitsPixel <= 8)
							{
								if (bmBitsPixel != 4)
								{
									if (bmBitsPixel == 8)
									{
										this.colorDepth = ColorDepth.Depth8Bit;
									}
								}
								else
								{
									this.colorDepth = ColorDepth.Depth4Bit;
								}
							}
							else if (bmBitsPixel != 16)
							{
								if (bmBitsPixel != 24)
								{
									if (bmBitsPixel == 32)
									{
										this.colorDepth = ColorDepth.Depth32Bit;
									}
								}
								else
								{
									this.colorDepth = ColorDepth.Depth24Bit;
								}
							}
							else
							{
								this.colorDepth = ColorDepth.Depth16Bit;
							}
						}
						this.Images.ResetKeys();
						if (handleCreated)
						{
							this.OnRecreateHandle(new EventArgs());
							return;
						}
					}
				}
				else
				{
					this.DestroyHandle();
					this.Images.Clear();
				}
			}
		}

		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x0600268A RID: 9866 RVA: 0x000B6429 File Offset: 0x000B4629
		// (set) Token: 0x0600268B RID: 9867 RVA: 0x000B6431 File Offset: 0x000B4631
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

		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x0600268C RID: 9868 RVA: 0x000B643A File Offset: 0x000B463A
		// (set) Token: 0x0600268D RID: 9869 RVA: 0x000B6442 File Offset: 0x000B4642
		[SRCategory("CatBehavior")]
		[SRDescription("ImageListTransparentColorDescr")]
		public Color TransparentColor
		{
			get
			{
				return this.transparentColor;
			}
			set
			{
				this.transparentColor = value;
			}
		}

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x0600268E RID: 9870 RVA: 0x000B644C File Offset: 0x000B464C
		private bool UseTransparentColor
		{
			get
			{
				return this.TransparentColor.A > 0;
			}
		}

		// Token: 0x140001CE RID: 462
		// (add) Token: 0x0600268F RID: 9871 RVA: 0x000B646A File Offset: 0x000B466A
		// (remove) Token: 0x06002690 RID: 9872 RVA: 0x000B6483 File Offset: 0x000B4683
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[SRDescription("ImageListOnRecreateHandleDescr")]
		public event EventHandler RecreateHandle
		{
			add
			{
				this.recreateHandler = (EventHandler)Delegate.Combine(this.recreateHandler, value);
			}
			remove
			{
				this.recreateHandler = (EventHandler)Delegate.Remove(this.recreateHandler, value);
			}
		}

		// Token: 0x140001CF RID: 463
		// (add) Token: 0x06002691 RID: 9873 RVA: 0x000B649C File Offset: 0x000B469C
		// (remove) Token: 0x06002692 RID: 9874 RVA: 0x000B64B5 File Offset: 0x000B46B5
		internal event EventHandler ChangeHandle
		{
			add
			{
				this.changeHandler = (EventHandler)Delegate.Combine(this.changeHandler, value);
			}
			remove
			{
				this.changeHandler = (EventHandler)Delegate.Remove(this.changeHandler, value);
			}
		}

		// Token: 0x06002693 RID: 9875 RVA: 0x000B64D0 File Offset: 0x000B46D0
		private Bitmap CreateBitmap(ImageList.Original original, out bool ownsBitmap)
		{
			Color customTransparentColor = this.transparentColor;
			ownsBitmap = false;
			if ((original.options & ImageList.OriginalOptions.CustomTransparentColor) != ImageList.OriginalOptions.Default)
			{
				customTransparentColor = original.customTransparentColor;
			}
			Bitmap bitmap;
			if (original.image is Bitmap)
			{
				bitmap = (Bitmap)original.image;
			}
			else if (original.image is Icon)
			{
				bitmap = ((Icon)original.image).ToBitmap();
				ownsBitmap = true;
			}
			else
			{
				bitmap = new Bitmap((Image)original.image);
				ownsBitmap = true;
			}
			if (customTransparentColor.A > 0)
			{
				Bitmap bitmap2 = bitmap;
				bitmap = (Bitmap)bitmap.Clone();
				bitmap.MakeTransparent(customTransparentColor);
				if (ownsBitmap)
				{
					bitmap2.Dispose();
				}
				ownsBitmap = true;
			}
			Size size = bitmap.Size;
			if ((original.options & ImageList.OriginalOptions.ImageStrip) != ImageList.OriginalOptions.Default)
			{
				if (size.Width == 0 || size.Width % this.imageSize.Width != 0)
				{
					throw new ArgumentException(SR.GetString("ImageListStripBadWidth"), "original");
				}
				if (size.Height != this.imageSize.Height)
				{
					throw new ArgumentException(SR.GetString("ImageListImageTooShort"), "original");
				}
			}
			else if (!size.Equals(this.ImageSize))
			{
				Bitmap bitmap3 = bitmap;
				bitmap = new Bitmap(bitmap3, this.ImageSize);
				if (ownsBitmap)
				{
					bitmap3.Dispose();
				}
				ownsBitmap = true;
			}
			return bitmap;
		}

		// Token: 0x06002694 RID: 9876 RVA: 0x000B6620 File Offset: 0x000B4820
		private int AddIconToHandle(ImageList.Original original, Icon icon)
		{
			int result;
			try
			{
				int num = SafeNativeMethods.ImageList_ReplaceIcon(new HandleRef(this, this.Handle), -1, new HandleRef(icon, icon.Handle));
				if (num == -1)
				{
					throw new InvalidOperationException(SR.GetString("ImageListAddFailed"));
				}
				result = num;
			}
			finally
			{
				if ((original.options & ImageList.OriginalOptions.OwnsImage) != ImageList.OriginalOptions.Default)
				{
					icon.Dispose();
				}
			}
			return result;
		}

		// Token: 0x06002695 RID: 9877 RVA: 0x000B6688 File Offset: 0x000B4888
		private int AddToHandle(ImageList.Original original, Bitmap bitmap)
		{
			IntPtr intPtr = ControlPaint.CreateHBitmapTransparencyMask(bitmap);
			IntPtr handle = ControlPaint.CreateHBitmapColorMask(bitmap, intPtr);
			int num = SafeNativeMethods.ImageList_Add(new HandleRef(this, this.Handle), new HandleRef(null, handle), new HandleRef(null, intPtr));
			SafeNativeMethods.DeleteObject(new HandleRef(null, handle));
			SafeNativeMethods.DeleteObject(new HandleRef(null, intPtr));
			if (num == -1)
			{
				throw new InvalidOperationException(SR.GetString("ImageListAddFailed"));
			}
			return num;
		}

		// Token: 0x06002696 RID: 9878 RVA: 0x000B66F4 File Offset: 0x000B48F4
		private void CreateHandle()
		{
			int num = 1;
			ColorDepth colorDepth = this.colorDepth;
			if (colorDepth <= ColorDepth.Depth8Bit)
			{
				if (colorDepth != ColorDepth.Depth4Bit)
				{
					if (colorDepth == ColorDepth.Depth8Bit)
					{
						num |= 8;
					}
				}
				else
				{
					num |= 4;
				}
			}
			else if (colorDepth != ColorDepth.Depth16Bit)
			{
				if (colorDepth != ColorDepth.Depth24Bit)
				{
					if (colorDepth == ColorDepth.Depth32Bit)
					{
						num |= 32;
					}
				}
				else
				{
					num |= 24;
				}
			}
			else
			{
				num |= 16;
			}
			IntPtr userCookie = UnsafeNativeMethods.ThemingScope.Activate();
			try
			{
				SafeNativeMethods.InitCommonControls();
				this.nativeImageList = new ImageList.NativeImageList(SafeNativeMethods.ImageList_Create(this.imageSize.Width, this.imageSize.Height, num, 4, 4));
			}
			finally
			{
				UnsafeNativeMethods.ThemingScope.Deactivate(userCookie);
			}
			if (this.Handle == IntPtr.Zero)
			{
				throw new InvalidOperationException(SR.GetString("ImageListCreateFailed"));
			}
			SafeNativeMethods.ImageList_SetBkColor(new HandleRef(this, this.Handle), -1);
			for (int i = 0; i < this.originals.Count; i++)
			{
				ImageList.Original original = (ImageList.Original)this.originals[i];
				if (original.image is Icon)
				{
					this.AddIconToHandle(original, (Icon)original.image);
				}
				else
				{
					bool flag = false;
					Bitmap bitmap = this.CreateBitmap(original, out flag);
					this.AddToHandle(original, bitmap);
					if (flag)
					{
						bitmap.Dispose();
					}
				}
			}
			this.originals = null;
		}

		// Token: 0x06002697 RID: 9879 RVA: 0x000B6848 File Offset: 0x000B4A48
		private void DestroyHandle()
		{
			if (this.HandleCreated)
			{
				this.nativeImageList.Dispose();
				this.nativeImageList = null;
				this.originals = new ArrayList();
			}
		}

		// Token: 0x06002698 RID: 9880 RVA: 0x000B6870 File Offset: 0x000B4A70
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.originals != null)
				{
					foreach (object obj in this.originals)
					{
						ImageList.Original original = (ImageList.Original)obj;
						if ((original.options & ImageList.OriginalOptions.OwnsImage) != ImageList.OriginalOptions.Default)
						{
							((IDisposable)original.image).Dispose();
						}
					}
				}
				this.DestroyHandle();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06002699 RID: 9881 RVA: 0x000B68F4 File Offset: 0x000B4AF4
		public void Draw(Graphics g, Point pt, int index)
		{
			this.Draw(g, pt.X, pt.Y, index);
		}

		// Token: 0x0600269A RID: 9882 RVA: 0x000B690C File Offset: 0x000B4B0C
		public void Draw(Graphics g, int x, int y, int index)
		{
			this.Draw(g, x, y, this.imageSize.Width, this.imageSize.Height, index);
		}

		// Token: 0x0600269B RID: 9883 RVA: 0x000B6930 File Offset: 0x000B4B30
		public void Draw(Graphics g, int x, int y, int width, int height, int index)
		{
			if (index < 0 || index >= this.Images.Count)
			{
				throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
				{
					"index",
					index.ToString(CultureInfo.CurrentCulture)
				}));
			}
			IntPtr hdc = g.GetHdc();
			try
			{
				SafeNativeMethods.ImageList_DrawEx(new HandleRef(this, this.Handle), index, new HandleRef(g, hdc), x, y, width, height, -1, -1, 1);
			}
			finally
			{
				g.ReleaseHdcInternal(hdc);
			}
		}

		// Token: 0x0600269C RID: 9884 RVA: 0x000B69C8 File Offset: 0x000B4BC8
		private void CopyBitmapData(BitmapData sourceData, BitmapData targetData)
		{
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < targetData.Height; i++)
			{
				IntPtr handle;
				IntPtr handle2;
				if (IntPtr.Size == 4)
				{
					handle = new IntPtr(sourceData.Scan0.ToInt32() + num);
					handle2 = new IntPtr(targetData.Scan0.ToInt32() + num2);
				}
				else
				{
					handle = new IntPtr(sourceData.Scan0.ToInt64() + (long)num);
					handle2 = new IntPtr(targetData.Scan0.ToInt64() + (long)num2);
				}
				UnsafeNativeMethods.CopyMemory(new HandleRef(this, handle2), new HandleRef(this, handle), Math.Abs(targetData.Stride));
				num += sourceData.Stride;
				num2 += targetData.Stride;
			}
		}

		// Token: 0x0600269D RID: 9885 RVA: 0x000B6A90 File Offset: 0x000B4C90
		private unsafe static bool BitmapHasAlpha(BitmapData bmpData)
		{
			if (bmpData.PixelFormat != PixelFormat.Format32bppArgb && bmpData.PixelFormat != PixelFormat.Format32bppRgb)
			{
				return false;
			}
			bool result = false;
			for (int i = 0; i < bmpData.Height; i++)
			{
				int num = i * bmpData.Stride;
				for (int j = 3; j < bmpData.Width * 4; j += 4)
				{
					byte* ptr = (byte*)((byte*)bmpData.Scan0.ToPointer() + num) + j;
					if (*ptr != 0)
					{
						return true;
					}
				}
			}
			return result;
		}

		// Token: 0x0600269E RID: 9886 RVA: 0x000B6B08 File Offset: 0x000B4D08
		private Bitmap GetBitmap(int index)
		{
			if (index < 0 || index >= this.Images.Count)
			{
				throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
				{
					"index",
					index.ToString(CultureInfo.CurrentCulture)
				}));
			}
			Bitmap bitmap = null;
			if (this.ColorDepth == ColorDepth.Depth32Bit)
			{
				NativeMethods.IMAGEINFO imageinfo = new NativeMethods.IMAGEINFO();
				if (SafeNativeMethods.ImageList_GetImageInfo(new HandleRef(this, this.Handle), index, imageinfo))
				{
					Bitmap bitmap2 = null;
					BitmapData bitmapData = null;
					BitmapData bitmapData2 = null;
					IntSecurity.ObjectFromWin32Handle.Assert();
					try
					{
						bitmap2 = Image.FromHbitmap(imageinfo.hbmImage);
						bitmapData = bitmap2.LockBits(new Rectangle(imageinfo.rcImage_left, imageinfo.rcImage_top, imageinfo.rcImage_right - imageinfo.rcImage_left, imageinfo.rcImage_bottom - imageinfo.rcImage_top), ImageLockMode.ReadOnly, bitmap2.PixelFormat);
						int num = bitmapData.Stride * this.imageSize.Height * index;
						if (ImageList.BitmapHasAlpha(bitmapData))
						{
							bitmap = new Bitmap(this.imageSize.Width, this.imageSize.Height, PixelFormat.Format32bppArgb);
							bitmapData2 = bitmap.LockBits(new Rectangle(0, 0, this.imageSize.Width, this.imageSize.Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
							this.CopyBitmapData(bitmapData, bitmapData2);
						}
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
						if (bitmap2 != null)
						{
							if (bitmapData != null)
							{
								bitmap2.UnlockBits(bitmapData);
							}
							bitmap2.Dispose();
						}
						if (bitmap != null && bitmapData2 != null)
						{
							bitmap.UnlockBits(bitmapData2);
						}
					}
				}
			}
			if (bitmap == null)
			{
				bitmap = new Bitmap(this.imageSize.Width, this.imageSize.Height);
				Graphics graphics = Graphics.FromImage(bitmap);
				try
				{
					IntPtr hdc = graphics.GetHdc();
					try
					{
						SafeNativeMethods.ImageList_DrawEx(new HandleRef(this, this.Handle), index, new HandleRef(graphics, hdc), 0, 0, this.imageSize.Width, this.imageSize.Height, -1, -1, 1);
					}
					finally
					{
						graphics.ReleaseHdcInternal(hdc);
					}
				}
				finally
				{
					graphics.Dispose();
				}
			}
			bitmap.MakeTransparent(ImageList.fakeTransparencyColor);
			return bitmap;
		}

		// Token: 0x0600269F RID: 9887 RVA: 0x000B6D28 File Offset: 0x000B4F28
		private void OnRecreateHandle(EventArgs eventargs)
		{
			if (this.recreateHandler != null)
			{
				this.recreateHandler(this, eventargs);
			}
		}

		// Token: 0x060026A0 RID: 9888 RVA: 0x000B6D3F File Offset: 0x000B4F3F
		private void OnChangeHandle(EventArgs eventargs)
		{
			if (this.changeHandler != null)
			{
				this.changeHandler(this, eventargs);
			}
		}

		// Token: 0x060026A1 RID: 9889 RVA: 0x000B6D58 File Offset: 0x000B4F58
		private void PerformRecreateHandle(string reason)
		{
			if (!this.HandleCreated)
			{
				return;
			}
			if (this.originals == null || this.Images.Empty)
			{
				this.originals = new ArrayList();
			}
			if (this.originals == null)
			{
				throw new InvalidOperationException(SR.GetString("ImageListCantRecreate", new object[]
				{
					reason
				}));
			}
			this.DestroyHandle();
			this.CreateHandle();
			this.OnRecreateHandle(new EventArgs());
		}

		// Token: 0x060026A2 RID: 9890 RVA: 0x000B6DC7 File Offset: 0x000B4FC7
		private void ResetImageSize()
		{
			this.ImageSize = ImageList.DefaultImageSize;
		}

		// Token: 0x060026A3 RID: 9891 RVA: 0x000B6DD4 File Offset: 0x000B4FD4
		private void ResetTransparentColor()
		{
			this.TransparentColor = Color.LightGray;
		}

		// Token: 0x060026A4 RID: 9892 RVA: 0x000B6DE4 File Offset: 0x000B4FE4
		private bool ShouldSerializeTransparentColor()
		{
			return !this.TransparentColor.Equals(Color.LightGray);
		}

		// Token: 0x060026A5 RID: 9893 RVA: 0x000B6E14 File Offset: 0x000B5014
		public override string ToString()
		{
			string text = base.ToString();
			if (this.Images != null)
			{
				return string.Concat(new string[]
				{
					text,
					" Images.Count: ",
					this.Images.Count.ToString(CultureInfo.CurrentCulture),
					", ImageSize: ",
					this.ImageSize.ToString()
				});
			}
			return text;
		}

		// Token: 0x0400103D RID: 4157
		private static Color fakeTransparencyColor = Color.FromArgb(13, 11, 12);

		// Token: 0x0400103E RID: 4158
		private static Size DefaultImageSize = new Size(16, 16);

		// Token: 0x0400103F RID: 4159
		private const int INITIAL_CAPACITY = 4;

		// Token: 0x04001040 RID: 4160
		private const int GROWBY = 4;

		// Token: 0x04001041 RID: 4161
		private const int MAX_DIMENSION = 256;

		// Token: 0x04001042 RID: 4162
		private static int maxImageWidth = 256;

		// Token: 0x04001043 RID: 4163
		private static int maxImageHeight = 256;

		// Token: 0x04001044 RID: 4164
		private static bool isScalingInitialized;

		// Token: 0x04001045 RID: 4165
		private ImageList.NativeImageList nativeImageList;

		// Token: 0x04001046 RID: 4166
		private ColorDepth colorDepth = ColorDepth.Depth8Bit;

		// Token: 0x04001047 RID: 4167
		private Color transparentColor = Color.Transparent;

		// Token: 0x04001048 RID: 4168
		private Size imageSize = ImageList.DefaultImageSize;

		// Token: 0x04001049 RID: 4169
		private ImageList.ImageCollection imageCollection;

		// Token: 0x0400104A RID: 4170
		private object userData;

		// Token: 0x0400104B RID: 4171
		private IList originals = new ArrayList();

		// Token: 0x0400104C RID: 4172
		private EventHandler recreateHandler;

		// Token: 0x0400104D RID: 4173
		private EventHandler changeHandler;

		// Token: 0x0400104E RID: 4174
		private bool inAddRange;

		// Token: 0x020005EF RID: 1519
		internal class Indexer
		{
			// Token: 0x170015F5 RID: 5621
			// (get) Token: 0x06005BA7 RID: 23463 RVA: 0x0017F6AF File Offset: 0x0017D8AF
			// (set) Token: 0x06005BA8 RID: 23464 RVA: 0x0017F6B7 File Offset: 0x0017D8B7
			public virtual ImageList ImageList
			{
				get
				{
					return this.imageList;
				}
				set
				{
					this.imageList = value;
				}
			}

			// Token: 0x170015F6 RID: 5622
			// (get) Token: 0x06005BA9 RID: 23465 RVA: 0x0017F6C0 File Offset: 0x0017D8C0
			// (set) Token: 0x06005BAA RID: 23466 RVA: 0x0017F6C8 File Offset: 0x0017D8C8
			public virtual string Key
			{
				get
				{
					return this.key;
				}
				set
				{
					this.index = -1;
					this.key = ((value == null) ? string.Empty : value);
					this.useIntegerIndex = false;
				}
			}

			// Token: 0x170015F7 RID: 5623
			// (get) Token: 0x06005BAB RID: 23467 RVA: 0x0017F6E9 File Offset: 0x0017D8E9
			// (set) Token: 0x06005BAC RID: 23468 RVA: 0x0017F6F1 File Offset: 0x0017D8F1
			public virtual int Index
			{
				get
				{
					return this.index;
				}
				set
				{
					this.key = string.Empty;
					this.index = value;
					this.useIntegerIndex = true;
				}
			}

			// Token: 0x170015F8 RID: 5624
			// (get) Token: 0x06005BAD RID: 23469 RVA: 0x0017F70C File Offset: 0x0017D90C
			public virtual int ActualIndex
			{
				get
				{
					if (this.useIntegerIndex)
					{
						return this.Index;
					}
					if (this.ImageList != null)
					{
						return this.ImageList.Images.IndexOfKey(this.Key);
					}
					return -1;
				}
			}

			// Token: 0x040039BA RID: 14778
			private string key = string.Empty;

			// Token: 0x040039BB RID: 14779
			private int index = -1;

			// Token: 0x040039BC RID: 14780
			private bool useIntegerIndex = true;

			// Token: 0x040039BD RID: 14781
			private ImageList imageList;
		}

		// Token: 0x020005F0 RID: 1520
		internal class NativeImageList : IDisposable
		{
			// Token: 0x06005BAF RID: 23471 RVA: 0x0017F75E File Offset: 0x0017D95E
			internal NativeImageList(IntPtr himl)
			{
				this.himl = himl;
			}

			// Token: 0x170015F9 RID: 5625
			// (get) Token: 0x06005BB0 RID: 23472 RVA: 0x0017F76D File Offset: 0x0017D96D
			internal IntPtr Handle
			{
				get
				{
					return this.himl;
				}
			}

			// Token: 0x06005BB1 RID: 23473 RVA: 0x0017F775 File Offset: 0x0017D975
			public void Dispose()
			{
				this.Dispose(true);
				GC.SuppressFinalize(this);
			}

			// Token: 0x06005BB2 RID: 23474 RVA: 0x0017F784 File Offset: 0x0017D984
			public void Dispose(bool disposing)
			{
				if (this.himl != IntPtr.Zero)
				{
					SafeNativeMethods.ImageList_Destroy(new HandleRef(null, this.himl));
					this.himl = IntPtr.Zero;
				}
			}

			// Token: 0x06005BB3 RID: 23475 RVA: 0x0017F7B8 File Offset: 0x0017D9B8
			~NativeImageList()
			{
				this.Dispose(false);
			}

			// Token: 0x040039BE RID: 14782
			private IntPtr himl;
		}

		// Token: 0x020005F1 RID: 1521
		private class Original
		{
			// Token: 0x06005BB4 RID: 23476 RVA: 0x0017F7E8 File Offset: 0x0017D9E8
			internal Original(object image, ImageList.OriginalOptions options) : this(image, options, Color.Transparent)
			{
			}

			// Token: 0x06005BB5 RID: 23477 RVA: 0x0017F7F7 File Offset: 0x0017D9F7
			internal Original(object image, ImageList.OriginalOptions options, int nImages) : this(image, options, Color.Transparent)
			{
				this.nImages = nImages;
			}

			// Token: 0x06005BB6 RID: 23478 RVA: 0x0017F810 File Offset: 0x0017DA10
			internal Original(object image, ImageList.OriginalOptions options, Color customTransparentColor)
			{
				if (!(image is Icon) && !(image is Image))
				{
					throw new InvalidOperationException(SR.GetString("ImageListEntryType"));
				}
				this.image = image;
				this.options = options;
				this.customTransparentColor = customTransparentColor;
				ImageList.OriginalOptions originalOptions = options & ImageList.OriginalOptions.CustomTransparentColor;
			}

			// Token: 0x040039BF RID: 14783
			internal object image;

			// Token: 0x040039C0 RID: 14784
			internal ImageList.OriginalOptions options;

			// Token: 0x040039C1 RID: 14785
			internal Color customTransparentColor = Color.Transparent;

			// Token: 0x040039C2 RID: 14786
			internal int nImages = 1;
		}

		// Token: 0x020005F2 RID: 1522
		[Flags]
		private enum OriginalOptions
		{
			// Token: 0x040039C4 RID: 14788
			Default = 0,
			// Token: 0x040039C5 RID: 14789
			ImageStrip = 1,
			// Token: 0x040039C6 RID: 14790
			CustomTransparentColor = 2,
			// Token: 0x040039C7 RID: 14791
			OwnsImage = 4
		}

		// Token: 0x020005F3 RID: 1523
		[Editor("System.Windows.Forms.Design.ImageCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		public sealed class ImageCollection : IList, ICollection, IEnumerable
		{
			// Token: 0x170015FA RID: 5626
			// (get) Token: 0x06005BB7 RID: 23479 RVA: 0x0017F870 File Offset: 0x0017DA70
			public StringCollection Keys
			{
				get
				{
					StringCollection stringCollection = new StringCollection();
					for (int i = 0; i < this.imageInfoCollection.Count; i++)
					{
						ImageList.ImageCollection.ImageInfo imageInfo = this.imageInfoCollection[i] as ImageList.ImageCollection.ImageInfo;
						if (imageInfo != null && imageInfo.Name != null && imageInfo.Name.Length != 0)
						{
							stringCollection.Add(imageInfo.Name);
						}
						else
						{
							stringCollection.Add(string.Empty);
						}
					}
					return stringCollection;
				}
			}

			// Token: 0x06005BB8 RID: 23480 RVA: 0x0017F8DF File Offset: 0x0017DADF
			internal ImageCollection(ImageList owner)
			{
				this.owner = owner;
			}

			// Token: 0x06005BB9 RID: 23481 RVA: 0x0017F900 File Offset: 0x0017DB00
			internal void ResetKeys()
			{
				if (this.imageInfoCollection != null)
				{
					this.imageInfoCollection.Clear();
				}
				for (int i = 0; i < this.Count; i++)
				{
					this.imageInfoCollection.Add(new ImageList.ImageCollection.ImageInfo());
				}
			}

			// Token: 0x06005BBA RID: 23482 RVA: 0x0000704A File Offset: 0x0000524A
			[Conditional("DEBUG")]
			private void AssertInvariant()
			{
			}

			// Token: 0x170015FB RID: 5627
			// (get) Token: 0x06005BBB RID: 23483 RVA: 0x0017F944 File Offset: 0x0017DB44
			[Browsable(false)]
			public int Count
			{
				get
				{
					if (this.owner.HandleCreated)
					{
						return SafeNativeMethods.ImageList_GetImageCount(new HandleRef(this.owner, this.owner.Handle));
					}
					int num = 0;
					foreach (object obj in this.owner.originals)
					{
						ImageList.Original original = (ImageList.Original)obj;
						if (original != null)
						{
							num += original.nImages;
						}
					}
					return num;
				}
			}

			// Token: 0x170015FC RID: 5628
			// (get) Token: 0x06005BBC RID: 23484 RVA: 0x000069ED File Offset: 0x00004BED
			object ICollection.SyncRoot
			{
				get
				{
					return this;
				}
			}

			// Token: 0x170015FD RID: 5629
			// (get) Token: 0x06005BBD RID: 23485 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x170015FE RID: 5630
			// (get) Token: 0x06005BBE RID: 23486 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			bool IList.IsFixedSize
			{
				get
				{
					return false;
				}
			}

			// Token: 0x170015FF RID: 5631
			// (get) Token: 0x06005BBF RID: 23487 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			public bool IsReadOnly
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17001600 RID: 5632
			// (get) Token: 0x06005BC0 RID: 23488 RVA: 0x0017F9D4 File Offset: 0x0017DBD4
			public bool Empty
			{
				get
				{
					return this.Count == 0;
				}
			}

			// Token: 0x17001601 RID: 5633
			[Browsable(false)]
			[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
			public Image this[int index]
			{
				get
				{
					if (index < 0 || index >= this.Count)
					{
						throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
						{
							"index",
							index.ToString(CultureInfo.CurrentCulture)
						}));
					}
					return this.owner.GetBitmap(index);
				}
				set
				{
					if (index < 0 || index >= this.Count)
					{
						throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
						{
							"index",
							index.ToString(CultureInfo.CurrentCulture)
						}));
					}
					if (value == null)
					{
						throw new ArgumentNullException("value");
					}
					if (!(value is Bitmap))
					{
						throw new ArgumentException(SR.GetString("ImageListBitmap"));
					}
					Bitmap bitmap = (Bitmap)value;
					bool flag = false;
					if (this.owner.UseTransparentColor)
					{
						bitmap = (Bitmap)bitmap.Clone();
						bitmap.MakeTransparent(this.owner.transparentColor);
						flag = true;
					}
					try
					{
						IntPtr intPtr = ControlPaint.CreateHBitmapTransparencyMask(bitmap);
						IntPtr handle = ControlPaint.CreateHBitmapColorMask(bitmap, intPtr);
						bool flag2 = SafeNativeMethods.ImageList_Replace(new HandleRef(this.owner, this.owner.Handle), index, new HandleRef(null, handle), new HandleRef(null, intPtr));
						SafeNativeMethods.DeleteObject(new HandleRef(null, handle));
						SafeNativeMethods.DeleteObject(new HandleRef(null, intPtr));
						if (!flag2)
						{
							throw new InvalidOperationException(SR.GetString("ImageListReplaceFailed"));
						}
					}
					finally
					{
						if (flag)
						{
							bitmap.Dispose();
						}
					}
				}
			}

			// Token: 0x17001602 RID: 5634
			object IList.this[int index]
			{
				get
				{
					return this[index];
				}
				set
				{
					if (value is Image)
					{
						this[index] = (Image)value;
						return;
					}
					throw new ArgumentException(SR.GetString("ImageListBadImage"), "value");
				}
			}

			// Token: 0x17001603 RID: 5635
			public Image this[string key]
			{
				get
				{
					if (key == null || key.Length == 0)
					{
						return null;
					}
					int index = this.IndexOfKey(key);
					if (this.IsValidIndex(index))
					{
						return this[index];
					}
					return null;
				}
			}

			// Token: 0x06005BC6 RID: 23494 RVA: 0x0017FBD8 File Offset: 0x0017DDD8
			public void Add(string key, Image image)
			{
				ImageList.ImageCollection.ImageInfo imageInfo = new ImageList.ImageCollection.ImageInfo();
				imageInfo.Name = key;
				ImageList.Original original = new ImageList.Original(image, ImageList.OriginalOptions.Default);
				this.Add(original, imageInfo);
			}

			// Token: 0x06005BC7 RID: 23495 RVA: 0x0017FC04 File Offset: 0x0017DE04
			public void Add(string key, Icon icon)
			{
				ImageList.ImageCollection.ImageInfo imageInfo = new ImageList.ImageCollection.ImageInfo();
				imageInfo.Name = key;
				ImageList.Original original = new ImageList.Original(icon, ImageList.OriginalOptions.Default);
				this.Add(original, imageInfo);
			}

			// Token: 0x06005BC8 RID: 23496 RVA: 0x0017FC2F File Offset: 0x0017DE2F
			int IList.Add(object value)
			{
				if (value is Image)
				{
					this.Add((Image)value);
					return this.Count - 1;
				}
				throw new ArgumentException(SR.GetString("ImageListBadImage"), "value");
			}

			// Token: 0x06005BC9 RID: 23497 RVA: 0x0017FC62 File Offset: 0x0017DE62
			public void Add(Icon value)
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.Add(new ImageList.Original(value.Clone(), ImageList.OriginalOptions.OwnsImage), null);
			}

			// Token: 0x06005BCA RID: 23498 RVA: 0x0017FC88 File Offset: 0x0017DE88
			public void Add(Image value)
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				ImageList.Original original = new ImageList.Original(value, ImageList.OriginalOptions.Default);
				this.Add(original, null);
			}

			// Token: 0x06005BCB RID: 23499 RVA: 0x0017FCB4 File Offset: 0x0017DEB4
			public int Add(Image value, Color transparentColor)
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				ImageList.Original original = new ImageList.Original(value, ImageList.OriginalOptions.CustomTransparentColor, transparentColor);
				return this.Add(original, null);
			}

			// Token: 0x06005BCC RID: 23500 RVA: 0x0017FCE0 File Offset: 0x0017DEE0
			private int Add(ImageList.Original original, ImageList.ImageCollection.ImageInfo imageInfo)
			{
				if (original == null || original.image == null)
				{
					throw new ArgumentNullException("original");
				}
				int result = -1;
				if (original.image is Bitmap)
				{
					if (this.owner.originals != null)
					{
						result = this.owner.originals.Add(original);
					}
					if (this.owner.HandleCreated)
					{
						bool flag = false;
						Bitmap bitmap = this.owner.CreateBitmap(original, out flag);
						result = this.owner.AddToHandle(original, bitmap);
						if (flag)
						{
							bitmap.Dispose();
						}
					}
				}
				else
				{
					if (!(original.image is Icon))
					{
						throw new ArgumentException(SR.GetString("ImageListBitmap"));
					}
					if (this.owner.originals != null)
					{
						result = this.owner.originals.Add(original);
					}
					if (this.owner.HandleCreated)
					{
						result = this.owner.AddIconToHandle(original, (Icon)original.image);
					}
				}
				if ((original.options & ImageList.OriginalOptions.ImageStrip) != ImageList.OriginalOptions.Default)
				{
					for (int i = 0; i < original.nImages; i++)
					{
						this.imageInfoCollection.Add(new ImageList.ImageCollection.ImageInfo());
					}
				}
				else
				{
					if (imageInfo == null)
					{
						imageInfo = new ImageList.ImageCollection.ImageInfo();
					}
					this.imageInfoCollection.Add(imageInfo);
				}
				if (!this.owner.inAddRange)
				{
					this.owner.OnChangeHandle(new EventArgs());
				}
				return result;
			}

			// Token: 0x06005BCD RID: 23501 RVA: 0x0017FE34 File Offset: 0x0017E034
			public void AddRange(Image[] images)
			{
				if (images == null)
				{
					throw new ArgumentNullException("images");
				}
				this.owner.inAddRange = true;
				foreach (Image value in images)
				{
					this.Add(value);
				}
				this.owner.inAddRange = false;
				this.owner.OnChangeHandle(new EventArgs());
			}

			// Token: 0x06005BCE RID: 23502 RVA: 0x0017FE94 File Offset: 0x0017E094
			public int AddStrip(Image value)
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.Width == 0 || value.Width % this.owner.ImageSize.Width != 0)
				{
					throw new ArgumentException(SR.GetString("ImageListStripBadWidth"), "value");
				}
				if (value.Height != this.owner.ImageSize.Height)
				{
					throw new ArgumentException(SR.GetString("ImageListImageTooShort"), "value");
				}
				int nImages = value.Width / this.owner.ImageSize.Width;
				ImageList.Original original = new ImageList.Original(value, ImageList.OriginalOptions.ImageStrip, nImages);
				return this.Add(original, null);
			}

			// Token: 0x06005BCF RID: 23503 RVA: 0x0017FF44 File Offset: 0x0017E144
			public void Clear()
			{
				if (this.owner.originals != null)
				{
					this.owner.originals.Clear();
				}
				this.imageInfoCollection.Clear();
				if (this.owner.HandleCreated)
				{
					SafeNativeMethods.ImageList_Remove(new HandleRef(this.owner, this.owner.Handle), -1);
				}
				this.owner.OnChangeHandle(new EventArgs());
			}

			// Token: 0x06005BD0 RID: 23504 RVA: 0x0000A2DB File Offset: 0x000084DB
			[EditorBrowsable(EditorBrowsableState.Never)]
			public bool Contains(Image image)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005BD1 RID: 23505 RVA: 0x0017FFB3 File Offset: 0x0017E1B3
			bool IList.Contains(object image)
			{
				return image is Image && this.Contains((Image)image);
			}

			// Token: 0x06005BD2 RID: 23506 RVA: 0x0017FFCB File Offset: 0x0017E1CB
			public bool ContainsKey(string key)
			{
				return this.IsValidIndex(this.IndexOfKey(key));
			}

			// Token: 0x06005BD3 RID: 23507 RVA: 0x0000A2DB File Offset: 0x000084DB
			[EditorBrowsable(EditorBrowsableState.Never)]
			public int IndexOf(Image image)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005BD4 RID: 23508 RVA: 0x0017FFDA File Offset: 0x0017E1DA
			int IList.IndexOf(object image)
			{
				if (image is Image)
				{
					return this.IndexOf((Image)image);
				}
				return -1;
			}

			// Token: 0x06005BD5 RID: 23509 RVA: 0x0017FFF4 File Offset: 0x0017E1F4
			public int IndexOfKey(string key)
			{
				if (key == null || key.Length == 0)
				{
					return -1;
				}
				if (this.IsValidIndex(this.lastAccessedIndex) && this.imageInfoCollection[this.lastAccessedIndex] != null && WindowsFormsUtils.SafeCompareStrings(((ImageList.ImageCollection.ImageInfo)this.imageInfoCollection[this.lastAccessedIndex]).Name, key, true))
				{
					return this.lastAccessedIndex;
				}
				for (int i = 0; i < this.Count; i++)
				{
					if (this.imageInfoCollection[i] != null && WindowsFormsUtils.SafeCompareStrings(((ImageList.ImageCollection.ImageInfo)this.imageInfoCollection[i]).Name, key, true))
					{
						this.lastAccessedIndex = i;
						return i;
					}
				}
				this.lastAccessedIndex = -1;
				return -1;
			}

			// Token: 0x06005BD6 RID: 23510 RVA: 0x0000A2DB File Offset: 0x000084DB
			void IList.Insert(int index, object value)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005BD7 RID: 23511 RVA: 0x001800A9 File Offset: 0x0017E2A9
			private bool IsValidIndex(int index)
			{
				return index >= 0 && index < this.Count;
			}

			// Token: 0x06005BD8 RID: 23512 RVA: 0x001800BC File Offset: 0x0017E2BC
			void ICollection.CopyTo(Array dest, int index)
			{
				for (int i = 0; i < this.Count; i++)
				{
					dest.SetValue(this.owner.GetBitmap(i), index++);
				}
			}

			// Token: 0x06005BD9 RID: 23513 RVA: 0x001800F4 File Offset: 0x0017E2F4
			public IEnumerator GetEnumerator()
			{
				Image[] array = new Image[this.Count];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = this.owner.GetBitmap(i);
				}
				return array.GetEnumerator();
			}

			// Token: 0x06005BDA RID: 23514 RVA: 0x0000A2DB File Offset: 0x000084DB
			[EditorBrowsable(EditorBrowsableState.Never)]
			public void Remove(Image image)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005BDB RID: 23515 RVA: 0x00180130 File Offset: 0x0017E330
			void IList.Remove(object image)
			{
				if (image is Image)
				{
					this.Remove((Image)image);
					this.owner.OnChangeHandle(new EventArgs());
				}
			}

			// Token: 0x06005BDC RID: 23516 RVA: 0x00180158 File Offset: 0x0017E358
			public void RemoveAt(int index)
			{
				if (index < 0 || index >= this.Count)
				{
					throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
					{
						"index",
						index.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (!SafeNativeMethods.ImageList_Remove(new HandleRef(this.owner, this.owner.Handle), index))
				{
					throw new InvalidOperationException(SR.GetString("ImageListRemoveFailed"));
				}
				if (this.imageInfoCollection != null && index >= 0 && index < this.imageInfoCollection.Count)
				{
					this.imageInfoCollection.RemoveAt(index);
					this.owner.OnChangeHandle(new EventArgs());
				}
			}

			// Token: 0x06005BDD RID: 23517 RVA: 0x0018020C File Offset: 0x0017E40C
			public void RemoveByKey(string key)
			{
				int index = this.IndexOfKey(key);
				if (this.IsValidIndex(index))
				{
					this.RemoveAt(index);
				}
			}

			// Token: 0x06005BDE RID: 23518 RVA: 0x00180234 File Offset: 0x0017E434
			public void SetKeyName(int index, string name)
			{
				if (!this.IsValidIndex(index))
				{
					throw new IndexOutOfRangeException();
				}
				if (this.imageInfoCollection[index] == null)
				{
					this.imageInfoCollection[index] = new ImageList.ImageCollection.ImageInfo();
				}
				((ImageList.ImageCollection.ImageInfo)this.imageInfoCollection[index]).Name = name;
			}

			// Token: 0x040039C8 RID: 14792
			private ImageList owner;

			// Token: 0x040039C9 RID: 14793
			private ArrayList imageInfoCollection = new ArrayList();

			// Token: 0x040039CA RID: 14794
			private int lastAccessedIndex = -1;

			// Token: 0x02000893 RID: 2195
			internal class ImageInfo
			{
				// Token: 0x17001881 RID: 6273
				// (get) Token: 0x060070C5 RID: 28869 RVA: 0x0019C8BB File Offset: 0x0019AABB
				// (set) Token: 0x060070C6 RID: 28870 RVA: 0x0019C8C3 File Offset: 0x0019AAC3
				public string Name
				{
					get
					{
						return this.name;
					}
					set
					{
						this.name = value;
					}
				}

				// Token: 0x040043F1 RID: 17393
				private string name;
			}
		}
	}
}
