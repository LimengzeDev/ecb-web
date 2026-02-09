using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x0200030A RID: 778
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DefaultProperty("Image")]
	[DefaultBindingProperty("Image")]
	[Docking(DockingBehavior.Ask)]
	[Designer("System.Windows.Forms.Design.PictureBoxDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SRDescription("DescriptionPictureBox")]
	public class PictureBox : Control, ISupportInitialize
	{
		// Token: 0x06002F26 RID: 12070 RVA: 0x000DA3A4 File Offset: 0x000D85A4
		public PictureBox()
		{
			base.SetState2(2048, true);
			this.pictureBoxState = new BitVector32(12);
			base.SetStyle(ControlStyles.Opaque | ControlStyles.Selectable, false);
			base.SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer, true);
			this.TabStop = false;
			this.savedSize = base.Size;
		}

		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x06002F27 RID: 12071 RVA: 0x000B0E0D File Offset: 0x000AF00D
		// (set) Token: 0x06002F28 RID: 12072 RVA: 0x000B0E15 File Offset: 0x000AF015
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool AllowDrop
		{
			get
			{
				return base.AllowDrop;
			}
			set
			{
				base.AllowDrop = value;
			}
		}

		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x06002F29 RID: 12073 RVA: 0x000DA406 File Offset: 0x000D8606
		// (set) Token: 0x06002F2A RID: 12074 RVA: 0x000DA410 File Offset: 0x000D8610
		[DefaultValue(BorderStyle.None)]
		[SRCategory("CatAppearance")]
		[DispId(-504)]
		[SRDescription("PictureBoxBorderStyleDescr")]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.borderStyle;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(BorderStyle));
				}
				if (this.borderStyle != value)
				{
					this.borderStyle = value;
					base.RecreateHandle();
					this.AdjustSize();
				}
			}
		}

		// Token: 0x06002F2B RID: 12075 RVA: 0x000DA460 File Offset: 0x000D8660
		private Uri CalculateUri(string path)
		{
			Uri result;
			try
			{
				result = new Uri(path);
			}
			catch (UriFormatException)
			{
				path = Path.GetFullPath(path);
				result = new Uri(path);
			}
			return result;
		}

		// Token: 0x06002F2C RID: 12076 RVA: 0x000DA49C File Offset: 0x000D869C
		[SRCategory("CatAsynchronous")]
		[SRDescription("PictureBoxCancelAsyncDescr")]
		public void CancelAsync()
		{
			this.pictureBoxState[2] = true;
		}

		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x06002F2D RID: 12077 RVA: 0x000DA4AB File Offset: 0x000D86AB
		// (set) Token: 0x06002F2E RID: 12078 RVA: 0x000DA4B3 File Offset: 0x000D86B3
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new bool CausesValidation
		{
			get
			{
				return base.CausesValidation;
			}
			set
			{
				base.CausesValidation = value;
			}
		}

		// Token: 0x14000234 RID: 564
		// (add) Token: 0x06002F2F RID: 12079 RVA: 0x000DA4BC File Offset: 0x000D86BC
		// (remove) Token: 0x06002F30 RID: 12080 RVA: 0x000DA4C5 File Offset: 0x000D86C5
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler CausesValidationChanged
		{
			add
			{
				base.CausesValidationChanged += value;
			}
			remove
			{
				base.CausesValidationChanged -= value;
			}
		}

		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x06002F31 RID: 12081 RVA: 0x000DA4D0 File Offset: 0x000D86D0
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				BorderStyle borderStyle = this.borderStyle;
				if (borderStyle != BorderStyle.FixedSingle)
				{
					if (borderStyle == BorderStyle.Fixed3D)
					{
						createParams.ExStyle |= 512;
					}
				}
				else
				{
					createParams.Style |= 8388608;
				}
				return createParams;
			}
		}

		// Token: 0x17000B65 RID: 2917
		// (get) Token: 0x06002F32 RID: 12082 RVA: 0x0001BC73 File Offset: 0x00019E73
		protected override ImeMode DefaultImeMode
		{
			get
			{
				return ImeMode.Disable;
			}
		}

		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x06002F33 RID: 12083 RVA: 0x000DA51A File Offset: 0x000D871A
		protected override Size DefaultSize
		{
			get
			{
				return new Size(100, 50);
			}
		}

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x06002F34 RID: 12084 RVA: 0x000DA528 File Offset: 0x000D8728
		// (set) Token: 0x06002F35 RID: 12085 RVA: 0x000DA590 File Offset: 0x000D8790
		[SRCategory("CatAsynchronous")]
		[Localizable(true)]
		[RefreshProperties(RefreshProperties.All)]
		[SRDescription("PictureBoxErrorImageDescr")]
		public Image ErrorImage
		{
			get
			{
				if (this.errorImage == null && this.pictureBoxState[8])
				{
					if (this.defaultErrorImage == null)
					{
						if (PictureBox.defaultErrorImageForThread == null)
						{
							PictureBox.defaultErrorImageForThread = new Bitmap(typeof(PictureBox), "ImageInError.bmp");
						}
						this.defaultErrorImage = PictureBox.defaultErrorImageForThread;
					}
					this.errorImage = this.defaultErrorImage;
				}
				return this.errorImage;
			}
			set
			{
				if (this.ErrorImage != value)
				{
					this.pictureBoxState[8] = false;
				}
				this.errorImage = value;
			}
		}

		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x06002F36 RID: 12086 RVA: 0x00012162 File Offset: 0x00010362
		// (set) Token: 0x06002F37 RID: 12087 RVA: 0x0001216A File Offset: 0x0001036A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Color ForeColor
		{
			get
			{
				return base.ForeColor;
			}
			set
			{
				base.ForeColor = value;
			}
		}

		// Token: 0x14000235 RID: 565
		// (add) Token: 0x06002F38 RID: 12088 RVA: 0x000529B6 File Offset: 0x00050BB6
		// (remove) Token: 0x06002F39 RID: 12089 RVA: 0x000529BF File Offset: 0x00050BBF
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler ForeColorChanged
		{
			add
			{
				base.ForeColorChanged += value;
			}
			remove
			{
				base.ForeColorChanged -= value;
			}
		}

		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x06002F3A RID: 12090 RVA: 0x00012151 File Offset: 0x00010351
		// (set) Token: 0x06002F3B RID: 12091 RVA: 0x00012159 File Offset: 0x00010359
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Font Font
		{
			get
			{
				return base.Font;
			}
			set
			{
				base.Font = value;
			}
		}

		// Token: 0x14000236 RID: 566
		// (add) Token: 0x06002F3C RID: 12092 RVA: 0x000529C8 File Offset: 0x00050BC8
		// (remove) Token: 0x06002F3D RID: 12093 RVA: 0x000529D1 File Offset: 0x00050BD1
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler FontChanged
		{
			add
			{
				base.FontChanged += value;
			}
			remove
			{
				base.FontChanged -= value;
			}
		}

		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x06002F3E RID: 12094 RVA: 0x000DA5AF File Offset: 0x000D87AF
		// (set) Token: 0x06002F3F RID: 12095 RVA: 0x000DA5B7 File Offset: 0x000D87B7
		[SRCategory("CatAppearance")]
		[Localizable(true)]
		[Bindable(true)]
		[SRDescription("PictureBoxImageDescr")]
		public Image Image
		{
			get
			{
				return this.image;
			}
			set
			{
				this.InstallNewImage(value, PictureBox.ImageInstallationType.DirectlySpecified);
			}
		}

		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x06002F40 RID: 12096 RVA: 0x000DA5C1 File Offset: 0x000D87C1
		// (set) Token: 0x06002F41 RID: 12097 RVA: 0x000DA5CC File Offset: 0x000D87CC
		[SRCategory("CatAsynchronous")]
		[Localizable(true)]
		[DefaultValue(null)]
		[RefreshProperties(RefreshProperties.All)]
		[SRDescription("PictureBoxImageLocationDescr")]
		public string ImageLocation
		{
			get
			{
				return this.imageLocation;
			}
			set
			{
				this.imageLocation = value;
				this.pictureBoxState[32] = !string.IsNullOrEmpty(this.imageLocation);
				if (string.IsNullOrEmpty(this.imageLocation) && this.imageInstallationType != PictureBox.ImageInstallationType.DirectlySpecified)
				{
					this.InstallNewImage(null, PictureBox.ImageInstallationType.DirectlySpecified);
				}
				if (this.WaitOnLoad && !this.pictureBoxState[64] && !string.IsNullOrEmpty(this.imageLocation))
				{
					this.Load();
				}
				base.Invalidate();
			}
		}

		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x06002F42 RID: 12098 RVA: 0x000DA648 File Offset: 0x000D8848
		private Rectangle ImageRectangle
		{
			get
			{
				return this.ImageRectangleFromSizeMode(this.sizeMode);
			}
		}

		// Token: 0x06002F43 RID: 12099 RVA: 0x000DA658 File Offset: 0x000D8858
		private Rectangle ImageRectangleFromSizeMode(PictureBoxSizeMode mode)
		{
			Rectangle result = LayoutUtils.DeflateRect(base.ClientRectangle, base.Padding);
			if (this.image != null)
			{
				switch (mode)
				{
				case PictureBoxSizeMode.Normal:
				case PictureBoxSizeMode.AutoSize:
					result.Size = this.image.Size;
					break;
				case PictureBoxSizeMode.CenterImage:
					result.X += (result.Width - this.image.Width) / 2;
					result.Y += (result.Height - this.image.Height) / 2;
					result.Size = this.image.Size;
					break;
				case PictureBoxSizeMode.Zoom:
				{
					Size size = this.image.Size;
					float num = Math.Min((float)base.ClientRectangle.Width / (float)size.Width, (float)base.ClientRectangle.Height / (float)size.Height);
					result.Width = (int)((float)size.Width * num);
					result.Height = (int)((float)size.Height * num);
					result.X = (base.ClientRectangle.Width - result.Width) / 2;
					result.Y = (base.ClientRectangle.Height - result.Height) / 2;
					break;
				}
				}
			}
			return result;
		}

		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x06002F44 RID: 12100 RVA: 0x000DA7BC File Offset: 0x000D89BC
		// (set) Token: 0x06002F45 RID: 12101 RVA: 0x000DA824 File Offset: 0x000D8A24
		[SRCategory("CatAsynchronous")]
		[Localizable(true)]
		[RefreshProperties(RefreshProperties.All)]
		[SRDescription("PictureBoxInitialImageDescr")]
		public Image InitialImage
		{
			get
			{
				if (this.initialImage == null && this.pictureBoxState[4])
				{
					if (this.defaultInitialImage == null)
					{
						if (PictureBox.defaultInitialImageForThread == null)
						{
							PictureBox.defaultInitialImageForThread = new Bitmap(typeof(PictureBox), "PictureBox.Loading.bmp");
						}
						this.defaultInitialImage = PictureBox.defaultInitialImageForThread;
					}
					this.initialImage = this.defaultInitialImage;
				}
				return this.initialImage;
			}
			set
			{
				if (this.InitialImage != value)
				{
					this.pictureBoxState[4] = false;
				}
				this.initialImage = value;
			}
		}

		// Token: 0x06002F46 RID: 12102 RVA: 0x000DA844 File Offset: 0x000D8A44
		private void InstallNewImage(Image value, PictureBox.ImageInstallationType installationType)
		{
			this.StopAnimate();
			this.image = value;
			LayoutTransaction.DoLayoutIf(this.AutoSize, this, this, PropertyNames.Image);
			this.Animate();
			if (installationType != PictureBox.ImageInstallationType.ErrorOrInitial)
			{
				this.AdjustSize();
			}
			this.imageInstallationType = installationType;
			base.Invalidate();
			CommonProperties.xClearPreferredSizeCache(this);
		}

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x06002F47 RID: 12103 RVA: 0x000120C4 File Offset: 0x000102C4
		// (set) Token: 0x06002F48 RID: 12104 RVA: 0x000120CC File Offset: 0x000102CC
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new ImeMode ImeMode
		{
			get
			{
				return base.ImeMode;
			}
			set
			{
				base.ImeMode = value;
			}
		}

		// Token: 0x14000237 RID: 567
		// (add) Token: 0x06002F49 RID: 12105 RVA: 0x0001C00C File Offset: 0x0001A20C
		// (remove) Token: 0x06002F4A RID: 12106 RVA: 0x0001C015 File Offset: 0x0001A215
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler ImeModeChanged
		{
			add
			{
				base.ImeModeChanged += value;
			}
			remove
			{
				base.ImeModeChanged -= value;
			}
		}

		// Token: 0x06002F4B RID: 12107 RVA: 0x000DA894 File Offset: 0x000D8A94
		[SRCategory("CatAsynchronous")]
		[SRDescription("PictureBoxLoad0Descr")]
		public void Load()
		{
			if (this.imageLocation == null || this.imageLocation.Length == 0)
			{
				throw new InvalidOperationException(SR.GetString("PictureBoxNoImageLocation"));
			}
			this.pictureBoxState[32] = false;
			PictureBox.ImageInstallationType installationType = PictureBox.ImageInstallationType.FromUrl;
			Image value;
			try
			{
				this.DisposeImageStream();
				Uri uri = this.CalculateUri(this.imageLocation);
				if (uri.IsFile)
				{
					this.localImageStreamReader = new StreamReader(uri.LocalPath);
					value = Image.FromStream(this.localImageStreamReader.BaseStream);
				}
				else
				{
					using (WebClient webClient = new WebClient())
					{
						this.uriImageStream = webClient.OpenRead(uri.ToString());
						value = Image.FromStream(this.uriImageStream);
					}
				}
			}
			catch
			{
				if (!base.DesignMode)
				{
					throw;
				}
				value = this.ErrorImage;
				installationType = PictureBox.ImageInstallationType.ErrorOrInitial;
			}
			this.InstallNewImage(value, installationType);
		}

		// Token: 0x06002F4C RID: 12108 RVA: 0x000DA984 File Offset: 0x000D8B84
		[SRCategory("CatAsynchronous")]
		[SRDescription("PictureBoxLoad1Descr")]
		public void Load(string url)
		{
			this.ImageLocation = url;
			this.Load();
		}

		// Token: 0x06002F4D RID: 12109 RVA: 0x000DA994 File Offset: 0x000D8B94
		[SRCategory("CatAsynchronous")]
		[SRDescription("PictureBoxLoadAsync0Descr")]
		public void LoadAsync()
		{
			if (this.imageLocation == null || this.imageLocation.Length == 0)
			{
				throw new InvalidOperationException(SR.GetString("PictureBoxNoImageLocation"));
			}
			if (this.pictureBoxState[1])
			{
				return;
			}
			this.pictureBoxState[1] = true;
			if ((this.Image == null || this.imageInstallationType == PictureBox.ImageInstallationType.ErrorOrInitial) && this.InitialImage != null)
			{
				this.InstallNewImage(this.InitialImage, PictureBox.ImageInstallationType.ErrorOrInitial);
			}
			this.currentAsyncLoadOperation = AsyncOperationManager.CreateOperation(null);
			if (this.loadCompletedDelegate == null)
			{
				this.loadCompletedDelegate = new SendOrPostCallback(this.LoadCompletedDelegate);
				this.loadProgressDelegate = new SendOrPostCallback(this.LoadProgressDelegate);
				this.readBuffer = new byte[4096];
			}
			this.pictureBoxState[32] = false;
			this.pictureBoxState[2] = false;
			this.contentLength = -1;
			this.tempDownloadStream = new MemoryStream();
			WebRequest state = WebRequest.Create(this.CalculateUri(this.imageLocation));
			new WaitCallback(this.BeginGetResponseDelegate).BeginInvoke(state, null, null);
		}

		// Token: 0x06002F4E RID: 12110 RVA: 0x000DAAA4 File Offset: 0x000D8CA4
		private void BeginGetResponseDelegate(object arg)
		{
			WebRequest webRequest = (WebRequest)arg;
			webRequest.BeginGetResponse(new AsyncCallback(this.GetResponseCallback), webRequest);
		}

		// Token: 0x06002F4F RID: 12111 RVA: 0x000DAACC File Offset: 0x000D8CCC
		private void PostCompleted(Exception error, bool cancelled)
		{
			AsyncOperation asyncOperation = this.currentAsyncLoadOperation;
			this.currentAsyncLoadOperation = null;
			if (asyncOperation != null)
			{
				asyncOperation.PostOperationCompleted(this.loadCompletedDelegate, new AsyncCompletedEventArgs(error, cancelled, null));
			}
		}

		// Token: 0x06002F50 RID: 12112 RVA: 0x000DAB00 File Offset: 0x000D8D00
		private void LoadCompletedDelegate(object arg)
		{
			AsyncCompletedEventArgs asyncCompletedEventArgs = (AsyncCompletedEventArgs)arg;
			Image value = this.ErrorImage;
			PictureBox.ImageInstallationType installationType = PictureBox.ImageInstallationType.ErrorOrInitial;
			if (!asyncCompletedEventArgs.Cancelled && asyncCompletedEventArgs.Error == null)
			{
				try
				{
					value = Image.FromStream(this.tempDownloadStream);
					installationType = PictureBox.ImageInstallationType.FromUrl;
				}
				catch (Exception error)
				{
					asyncCompletedEventArgs = new AsyncCompletedEventArgs(error, false, null);
				}
			}
			if (!asyncCompletedEventArgs.Cancelled)
			{
				this.InstallNewImage(value, installationType);
			}
			this.tempDownloadStream = null;
			this.pictureBoxState[2] = false;
			this.pictureBoxState[1] = false;
			this.OnLoadCompleted(asyncCompletedEventArgs);
		}

		// Token: 0x06002F51 RID: 12113 RVA: 0x000DAB94 File Offset: 0x000D8D94
		private void LoadProgressDelegate(object arg)
		{
			this.OnLoadProgressChanged((ProgressChangedEventArgs)arg);
		}

		// Token: 0x06002F52 RID: 12114 RVA: 0x000DABA4 File Offset: 0x000D8DA4
		private void GetResponseCallback(IAsyncResult result)
		{
			if (this.pictureBoxState[2])
			{
				this.PostCompleted(null, true);
				return;
			}
			try
			{
				WebRequest webRequest = (WebRequest)result.AsyncState;
				WebResponse webResponse = webRequest.EndGetResponse(result);
				this.contentLength = (int)webResponse.ContentLength;
				this.totalBytesRead = 0;
				Stream responseStream = webResponse.GetResponseStream();
				responseStream.BeginRead(this.readBuffer, 0, 4096, new AsyncCallback(this.ReadCallBack), responseStream);
			}
			catch (Exception error)
			{
				this.PostCompleted(error, false);
			}
		}

		// Token: 0x06002F53 RID: 12115 RVA: 0x000DAC38 File Offset: 0x000D8E38
		private void ReadCallBack(IAsyncResult result)
		{
			if (this.pictureBoxState[2])
			{
				this.PostCompleted(null, true);
				return;
			}
			Stream stream = (Stream)result.AsyncState;
			try
			{
				int num = stream.EndRead(result);
				if (num > 0)
				{
					this.totalBytesRead += num;
					this.tempDownloadStream.Write(this.readBuffer, 0, num);
					stream.BeginRead(this.readBuffer, 0, 4096, new AsyncCallback(this.ReadCallBack), stream);
					if (this.contentLength != -1)
					{
						int progressPercentage = (int)(100f * ((float)this.totalBytesRead / (float)this.contentLength));
						if (this.currentAsyncLoadOperation != null)
						{
							this.currentAsyncLoadOperation.Post(this.loadProgressDelegate, new ProgressChangedEventArgs(progressPercentage, null));
						}
					}
				}
				else
				{
					this.tempDownloadStream.Seek(0L, SeekOrigin.Begin);
					if (this.currentAsyncLoadOperation != null)
					{
						this.currentAsyncLoadOperation.Post(this.loadProgressDelegate, new ProgressChangedEventArgs(100, null));
					}
					this.PostCompleted(null, false);
					Stream stream2 = stream;
					stream = null;
					stream2.Close();
				}
			}
			catch (Exception error)
			{
				this.PostCompleted(error, false);
				if (stream != null)
				{
					stream.Close();
				}
			}
		}

		// Token: 0x06002F54 RID: 12116 RVA: 0x000DAD64 File Offset: 0x000D8F64
		[SRCategory("CatAsynchronous")]
		[SRDescription("PictureBoxLoadAsync1Descr")]
		public void LoadAsync(string url)
		{
			this.ImageLocation = url;
			this.LoadAsync();
		}

		// Token: 0x14000238 RID: 568
		// (add) Token: 0x06002F55 RID: 12117 RVA: 0x000DAD73 File Offset: 0x000D8F73
		// (remove) Token: 0x06002F56 RID: 12118 RVA: 0x000DAD86 File Offset: 0x000D8F86
		[SRCategory("CatAsynchronous")]
		[SRDescription("PictureBoxLoadCompletedDescr")]
		public event AsyncCompletedEventHandler LoadCompleted
		{
			add
			{
				base.Events.AddHandler(PictureBox.loadCompletedKey, value);
			}
			remove
			{
				base.Events.RemoveHandler(PictureBox.loadCompletedKey, value);
			}
		}

		// Token: 0x14000239 RID: 569
		// (add) Token: 0x06002F57 RID: 12119 RVA: 0x000DAD99 File Offset: 0x000D8F99
		// (remove) Token: 0x06002F58 RID: 12120 RVA: 0x000DADAC File Offset: 0x000D8FAC
		[SRCategory("CatAsynchronous")]
		[SRDescription("PictureBoxLoadProgressChangedDescr")]
		public event ProgressChangedEventHandler LoadProgressChanged
		{
			add
			{
				base.Events.AddHandler(PictureBox.loadProgressChangedKey, value);
			}
			remove
			{
				base.Events.RemoveHandler(PictureBox.loadProgressChangedKey, value);
			}
		}

		// Token: 0x06002F59 RID: 12121 RVA: 0x000DADBF File Offset: 0x000D8FBF
		private void ResetInitialImage()
		{
			this.pictureBoxState[4] = true;
			this.initialImage = this.defaultInitialImage;
		}

		// Token: 0x06002F5A RID: 12122 RVA: 0x000DADDA File Offset: 0x000D8FDA
		private void ResetErrorImage()
		{
			this.pictureBoxState[8] = true;
			this.errorImage = this.defaultErrorImage;
		}

		// Token: 0x06002F5B RID: 12123 RVA: 0x000DADF5 File Offset: 0x000D8FF5
		private void ResetImage()
		{
			this.InstallNewImage(null, PictureBox.ImageInstallationType.DirectlySpecified);
		}

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x06002F5C RID: 12124 RVA: 0x000DADFF File Offset: 0x000D8FFF
		// (set) Token: 0x06002F5D RID: 12125 RVA: 0x000BDE89 File Offset: 0x000BC089
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override RightToLeft RightToLeft
		{
			get
			{
				return base.RightToLeft;
			}
			set
			{
				base.RightToLeft = value;
			}
		}

		// Token: 0x1400023A RID: 570
		// (add) Token: 0x06002F5E RID: 12126 RVA: 0x000DAE07 File Offset: 0x000D9007
		// (remove) Token: 0x06002F5F RID: 12127 RVA: 0x000DAE10 File Offset: 0x000D9010
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler RightToLeftChanged
		{
			add
			{
				base.RightToLeftChanged += value;
			}
			remove
			{
				base.RightToLeftChanged -= value;
			}
		}

		// Token: 0x06002F60 RID: 12128 RVA: 0x000DAE19 File Offset: 0x000D9019
		private bool ShouldSerializeInitialImage()
		{
			return !this.pictureBoxState[4];
		}

		// Token: 0x06002F61 RID: 12129 RVA: 0x000DAE2A File Offset: 0x000D902A
		private bool ShouldSerializeErrorImage()
		{
			return !this.pictureBoxState[8];
		}

		// Token: 0x06002F62 RID: 12130 RVA: 0x000DAE3B File Offset: 0x000D903B
		private bool ShouldSerializeImage()
		{
			return this.imageInstallationType == PictureBox.ImageInstallationType.DirectlySpecified && this.Image != null;
		}

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x06002F63 RID: 12131 RVA: 0x000DAE50 File Offset: 0x000D9050
		// (set) Token: 0x06002F64 RID: 12132 RVA: 0x000DAE58 File Offset: 0x000D9058
		[DefaultValue(PictureBoxSizeMode.Normal)]
		[SRCategory("CatBehavior")]
		[Localizable(true)]
		[SRDescription("PictureBoxSizeModeDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public PictureBoxSizeMode SizeMode
		{
			get
			{
				return this.sizeMode;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 4))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(PictureBoxSizeMode));
				}
				if (this.sizeMode != value)
				{
					if (value == PictureBoxSizeMode.AutoSize)
					{
						this.AutoSize = true;
						base.SetStyle(ControlStyles.FixedWidth | ControlStyles.FixedHeight, true);
					}
					if (value != PictureBoxSizeMode.AutoSize)
					{
						this.AutoSize = false;
						base.SetStyle(ControlStyles.FixedWidth | ControlStyles.FixedHeight, false);
						this.savedSize = base.Size;
					}
					this.sizeMode = value;
					this.AdjustSize();
					base.Invalidate();
					this.OnSizeModeChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x1400023B RID: 571
		// (add) Token: 0x06002F65 RID: 12133 RVA: 0x000DAEE6 File Offset: 0x000D90E6
		// (remove) Token: 0x06002F66 RID: 12134 RVA: 0x000DAEF9 File Offset: 0x000D90F9
		[SRCategory("CatPropertyChanged")]
		[SRDescription("PictureBoxOnSizeModeChangedDescr")]
		public event EventHandler SizeModeChanged
		{
			add
			{
				base.Events.AddHandler(PictureBox.EVENT_SIZEMODECHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(PictureBox.EVENT_SIZEMODECHANGED, value);
			}
		}

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x06002F67 RID: 12135 RVA: 0x000AA365 File Offset: 0x000A8565
		// (set) Token: 0x06002F68 RID: 12136 RVA: 0x000AA36D File Offset: 0x000A856D
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new bool TabStop
		{
			get
			{
				return base.TabStop;
			}
			set
			{
				base.TabStop = value;
			}
		}

		// Token: 0x1400023C RID: 572
		// (add) Token: 0x06002F69 RID: 12137 RVA: 0x000AA376 File Offset: 0x000A8576
		// (remove) Token: 0x06002F6A RID: 12138 RVA: 0x000AA37F File Offset: 0x000A857F
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler TabStopChanged
		{
			add
			{
				base.TabStopChanged += value;
			}
			remove
			{
				base.TabStopChanged -= value;
			}
		}

		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x06002F6B RID: 12139 RVA: 0x000AA342 File Offset: 0x000A8542
		// (set) Token: 0x06002F6C RID: 12140 RVA: 0x000AA34A File Offset: 0x000A854A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new int TabIndex
		{
			get
			{
				return base.TabIndex;
			}
			set
			{
				base.TabIndex = value;
			}
		}

		// Token: 0x1400023D RID: 573
		// (add) Token: 0x06002F6D RID: 12141 RVA: 0x000AA353 File Offset: 0x000A8553
		// (remove) Token: 0x06002F6E RID: 12142 RVA: 0x000AA35C File Offset: 0x000A855C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler TabIndexChanged
		{
			add
			{
				base.TabIndexChanged += value;
			}
			remove
			{
				base.TabIndexChanged -= value;
			}
		}

		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x06002F6F RID: 12143 RVA: 0x0001C085 File Offset: 0x0001A285
		// (set) Token: 0x06002F70 RID: 12144 RVA: 0x0001C08D File Offset: 0x0001A28D
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Bindable(false)]
		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				base.Text = value;
			}
		}

		// Token: 0x1400023E RID: 574
		// (add) Token: 0x06002F71 RID: 12145 RVA: 0x0003E685 File Offset: 0x0003C885
		// (remove) Token: 0x06002F72 RID: 12146 RVA: 0x0003E68E File Offset: 0x0003C88E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler TextChanged
		{
			add
			{
				base.TextChanged += value;
			}
			remove
			{
				base.TextChanged -= value;
			}
		}

		// Token: 0x1400023F RID: 575
		// (add) Token: 0x06002F73 RID: 12147 RVA: 0x000DAF0C File Offset: 0x000D910C
		// (remove) Token: 0x06002F74 RID: 12148 RVA: 0x000DAF15 File Offset: 0x000D9115
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler Enter
		{
			add
			{
				base.Enter += value;
			}
			remove
			{
				base.Enter -= value;
			}
		}

		// Token: 0x14000240 RID: 576
		// (add) Token: 0x06002F75 RID: 12149 RVA: 0x000B10DC File Offset: 0x000AF2DC
		// (remove) Token: 0x06002F76 RID: 12150 RVA: 0x000B10E5 File Offset: 0x000AF2E5
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event KeyEventHandler KeyUp
		{
			add
			{
				base.KeyUp += value;
			}
			remove
			{
				base.KeyUp -= value;
			}
		}

		// Token: 0x14000241 RID: 577
		// (add) Token: 0x06002F77 RID: 12151 RVA: 0x000B10EE File Offset: 0x000AF2EE
		// (remove) Token: 0x06002F78 RID: 12152 RVA: 0x000B10F7 File Offset: 0x000AF2F7
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event KeyEventHandler KeyDown
		{
			add
			{
				base.KeyDown += value;
			}
			remove
			{
				base.KeyDown -= value;
			}
		}

		// Token: 0x14000242 RID: 578
		// (add) Token: 0x06002F79 RID: 12153 RVA: 0x000B1100 File Offset: 0x000AF300
		// (remove) Token: 0x06002F7A RID: 12154 RVA: 0x000B1109 File Offset: 0x000AF309
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event KeyPressEventHandler KeyPress
		{
			add
			{
				base.KeyPress += value;
			}
			remove
			{
				base.KeyPress -= value;
			}
		}

		// Token: 0x14000243 RID: 579
		// (add) Token: 0x06002F7B RID: 12155 RVA: 0x000DAF1E File Offset: 0x000D911E
		// (remove) Token: 0x06002F7C RID: 12156 RVA: 0x000DAF27 File Offset: 0x000D9127
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler Leave
		{
			add
			{
				base.Leave += value;
			}
			remove
			{
				base.Leave -= value;
			}
		}

		// Token: 0x06002F7D RID: 12157 RVA: 0x000DAF30 File Offset: 0x000D9130
		private void AdjustSize()
		{
			if (this.sizeMode == PictureBoxSizeMode.AutoSize)
			{
				base.Size = base.PreferredSize;
				return;
			}
			base.Size = this.savedSize;
		}

		// Token: 0x06002F7E RID: 12158 RVA: 0x000DAF54 File Offset: 0x000D9154
		private void Animate()
		{
			this.Animate(!base.DesignMode && base.Visible && base.Enabled && this.ParentInternal != null);
		}

		// Token: 0x06002F7F RID: 12159 RVA: 0x000DAF80 File Offset: 0x000D9180
		private void StopAnimate()
		{
			this.Animate(false);
		}

		// Token: 0x06002F80 RID: 12160 RVA: 0x000DAF8C File Offset: 0x000D918C
		private void Animate(bool animate)
		{
			if (animate != this.currentlyAnimating)
			{
				if (animate)
				{
					if (this.image != null)
					{
						ImageAnimator.Animate(this.image, new EventHandler(this.OnFrameChanged));
						this.currentlyAnimating = animate;
						return;
					}
				}
				else if (this.image != null)
				{
					ImageAnimator.StopAnimate(this.image, new EventHandler(this.OnFrameChanged));
					this.currentlyAnimating = animate;
				}
			}
		}

		// Token: 0x06002F81 RID: 12161 RVA: 0x000DAFF2 File Offset: 0x000D91F2
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.StopAnimate();
			}
			this.DisposeImageStream();
			base.Dispose(disposing);
		}

		// Token: 0x06002F82 RID: 12162 RVA: 0x000DB00A File Offset: 0x000D920A
		private void DisposeImageStream()
		{
			if (this.localImageStreamReader != null)
			{
				this.localImageStreamReader.Dispose();
				this.localImageStreamReader = null;
			}
			if (this.uriImageStream != null)
			{
				this.uriImageStream.Dispose();
				this.localImageStreamReader = null;
			}
		}

		// Token: 0x06002F83 RID: 12163 RVA: 0x000DB040 File Offset: 0x000D9240
		internal override Size GetPreferredSizeCore(Size proposedSize)
		{
			if (this.image == null)
			{
				return CommonProperties.GetSpecifiedBounds(this).Size;
			}
			Size sz = this.SizeFromClientSize(Size.Empty) + base.Padding.Size;
			return this.image.Size + sz;
		}

		// Token: 0x06002F84 RID: 12164 RVA: 0x000DB094 File Offset: 0x000D9294
		protected override void OnEnabledChanged(EventArgs e)
		{
			base.OnEnabledChanged(e);
			this.Animate();
		}

		// Token: 0x06002F85 RID: 12165 RVA: 0x000DB0A4 File Offset: 0x000D92A4
		private void OnFrameChanged(object o, EventArgs e)
		{
			if (base.Disposing || base.IsDisposed)
			{
				return;
			}
			if (base.InvokeRequired && base.IsHandleCreated)
			{
				object obj = this.internalSyncObject;
				lock (obj)
				{
					if (this.handleValid)
					{
						base.BeginInvoke(new EventHandler(this.OnFrameChanged), new object[]
						{
							o,
							e
						});
					}
					return;
				}
			}
			base.Invalidate();
		}

		// Token: 0x06002F86 RID: 12166 RVA: 0x000DB130 File Offset: 0x000D9330
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override void OnHandleDestroyed(EventArgs e)
		{
			object obj = this.internalSyncObject;
			lock (obj)
			{
				this.handleValid = false;
			}
			base.OnHandleDestroyed(e);
		}

		// Token: 0x06002F87 RID: 12167 RVA: 0x000DB178 File Offset: 0x000D9378
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override void OnHandleCreated(EventArgs e)
		{
			object obj = this.internalSyncObject;
			lock (obj)
			{
				this.handleValid = true;
			}
			base.OnHandleCreated(e);
		}

		// Token: 0x06002F88 RID: 12168 RVA: 0x000DB1C0 File Offset: 0x000D93C0
		protected virtual void OnLoadCompleted(AsyncCompletedEventArgs e)
		{
			AsyncCompletedEventHandler asyncCompletedEventHandler = (AsyncCompletedEventHandler)base.Events[PictureBox.loadCompletedKey];
			if (asyncCompletedEventHandler != null)
			{
				asyncCompletedEventHandler(this, e);
			}
		}

		// Token: 0x06002F89 RID: 12169 RVA: 0x000DB1F0 File Offset: 0x000D93F0
		protected virtual void OnLoadProgressChanged(ProgressChangedEventArgs e)
		{
			ProgressChangedEventHandler progressChangedEventHandler = (ProgressChangedEventHandler)base.Events[PictureBox.loadProgressChangedKey];
			if (progressChangedEventHandler != null)
			{
				progressChangedEventHandler(this, e);
			}
		}

		// Token: 0x06002F8A RID: 12170 RVA: 0x000DB220 File Offset: 0x000D9420
		protected override void OnPaint(PaintEventArgs pe)
		{
			if (this.pictureBoxState[32])
			{
				try
				{
					if (this.WaitOnLoad)
					{
						this.Load();
					}
					else
					{
						this.LoadAsync();
					}
				}
				catch (Exception ex)
				{
					if (ClientUtils.IsCriticalException(ex))
					{
						throw;
					}
					this.image = this.ErrorImage;
				}
			}
			if (this.image != null)
			{
				this.Animate();
				ImageAnimator.UpdateFrames(this.Image);
				Rectangle rect = (this.imageInstallationType == PictureBox.ImageInstallationType.ErrorOrInitial) ? this.ImageRectangleFromSizeMode(PictureBoxSizeMode.CenterImage) : this.ImageRectangle;
				pe.Graphics.DrawImage(this.image, rect);
			}
			base.OnPaint(pe);
		}

		// Token: 0x06002F8B RID: 12171 RVA: 0x000DB2C8 File Offset: 0x000D94C8
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			this.Animate();
		}

		// Token: 0x06002F8C RID: 12172 RVA: 0x000DB2D7 File Offset: 0x000D94D7
		protected override void OnParentChanged(EventArgs e)
		{
			base.OnParentChanged(e);
			this.Animate();
		}

		// Token: 0x06002F8D RID: 12173 RVA: 0x000DB2E6 File Offset: 0x000D94E6
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			if (this.sizeMode == PictureBoxSizeMode.Zoom || this.sizeMode == PictureBoxSizeMode.StretchImage || this.sizeMode == PictureBoxSizeMode.CenterImage || this.BackgroundImage != null)
			{
				base.Invalidate();
			}
			this.savedSize = base.Size;
		}

		// Token: 0x06002F8E RID: 12174 RVA: 0x000DB324 File Offset: 0x000D9524
		protected virtual void OnSizeModeChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[PictureBox.EVENT_SIZEMODECHANGED] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06002F8F RID: 12175 RVA: 0x000DB354 File Offset: 0x000D9554
		public override string ToString()
		{
			string str = base.ToString();
			return str + ", SizeMode: " + this.sizeMode.ToString("G");
		}

		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x06002F90 RID: 12176 RVA: 0x000DB388 File Offset: 0x000D9588
		// (set) Token: 0x06002F91 RID: 12177 RVA: 0x000DB397 File Offset: 0x000D9597
		[SRCategory("CatAsynchronous")]
		[Localizable(true)]
		[DefaultValue(false)]
		[SRDescription("PictureBoxWaitOnLoadDescr")]
		public bool WaitOnLoad
		{
			get
			{
				return this.pictureBoxState[16];
			}
			set
			{
				this.pictureBoxState[16] = value;
			}
		}

		// Token: 0x06002F92 RID: 12178 RVA: 0x000DB3A7 File Offset: 0x000D95A7
		void ISupportInitialize.BeginInit()
		{
			this.pictureBoxState[64] = true;
		}

		// Token: 0x06002F93 RID: 12179 RVA: 0x000DB3B7 File Offset: 0x000D95B7
		void ISupportInitialize.EndInit()
		{
			if (this.ImageLocation != null && this.ImageLocation.Length != 0 && this.WaitOnLoad)
			{
				this.Load();
			}
			this.pictureBoxState[64] = false;
		}

		// Token: 0x04001D5A RID: 7514
		private BorderStyle borderStyle;

		// Token: 0x04001D5B RID: 7515
		private Image image;

		// Token: 0x04001D5C RID: 7516
		private PictureBoxSizeMode sizeMode;

		// Token: 0x04001D5D RID: 7517
		private Size savedSize;

		// Token: 0x04001D5E RID: 7518
		private bool currentlyAnimating;

		// Token: 0x04001D5F RID: 7519
		private AsyncOperation currentAsyncLoadOperation;

		// Token: 0x04001D60 RID: 7520
		private string imageLocation;

		// Token: 0x04001D61 RID: 7521
		private Image initialImage;

		// Token: 0x04001D62 RID: 7522
		private Image errorImage;

		// Token: 0x04001D63 RID: 7523
		private int contentLength;

		// Token: 0x04001D64 RID: 7524
		private int totalBytesRead;

		// Token: 0x04001D65 RID: 7525
		private MemoryStream tempDownloadStream;

		// Token: 0x04001D66 RID: 7526
		private const int readBlockSize = 4096;

		// Token: 0x04001D67 RID: 7527
		private byte[] readBuffer;

		// Token: 0x04001D68 RID: 7528
		private PictureBox.ImageInstallationType imageInstallationType;

		// Token: 0x04001D69 RID: 7529
		private SendOrPostCallback loadCompletedDelegate;

		// Token: 0x04001D6A RID: 7530
		private SendOrPostCallback loadProgressDelegate;

		// Token: 0x04001D6B RID: 7531
		private bool handleValid;

		// Token: 0x04001D6C RID: 7532
		private object internalSyncObject = new object();

		// Token: 0x04001D6D RID: 7533
		private Image defaultInitialImage;

		// Token: 0x04001D6E RID: 7534
		private Image defaultErrorImage;

		// Token: 0x04001D6F RID: 7535
		[ThreadStatic]
		private static Image defaultInitialImageForThread = null;

		// Token: 0x04001D70 RID: 7536
		[ThreadStatic]
		private static Image defaultErrorImageForThread = null;

		// Token: 0x04001D71 RID: 7537
		private static readonly object defaultInitialImageKey = new object();

		// Token: 0x04001D72 RID: 7538
		private static readonly object defaultErrorImageKey = new object();

		// Token: 0x04001D73 RID: 7539
		private static readonly object loadCompletedKey = new object();

		// Token: 0x04001D74 RID: 7540
		private static readonly object loadProgressChangedKey = new object();

		// Token: 0x04001D75 RID: 7541
		private const int PICTUREBOXSTATE_asyncOperationInProgress = 1;

		// Token: 0x04001D76 RID: 7542
		private const int PICTUREBOXSTATE_cancellationPending = 2;

		// Token: 0x04001D77 RID: 7543
		private const int PICTUREBOXSTATE_useDefaultInitialImage = 4;

		// Token: 0x04001D78 RID: 7544
		private const int PICTUREBOXSTATE_useDefaultErrorImage = 8;

		// Token: 0x04001D79 RID: 7545
		private const int PICTUREBOXSTATE_waitOnLoad = 16;

		// Token: 0x04001D7A RID: 7546
		private const int PICTUREBOXSTATE_needToLoadImageLocation = 32;

		// Token: 0x04001D7B RID: 7547
		private const int PICTUREBOXSTATE_inInitialization = 64;

		// Token: 0x04001D7C RID: 7548
		private BitVector32 pictureBoxState;

		// Token: 0x04001D7D RID: 7549
		private StreamReader localImageStreamReader;

		// Token: 0x04001D7E RID: 7550
		private Stream uriImageStream;

		// Token: 0x04001D7F RID: 7551
		private static readonly object EVENT_SIZEMODECHANGED = new object();

		// Token: 0x020006FE RID: 1790
		private enum ImageInstallationType
		{
			// Token: 0x04004042 RID: 16450
			DirectlySpecified,
			// Token: 0x04004043 RID: 16451
			ErrorOrInitial,
			// Token: 0x04004044 RID: 16452
			FromUrl
		}
	}
}
