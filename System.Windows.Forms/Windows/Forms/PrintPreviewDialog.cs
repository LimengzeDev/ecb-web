using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x0200043F RID: 1087
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[Designer("System.ComponentModel.Design.ComponentDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DesignTimeVisible(true)]
	[DefaultProperty("Document")]
	[ToolboxItemFilter("System.Windows.Forms.Control.TopLevel")]
	[ToolboxItem(true)]
	[SRDescription("DescriptionPrintPreviewDialog")]
	public partial class PrintPreviewDialog : Form
	{
		// Token: 0x06004BD0 RID: 19408 RVA: 0x0013913C File Offset: 0x0013733C
		public PrintPreviewDialog()
		{
			base.AutoScaleBaseSize = new Size(5, 13);
			this.previewControl = new PrintPreviewControl();
			this.imageList = new ImageList();
			Bitmap bitmap = new Bitmap(typeof(PrintPreviewDialog), "PrintPreviewStrip.bmp");
			bitmap.MakeTransparent();
			this.imageList.Images.AddStrip(bitmap);
			this.InitForm();
		}

		// Token: 0x1700129A RID: 4762
		// (get) Token: 0x06004BD1 RID: 19409 RVA: 0x001391A6 File Offset: 0x001373A6
		// (set) Token: 0x06004BD2 RID: 19410 RVA: 0x001391AE File Offset: 0x001373AE
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new IButtonControl AcceptButton
		{
			get
			{
				return base.AcceptButton;
			}
			set
			{
				base.AcceptButton = value;
			}
		}

		// Token: 0x1700129B RID: 4763
		// (get) Token: 0x06004BD3 RID: 19411 RVA: 0x001391B7 File Offset: 0x001373B7
		// (set) Token: 0x06004BD4 RID: 19412 RVA: 0x001391BF File Offset: 0x001373BF
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new bool AutoScale
		{
			get
			{
				return base.AutoScale;
			}
			set
			{
				base.AutoScale = value;
			}
		}

		// Token: 0x1700129C RID: 4764
		// (get) Token: 0x06004BD5 RID: 19413 RVA: 0x001391C8 File Offset: 0x001373C8
		// (set) Token: 0x06004BD6 RID: 19414 RVA: 0x001391D0 File Offset: 0x001373D0
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool AutoScroll
		{
			get
			{
				return base.AutoScroll;
			}
			set
			{
				base.AutoScroll = value;
			}
		}

		// Token: 0x1700129D RID: 4765
		// (get) Token: 0x06004BD7 RID: 19415 RVA: 0x00102886 File Offset: 0x00100A86
		// (set) Token: 0x06004BD8 RID: 19416 RVA: 0x0010288E File Offset: 0x00100A8E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override bool AutoSize
		{
			get
			{
				return base.AutoSize;
			}
			set
			{
				base.AutoSize = value;
			}
		}

		// Token: 0x140003EE RID: 1006
		// (add) Token: 0x06004BD9 RID: 19417 RVA: 0x00102897 File Offset: 0x00100A97
		// (remove) Token: 0x06004BDA RID: 19418 RVA: 0x001028A0 File Offset: 0x00100AA0
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler AutoSizeChanged
		{
			add
			{
				base.AutoSizeChanged += value;
			}
			remove
			{
				base.AutoSizeChanged -= value;
			}
		}

		// Token: 0x1700129E RID: 4766
		// (get) Token: 0x06004BDB RID: 19419 RVA: 0x001391D9 File Offset: 0x001373D9
		// (set) Token: 0x06004BDC RID: 19420 RVA: 0x001391E1 File Offset: 0x001373E1
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override AutoValidate AutoValidate
		{
			get
			{
				return base.AutoValidate;
			}
			set
			{
				base.AutoValidate = value;
			}
		}

		// Token: 0x140003EF RID: 1007
		// (add) Token: 0x06004BDD RID: 19421 RVA: 0x001391EA File Offset: 0x001373EA
		// (remove) Token: 0x06004BDE RID: 19422 RVA: 0x001391F3 File Offset: 0x001373F3
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler AutoValidateChanged
		{
			add
			{
				base.AutoValidateChanged += value;
			}
			remove
			{
				base.AutoValidateChanged -= value;
			}
		}

		// Token: 0x1700129F RID: 4767
		// (get) Token: 0x06004BDF RID: 19423 RVA: 0x001391FC File Offset: 0x001373FC
		// (set) Token: 0x06004BE0 RID: 19424 RVA: 0x00139204 File Offset: 0x00137404
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Color BackColor
		{
			get
			{
				return base.BackColor;
			}
			set
			{
				base.BackColor = value;
			}
		}

		// Token: 0x140003F0 RID: 1008
		// (add) Token: 0x06004BE1 RID: 19425 RVA: 0x00050CCA File Offset: 0x0004EECA
		// (remove) Token: 0x06004BE2 RID: 19426 RVA: 0x00050CD3 File Offset: 0x0004EED3
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler BackColorChanged
		{
			add
			{
				base.BackColorChanged += value;
			}
			remove
			{
				base.BackColorChanged -= value;
			}
		}

		// Token: 0x170012A0 RID: 4768
		// (get) Token: 0x06004BE3 RID: 19427 RVA: 0x0013920D File Offset: 0x0013740D
		// (set) Token: 0x06004BE4 RID: 19428 RVA: 0x00139215 File Offset: 0x00137415
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new IButtonControl CancelButton
		{
			get
			{
				return base.CancelButton;
			}
			set
			{
				base.CancelButton = value;
			}
		}

		// Token: 0x170012A1 RID: 4769
		// (get) Token: 0x06004BE5 RID: 19429 RVA: 0x0013921E File Offset: 0x0013741E
		// (set) Token: 0x06004BE6 RID: 19430 RVA: 0x00139226 File Offset: 0x00137426
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new bool ControlBox
		{
			get
			{
				return base.ControlBox;
			}
			set
			{
				base.ControlBox = value;
			}
		}

		// Token: 0x170012A2 RID: 4770
		// (get) Token: 0x06004BE7 RID: 19431 RVA: 0x0010C3B2 File Offset: 0x0010A5B2
		// (set) Token: 0x06004BE8 RID: 19432 RVA: 0x0010C3BA File Offset: 0x0010A5BA
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override ContextMenuStrip ContextMenuStrip
		{
			get
			{
				return base.ContextMenuStrip;
			}
			set
			{
				base.ContextMenuStrip = value;
			}
		}

		// Token: 0x140003F1 RID: 1009
		// (add) Token: 0x06004BE9 RID: 19433 RVA: 0x0010C3C3 File Offset: 0x0010A5C3
		// (remove) Token: 0x06004BEA RID: 19434 RVA: 0x0010C3CC File Offset: 0x0010A5CC
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler ContextMenuStripChanged
		{
			add
			{
				base.ContextMenuStripChanged += value;
			}
			remove
			{
				base.ContextMenuStripChanged -= value;
			}
		}

		// Token: 0x170012A3 RID: 4771
		// (get) Token: 0x06004BEB RID: 19435 RVA: 0x0013922F File Offset: 0x0013742F
		// (set) Token: 0x06004BEC RID: 19436 RVA: 0x00139237 File Offset: 0x00137437
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new FormBorderStyle FormBorderStyle
		{
			get
			{
				return base.FormBorderStyle;
			}
			set
			{
				base.FormBorderStyle = value;
			}
		}

		// Token: 0x170012A4 RID: 4772
		// (get) Token: 0x06004BED RID: 19437 RVA: 0x00139240 File Offset: 0x00137440
		// (set) Token: 0x06004BEE RID: 19438 RVA: 0x00139248 File Offset: 0x00137448
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new bool HelpButton
		{
			get
			{
				return base.HelpButton;
			}
			set
			{
				base.HelpButton = value;
			}
		}

		// Token: 0x170012A5 RID: 4773
		// (get) Token: 0x06004BEF RID: 19439 RVA: 0x00139251 File Offset: 0x00137451
		// (set) Token: 0x06004BF0 RID: 19440 RVA: 0x00139259 File Offset: 0x00137459
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Icon Icon
		{
			get
			{
				return base.Icon;
			}
			set
			{
				base.Icon = value;
			}
		}

		// Token: 0x170012A6 RID: 4774
		// (get) Token: 0x06004BF1 RID: 19441 RVA: 0x00139262 File Offset: 0x00137462
		// (set) Token: 0x06004BF2 RID: 19442 RVA: 0x0013926A File Offset: 0x0013746A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new bool IsMdiContainer
		{
			get
			{
				return base.IsMdiContainer;
			}
			set
			{
				base.IsMdiContainer = value;
			}
		}

		// Token: 0x170012A7 RID: 4775
		// (get) Token: 0x06004BF3 RID: 19443 RVA: 0x00139273 File Offset: 0x00137473
		// (set) Token: 0x06004BF4 RID: 19444 RVA: 0x0013927B File Offset: 0x0013747B
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new bool KeyPreview
		{
			get
			{
				return base.KeyPreview;
			}
			set
			{
				base.KeyPreview = value;
			}
		}

		// Token: 0x170012A8 RID: 4776
		// (get) Token: 0x06004BF5 RID: 19445 RVA: 0x00139284 File Offset: 0x00137484
		// (set) Token: 0x06004BF6 RID: 19446 RVA: 0x0013928C File Offset: 0x0013748C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Size MaximumSize
		{
			get
			{
				return base.MaximumSize;
			}
			set
			{
				base.MaximumSize = value;
			}
		}

		// Token: 0x140003F2 RID: 1010
		// (add) Token: 0x06004BF7 RID: 19447 RVA: 0x00139295 File Offset: 0x00137495
		// (remove) Token: 0x06004BF8 RID: 19448 RVA: 0x0013929E File Offset: 0x0013749E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler MaximumSizeChanged
		{
			add
			{
				base.MaximumSizeChanged += value;
			}
			remove
			{
				base.MaximumSizeChanged -= value;
			}
		}

		// Token: 0x170012A9 RID: 4777
		// (get) Token: 0x06004BF9 RID: 19449 RVA: 0x001392A7 File Offset: 0x001374A7
		// (set) Token: 0x06004BFA RID: 19450 RVA: 0x001392AF File Offset: 0x001374AF
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new bool MaximizeBox
		{
			get
			{
				return base.MaximizeBox;
			}
			set
			{
				base.MaximizeBox = value;
			}
		}

		// Token: 0x170012AA RID: 4778
		// (get) Token: 0x06004BFB RID: 19451 RVA: 0x001392B8 File Offset: 0x001374B8
		// (set) Token: 0x06004BFC RID: 19452 RVA: 0x001392C0 File Offset: 0x001374C0
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Padding Margin
		{
			get
			{
				return base.Margin;
			}
			set
			{
				base.Margin = value;
			}
		}

		// Token: 0x140003F3 RID: 1011
		// (add) Token: 0x06004BFD RID: 19453 RVA: 0x001392C9 File Offset: 0x001374C9
		// (remove) Token: 0x06004BFE RID: 19454 RVA: 0x001392D2 File Offset: 0x001374D2
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler MarginChanged
		{
			add
			{
				base.MarginChanged += value;
			}
			remove
			{
				base.MarginChanged -= value;
			}
		}

		// Token: 0x170012AB RID: 4779
		// (get) Token: 0x06004BFF RID: 19455 RVA: 0x001392DB File Offset: 0x001374DB
		// (set) Token: 0x06004C00 RID: 19456 RVA: 0x001392E3 File Offset: 0x001374E3
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new MainMenu Menu
		{
			get
			{
				return base.Menu;
			}
			set
			{
				base.Menu = value;
			}
		}

		// Token: 0x170012AC RID: 4780
		// (get) Token: 0x06004C01 RID: 19457 RVA: 0x001392EC File Offset: 0x001374EC
		// (set) Token: 0x06004C02 RID: 19458 RVA: 0x001392F4 File Offset: 0x001374F4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Size MinimumSize
		{
			get
			{
				return base.MinimumSize;
			}
			set
			{
				base.MinimumSize = value;
			}
		}

		// Token: 0x140003F4 RID: 1012
		// (add) Token: 0x06004C03 RID: 19459 RVA: 0x001392FD File Offset: 0x001374FD
		// (remove) Token: 0x06004C04 RID: 19460 RVA: 0x00139306 File Offset: 0x00137506
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler MinimumSizeChanged
		{
			add
			{
				base.MinimumSizeChanged += value;
			}
			remove
			{
				base.MinimumSizeChanged -= value;
			}
		}

		// Token: 0x170012AD RID: 4781
		// (get) Token: 0x06004C05 RID: 19461 RVA: 0x0002057A File Offset: 0x0001E77A
		// (set) Token: 0x06004C06 RID: 19462 RVA: 0x00020582 File Offset: 0x0001E782
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Padding Padding
		{
			get
			{
				return base.Padding;
			}
			set
			{
				base.Padding = value;
			}
		}

		// Token: 0x140003F5 RID: 1013
		// (add) Token: 0x06004C07 RID: 19463 RVA: 0x0002058B File Offset: 0x0001E78B
		// (remove) Token: 0x06004C08 RID: 19464 RVA: 0x00020594 File Offset: 0x0001E794
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler PaddingChanged
		{
			add
			{
				base.PaddingChanged += value;
			}
			remove
			{
				base.PaddingChanged -= value;
			}
		}

		// Token: 0x170012AE RID: 4782
		// (get) Token: 0x06004C09 RID: 19465 RVA: 0x0013930F File Offset: 0x0013750F
		// (set) Token: 0x06004C0A RID: 19466 RVA: 0x00139317 File Offset: 0x00137517
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Size Size
		{
			get
			{
				return base.Size;
			}
			set
			{
				base.Size = value;
			}
		}

		// Token: 0x140003F6 RID: 1014
		// (add) Token: 0x06004C0B RID: 19467 RVA: 0x00139320 File Offset: 0x00137520
		// (remove) Token: 0x06004C0C RID: 19468 RVA: 0x00139329 File Offset: 0x00137529
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler SizeChanged
		{
			add
			{
				base.SizeChanged += value;
			}
			remove
			{
				base.SizeChanged -= value;
			}
		}

		// Token: 0x170012AF RID: 4783
		// (get) Token: 0x06004C0D RID: 19469 RVA: 0x00139332 File Offset: 0x00137532
		// (set) Token: 0x06004C0E RID: 19470 RVA: 0x0013933A File Offset: 0x0013753A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new FormStartPosition StartPosition
		{
			get
			{
				return base.StartPosition;
			}
			set
			{
				base.StartPosition = value;
			}
		}

		// Token: 0x170012B0 RID: 4784
		// (get) Token: 0x06004C0F RID: 19471 RVA: 0x00139343 File Offset: 0x00137543
		// (set) Token: 0x06004C10 RID: 19472 RVA: 0x0013934B File Offset: 0x0013754B
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new bool TopMost
		{
			get
			{
				return base.TopMost;
			}
			set
			{
				base.TopMost = value;
			}
		}

		// Token: 0x170012B1 RID: 4785
		// (get) Token: 0x06004C11 RID: 19473 RVA: 0x00139354 File Offset: 0x00137554
		// (set) Token: 0x06004C12 RID: 19474 RVA: 0x0013935C File Offset: 0x0013755C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Color TransparencyKey
		{
			get
			{
				return base.TransparencyKey;
			}
			set
			{
				base.TransparencyKey = value;
			}
		}

		// Token: 0x170012B2 RID: 4786
		// (get) Token: 0x06004C13 RID: 19475 RVA: 0x00134E4B File Offset: 0x0013304B
		// (set) Token: 0x06004C14 RID: 19476 RVA: 0x00139365 File Offset: 0x00137565
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new bool UseWaitCursor
		{
			get
			{
				return base.UseWaitCursor;
			}
			set
			{
				base.UseWaitCursor = value;
			}
		}

		// Token: 0x170012B3 RID: 4787
		// (get) Token: 0x06004C15 RID: 19477 RVA: 0x0013936E File Offset: 0x0013756E
		// (set) Token: 0x06004C16 RID: 19478 RVA: 0x00139376 File Offset: 0x00137576
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new FormWindowState WindowState
		{
			get
			{
				return base.WindowState;
			}
			set
			{
				base.WindowState = value;
			}
		}

		// Token: 0x170012B4 RID: 4788
		// (get) Token: 0x06004C17 RID: 19479 RVA: 0x0013937F File Offset: 0x0013757F
		// (set) Token: 0x06004C18 RID: 19480 RVA: 0x00139387 File Offset: 0x00137587
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new AccessibleRole AccessibleRole
		{
			get
			{
				return base.AccessibleRole;
			}
			set
			{
				base.AccessibleRole = value;
			}
		}

		// Token: 0x170012B5 RID: 4789
		// (get) Token: 0x06004C19 RID: 19481 RVA: 0x00139390 File Offset: 0x00137590
		// (set) Token: 0x06004C1A RID: 19482 RVA: 0x00139398 File Offset: 0x00137598
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new string AccessibleDescription
		{
			get
			{
				return base.AccessibleDescription;
			}
			set
			{
				base.AccessibleDescription = value;
			}
		}

		// Token: 0x170012B6 RID: 4790
		// (get) Token: 0x06004C1B RID: 19483 RVA: 0x001393A1 File Offset: 0x001375A1
		// (set) Token: 0x06004C1C RID: 19484 RVA: 0x001393A9 File Offset: 0x001375A9
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new string AccessibleName
		{
			get
			{
				return base.AccessibleName;
			}
			set
			{
				base.AccessibleName = value;
			}
		}

		// Token: 0x170012B7 RID: 4791
		// (get) Token: 0x06004C1D RID: 19485 RVA: 0x000DA4AB File Offset: 0x000D86AB
		// (set) Token: 0x06004C1E RID: 19486 RVA: 0x000DA4B3 File Offset: 0x000D86B3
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

		// Token: 0x140003F7 RID: 1015
		// (add) Token: 0x06004C1F RID: 19487 RVA: 0x000DA4BC File Offset: 0x000D86BC
		// (remove) Token: 0x06004C20 RID: 19488 RVA: 0x000DA4C5 File Offset: 0x000D86C5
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

		// Token: 0x170012B8 RID: 4792
		// (get) Token: 0x06004C21 RID: 19489 RVA: 0x001393B2 File Offset: 0x001375B2
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new ControlBindingsCollection DataBindings
		{
			get
			{
				return base.DataBindings;
			}
		}

		// Token: 0x170012B9 RID: 4793
		// (get) Token: 0x06004C22 RID: 19490 RVA: 0x001393BA File Offset: 0x001375BA
		protected override Size DefaultMinimumSize
		{
			get
			{
				return new Size(375, 250);
			}
		}

		// Token: 0x170012BA RID: 4794
		// (get) Token: 0x06004C23 RID: 19491 RVA: 0x00012140 File Offset: 0x00010340
		// (set) Token: 0x06004C24 RID: 19492 RVA: 0x00012148 File Offset: 0x00010348
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new bool Enabled
		{
			get
			{
				return base.Enabled;
			}
			set
			{
				base.Enabled = value;
			}
		}

		// Token: 0x140003F8 RID: 1016
		// (add) Token: 0x06004C25 RID: 19493 RVA: 0x000FECFA File Offset: 0x000FCEFA
		// (remove) Token: 0x06004C26 RID: 19494 RVA: 0x000FED03 File Offset: 0x000FCF03
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler EnabledChanged
		{
			add
			{
				base.EnabledChanged += value;
			}
			remove
			{
				base.EnabledChanged -= value;
			}
		}

		// Token: 0x170012BB RID: 4795
		// (get) Token: 0x06004C27 RID: 19495 RVA: 0x001393CB File Offset: 0x001375CB
		// (set) Token: 0x06004C28 RID: 19496 RVA: 0x001393D3 File Offset: 0x001375D3
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Point Location
		{
			get
			{
				return base.Location;
			}
			set
			{
				base.Location = value;
			}
		}

		// Token: 0x140003F9 RID: 1017
		// (add) Token: 0x06004C29 RID: 19497 RVA: 0x000F793A File Offset: 0x000F5B3A
		// (remove) Token: 0x06004C2A RID: 19498 RVA: 0x000F7943 File Offset: 0x000F5B43
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler LocationChanged
		{
			add
			{
				base.LocationChanged += value;
			}
			remove
			{
				base.LocationChanged -= value;
			}
		}

		// Token: 0x170012BC RID: 4796
		// (get) Token: 0x06004C2B RID: 19499 RVA: 0x001393DC File Offset: 0x001375DC
		// (set) Token: 0x06004C2C RID: 19500 RVA: 0x001393E4 File Offset: 0x001375E4
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new object Tag
		{
			get
			{
				return base.Tag;
			}
			set
			{
				base.Tag = value;
			}
		}

		// Token: 0x170012BD RID: 4797
		// (get) Token: 0x06004C2D RID: 19501 RVA: 0x000B0E0D File Offset: 0x000AF00D
		// (set) Token: 0x06004C2E RID: 19502 RVA: 0x000B0E15 File Offset: 0x000AF015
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

		// Token: 0x170012BE RID: 4798
		// (get) Token: 0x06004C2F RID: 19503 RVA: 0x00012113 File Offset: 0x00010313
		// (set) Token: 0x06004C30 RID: 19504 RVA: 0x0001211B File Offset: 0x0001031B
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Cursor Cursor
		{
			get
			{
				return base.Cursor;
			}
			set
			{
				base.Cursor = value;
			}
		}

		// Token: 0x140003FA RID: 1018
		// (add) Token: 0x06004C31 RID: 19505 RVA: 0x0003E303 File Offset: 0x0003C503
		// (remove) Token: 0x06004C32 RID: 19506 RVA: 0x0003E30C File Offset: 0x0003C50C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler CursorChanged
		{
			add
			{
				base.CursorChanged += value;
			}
			remove
			{
				base.CursorChanged -= value;
			}
		}

		// Token: 0x170012BF RID: 4799
		// (get) Token: 0x06004C33 RID: 19507 RVA: 0x000120A2 File Offset: 0x000102A2
		// (set) Token: 0x06004C34 RID: 19508 RVA: 0x000120AA File Offset: 0x000102AA
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Image BackgroundImage
		{
			get
			{
				return base.BackgroundImage;
			}
			set
			{
				base.BackgroundImage = value;
			}
		}

		// Token: 0x140003FB RID: 1019
		// (add) Token: 0x06004C35 RID: 19509 RVA: 0x0001FE61 File Offset: 0x0001E061
		// (remove) Token: 0x06004C36 RID: 19510 RVA: 0x0001FE6A File Offset: 0x0001E06A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler BackgroundImageChanged
		{
			add
			{
				base.BackgroundImageChanged += value;
			}
			remove
			{
				base.BackgroundImageChanged -= value;
			}
		}

		// Token: 0x170012C0 RID: 4800
		// (get) Token: 0x06004C37 RID: 19511 RVA: 0x000120B3 File Offset: 0x000102B3
		// (set) Token: 0x06004C38 RID: 19512 RVA: 0x000120BB File Offset: 0x000102BB
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override ImageLayout BackgroundImageLayout
		{
			get
			{
				return base.BackgroundImageLayout;
			}
			set
			{
				base.BackgroundImageLayout = value;
			}
		}

		// Token: 0x140003FC RID: 1020
		// (add) Token: 0x06004C39 RID: 19513 RVA: 0x0001FE73 File Offset: 0x0001E073
		// (remove) Token: 0x06004C3A RID: 19514 RVA: 0x0001FE7C File Offset: 0x0001E07C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler BackgroundImageLayoutChanged
		{
			add
			{
				base.BackgroundImageLayoutChanged += value;
			}
			remove
			{
				base.BackgroundImageLayoutChanged -= value;
			}
		}

		// Token: 0x170012C1 RID: 4801
		// (get) Token: 0x06004C3B RID: 19515 RVA: 0x000120C4 File Offset: 0x000102C4
		// (set) Token: 0x06004C3C RID: 19516 RVA: 0x000120CC File Offset: 0x000102CC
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

		// Token: 0x140003FD RID: 1021
		// (add) Token: 0x06004C3D RID: 19517 RVA: 0x0001C00C File Offset: 0x0001A20C
		// (remove) Token: 0x06004C3E RID: 19518 RVA: 0x0001C015 File Offset: 0x0001A215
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

		// Token: 0x170012C2 RID: 4802
		// (get) Token: 0x06004C3F RID: 19519 RVA: 0x000F3EF0 File Offset: 0x000F20F0
		// (set) Token: 0x06004C40 RID: 19520 RVA: 0x000F3EF8 File Offset: 0x000F20F8
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Size AutoScrollMargin
		{
			get
			{
				return base.AutoScrollMargin;
			}
			set
			{
				base.AutoScrollMargin = value;
			}
		}

		// Token: 0x170012C3 RID: 4803
		// (get) Token: 0x06004C41 RID: 19521 RVA: 0x000F3EDF File Offset: 0x000F20DF
		// (set) Token: 0x06004C42 RID: 19522 RVA: 0x000F3EE7 File Offset: 0x000F20E7
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Size AutoScrollMinSize
		{
			get
			{
				return base.AutoScrollMinSize;
			}
			set
			{
				base.AutoScrollMinSize = value;
			}
		}

		// Token: 0x170012C4 RID: 4804
		// (get) Token: 0x06004C43 RID: 19523 RVA: 0x000F77FC File Offset: 0x000F59FC
		// (set) Token: 0x06004C44 RID: 19524 RVA: 0x000F7804 File Offset: 0x000F5A04
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override AnchorStyles Anchor
		{
			get
			{
				return base.Anchor;
			}
			set
			{
				base.Anchor = value;
			}
		}

		// Token: 0x170012C5 RID: 4805
		// (get) Token: 0x06004C45 RID: 19525 RVA: 0x000F78D1 File Offset: 0x000F5AD1
		// (set) Token: 0x06004C46 RID: 19526 RVA: 0x000F78D9 File Offset: 0x000F5AD9
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new bool Visible
		{
			get
			{
				return base.Visible;
			}
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x140003FE RID: 1022
		// (add) Token: 0x06004C47 RID: 19527 RVA: 0x000F7916 File Offset: 0x000F5B16
		// (remove) Token: 0x06004C48 RID: 19528 RVA: 0x000F791F File Offset: 0x000F5B1F
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler VisibleChanged
		{
			add
			{
				base.VisibleChanged += value;
			}
			remove
			{
				base.VisibleChanged -= value;
			}
		}

		// Token: 0x170012C6 RID: 4806
		// (get) Token: 0x06004C49 RID: 19529 RVA: 0x00012162 File Offset: 0x00010362
		// (set) Token: 0x06004C4A RID: 19530 RVA: 0x0001216A File Offset: 0x0001036A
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

		// Token: 0x140003FF RID: 1023
		// (add) Token: 0x06004C4B RID: 19531 RVA: 0x000529B6 File Offset: 0x00050BB6
		// (remove) Token: 0x06004C4C RID: 19532 RVA: 0x000529BF File Offset: 0x00050BBF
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

		// Token: 0x170012C7 RID: 4807
		// (get) Token: 0x06004C4D RID: 19533 RVA: 0x000DADFF File Offset: 0x000D8FFF
		// (set) Token: 0x06004C4E RID: 19534 RVA: 0x000BDE89 File Offset: 0x000BC089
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

		// Token: 0x170012C8 RID: 4808
		// (get) Token: 0x06004C4F RID: 19535 RVA: 0x001393ED File Offset: 0x001375ED
		// (set) Token: 0x06004C50 RID: 19536 RVA: 0x001393F5 File Offset: 0x001375F5
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool RightToLeftLayout
		{
			get
			{
				return base.RightToLeftLayout;
			}
			set
			{
				base.RightToLeftLayout = value;
			}
		}

		// Token: 0x14000400 RID: 1024
		// (add) Token: 0x06004C51 RID: 19537 RVA: 0x000DAE07 File Offset: 0x000D9007
		// (remove) Token: 0x06004C52 RID: 19538 RVA: 0x000DAE10 File Offset: 0x000D9010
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

		// Token: 0x14000401 RID: 1025
		// (add) Token: 0x06004C53 RID: 19539 RVA: 0x001393FE File Offset: 0x001375FE
		// (remove) Token: 0x06004C54 RID: 19540 RVA: 0x00139407 File Offset: 0x00137607
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler RightToLeftLayoutChanged
		{
			add
			{
				base.RightToLeftLayoutChanged += value;
			}
			remove
			{
				base.RightToLeftLayoutChanged -= value;
			}
		}

		// Token: 0x170012C9 RID: 4809
		// (get) Token: 0x06004C55 RID: 19541 RVA: 0x00139410 File Offset: 0x00137610
		// (set) Token: 0x06004C56 RID: 19542 RVA: 0x00139418 File Offset: 0x00137618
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

		// Token: 0x14000402 RID: 1026
		// (add) Token: 0x06004C57 RID: 19543 RVA: 0x00139421 File Offset: 0x00137621
		// (remove) Token: 0x06004C58 RID: 19544 RVA: 0x0013942A File Offset: 0x0013762A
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

		// Token: 0x170012CA RID: 4810
		// (get) Token: 0x06004C59 RID: 19545 RVA: 0x00139433 File Offset: 0x00137633
		// (set) Token: 0x06004C5A RID: 19546 RVA: 0x0013943B File Offset: 0x0013763B
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x14000403 RID: 1027
		// (add) Token: 0x06004C5B RID: 19547 RVA: 0x0003E685 File Offset: 0x0003C885
		// (remove) Token: 0x06004C5C RID: 19548 RVA: 0x0003E68E File Offset: 0x0003C88E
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

		// Token: 0x170012CB RID: 4811
		// (get) Token: 0x06004C5D RID: 19549 RVA: 0x000F3FEE File Offset: 0x000F21EE
		// (set) Token: 0x06004C5E RID: 19550 RVA: 0x000F781E File Offset: 0x000F5A1E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override DockStyle Dock
		{
			get
			{
				return base.Dock;
			}
			set
			{
				base.Dock = value;
			}
		}

		// Token: 0x14000404 RID: 1028
		// (add) Token: 0x06004C5F RID: 19551 RVA: 0x000F7928 File Offset: 0x000F5B28
		// (remove) Token: 0x06004C60 RID: 19552 RVA: 0x000F7931 File Offset: 0x000F5B31
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler DockChanged
		{
			add
			{
				base.DockChanged += value;
			}
			remove
			{
				base.DockChanged -= value;
			}
		}

		// Token: 0x170012CC RID: 4812
		// (get) Token: 0x06004C61 RID: 19553 RVA: 0x00012151 File Offset: 0x00010351
		// (set) Token: 0x06004C62 RID: 19554 RVA: 0x00012159 File Offset: 0x00010359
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

		// Token: 0x14000405 RID: 1029
		// (add) Token: 0x06004C63 RID: 19555 RVA: 0x000529C8 File Offset: 0x00050BC8
		// (remove) Token: 0x06004C64 RID: 19556 RVA: 0x000529D1 File Offset: 0x00050BD1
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

		// Token: 0x170012CD RID: 4813
		// (get) Token: 0x06004C65 RID: 19557 RVA: 0x00012124 File Offset: 0x00010324
		// (set) Token: 0x06004C66 RID: 19558 RVA: 0x0001212C File Offset: 0x0001032C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override ContextMenu ContextMenu
		{
			get
			{
				return base.ContextMenu;
			}
			set
			{
				base.ContextMenu = value;
			}
		}

		// Token: 0x14000406 RID: 1030
		// (add) Token: 0x06004C67 RID: 19559 RVA: 0x0010C3A0 File Offset: 0x0010A5A0
		// (remove) Token: 0x06004C68 RID: 19560 RVA: 0x0010C3A9 File Offset: 0x0010A5A9
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler ContextMenuChanged
		{
			add
			{
				base.ContextMenuChanged += value;
			}
			remove
			{
				base.ContextMenuChanged -= value;
			}
		}

		// Token: 0x170012CE RID: 4814
		// (get) Token: 0x06004C69 RID: 19561 RVA: 0x000F7827 File Offset: 0x000F5A27
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new ScrollableControl.DockPaddingEdges DockPadding
		{
			get
			{
				return base.DockPadding;
			}
		}

		// Token: 0x170012CF RID: 4815
		// (get) Token: 0x06004C6A RID: 19562 RVA: 0x00139444 File Offset: 0x00137644
		// (set) Token: 0x06004C6B RID: 19563 RVA: 0x00139451 File Offset: 0x00137651
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("PrintPreviewAntiAliasDescr")]
		public bool UseAntiAlias
		{
			get
			{
				return this.PrintPreviewControl.UseAntiAlias;
			}
			set
			{
				this.PrintPreviewControl.UseAntiAlias = value;
			}
		}

		// Token: 0x170012D0 RID: 4816
		// (get) Token: 0x06004C6C RID: 19564 RVA: 0x0013945F File Offset: 0x0013765F
		// (set) Token: 0x06004C6D RID: 19565 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("This property has been deprecated. Use the AutoScaleDimensions property instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
		public override Size AutoScaleBaseSize
		{
			get
			{
				return base.AutoScaleBaseSize;
			}
			set
			{
			}
		}

		// Token: 0x170012D1 RID: 4817
		// (get) Token: 0x06004C6E RID: 19566 RVA: 0x00139467 File Offset: 0x00137667
		// (set) Token: 0x06004C6F RID: 19567 RVA: 0x00139474 File Offset: 0x00137674
		[SRCategory("CatBehavior")]
		[DefaultValue(null)]
		[SRDescription("PrintPreviewDocumentDescr")]
		public PrintDocument Document
		{
			get
			{
				return this.previewControl.Document;
			}
			set
			{
				this.previewControl.Document = value;
			}
		}

		// Token: 0x170012D2 RID: 4818
		// (get) Token: 0x06004C70 RID: 19568 RVA: 0x00139482 File Offset: 0x00137682
		// (set) Token: 0x06004C71 RID: 19569 RVA: 0x0013948A File Offset: 0x0013768A
		[Browsable(false)]
		[DefaultValue(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new bool MinimizeBox
		{
			get
			{
				return base.MinimizeBox;
			}
			set
			{
				base.MinimizeBox = value;
			}
		}

		// Token: 0x170012D3 RID: 4819
		// (get) Token: 0x06004C72 RID: 19570 RVA: 0x00139493 File Offset: 0x00137693
		[SRCategory("CatBehavior")]
		[SRDescription("PrintPreviewPrintPreviewControlDescr")]
		[Browsable(false)]
		public PrintPreviewControl PrintPreviewControl
		{
			get
			{
				return this.previewControl;
			}
		}

		// Token: 0x170012D4 RID: 4820
		// (get) Token: 0x06004C73 RID: 19571 RVA: 0x0013949B File Offset: 0x0013769B
		// (set) Token: 0x06004C74 RID: 19572 RVA: 0x001394A3 File Offset: 0x001376A3
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new double Opacity
		{
			get
			{
				return base.Opacity;
			}
			set
			{
				base.Opacity = value;
			}
		}

		// Token: 0x170012D5 RID: 4821
		// (get) Token: 0x06004C75 RID: 19573 RVA: 0x001394AC File Offset: 0x001376AC
		// (set) Token: 0x06004C76 RID: 19574 RVA: 0x001394B4 File Offset: 0x001376B4
		[Browsable(false)]
		[DefaultValue(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new bool ShowInTaskbar
		{
			get
			{
				return base.ShowInTaskbar;
			}
			set
			{
				base.ShowInTaskbar = value;
			}
		}

		// Token: 0x170012D6 RID: 4822
		// (get) Token: 0x06004C77 RID: 19575 RVA: 0x001394BD File Offset: 0x001376BD
		// (set) Token: 0x06004C78 RID: 19576 RVA: 0x001394C5 File Offset: 0x001376C5
		[Browsable(false)]
		[DefaultValue(SizeGripStyle.Hide)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new SizeGripStyle SizeGripStyle
		{
			get
			{
				return base.SizeGripStyle;
			}
			set
			{
				base.SizeGripStyle = value;
			}
		}

		// Token: 0x06004C79 RID: 19577 RVA: 0x001394D0 File Offset: 0x001376D0
		private void InitForm()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(PrintPreviewDialog));
			this.toolStrip1 = new ToolStrip();
			this.printToolStripButton = new ToolStripButton();
			this.zoomToolStripSplitButton = new ToolStripSplitButton();
			this.autoToolStripMenuItem = new ToolStripMenuItem();
			this.toolStripMenuItem1 = new ToolStripMenuItem();
			this.toolStripMenuItem2 = new ToolStripMenuItem();
			this.toolStripMenuItem3 = new ToolStripMenuItem();
			this.toolStripMenuItem4 = new ToolStripMenuItem();
			this.toolStripMenuItem5 = new ToolStripMenuItem();
			this.toolStripMenuItem6 = new ToolStripMenuItem();
			this.toolStripMenuItem7 = new ToolStripMenuItem();
			this.toolStripMenuItem8 = new ToolStripMenuItem();
			this.separatorToolStripSeparator = new ToolStripSeparator();
			this.onepageToolStripButton = new ToolStripButton();
			this.twopagesToolStripButton = new ToolStripButton();
			this.threepagesToolStripButton = new ToolStripButton();
			this.fourpagesToolStripButton = new ToolStripButton();
			this.sixpagesToolStripButton = new ToolStripButton();
			this.separatorToolStripSeparator1 = new ToolStripSeparator();
			this.closeToolStripButton = new ToolStripButton();
			this.pageCounter = new NumericUpDown();
			this.pageToolStripLabel = new ToolStripLabel();
			this.toolStrip1.SuspendLayout();
			((ISupportInitialize)this.pageCounter).BeginInit();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.toolStrip1, "toolStrip1");
			this.toolStrip1.Items.AddRange(new ToolStripItem[]
			{
				this.printToolStripButton,
				this.zoomToolStripSplitButton,
				this.separatorToolStripSeparator,
				this.onepageToolStripButton,
				this.twopagesToolStripButton,
				this.threepagesToolStripButton,
				this.fourpagesToolStripButton,
				this.sixpagesToolStripButton,
				this.separatorToolStripSeparator1,
				this.closeToolStripButton
			});
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.RenderMode = ToolStripRenderMode.System;
			this.toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
			this.printToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.printToolStripButton.Name = "printToolStripButton";
			componentResourceManager.ApplyResources(this.printToolStripButton, "printToolStripButton");
			this.zoomToolStripSplitButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.zoomToolStripSplitButton.DoubleClickEnabled = true;
			this.zoomToolStripSplitButton.DropDownItems.AddRange(new ToolStripItem[]
			{
				this.autoToolStripMenuItem,
				this.toolStripMenuItem1,
				this.toolStripMenuItem2,
				this.toolStripMenuItem3,
				this.toolStripMenuItem4,
				this.toolStripMenuItem5,
				this.toolStripMenuItem6,
				this.toolStripMenuItem7,
				this.toolStripMenuItem8
			});
			this.zoomToolStripSplitButton.Name = "zoomToolStripSplitButton";
			this.zoomToolStripSplitButton.SplitterWidth = 1;
			componentResourceManager.ApplyResources(this.zoomToolStripSplitButton, "zoomToolStripSplitButton");
			this.autoToolStripMenuItem.CheckOnClick = true;
			this.autoToolStripMenuItem.DoubleClickEnabled = true;
			this.autoToolStripMenuItem.Checked = true;
			this.autoToolStripMenuItem.Name = "autoToolStripMenuItem";
			componentResourceManager.ApplyResources(this.autoToolStripMenuItem, "autoToolStripMenuItem");
			this.toolStripMenuItem1.CheckOnClick = true;
			this.toolStripMenuItem1.DoubleClickEnabled = true;
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			componentResourceManager.ApplyResources(this.toolStripMenuItem1, "toolStripMenuItem1");
			this.toolStripMenuItem2.CheckOnClick = true;
			this.toolStripMenuItem2.DoubleClickEnabled = true;
			this.toolStripMenuItem2.Name = "toolStripMenuItem2";
			componentResourceManager.ApplyResources(this.toolStripMenuItem2, "toolStripMenuItem2");
			this.toolStripMenuItem3.CheckOnClick = true;
			this.toolStripMenuItem3.DoubleClickEnabled = true;
			this.toolStripMenuItem3.Name = "toolStripMenuItem3";
			componentResourceManager.ApplyResources(this.toolStripMenuItem3, "toolStripMenuItem3");
			this.toolStripMenuItem4.CheckOnClick = true;
			this.toolStripMenuItem4.DoubleClickEnabled = true;
			this.toolStripMenuItem4.Name = "toolStripMenuItem4";
			componentResourceManager.ApplyResources(this.toolStripMenuItem4, "toolStripMenuItem4");
			this.toolStripMenuItem5.CheckOnClick = true;
			this.toolStripMenuItem5.DoubleClickEnabled = true;
			this.toolStripMenuItem5.Name = "toolStripMenuItem5";
			componentResourceManager.ApplyResources(this.toolStripMenuItem5, "toolStripMenuItem5");
			this.toolStripMenuItem6.CheckOnClick = true;
			this.toolStripMenuItem6.DoubleClickEnabled = true;
			this.toolStripMenuItem6.Name = "toolStripMenuItem6";
			componentResourceManager.ApplyResources(this.toolStripMenuItem6, "toolStripMenuItem6");
			this.toolStripMenuItem7.CheckOnClick = true;
			this.toolStripMenuItem7.DoubleClickEnabled = true;
			this.toolStripMenuItem7.Name = "toolStripMenuItem7";
			componentResourceManager.ApplyResources(this.toolStripMenuItem7, "toolStripMenuItem7");
			this.toolStripMenuItem8.CheckOnClick = true;
			this.toolStripMenuItem8.DoubleClickEnabled = true;
			this.toolStripMenuItem8.Name = "toolStripMenuItem8";
			componentResourceManager.ApplyResources(this.toolStripMenuItem8, "toolStripMenuItem8");
			this.separatorToolStripSeparator.Name = "separatorToolStripSeparator";
			this.onepageToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.onepageToolStripButton.Name = "onepageToolStripButton";
			componentResourceManager.ApplyResources(this.onepageToolStripButton, "onepageToolStripButton");
			this.twopagesToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.twopagesToolStripButton.Name = "twopagesToolStripButton";
			componentResourceManager.ApplyResources(this.twopagesToolStripButton, "twopagesToolStripButton");
			this.threepagesToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.threepagesToolStripButton.Name = "threepagesToolStripButton";
			componentResourceManager.ApplyResources(this.threepagesToolStripButton, "threepagesToolStripButton");
			this.fourpagesToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.fourpagesToolStripButton.Name = "fourpagesToolStripButton";
			componentResourceManager.ApplyResources(this.fourpagesToolStripButton, "fourpagesToolStripButton");
			this.sixpagesToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.sixpagesToolStripButton.Name = "sixpagesToolStripButton";
			componentResourceManager.ApplyResources(this.sixpagesToolStripButton, "sixpagesToolStripButton");
			this.separatorToolStripSeparator1.Name = "separatorToolStripSeparator1";
			this.closeToolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
			this.closeToolStripButton.Name = "closeToolStripButton";
			componentResourceManager.ApplyResources(this.closeToolStripButton, "closeToolStripButton");
			componentResourceManager.ApplyResources(this.pageCounter, "pageCounter");
			this.pageCounter.Text = "1";
			this.pageCounter.TextAlign = HorizontalAlignment.Right;
			this.pageCounter.DecimalPlaces = 0;
			this.pageCounter.Minimum = new decimal(0.0);
			this.pageCounter.Maximum = new decimal(1000.0);
			this.pageCounter.ValueChanged += this.UpdownMove;
			this.pageCounter.Name = "pageCounter";
			this.pageToolStripLabel.Alignment = ToolStripItemAlignment.Right;
			this.pageToolStripLabel.Name = "pageToolStripLabel";
			componentResourceManager.ApplyResources(this.pageToolStripLabel, "pageToolStripLabel");
			this.previewControl.Size = new Size(792, 610);
			this.previewControl.Location = new Point(0, 43);
			this.previewControl.Dock = DockStyle.Fill;
			this.previewControl.StartPageChanged += this.previewControl_StartPageChanged;
			this.printToolStripButton.Click += this.OnprintToolStripButtonClick;
			this.autoToolStripMenuItem.Click += this.ZoomAuto;
			this.toolStripMenuItem1.Click += this.Zoom500;
			this.toolStripMenuItem2.Click += this.Zoom250;
			this.toolStripMenuItem3.Click += this.Zoom150;
			this.toolStripMenuItem4.Click += this.Zoom100;
			this.toolStripMenuItem5.Click += this.Zoom75;
			this.toolStripMenuItem6.Click += this.Zoom50;
			this.toolStripMenuItem7.Click += this.Zoom25;
			this.toolStripMenuItem8.Click += this.Zoom10;
			this.onepageToolStripButton.Click += this.OnonepageToolStripButtonClick;
			this.twopagesToolStripButton.Click += this.OntwopagesToolStripButtonClick;
			this.threepagesToolStripButton.Click += this.OnthreepagesToolStripButtonClick;
			this.fourpagesToolStripButton.Click += this.OnfourpagesToolStripButtonClick;
			this.sixpagesToolStripButton.Click += this.OnsixpagesToolStripButtonClick;
			this.closeToolStripButton.Click += this.OncloseToolStripButtonClick;
			this.closeToolStripButton.Paint += this.OncloseToolStripButtonPaint;
			this.toolStrip1.ImageList = this.imageList;
			this.printToolStripButton.ImageIndex = 0;
			this.zoomToolStripSplitButton.ImageIndex = 1;
			this.onepageToolStripButton.ImageIndex = 2;
			this.twopagesToolStripButton.ImageIndex = 3;
			this.threepagesToolStripButton.ImageIndex = 4;
			this.fourpagesToolStripButton.ImageIndex = 5;
			this.sixpagesToolStripButton.ImageIndex = 6;
			this.previewControl.TabIndex = 0;
			this.toolStrip1.TabIndex = 1;
			this.zoomToolStripSplitButton.DefaultItem = this.autoToolStripMenuItem;
			ToolStripDropDownMenu toolStripDropDownMenu = this.zoomToolStripSplitButton.DropDown as ToolStripDropDownMenu;
			if (toolStripDropDownMenu != null)
			{
				toolStripDropDownMenu.ShowCheckMargin = true;
				toolStripDropDownMenu.ShowImageMargin = false;
				toolStripDropDownMenu.RenderMode = ToolStripRenderMode.System;
			}
			ToolStripControlHost toolStripControlHost = new ToolStripControlHost(this.pageCounter);
			toolStripControlHost.Alignment = ToolStripItemAlignment.Right;
			this.toolStrip1.Items.Add(toolStripControlHost);
			this.toolStrip1.Items.Add(this.pageToolStripLabel);
			componentResourceManager.ApplyResources(this, "$this");
			base.Controls.Add(this.previewControl);
			base.Controls.Add(this.toolStrip1);
			base.ClientSize = new Size(400, 300);
			this.MinimizeBox = false;
			this.ShowInTaskbar = false;
			this.SizeGripStyle = SizeGripStyle.Hide;
			this.toolStrip1.ResumeLayout(false);
			((ISupportInitialize)this.pageCounter).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06004C7A RID: 19578 RVA: 0x00139EC0 File Offset: 0x001380C0
		protected override void OnClosing(CancelEventArgs e)
		{
			base.OnClosing(e);
			this.previewControl.InvalidatePreview();
		}

		// Token: 0x06004C7B RID: 19579 RVA: 0x00139ED4 File Offset: 0x001380D4
		protected override void CreateHandle()
		{
			if (this.Document != null && !this.Document.PrinterSettings.IsValid)
			{
				throw new InvalidPrinterException(this.Document.PrinterSettings);
			}
			base.CreateHandle();
		}

		// Token: 0x06004C7C RID: 19580 RVA: 0x00139F08 File Offset: 0x00138108
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if ((keyData & (Keys.Control | Keys.Alt)) == Keys.None)
			{
				Keys keys = keyData & Keys.KeyCode;
				if (keys - Keys.Left <= 3)
				{
					return false;
				}
			}
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x06004C7D RID: 19581 RVA: 0x00139F36 File Offset: 0x00138136
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessTabKey(bool forward)
		{
			if (base.ActiveControl == this.previewControl)
			{
				this.pageCounter.FocusInternal();
				return true;
			}
			return false;
		}

		// Token: 0x06004C7E RID: 19582 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		internal override bool ShouldSerializeAutoScaleBaseSize()
		{
			return false;
		}

		// Token: 0x06004C7F RID: 19583 RVA: 0x00139F55 File Offset: 0x00138155
		internal override bool ShouldSerializeText()
		{
			return !this.Text.Equals(SR.GetString("PrintPreviewDialog_PrintPreview"));
		}

		// Token: 0x06004C80 RID: 19584 RVA: 0x00139F6F File Offset: 0x0013816F
		private void OncloseToolStripButtonClick(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06004C81 RID: 19585 RVA: 0x00139F77 File Offset: 0x00138177
		private void previewControl_StartPageChanged(object sender, EventArgs e)
		{
			this.pageCounter.Value = this.previewControl.StartPage + 1;
		}

		// Token: 0x06004C82 RID: 19586 RVA: 0x00139F98 File Offset: 0x00138198
		private void CheckZoomMenu(ToolStripMenuItem toChecked)
		{
			foreach (object obj in this.zoomToolStripSplitButton.DropDownItems)
			{
				ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)obj;
				toolStripMenuItem.Checked = (toChecked == toolStripMenuItem);
			}
		}

		// Token: 0x06004C83 RID: 19587 RVA: 0x00139FFC File Offset: 0x001381FC
		private void ZoomAuto(object sender, EventArgs eventargs)
		{
			ToolStripMenuItem toChecked = sender as ToolStripMenuItem;
			this.CheckZoomMenu(toChecked);
			this.previewControl.AutoZoom = true;
		}

		// Token: 0x06004C84 RID: 19588 RVA: 0x0013A024 File Offset: 0x00138224
		private void Zoom500(object sender, EventArgs eventargs)
		{
			ToolStripMenuItem toChecked = sender as ToolStripMenuItem;
			this.CheckZoomMenu(toChecked);
			this.previewControl.Zoom = 5.0;
		}

		// Token: 0x06004C85 RID: 19589 RVA: 0x0013A054 File Offset: 0x00138254
		private void Zoom250(object sender, EventArgs eventargs)
		{
			ToolStripMenuItem toChecked = sender as ToolStripMenuItem;
			this.CheckZoomMenu(toChecked);
			this.previewControl.Zoom = 2.5;
		}

		// Token: 0x06004C86 RID: 19590 RVA: 0x0013A084 File Offset: 0x00138284
		private void Zoom150(object sender, EventArgs eventargs)
		{
			ToolStripMenuItem toChecked = sender as ToolStripMenuItem;
			this.CheckZoomMenu(toChecked);
			this.previewControl.Zoom = 1.5;
		}

		// Token: 0x06004C87 RID: 19591 RVA: 0x0013A0B4 File Offset: 0x001382B4
		private void Zoom100(object sender, EventArgs eventargs)
		{
			ToolStripMenuItem toChecked = sender as ToolStripMenuItem;
			this.CheckZoomMenu(toChecked);
			this.previewControl.Zoom = 1.0;
		}

		// Token: 0x06004C88 RID: 19592 RVA: 0x0013A0E4 File Offset: 0x001382E4
		private void Zoom75(object sender, EventArgs eventargs)
		{
			ToolStripMenuItem toChecked = sender as ToolStripMenuItem;
			this.CheckZoomMenu(toChecked);
			this.previewControl.Zoom = 0.75;
		}

		// Token: 0x06004C89 RID: 19593 RVA: 0x0013A114 File Offset: 0x00138314
		private void Zoom50(object sender, EventArgs eventargs)
		{
			ToolStripMenuItem toChecked = sender as ToolStripMenuItem;
			this.CheckZoomMenu(toChecked);
			this.previewControl.Zoom = 0.5;
		}

		// Token: 0x06004C8A RID: 19594 RVA: 0x0013A144 File Offset: 0x00138344
		private void Zoom25(object sender, EventArgs eventargs)
		{
			ToolStripMenuItem toChecked = sender as ToolStripMenuItem;
			this.CheckZoomMenu(toChecked);
			this.previewControl.Zoom = 0.25;
		}

		// Token: 0x06004C8B RID: 19595 RVA: 0x0013A174 File Offset: 0x00138374
		private void Zoom10(object sender, EventArgs eventargs)
		{
			ToolStripMenuItem toChecked = sender as ToolStripMenuItem;
			this.CheckZoomMenu(toChecked);
			this.previewControl.Zoom = 0.1;
		}

		// Token: 0x06004C8C RID: 19596 RVA: 0x0013A1A4 File Offset: 0x001383A4
		private void OncloseToolStripButtonPaint(object sender, PaintEventArgs e)
		{
			ToolStripItem toolStripItem = sender as ToolStripItem;
			if (toolStripItem != null && !toolStripItem.Selected)
			{
				Rectangle rect = new Rectangle(0, 0, toolStripItem.Bounds.Width - 1, toolStripItem.Bounds.Height - 1);
				using (Pen pen = new Pen(SystemColors.ControlDark))
				{
					e.Graphics.DrawRectangle(pen, rect);
				}
			}
		}

		// Token: 0x06004C8D RID: 19597 RVA: 0x0013A220 File Offset: 0x00138420
		private void OnprintToolStripButtonClick(object sender, EventArgs e)
		{
			if (this.previewControl.Document != null)
			{
				this.previewControl.Document.Print();
			}
		}

		// Token: 0x06004C8E RID: 19598 RVA: 0x0013A23F File Offset: 0x0013843F
		private void OnzoomToolStripSplitButtonClick(object sender, EventArgs e)
		{
			this.ZoomAuto(null, EventArgs.Empty);
		}

		// Token: 0x06004C8F RID: 19599 RVA: 0x0013A24D File Offset: 0x0013844D
		private void OnonepageToolStripButtonClick(object sender, EventArgs e)
		{
			this.previewControl.Rows = 1;
			this.previewControl.Columns = 1;
		}

		// Token: 0x06004C90 RID: 19600 RVA: 0x0013A267 File Offset: 0x00138467
		private void OntwopagesToolStripButtonClick(object sender, EventArgs e)
		{
			this.previewControl.Rows = 1;
			this.previewControl.Columns = 2;
		}

		// Token: 0x06004C91 RID: 19601 RVA: 0x0013A281 File Offset: 0x00138481
		private void OnthreepagesToolStripButtonClick(object sender, EventArgs e)
		{
			this.previewControl.Rows = 1;
			this.previewControl.Columns = 3;
		}

		// Token: 0x06004C92 RID: 19602 RVA: 0x0013A29B File Offset: 0x0013849B
		private void OnfourpagesToolStripButtonClick(object sender, EventArgs e)
		{
			this.previewControl.Rows = 2;
			this.previewControl.Columns = 2;
		}

		// Token: 0x06004C93 RID: 19603 RVA: 0x0013A2B5 File Offset: 0x001384B5
		private void OnsixpagesToolStripButtonClick(object sender, EventArgs e)
		{
			this.previewControl.Rows = 2;
			this.previewControl.Columns = 3;
		}

		// Token: 0x06004C94 RID: 19604 RVA: 0x0013A2D0 File Offset: 0x001384D0
		private void UpdownMove(object sender, EventArgs eventargs)
		{
			int num = (int)this.pageCounter.Value - 1;
			if (num >= 0)
			{
				this.previewControl.StartPage = num;
				return;
			}
			this.pageCounter.Value = this.previewControl.StartPage + 1;
		}

		// Token: 0x040027BA RID: 10170
		private PrintPreviewControl previewControl;

		// Token: 0x040027BB RID: 10171
		private ToolStrip toolStrip1;

		// Token: 0x040027BC RID: 10172
		private NumericUpDown pageCounter;

		// Token: 0x040027BD RID: 10173
		private ToolStripButton printToolStripButton;

		// Token: 0x040027BE RID: 10174
		private ToolStripSplitButton zoomToolStripSplitButton;

		// Token: 0x040027BF RID: 10175
		private ToolStripMenuItem autoToolStripMenuItem;

		// Token: 0x040027C0 RID: 10176
		private ToolStripMenuItem toolStripMenuItem1;

		// Token: 0x040027C1 RID: 10177
		private ToolStripMenuItem toolStripMenuItem2;

		// Token: 0x040027C2 RID: 10178
		private ToolStripMenuItem toolStripMenuItem3;

		// Token: 0x040027C3 RID: 10179
		private ToolStripMenuItem toolStripMenuItem4;

		// Token: 0x040027C4 RID: 10180
		private ToolStripMenuItem toolStripMenuItem5;

		// Token: 0x040027C5 RID: 10181
		private ToolStripMenuItem toolStripMenuItem6;

		// Token: 0x040027C6 RID: 10182
		private ToolStripMenuItem toolStripMenuItem7;

		// Token: 0x040027C7 RID: 10183
		private ToolStripMenuItem toolStripMenuItem8;

		// Token: 0x040027C8 RID: 10184
		private ToolStripSeparator separatorToolStripSeparator;

		// Token: 0x040027C9 RID: 10185
		private ToolStripButton onepageToolStripButton;

		// Token: 0x040027CA RID: 10186
		private ToolStripButton twopagesToolStripButton;

		// Token: 0x040027CB RID: 10187
		private ToolStripButton threepagesToolStripButton;

		// Token: 0x040027CC RID: 10188
		private ToolStripButton fourpagesToolStripButton;

		// Token: 0x040027CD RID: 10189
		private ToolStripButton sixpagesToolStripButton;

		// Token: 0x040027CE RID: 10190
		private ToolStripSeparator separatorToolStripSeparator1;

		// Token: 0x040027CF RID: 10191
		private ToolStripButton closeToolStripButton;

		// Token: 0x040027D0 RID: 10192
		private ToolStripLabel pageToolStripLabel;

		// Token: 0x040027D1 RID: 10193
		private ImageList imageList;
	}
}
