using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Drawing.Imaging;
using System.Drawing.Internal;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Drawing
{
	// Token: 0x02000020 RID: 32
	[TypeConverter(typeof(ImageConverter))]
	[Editor("System.Drawing.Design.ImageEditor, System.Drawing.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	[ImmutableObject(true)]
	[ComVisible(true)]
	[Serializable]
	public abstract class Image : MarshalByRefObject, ISerializable, ICloneable, IDisposable
	{
		// Token: 0x0600031E RID: 798 RVA: 0x000037F8 File Offset: 0x000019F8
		internal Image()
		{
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0000EB54 File Offset: 0x0000CD54
		internal Image(SerializationInfo info, StreamingContext context)
		{
			SerializationInfoEnumerator enumerator = info.GetEnumerator();
			if (enumerator == null)
			{
				return;
			}
			while (enumerator.MoveNext())
			{
				if (string.Equals(enumerator.Name, "Data", StringComparison.OrdinalIgnoreCase))
				{
					try
					{
						byte[] array = (byte[])enumerator.Value;
						if (array != null)
						{
							this.InitializeFromStream(new MemoryStream(array));
						}
					}
					catch (ExternalException ex)
					{
					}
					catch (ArgumentException ex2)
					{
					}
					catch (OutOfMemoryException ex3)
					{
					}
					catch (InvalidOperationException ex4)
					{
					}
					catch (NotImplementedException ex5)
					{
					}
					catch (FileNotFoundException ex6)
					{
					}
				}
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000320 RID: 800 RVA: 0x0000EC0C File Offset: 0x0000CE0C
		// (set) Token: 0x06000321 RID: 801 RVA: 0x0000EC14 File Offset: 0x0000CE14
		[Localizable(false)]
		[Bindable(true)]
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

		// Token: 0x06000322 RID: 802 RVA: 0x0000EC1D File Offset: 0x0000CE1D
		public static Image FromFile(string filename)
		{
			return Image.FromFile(filename, false);
		}

		// Token: 0x06000323 RID: 803 RVA: 0x0000EC28 File Offset: 0x0000CE28
		public static Image FromFile(string filename, bool useEmbeddedColorManagement)
		{
			if (!File.Exists(filename))
			{
				IntSecurity.DemandReadFileIO(filename);
				throw new FileNotFoundException(filename);
			}
			filename = Path.GetFullPath(filename);
			IntPtr zero = IntPtr.Zero;
			int num;
			if (useEmbeddedColorManagement)
			{
				num = SafeNativeMethods.Gdip.GdipLoadImageFromFileICM(filename, out zero);
			}
			else
			{
				num = SafeNativeMethods.Gdip.GdipLoadImageFromFile(filename, out zero);
			}
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			num = SafeNativeMethods.Gdip.GdipImageForceValidation(new HandleRef(null, zero));
			if (num != 0)
			{
				SafeNativeMethods.Gdip.GdipDisposeImage(new HandleRef(null, zero));
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			Image image = Image.CreateImageObject(zero);
			Image.EnsureSave(image, filename, null);
			return image;
		}

		// Token: 0x06000324 RID: 804 RVA: 0x0000ECAD File Offset: 0x0000CEAD
		public static Image FromStream(Stream stream)
		{
			return Image.FromStream(stream, false);
		}

		// Token: 0x06000325 RID: 805 RVA: 0x0000ECB6 File Offset: 0x0000CEB6
		public static Image FromStream(Stream stream, bool useEmbeddedColorManagement)
		{
			return Image.FromStream(stream, useEmbeddedColorManagement, true);
		}

		// Token: 0x06000326 RID: 806 RVA: 0x0000ECC0 File Offset: 0x0000CEC0
		public static Image FromStream(Stream stream, bool useEmbeddedColorManagement, bool validateImageData)
		{
			if (!validateImageData)
			{
				IntSecurity.UnmanagedCode.Demand();
			}
			if (stream == null)
			{
				throw new ArgumentException(SR.GetString("InvalidArgument", new object[]
				{
					"stream",
					"null"
				}));
			}
			IntPtr zero = IntPtr.Zero;
			int num;
			if (useEmbeddedColorManagement)
			{
				num = SafeNativeMethods.Gdip.GdipLoadImageFromStreamICM(new GPStream(stream), out zero);
			}
			else
			{
				num = SafeNativeMethods.Gdip.GdipLoadImageFromStream(new GPStream(stream), out zero);
			}
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			if (validateImageData)
			{
				num = SafeNativeMethods.Gdip.GdipImageForceValidation(new HandleRef(null, zero));
				if (num != 0)
				{
					SafeNativeMethods.Gdip.GdipDisposeImage(new HandleRef(null, zero));
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
			}
			Image image = Image.CreateImageObject(zero);
			Image.EnsureSave(image, null, stream);
			return image;
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0000ED6C File Offset: 0x0000CF6C
		private void InitializeFromStream(Stream stream)
		{
			IntPtr zero = IntPtr.Zero;
			int num = SafeNativeMethods.Gdip.GdipLoadImageFromStream(new GPStream(stream), out zero);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			num = SafeNativeMethods.Gdip.GdipImageForceValidation(new HandleRef(null, zero));
			if (num != 0)
			{
				SafeNativeMethods.Gdip.GdipDisposeImage(new HandleRef(null, zero));
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			this.nativeImage = zero;
			int num2 = -1;
			num = SafeNativeMethods.Gdip.GdipGetImageType(new HandleRef(this, this.nativeImage), out num2);
			Image.EnsureSave(this, null, stream);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0000EDEA File Offset: 0x0000CFEA
		internal Image(IntPtr nativeImage)
		{
			this.SetNativeImage(nativeImage);
		}

		// Token: 0x06000329 RID: 809 RVA: 0x0000EDFC File Offset: 0x0000CFFC
		public object Clone()
		{
			IntPtr zero = IntPtr.Zero;
			int num = SafeNativeMethods.Gdip.GdipCloneImage(new HandleRef(this, this.nativeImage), out zero);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			num = SafeNativeMethods.Gdip.GdipImageForceValidation(new HandleRef(null, zero));
			if (num != 0)
			{
				SafeNativeMethods.Gdip.GdipDisposeImage(new HandleRef(null, zero));
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return Image.CreateImageObject(zero);
		}

		// Token: 0x0600032A RID: 810 RVA: 0x0000EE57 File Offset: 0x0000D057
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600032B RID: 811 RVA: 0x0000EE68 File Offset: 0x0000D068
		protected virtual void Dispose(bool disposing)
		{
			if (this.nativeImage != IntPtr.Zero)
			{
				try
				{
					SafeNativeMethods.Gdip.GdipDisposeImage(new HandleRef(this, this.nativeImage));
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
					this.nativeImage = IntPtr.Zero;
				}
			}
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0000EED0 File Offset: 0x0000D0D0
		~Image()
		{
			this.Dispose(false);
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0000EF00 File Offset: 0x0000D100
		internal static void EnsureSave(Image image, string filename, Stream dataStream)
		{
			if (image.RawFormat.Equals(ImageFormat.Gif))
			{
				bool flag = false;
				Guid[] frameDimensionsList = image.FrameDimensionsList;
				foreach (Guid guid in frameDimensionsList)
				{
					FrameDimension frameDimension = new FrameDimension(guid);
					if (frameDimension.Equals(FrameDimension.Time))
					{
						flag = (image.GetFrameCount(FrameDimension.Time) > 1);
						break;
					}
				}
				if (flag)
				{
					try
					{
						Stream stream = null;
						long position = 0L;
						if (dataStream != null)
						{
							position = dataStream.Position;
							dataStream.Position = 0L;
						}
						try
						{
							if (dataStream == null)
							{
								dataStream = (stream = File.OpenRead(filename));
							}
							image.rawData = new byte[(int)dataStream.Length];
							dataStream.Read(image.rawData, 0, (int)dataStream.Length);
						}
						finally
						{
							if (stream != null)
							{
								stream.Close();
							}
							else
							{
								dataStream.Position = position;
							}
						}
					}
					catch (UnauthorizedAccessException)
					{
					}
					catch (DirectoryNotFoundException)
					{
					}
					catch (IOException)
					{
					}
					catch (NotSupportedException)
					{
					}
					catch (ObjectDisposedException)
					{
					}
					catch (ArgumentException)
					{
					}
				}
			}
		}

		// Token: 0x0600032E RID: 814 RVA: 0x0000F044 File Offset: 0x0000D244
		internal static Image CreateImageObject(IntPtr nativeImage)
		{
			int num = -1;
			int num2 = SafeNativeMethods.Gdip.GdipGetImageType(new HandleRef(null, nativeImage), out num);
			if (num2 != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num2);
			}
			Image.ImageTypeEnum imageTypeEnum = (Image.ImageTypeEnum)num;
			Image result;
			if (imageTypeEnum != Image.ImageTypeEnum.Bitmap)
			{
				if (imageTypeEnum != Image.ImageTypeEnum.Metafile)
				{
					throw new ArgumentException(SR.GetString("InvalidImage"));
				}
				result = Metafile.FromGDIplus(nativeImage);
			}
			else
			{
				result = Bitmap.FromGDIplus(nativeImage);
			}
			return result;
		}

		// Token: 0x0600032F RID: 815 RVA: 0x0000F09C File Offset: 0x0000D29C
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		void ISerializable.GetObjectData(SerializationInfo si, StreamingContext context)
		{
			using (MemoryStream memoryStream = new MemoryStream())
			{
				this.Save(memoryStream);
				si.AddValue("Data", memoryStream.ToArray(), typeof(byte[]));
			}
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0000F0F0 File Offset: 0x0000D2F0
		public EncoderParameters GetEncoderParameterList(Guid encoder)
		{
			int num2;
			int num = SafeNativeMethods.Gdip.GdipGetEncoderParameterListSize(new HandleRef(this, this.nativeImage), ref encoder, out num2);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			if (num2 <= 0)
			{
				return null;
			}
			IntPtr intPtr = Marshal.AllocHGlobal(num2);
			num = SafeNativeMethods.Gdip.GdipGetEncoderParameterList(new HandleRef(this, this.nativeImage), ref encoder, num2, intPtr);
			EncoderParameters result;
			try
			{
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				result = EncoderParameters.ConvertFromMemory(intPtr);
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
			return result;
		}

		// Token: 0x06000331 RID: 817 RVA: 0x0000F16C File Offset: 0x0000D36C
		public void Save(string filename)
		{
			this.Save(filename, this.RawFormat);
		}

		// Token: 0x06000332 RID: 818 RVA: 0x0000F17C File Offset: 0x0000D37C
		public void Save(string filename, ImageFormat format)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			ImageCodecInfo imageCodecInfo = format.FindEncoder();
			if (imageCodecInfo == null)
			{
				imageCodecInfo = ImageFormat.Png.FindEncoder();
			}
			this.Save(filename, imageCodecInfo, null);
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0000F1B8 File Offset: 0x0000D3B8
		public void Save(string filename, ImageCodecInfo encoder, EncoderParameters encoderParams)
		{
			if (filename == null)
			{
				throw new ArgumentNullException("filename");
			}
			if (encoder == null)
			{
				throw new ArgumentNullException("encoder");
			}
			IntSecurity.DemandWriteFileIO(filename);
			IntPtr intPtr = IntPtr.Zero;
			if (encoderParams != null)
			{
				this.rawData = null;
				intPtr = encoderParams.ConvertToMemory();
			}
			int num = 0;
			try
			{
				Guid clsid = encoder.Clsid;
				bool flag = false;
				if (this.rawData != null)
				{
					ImageCodecInfo imageCodecInfo = this.RawFormat.FindEncoder();
					if (imageCodecInfo != null && imageCodecInfo.Clsid == clsid)
					{
						using (FileStream fileStream = File.OpenWrite(filename))
						{
							fileStream.Write(this.rawData, 0, this.rawData.Length);
							flag = true;
						}
					}
				}
				if (!flag)
				{
					num = SafeNativeMethods.Gdip.GdipSaveImageToFile(new HandleRef(this, this.nativeImage), filename, ref clsid, new HandleRef(encoderParams, intPtr));
				}
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr);
				}
			}
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0000F2BC File Offset: 0x0000D4BC
		internal void Save(MemoryStream stream)
		{
			ImageFormat imageFormat = this.RawFormat;
			if (imageFormat == ImageFormat.Jpeg)
			{
				imageFormat = ImageFormat.Png;
			}
			ImageCodecInfo imageCodecInfo = imageFormat.FindEncoder();
			if (imageCodecInfo == null)
			{
				imageCodecInfo = ImageFormat.Png.FindEncoder();
			}
			this.Save(stream, imageCodecInfo, null);
		}

		// Token: 0x06000335 RID: 821 RVA: 0x0000F2FC File Offset: 0x0000D4FC
		public void Save(Stream stream, ImageFormat format)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			ImageCodecInfo encoder = format.FindEncoder();
			this.Save(stream, encoder, null);
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0000F328 File Offset: 0x0000D528
		public void Save(Stream stream, ImageCodecInfo encoder, EncoderParameters encoderParams)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (encoder == null)
			{
				throw new ArgumentNullException("encoder");
			}
			IntPtr intPtr = IntPtr.Zero;
			if (encoderParams != null)
			{
				this.rawData = null;
				intPtr = encoderParams.ConvertToMemory();
			}
			int num = 0;
			try
			{
				Guid clsid = encoder.Clsid;
				bool flag = false;
				if (this.rawData != null)
				{
					ImageCodecInfo imageCodecInfo = this.RawFormat.FindEncoder();
					if (imageCodecInfo != null && imageCodecInfo.Clsid == clsid)
					{
						stream.Write(this.rawData, 0, this.rawData.Length);
						flag = true;
					}
				}
				if (!flag)
				{
					num = SafeNativeMethods.Gdip.GdipSaveImageToStream(new HandleRef(this, this.nativeImage), new UnsafeNativeMethods.ComStreamFromDataStream(stream), ref clsid, new HandleRef(encoderParams, intPtr));
				}
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr);
				}
			}
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0000F408 File Offset: 0x0000D608
		public void SaveAdd(EncoderParameters encoderParams)
		{
			IntPtr intPtr = IntPtr.Zero;
			if (encoderParams != null)
			{
				intPtr = encoderParams.ConvertToMemory();
			}
			this.rawData = null;
			int num = SafeNativeMethods.Gdip.GdipSaveAdd(new HandleRef(this, this.nativeImage), new HandleRef(encoderParams, intPtr));
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(intPtr);
			}
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0000F464 File Offset: 0x0000D664
		public void SaveAdd(Image image, EncoderParameters encoderParams)
		{
			IntPtr intPtr = IntPtr.Zero;
			if (image == null)
			{
				throw new ArgumentNullException("image");
			}
			if (encoderParams != null)
			{
				intPtr = encoderParams.ConvertToMemory();
			}
			this.rawData = null;
			int num = SafeNativeMethods.Gdip.GdipSaveAddImage(new HandleRef(this, this.nativeImage), new HandleRef(image, image.nativeImage), new HandleRef(encoderParams, intPtr));
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(intPtr);
			}
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0000F4D8 File Offset: 0x0000D6D8
		private SizeF _GetPhysicalDimension()
		{
			float width;
			float height;
			int num = SafeNativeMethods.Gdip.GdipGetImageDimension(new HandleRef(this, this.nativeImage), out width, out height);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return new SizeF(width, height);
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600033A RID: 826 RVA: 0x0000F50C File Offset: 0x0000D70C
		public SizeF PhysicalDimension
		{
			get
			{
				return this._GetPhysicalDimension();
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x0600033B RID: 827 RVA: 0x0000F514 File Offset: 0x0000D714
		public Size Size
		{
			get
			{
				return new Size(this.Width, this.Height);
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x0600033C RID: 828 RVA: 0x0000F528 File Offset: 0x0000D728
		[DefaultValue(false)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int Width
		{
			get
			{
				int result;
				int num = SafeNativeMethods.Gdip.GdipGetImageWidth(new HandleRef(this, this.nativeImage), out result);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return result;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x0600033D RID: 829 RVA: 0x0000F554 File Offset: 0x0000D754
		[DefaultValue(false)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int Height
		{
			get
			{
				int result;
				int num = SafeNativeMethods.Gdip.GdipGetImageHeight(new HandleRef(this, this.nativeImage), out result);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return result;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x0600033E RID: 830 RVA: 0x0000F580 File Offset: 0x0000D780
		public float HorizontalResolution
		{
			get
			{
				float result;
				int num = SafeNativeMethods.Gdip.GdipGetImageHorizontalResolution(new HandleRef(this, this.nativeImage), out result);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return result;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x0600033F RID: 831 RVA: 0x0000F5AC File Offset: 0x0000D7AC
		public float VerticalResolution
		{
			get
			{
				float result;
				int num = SafeNativeMethods.Gdip.GdipGetImageVerticalResolution(new HandleRef(this, this.nativeImage), out result);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return result;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000340 RID: 832 RVA: 0x0000F5D8 File Offset: 0x0000D7D8
		[Browsable(false)]
		public int Flags
		{
			get
			{
				int result;
				int num = SafeNativeMethods.Gdip.GdipGetImageFlags(new HandleRef(this, this.nativeImage), out result);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return result;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000341 RID: 833 RVA: 0x0000F604 File Offset: 0x0000D804
		public ImageFormat RawFormat
		{
			get
			{
				Guid guid = default(Guid);
				int num = SafeNativeMethods.Gdip.GdipGetImageRawFormat(new HandleRef(this, this.nativeImage), ref guid);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return new ImageFormat(guid);
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000342 RID: 834 RVA: 0x0000F640 File Offset: 0x0000D840
		public PixelFormat PixelFormat
		{
			get
			{
				int result;
				int num = SafeNativeMethods.Gdip.GdipGetImagePixelFormat(new HandleRef(this, this.nativeImage), out result);
				if (num != 0)
				{
					return PixelFormat.Undefined;
				}
				return (PixelFormat)result;
			}
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0000F668 File Offset: 0x0000D868
		public RectangleF GetBounds(ref GraphicsUnit pageUnit)
		{
			GPRECTF gprectf = default(GPRECTF);
			int num = SafeNativeMethods.Gdip.GdipGetImageBounds(new HandleRef(this, this.nativeImage), ref gprectf, out pageUnit);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return gprectf.ToRectangleF();
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0000F6A4 File Offset: 0x0000D8A4
		private ColorPalette _GetColorPalette()
		{
			int num = -1;
			int num2 = SafeNativeMethods.Gdip.GdipGetImagePaletteSize(new HandleRef(this, this.nativeImage), out num);
			if (num2 != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num2);
			}
			ColorPalette colorPalette = new ColorPalette(num);
			IntPtr intPtr = Marshal.AllocHGlobal(num);
			num2 = SafeNativeMethods.Gdip.GdipGetImagePalette(new HandleRef(this, this.nativeImage), intPtr, num);
			try
			{
				if (num2 != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num2);
				}
				colorPalette.ConvertFromMemory(intPtr);
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
			return colorPalette;
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0000F720 File Offset: 0x0000D920
		private void _SetColorPalette(ColorPalette palette)
		{
			IntPtr intPtr = palette.ConvertToMemory();
			int num = SafeNativeMethods.Gdip.GdipSetImagePalette(new HandleRef(this, this.nativeImage), intPtr);
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(intPtr);
			}
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000346 RID: 838 RVA: 0x0000F764 File Offset: 0x0000D964
		// (set) Token: 0x06000347 RID: 839 RVA: 0x0000F76C File Offset: 0x0000D96C
		[Browsable(false)]
		public ColorPalette Palette
		{
			get
			{
				return this._GetColorPalette();
			}
			set
			{
				this._SetColorPalette(value);
			}
		}

		// Token: 0x06000348 RID: 840 RVA: 0x0000F778 File Offset: 0x0000D978
		public Image GetThumbnailImage(int thumbWidth, int thumbHeight, Image.GetThumbnailImageAbort callback, IntPtr callbackData)
		{
			IntPtr zero = IntPtr.Zero;
			int num = SafeNativeMethods.Gdip.GdipGetImageThumbnail(new HandleRef(this, this.nativeImage), thumbWidth, thumbHeight, out zero, callback, callbackData);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return Image.CreateImageObject(zero);
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000349 RID: 841 RVA: 0x0000F7B4 File Offset: 0x0000D9B4
		[Browsable(false)]
		public Guid[] FrameDimensionsList
		{
			get
			{
				int num2;
				int num = SafeNativeMethods.Gdip.GdipImageGetFrameDimensionsCount(new HandleRef(this, this.nativeImage), out num2);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				if (num2 <= 0)
				{
					return new Guid[0];
				}
				int num3 = Marshal.SizeOf(typeof(Guid));
				IntPtr intPtr = Marshal.AllocHGlobal(checked(num3 * num2));
				if (intPtr == IntPtr.Zero)
				{
					throw SafeNativeMethods.Gdip.StatusException(3);
				}
				num = SafeNativeMethods.Gdip.GdipImageGetFrameDimensionsList(new HandleRef(this, this.nativeImage), intPtr, num2);
				if (num != 0)
				{
					Marshal.FreeHGlobal(intPtr);
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				Guid[] array = new Guid[num2];
				try
				{
					for (int i = 0; i < num2; i++)
					{
						array[i] = (Guid)UnsafeNativeMethods.PtrToStructure((IntPtr)((long)intPtr + (long)(num3 * i)), typeof(Guid));
					}
				}
				finally
				{
					Marshal.FreeHGlobal(intPtr);
				}
				return array;
			}
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0000F89C File Offset: 0x0000DA9C
		public int GetFrameCount(FrameDimension dimension)
		{
			int[] array = new int[1];
			Guid guid = dimension.Guid;
			int num = SafeNativeMethods.Gdip.GdipImageGetFrameCount(new HandleRef(this, this.nativeImage), ref guid, array);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return array[0];
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0000F8DC File Offset: 0x0000DADC
		public int SelectActiveFrame(FrameDimension dimension, int frameIndex)
		{
			int[] array = new int[1];
			Guid guid = dimension.Guid;
			int num = SafeNativeMethods.Gdip.GdipImageSelectActiveFrame(new HandleRef(this, this.nativeImage), ref guid, frameIndex);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return array[0];
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0000F91C File Offset: 0x0000DB1C
		public void RotateFlip(RotateFlipType rotateFlipType)
		{
			int num = SafeNativeMethods.Gdip.GdipImageRotateFlip(new HandleRef(this, this.nativeImage), (int)rotateFlipType);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x0600034D RID: 845 RVA: 0x0000F948 File Offset: 0x0000DB48
		[Browsable(false)]
		public int[] PropertyIdList
		{
			get
			{
				int num2;
				int num = SafeNativeMethods.Gdip.GdipGetPropertyCount(new HandleRef(this, this.nativeImage), out num2);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				int[] array = new int[num2];
				if (num2 == 0)
				{
					return array;
				}
				num = SafeNativeMethods.Gdip.GdipGetPropertyIdList(new HandleRef(this, this.nativeImage), num2, array);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				return array;
			}
		}

		// Token: 0x0600034E RID: 846 RVA: 0x0000F9A0 File Offset: 0x0000DBA0
		public PropertyItem GetPropertyItem(int propid)
		{
			int num2;
			int num = SafeNativeMethods.Gdip.GdipGetPropertyItemSize(new HandleRef(this, this.nativeImage), propid, out num2);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			if (num2 == 0)
			{
				return null;
			}
			IntPtr intPtr = Marshal.AllocHGlobal(num2);
			if (intPtr == IntPtr.Zero)
			{
				throw SafeNativeMethods.Gdip.StatusException(3);
			}
			num = SafeNativeMethods.Gdip.GdipGetPropertyItem(new HandleRef(this, this.nativeImage), propid, num2, intPtr);
			PropertyItem result;
			try
			{
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				result = PropertyItemInternal.ConvertFromMemory(intPtr, 1)[0];
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
			return result;
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0000FA30 File Offset: 0x0000DC30
		public void RemovePropertyItem(int propid)
		{
			int num = SafeNativeMethods.Gdip.GdipRemovePropertyItem(new HandleRef(this, this.nativeImage), propid);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
		}

		// Token: 0x06000350 RID: 848 RVA: 0x0000FA5C File Offset: 0x0000DC5C
		public void SetPropertyItem(PropertyItem propitem)
		{
			PropertyItemInternal propertyItemInternal = PropertyItemInternal.ConvertFromPropertyItem(propitem);
			using (propertyItemInternal)
			{
				int num = SafeNativeMethods.Gdip.GdipSetPropertyItem(new HandleRef(this, this.nativeImage), propertyItemInternal);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000351 RID: 849 RVA: 0x0000FAAC File Offset: 0x0000DCAC
		[Browsable(false)]
		public PropertyItem[] PropertyItems
		{
			get
			{
				int num2;
				int num = SafeNativeMethods.Gdip.GdipGetPropertyCount(new HandleRef(this, this.nativeImage), out num2);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				int num3;
				num = SafeNativeMethods.Gdip.GdipGetPropertySize(new HandleRef(this, this.nativeImage), out num3, ref num2);
				if (num != 0)
				{
					throw SafeNativeMethods.Gdip.StatusException(num);
				}
				if (num3 == 0 || num2 == 0)
				{
					return new PropertyItem[0];
				}
				IntPtr intPtr = Marshal.AllocHGlobal(num3);
				num = SafeNativeMethods.Gdip.GdipGetAllPropertyItems(new HandleRef(this, this.nativeImage), num3, num2, intPtr);
				PropertyItem[] result = null;
				try
				{
					if (num != 0)
					{
						throw SafeNativeMethods.Gdip.StatusException(num);
					}
					result = PropertyItemInternal.ConvertFromMemory(intPtr, num2);
				}
				finally
				{
					Marshal.FreeHGlobal(intPtr);
				}
				return result;
			}
		}

		// Token: 0x06000352 RID: 850 RVA: 0x0000FB54 File Offset: 0x0000DD54
		internal void SetNativeImage(IntPtr handle)
		{
			if (handle == IntPtr.Zero)
			{
				throw new ArgumentException(SR.GetString("NativeHandle0"), "handle");
			}
			this.nativeImage = handle;
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0000FB7F File Offset: 0x0000DD7F
		public static Bitmap FromHbitmap(IntPtr hbitmap)
		{
			IntSecurity.ObjectFromWin32Handle.Demand();
			return Image.FromHbitmap(hbitmap, IntPtr.Zero);
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0000FB98 File Offset: 0x0000DD98
		public static Bitmap FromHbitmap(IntPtr hbitmap, IntPtr hpalette)
		{
			IntSecurity.ObjectFromWin32Handle.Demand();
			IntPtr zero = IntPtr.Zero;
			int num = SafeNativeMethods.Gdip.GdipCreateBitmapFromHBITMAP(new HandleRef(null, hbitmap), new HandleRef(null, hpalette), out zero);
			if (num != 0)
			{
				throw SafeNativeMethods.Gdip.StatusException(num);
			}
			return Bitmap.FromGDIplus(zero);
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0000FBDB File Offset: 0x0000DDDB
		public static int GetPixelFormatSize(PixelFormat pixfmt)
		{
			return (int)(pixfmt >> 8 & (PixelFormat)255);
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0000FBE6 File Offset: 0x0000DDE6
		public static bool IsAlphaPixelFormat(PixelFormat pixfmt)
		{
			return (pixfmt & PixelFormat.Alpha) > PixelFormat.Undefined;
		}

		// Token: 0x06000357 RID: 855 RVA: 0x0000FBF2 File Offset: 0x0000DDF2
		public static bool IsExtendedPixelFormat(PixelFormat pixfmt)
		{
			return (pixfmt & PixelFormat.Extended) > PixelFormat.Undefined;
		}

		// Token: 0x06000358 RID: 856 RVA: 0x0000FBFE File Offset: 0x0000DDFE
		public static bool IsCanonicalPixelFormat(PixelFormat pixfmt)
		{
			return (pixfmt & PixelFormat.Canonical) > PixelFormat.Undefined;
		}

		// Token: 0x0400018E RID: 398
		internal IntPtr nativeImage;

		// Token: 0x0400018F RID: 399
		private byte[] rawData;

		// Token: 0x04000190 RID: 400
		private object userData;

		// Token: 0x020000FA RID: 250
		// (Invoke) Token: 0x06000CA9 RID: 3241
		public delegate bool GetThumbnailImageAbort();

		// Token: 0x020000FB RID: 251
		private enum ImageTypeEnum
		{
			// Token: 0x04000AEE RID: 2798
			Bitmap = 1,
			// Token: 0x04000AEF RID: 2799
			Metafile
		}
	}
}
