using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace System.Web.UI.Design.Util
{
	// Token: 0x02000166 RID: 358
	internal abstract partial class TaskFormBase : DesignerForm
	{
		// Token: 0x06000CB0 RID: 3248 RVA: 0x00051A97 File Offset: 0x0004FC97
		public TaskFormBase(IServiceProvider serviceProvider) : base(serviceProvider)
		{
			this.InitializeComponent();
			this.InitializeUI();
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000CB1 RID: 3249 RVA: 0x00051AAC File Offset: 0x0004FCAC
		protected Label CaptionLabel
		{
			get
			{
				return this._captionLabel;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000CB2 RID: 3250 RVA: 0x00051AB4 File Offset: 0x0004FCB4
		// (set) Token: 0x06000CB3 RID: 3251 RVA: 0x00051AC1 File Offset: 0x0004FCC1
		public Image Glyph
		{
			get
			{
				return this._glyphPictureBox.Image;
			}
			set
			{
				this._glyphPictureBox.Image = value;
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000CB4 RID: 3252 RVA: 0x00051ACF File Offset: 0x0004FCCF
		protected Panel TaskPanel
		{
			get
			{
				return this._taskPanel;
			}
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x00051DBC File Offset: 0x0004FFBC
		private void InitializeUI()
		{
			this.UpdateFonts();
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x00051DC4 File Offset: 0x0004FFC4
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.UpdateFonts();
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x00051DD3 File Offset: 0x0004FFD3
		private void UpdateFonts()
		{
			this._captionLabel.Font = new Font(this.Font.FontFamily, this.Font.Size + 2f, FontStyle.Bold, this.Font.Unit);
		}
	}
}
