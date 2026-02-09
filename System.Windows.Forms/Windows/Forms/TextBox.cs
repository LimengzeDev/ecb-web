using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms.VisualStyles;

namespace System.Windows.Forms
{
	// Token: 0x0200038F RID: 911
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Designer("System.Windows.Forms.Design.TextBoxDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SRDescription("DescriptionTextBox")]
	public class TextBox : TextBoxBase
	{
		// Token: 0x17000E52 RID: 3666
		// (get) Token: 0x06003950 RID: 14672 RVA: 0x000FF312 File Offset: 0x000FD512
		// (set) Token: 0x06003951 RID: 14673 RVA: 0x000FF31A File Offset: 0x000FD51A
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("TextBoxAcceptsReturnDescr")]
		public bool AcceptsReturn
		{
			get
			{
				return this.acceptsReturn;
			}
			set
			{
				this.acceptsReturn = value;
			}
		}

		// Token: 0x17000E53 RID: 3667
		// (get) Token: 0x06003952 RID: 14674 RVA: 0x000FF323 File Offset: 0x000FD523
		// (set) Token: 0x06003953 RID: 14675 RVA: 0x000FF32C File Offset: 0x000FD52C
		[DefaultValue(AutoCompleteMode.None)]
		[SRDescription("TextBoxAutoCompleteModeDescr")]
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public AutoCompleteMode AutoCompleteMode
		{
			get
			{
				return this.autoCompleteMode;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 3))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(AutoCompleteMode));
				}
				bool autoComplete = false;
				if (this.autoCompleteMode != AutoCompleteMode.None && value == AutoCompleteMode.None)
				{
					autoComplete = true;
				}
				this.autoCompleteMode = value;
				this.SetAutoComplete(autoComplete);
			}
		}

		// Token: 0x17000E54 RID: 3668
		// (get) Token: 0x06003954 RID: 14676 RVA: 0x000FF37C File Offset: 0x000FD57C
		// (set) Token: 0x06003955 RID: 14677 RVA: 0x000FF384 File Offset: 0x000FD584
		[DefaultValue(AutoCompleteSource.None)]
		[SRDescription("TextBoxAutoCompleteSourceDescr")]
		[TypeConverter(typeof(TextBoxAutoCompleteSourceConverter))]
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public AutoCompleteSource AutoCompleteSource
		{
			get
			{
				return this.autoCompleteSource;
			}
			set
			{
				if (!ClientUtils.IsEnumValid_NotSequential(value, (int)value, new int[]
				{
					128,
					7,
					6,
					64,
					1,
					32,
					2,
					256,
					4
				}))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(AutoCompleteSource));
				}
				if (value == AutoCompleteSource.ListItems)
				{
					throw new NotSupportedException(SR.GetString("TextBoxAutoCompleteSourceNoItems"));
				}
				if (value != AutoCompleteSource.None && value != AutoCompleteSource.CustomSource)
				{
					new FileIOPermission(PermissionState.Unrestricted)
					{
						AllFiles = FileIOPermissionAccess.PathDiscovery
					}.Demand();
				}
				this.autoCompleteSource = value;
				this.SetAutoComplete(false);
			}
		}

		// Token: 0x17000E55 RID: 3669
		// (get) Token: 0x06003956 RID: 14678 RVA: 0x000FF40E File Offset: 0x000FD60E
		// (set) Token: 0x06003957 RID: 14679 RVA: 0x000FF440 File Offset: 0x000FD640
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Localizable(true)]
		[SRDescription("TextBoxAutoCompleteCustomSourceDescr")]
		[Editor("System.Windows.Forms.Design.ListControlStringCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public AutoCompleteStringCollection AutoCompleteCustomSource
		{
			get
			{
				if (this.autoCompleteCustomSource == null)
				{
					this.autoCompleteCustomSource = new AutoCompleteStringCollection();
					this.autoCompleteCustomSource.CollectionChanged += this.OnAutoCompleteCustomSourceChanged;
				}
				return this.autoCompleteCustomSource;
			}
			set
			{
				if (this.autoCompleteCustomSource != value)
				{
					if (this.autoCompleteCustomSource != null)
					{
						this.autoCompleteCustomSource.CollectionChanged -= this.OnAutoCompleteCustomSourceChanged;
					}
					this.autoCompleteCustomSource = value;
					if (value != null)
					{
						this.autoCompleteCustomSource.CollectionChanged += this.OnAutoCompleteCustomSourceChanged;
					}
					this.SetAutoComplete(false);
				}
			}
		}

		// Token: 0x17000E56 RID: 3670
		// (get) Token: 0x06003958 RID: 14680 RVA: 0x000FF49D File Offset: 0x000FD69D
		// (set) Token: 0x06003959 RID: 14681 RVA: 0x000FF4A5 File Offset: 0x000FD6A5
		[SRCategory("CatBehavior")]
		[DefaultValue(CharacterCasing.Normal)]
		[SRDescription("TextBoxCharacterCasingDescr")]
		public CharacterCasing CharacterCasing
		{
			get
			{
				return this.characterCasing;
			}
			set
			{
				if (this.characterCasing != value)
				{
					if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
					{
						throw new InvalidEnumArgumentException("value", (int)value, typeof(CharacterCasing));
					}
					this.characterCasing = value;
					base.RecreateHandle();
				}
			}
		}

		// Token: 0x17000E57 RID: 3671
		// (get) Token: 0x0600395A RID: 14682 RVA: 0x000EB9F7 File Offset: 0x000E9BF7
		// (set) Token: 0x0600395B RID: 14683 RVA: 0x000FF4E3 File Offset: 0x000FD6E3
		public override bool Multiline
		{
			get
			{
				return base.Multiline;
			}
			set
			{
				if (this.Multiline != value)
				{
					base.Multiline = value;
					if (value && this.AutoCompleteMode != AutoCompleteMode.None)
					{
						base.RecreateHandle();
					}
				}
			}
		}

		// Token: 0x17000E58 RID: 3672
		// (get) Token: 0x0600395C RID: 14684 RVA: 0x000FF506 File Offset: 0x000FD706
		internal override bool PasswordProtect
		{
			get
			{
				return this.PasswordChar > '\0';
			}
		}

		// Token: 0x17000E59 RID: 3673
		// (get) Token: 0x0600395D RID: 14685 RVA: 0x000FF514 File Offset: 0x000FD714
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				CharacterCasing characterCasing = this.characterCasing;
				if (characterCasing != CharacterCasing.Upper)
				{
					if (characterCasing == CharacterCasing.Lower)
					{
						createParams.Style |= 16;
					}
				}
				else
				{
					createParams.Style |= 8;
				}
				HorizontalAlignment horizontalAlignment = base.RtlTranslateHorizontal(this.textAlign);
				createParams.ExStyle &= -4097;
				switch (horizontalAlignment)
				{
				case HorizontalAlignment.Left:
					createParams.Style |= 0;
					break;
				case HorizontalAlignment.Right:
					createParams.Style |= 2;
					break;
				case HorizontalAlignment.Center:
					createParams.Style |= 1;
					break;
				}
				if (this.Multiline)
				{
					if ((this.scrollBars & ScrollBars.Horizontal) == ScrollBars.Horizontal && this.textAlign == HorizontalAlignment.Left && !base.WordWrap)
					{
						createParams.Style |= 1048576;
					}
					if ((this.scrollBars & ScrollBars.Vertical) == ScrollBars.Vertical)
					{
						createParams.Style |= 2097152;
					}
				}
				if (this.useSystemPasswordChar)
				{
					createParams.Style |= 32;
				}
				return createParams;
			}
		}

		// Token: 0x17000E5A RID: 3674
		// (get) Token: 0x0600395E RID: 14686 RVA: 0x000FF621 File Offset: 0x000FD821
		// (set) Token: 0x0600395F RID: 14687 RVA: 0x000FF644 File Offset: 0x000FD844
		[SRCategory("CatBehavior")]
		[DefaultValue('\0')]
		[Localizable(true)]
		[SRDescription("TextBoxPasswordCharDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public char PasswordChar
		{
			get
			{
				if (!base.IsHandleCreated)
				{
					this.CreateHandle();
				}
				return (char)((int)base.SendMessage(210, 0, 0));
			}
			set
			{
				this.passwordChar = value;
				if (!this.useSystemPasswordChar && base.IsHandleCreated && this.PasswordChar != value)
				{
					base.SendMessage(204, (int)value, 0);
					base.VerifyImeRestrictedModeChanged();
					this.ResetAutoComplete(false);
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000E5B RID: 3675
		// (get) Token: 0x06003960 RID: 14688 RVA: 0x000FF692 File Offset: 0x000FD892
		// (set) Token: 0x06003961 RID: 14689 RVA: 0x000FF69A File Offset: 0x000FD89A
		[SRCategory("CatAppearance")]
		[Localizable(true)]
		[DefaultValue(ScrollBars.None)]
		[SRDescription("TextBoxScrollBarsDescr")]
		public ScrollBars ScrollBars
		{
			get
			{
				return this.scrollBars;
			}
			set
			{
				if (this.scrollBars != value)
				{
					if (!ClientUtils.IsEnumValid(value, (int)value, 0, 3))
					{
						throw new InvalidEnumArgumentException("value", (int)value, typeof(ScrollBars));
					}
					this.scrollBars = value;
					base.RecreateHandle();
				}
			}
		}

		// Token: 0x06003962 RID: 14690 RVA: 0x000FF6D8 File Offset: 0x000FD8D8
		internal override Size GetPreferredSizeCore(Size proposedConstraints)
		{
			Size empty = Size.Empty;
			if (this.Multiline && !base.WordWrap && (this.ScrollBars & ScrollBars.Horizontal) != ScrollBars.None)
			{
				empty.Height += SystemInformation.GetHorizontalScrollBarHeightForDpi(this.deviceDpi);
			}
			if (this.Multiline && (this.ScrollBars & ScrollBars.Vertical) != ScrollBars.None)
			{
				empty.Width += SystemInformation.GetVerticalScrollBarWidthForDpi(this.deviceDpi);
			}
			proposedConstraints -= empty;
			Size preferredSizeCore = base.GetPreferredSizeCore(proposedConstraints);
			return preferredSizeCore + empty;
		}

		// Token: 0x17000E5C RID: 3676
		// (get) Token: 0x06003963 RID: 14691 RVA: 0x000FF761 File Offset: 0x000FD961
		// (set) Token: 0x06003964 RID: 14692 RVA: 0x000FF769 File Offset: 0x000FD969
		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				base.Text = value;
				this.selectionSet = false;
			}
		}

		// Token: 0x17000E5D RID: 3677
		// (get) Token: 0x06003965 RID: 14693 RVA: 0x000FF779 File Offset: 0x000FD979
		// (set) Token: 0x06003966 RID: 14694 RVA: 0x000FF784 File Offset: 0x000FD984
		[Localizable(true)]
		[SRCategory("CatAppearance")]
		[DefaultValue(HorizontalAlignment.Left)]
		[SRDescription("TextBoxTextAlignDescr")]
		public HorizontalAlignment TextAlign
		{
			get
			{
				return this.textAlign;
			}
			set
			{
				if (this.textAlign != value)
				{
					if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
					{
						throw new InvalidEnumArgumentException("value", (int)value, typeof(HorizontalAlignment));
					}
					this.textAlign = value;
					base.RecreateHandle();
					this.OnTextAlignChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x17000E5E RID: 3678
		// (get) Token: 0x06003967 RID: 14695 RVA: 0x000FF7D8 File Offset: 0x000FD9D8
		// (set) Token: 0x06003968 RID: 14696 RVA: 0x000FF7E0 File Offset: 0x000FD9E0
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("TextBoxUseSystemPasswordCharDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public bool UseSystemPasswordChar
		{
			get
			{
				return this.useSystemPasswordChar;
			}
			set
			{
				if (value != this.useSystemPasswordChar)
				{
					this.useSystemPasswordChar = value;
					base.RecreateHandle();
					if (value)
					{
						this.ResetAutoComplete(false);
					}
				}
			}
		}

		// Token: 0x140002CA RID: 714
		// (add) Token: 0x06003969 RID: 14697 RVA: 0x000FF802 File Offset: 0x000FDA02
		// (remove) Token: 0x0600396A RID: 14698 RVA: 0x000FF815 File Offset: 0x000FDA15
		[SRCategory("CatPropertyChanged")]
		[SRDescription("RadioButtonOnTextAlignChangedDescr")]
		public event EventHandler TextAlignChanged
		{
			add
			{
				base.Events.AddHandler(TextBox.EVENT_TEXTALIGNCHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(TextBox.EVENT_TEXTALIGNCHANGED, value);
			}
		}

		// Token: 0x0600396B RID: 14699 RVA: 0x000FF828 File Offset: 0x000FDA28
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.ResetAutoComplete(true);
				if (this.autoCompleteCustomSource != null)
				{
					this.autoCompleteCustomSource.CollectionChanged -= this.OnAutoCompleteCustomSourceChanged;
				}
				if (this.stringSource != null)
				{
					this.stringSource.ReleaseAutoComplete();
					this.stringSource = null;
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600396C RID: 14700 RVA: 0x000FF880 File Offset: 0x000FDA80
		protected override bool IsInputKey(Keys keyData)
		{
			if (this.Multiline && (keyData & Keys.Alt) == Keys.None)
			{
				Keys keys = keyData & Keys.KeyCode;
				if (keys == Keys.Return)
				{
					return this.acceptsReturn;
				}
			}
			return base.IsInputKey(keyData);
		}

		// Token: 0x0600396D RID: 14701 RVA: 0x000FF8B9 File Offset: 0x000FDAB9
		private void OnAutoCompleteCustomSourceChanged(object sender, CollectionChangeEventArgs e)
		{
			if (this.AutoCompleteSource == AutoCompleteSource.CustomSource)
			{
				this.SetAutoComplete(true);
			}
		}

		// Token: 0x0600396E RID: 14702 RVA: 0x000CC718 File Offset: 0x000CA918
		protected override void OnBackColorChanged(EventArgs e)
		{
			base.OnBackColorChanged(e);
			if (Application.RenderWithVisualStyles && base.IsHandleCreated && base.BorderStyle == BorderStyle.Fixed3D)
			{
				SafeNativeMethods.RedrawWindow(new HandleRef(this, base.Handle), null, NativeMethods.NullHandleRef, 1025);
			}
		}

		// Token: 0x0600396F RID: 14703 RVA: 0x000FF8CC File Offset: 0x000FDACC
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			if (this.AutoCompleteMode != AutoCompleteMode.None)
			{
				base.RecreateHandle();
			}
		}

		// Token: 0x06003970 RID: 14704 RVA: 0x000FF8E3 File Offset: 0x000FDAE3
		protected override void OnGotFocus(EventArgs e)
		{
			base.OnGotFocus(e);
			if (!this.selectionSet)
			{
				this.selectionSet = true;
				if (this.SelectionLength == 0 && Control.MouseButtons == MouseButtons.None)
				{
					base.SelectAll();
				}
			}
		}

		// Token: 0x06003971 RID: 14705 RVA: 0x000FF910 File Offset: 0x000FDB10
		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			base.SetSelectionOnHandle();
			if (this.passwordChar != '\0' && !this.useSystemPasswordChar)
			{
				base.SendMessage(204, (int)this.passwordChar, 0);
			}
			base.VerifyImeRestrictedModeChanged();
			if (this.AutoCompleteMode != AutoCompleteMode.None)
			{
				try
				{
					this.fromHandleCreate = true;
					this.SetAutoComplete(false);
				}
				finally
				{
					this.fromHandleCreate = false;
				}
			}
		}

		// Token: 0x06003972 RID: 14706 RVA: 0x000FF984 File Offset: 0x000FDB84
		protected override void OnHandleDestroyed(EventArgs e)
		{
			if (this.stringSource != null)
			{
				this.stringSource.ReleaseAutoComplete();
				this.stringSource = null;
			}
			base.OnHandleDestroyed(e);
		}

		// Token: 0x06003973 RID: 14707 RVA: 0x000FF9A8 File Offset: 0x000FDBA8
		protected virtual void OnTextAlignChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[TextBox.EVENT_TEXTALIGNCHANGED] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06003974 RID: 14708 RVA: 0x000FF9D8 File Offset: 0x000FDBD8
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override bool ProcessCmdKey(ref Message m, Keys keyData)
		{
			bool flag = base.ProcessCmdKey(ref m, keyData);
			if (!flag && this.Multiline && !LocalAppContextSwitches.DoNotSupportSelectAllShortcutInMultilineTextBox && this.ShortcutsEnabled && keyData == (Keys)131137)
			{
				base.SelectAll();
				return true;
			}
			return flag;
		}

		// Token: 0x06003975 RID: 14709 RVA: 0x000FFA19 File Offset: 0x000FDC19
		public void Paste(string text)
		{
			base.SetSelectedTextInternal(text, false);
		}

		// Token: 0x06003976 RID: 14710 RVA: 0x000FFA23 File Offset: 0x000FDC23
		internal override void SelectInternal(int start, int length, int textLen)
		{
			this.selectionSet = true;
			base.SelectInternal(start, length, textLen);
		}

		// Token: 0x06003977 RID: 14711 RVA: 0x000FFA38 File Offset: 0x000FDC38
		private string[] GetStringsForAutoComplete()
		{
			string[] array = new string[this.AutoCompleteCustomSource.Count];
			for (int i = 0; i < this.AutoCompleteCustomSource.Count; i++)
			{
				array[i] = this.AutoCompleteCustomSource[i];
			}
			return array;
		}

		// Token: 0x06003978 RID: 14712 RVA: 0x000FFA7C File Offset: 0x000FDC7C
		internal void SetAutoComplete(bool reset)
		{
			if (this.Multiline || this.passwordChar != '\0' || this.useSystemPasswordChar || this.AutoCompleteSource == AutoCompleteSource.None)
			{
				return;
			}
			if (this.AutoCompleteMode != AutoCompleteMode.None)
			{
				if (!this.fromHandleCreate)
				{
					AutoCompleteMode autoCompleteMode = this.AutoCompleteMode;
					this.autoCompleteMode = AutoCompleteMode.None;
					base.RecreateHandle();
					this.autoCompleteMode = autoCompleteMode;
				}
				if (this.AutoCompleteSource == AutoCompleteSource.CustomSource)
				{
					if (!base.IsHandleCreated || this.AutoCompleteCustomSource == null)
					{
						return;
					}
					if (this.AutoCompleteCustomSource.Count == 0)
					{
						this.ResetAutoComplete(true);
						return;
					}
					if (this.stringSource != null)
					{
						this.stringSource.RefreshList(this.GetStringsForAutoComplete());
						return;
					}
					this.stringSource = new StringSource(this.GetStringsForAutoComplete());
					if (!this.stringSource.Bind(new HandleRef(this, base.Handle), (int)this.AutoCompleteMode))
					{
						throw new ArgumentException(SR.GetString("AutoCompleteFailure"));
					}
					return;
				}
				else
				{
					try
					{
						if (base.IsHandleCreated)
						{
							int num = 0;
							if (this.AutoCompleteMode == AutoCompleteMode.Suggest)
							{
								num |= -1879048192;
							}
							if (this.AutoCompleteMode == AutoCompleteMode.Append)
							{
								num |= 1610612736;
							}
							if (this.AutoCompleteMode == AutoCompleteMode.SuggestAppend)
							{
								num |= 268435456;
								num |= 1073741824;
							}
							int num2 = SafeNativeMethods.SHAutoComplete(new HandleRef(this, base.Handle), (int)(this.AutoCompleteSource | (AutoCompleteSource)num));
						}
						return;
					}
					catch (SecurityException)
					{
						return;
					}
				}
			}
			if (reset)
			{
				this.ResetAutoComplete(true);
			}
		}

		// Token: 0x06003979 RID: 14713 RVA: 0x000FFBF4 File Offset: 0x000FDDF4
		private void ResetAutoComplete(bool force)
		{
			if ((this.AutoCompleteMode > AutoCompleteMode.None || force) && base.IsHandleCreated)
			{
				int flags = -1610612729;
				SafeNativeMethods.SHAutoComplete(new HandleRef(this, base.Handle), flags);
			}
		}

		// Token: 0x0600397A RID: 14714 RVA: 0x000FFC2F File Offset: 0x000FDE2F
		private void ResetAutoCompleteCustomSource()
		{
			this.AutoCompleteCustomSource = null;
		}

		// Token: 0x0600397B RID: 14715 RVA: 0x000FFC38 File Offset: 0x000FDE38
		private void WmPrint(ref Message m)
		{
			base.WndProc(ref m);
			if ((2 & (int)m.LParam) != 0 && Application.RenderWithVisualStyles && base.BorderStyle == BorderStyle.Fixed3D)
			{
				IntSecurity.UnmanagedCode.Assert();
				try
				{
					using (Graphics graphics = Graphics.FromHdc(m.WParam))
					{
						Rectangle rect = new Rectangle(0, 0, base.Size.Width - 1, base.Size.Height - 1);
						using (Pen pen = new Pen(VisualStyleInformation.TextControlBorder))
						{
							graphics.DrawRectangle(pen, rect);
						}
						rect.Inflate(-1, -1);
						graphics.DrawRectangle(SystemPens.Window, rect);
					}
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
		}

		// Token: 0x0600397C RID: 14716 RVA: 0x000FFD24 File Offset: 0x000FDF24
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg != 513)
			{
				if (msg == 514)
				{
					base.WndProc(ref m);
					return;
				}
				if (msg == 791)
				{
					this.WmPrint(ref m);
					return;
				}
				base.WndProc(ref m);
			}
			else
			{
				MouseButtons mouseButtons = Control.MouseButtons;
				bool validationCancelled = base.ValidationCancelled;
				this.FocusInternal();
				if (mouseButtons == Control.MouseButtons && (!base.ValidationCancelled || validationCancelled))
				{
					base.WndProc(ref m);
					return;
				}
			}
		}

		// Token: 0x0400228A RID: 8842
		private static readonly object EVENT_TEXTALIGNCHANGED = new object();

		// Token: 0x0400228B RID: 8843
		private bool acceptsReturn;

		// Token: 0x0400228C RID: 8844
		private char passwordChar;

		// Token: 0x0400228D RID: 8845
		private bool useSystemPasswordChar;

		// Token: 0x0400228E RID: 8846
		private CharacterCasing characterCasing;

		// Token: 0x0400228F RID: 8847
		private ScrollBars scrollBars;

		// Token: 0x04002290 RID: 8848
		private HorizontalAlignment textAlign;

		// Token: 0x04002291 RID: 8849
		private bool selectionSet;

		// Token: 0x04002292 RID: 8850
		private AutoCompleteMode autoCompleteMode;

		// Token: 0x04002293 RID: 8851
		private AutoCompleteSource autoCompleteSource = AutoCompleteSource.None;

		// Token: 0x04002294 RID: 8852
		private AutoCompleteStringCollection autoCompleteCustomSource;

		// Token: 0x04002295 RID: 8853
		private bool fromHandleCreate;

		// Token: 0x04002296 RID: 8854
		private StringSource stringSource;
	}
}
