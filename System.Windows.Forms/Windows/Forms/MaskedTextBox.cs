using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Media;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms.VisualStyles;

namespace System.Windows.Forms
{
	// Token: 0x020002D6 RID: 726
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DefaultEvent("MaskInputRejected")]
	[DefaultBindingProperty("Text")]
	[DefaultProperty("Mask")]
	[Designer("System.Windows.Forms.Design.MaskedTextBoxDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SRDescription("DescriptionMaskedTextBox")]
	public class MaskedTextBox : TextBoxBase
	{
		// Token: 0x06002B7D RID: 11133 RVA: 0x000CB3D0 File Offset: 0x000C95D0
		public MaskedTextBox()
		{
			MaskedTextProvider maskedTextProvider = new MaskedTextProvider("<>", CultureInfo.CurrentCulture);
			this.flagState[MaskedTextBox.IS_NULL_MASK] = true;
			this.Initialize(maskedTextProvider);
		}

		// Token: 0x06002B7E RID: 11134 RVA: 0x000CB40C File Offset: 0x000C960C
		public MaskedTextBox(string mask)
		{
			if (mask == null)
			{
				throw new ArgumentNullException();
			}
			MaskedTextProvider maskedTextProvider = new MaskedTextProvider(mask, CultureInfo.CurrentCulture);
			this.flagState[MaskedTextBox.IS_NULL_MASK] = false;
			this.Initialize(maskedTextProvider);
		}

		// Token: 0x06002B7F RID: 11135 RVA: 0x000CB44C File Offset: 0x000C964C
		public MaskedTextBox(MaskedTextProvider maskedTextProvider)
		{
			if (maskedTextProvider == null)
			{
				throw new ArgumentNullException();
			}
			this.flagState[MaskedTextBox.IS_NULL_MASK] = false;
			this.Initialize(maskedTextProvider);
		}

		// Token: 0x06002B80 RID: 11136 RVA: 0x000CB478 File Offset: 0x000C9678
		private void Initialize(MaskedTextProvider maskedTextProvider)
		{
			this.maskedTextProvider = maskedTextProvider;
			if (!this.flagState[MaskedTextBox.IS_NULL_MASK])
			{
				this.SetWindowText();
			}
			this.passwordChar = this.maskedTextProvider.PasswordChar;
			this.insertMode = InsertKeyMode.Default;
			this.flagState[MaskedTextBox.HIDE_PROMPT_ON_LEAVE] = false;
			this.flagState[MaskedTextBox.BEEP_ON_ERROR] = false;
			this.flagState[MaskedTextBox.USE_SYSTEM_PASSWORD_CHAR] = false;
			this.flagState[MaskedTextBox.REJECT_INPUT_ON_FIRST_FAILURE] = false;
			this.flagState[MaskedTextBox.CUTCOPYINCLUDEPROMPT] = this.maskedTextProvider.IncludePrompt;
			this.flagState[MaskedTextBox.CUTCOPYINCLUDELITERALS] = this.maskedTextProvider.IncludeLiterals;
			this.flagState[MaskedTextBox.HANDLE_KEY_PRESS] = true;
			this.caretTestPos = 0;
		}

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x06002B81 RID: 11137 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		// (set) Token: 0x06002B82 RID: 11138 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new bool AcceptsTab
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x06002B83 RID: 11139 RVA: 0x000CB54E File Offset: 0x000C974E
		// (set) Token: 0x06002B84 RID: 11140 RVA: 0x000CB55C File Offset: 0x000C975C
		[SRCategory("CatBehavior")]
		[SRDescription("MaskedTextBoxAllowPromptAsInputDescr")]
		[DefaultValue(true)]
		public bool AllowPromptAsInput
		{
			get
			{
				return this.maskedTextProvider.AllowPromptAsInput;
			}
			set
			{
				if (value != this.maskedTextProvider.AllowPromptAsInput)
				{
					MaskedTextProvider maskedTextProvider = new MaskedTextProvider(this.maskedTextProvider.Mask, this.maskedTextProvider.Culture, value, this.maskedTextProvider.PromptChar, this.maskedTextProvider.PasswordChar, this.maskedTextProvider.AsciiOnly);
					this.SetMaskedTextProvider(maskedTextProvider);
				}
			}
		}

		// Token: 0x14000207 RID: 519
		// (add) Token: 0x06002B85 RID: 11141 RVA: 0x0000704A File Offset: 0x0000524A
		// (remove) Token: 0x06002B86 RID: 11142 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new event EventHandler AcceptsTabChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x06002B87 RID: 11143 RVA: 0x000CB5BC File Offset: 0x000C97BC
		// (set) Token: 0x06002B88 RID: 11144 RVA: 0x000CB5CC File Offset: 0x000C97CC
		[SRCategory("CatBehavior")]
		[SRDescription("MaskedTextBoxAsciiOnlyDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		[DefaultValue(false)]
		public bool AsciiOnly
		{
			get
			{
				return this.maskedTextProvider.AsciiOnly;
			}
			set
			{
				if (value != this.maskedTextProvider.AsciiOnly)
				{
					MaskedTextProvider maskedTextProvider = new MaskedTextProvider(this.maskedTextProvider.Mask, this.maskedTextProvider.Culture, this.maskedTextProvider.AllowPromptAsInput, this.maskedTextProvider.PromptChar, this.maskedTextProvider.PasswordChar, value);
					this.SetMaskedTextProvider(maskedTextProvider);
				}
			}
		}

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x06002B89 RID: 11145 RVA: 0x000CB62C File Offset: 0x000C982C
		// (set) Token: 0x06002B8A RID: 11146 RVA: 0x000CB63E File Offset: 0x000C983E
		[SRCategory("CatBehavior")]
		[SRDescription("MaskedTextBoxBeepOnErrorDescr")]
		[DefaultValue(false)]
		public bool BeepOnError
		{
			get
			{
				return this.flagState[MaskedTextBox.BEEP_ON_ERROR];
			}
			set
			{
				this.flagState[MaskedTextBox.BEEP_ON_ERROR] = value;
			}
		}

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x06002B8B RID: 11147 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new bool CanUndo
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x06002B8C RID: 11148 RVA: 0x000CB654 File Offset: 0x000C9854
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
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
				return createParams;
			}
		}

		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x06002B8D RID: 11149 RVA: 0x000CB6CA File Offset: 0x000C98CA
		// (set) Token: 0x06002B8E RID: 11150 RVA: 0x000CB6D8 File Offset: 0x000C98D8
		[SRCategory("CatBehavior")]
		[SRDescription("MaskedTextBoxCultureDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		public CultureInfo Culture
		{
			get
			{
				return this.maskedTextProvider.Culture;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				if (!this.maskedTextProvider.Culture.Equals(value))
				{
					MaskedTextProvider maskedTextProvider = new MaskedTextProvider(this.maskedTextProvider.Mask, value, this.maskedTextProvider.AllowPromptAsInput, this.maskedTextProvider.PromptChar, this.maskedTextProvider.PasswordChar, this.maskedTextProvider.AsciiOnly);
					this.SetMaskedTextProvider(maskedTextProvider);
				}
			}
		}

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x06002B8F RID: 11151 RVA: 0x000CB746 File Offset: 0x000C9946
		// (set) Token: 0x06002B90 RID: 11152 RVA: 0x000CB788 File Offset: 0x000C9988
		[SRCategory("CatBehavior")]
		[SRDescription("MaskedTextBoxCutCopyMaskFormat")]
		[RefreshProperties(RefreshProperties.Repaint)]
		[DefaultValue(MaskFormat.IncludeLiterals)]
		public MaskFormat CutCopyMaskFormat
		{
			get
			{
				if (this.flagState[MaskedTextBox.CUTCOPYINCLUDEPROMPT])
				{
					if (this.flagState[MaskedTextBox.CUTCOPYINCLUDELITERALS])
					{
						return MaskFormat.IncludePromptAndLiterals;
					}
					return MaskFormat.IncludePrompt;
				}
				else
				{
					if (this.flagState[MaskedTextBox.CUTCOPYINCLUDELITERALS])
					{
						return MaskFormat.IncludeLiterals;
					}
					return MaskFormat.ExcludePromptAndLiterals;
				}
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 3))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(MaskFormat));
				}
				if (value == MaskFormat.IncludePrompt)
				{
					this.flagState[MaskedTextBox.CUTCOPYINCLUDEPROMPT] = true;
					this.flagState[MaskedTextBox.CUTCOPYINCLUDELITERALS] = false;
					return;
				}
				if (value == MaskFormat.IncludeLiterals)
				{
					this.flagState[MaskedTextBox.CUTCOPYINCLUDEPROMPT] = false;
					this.flagState[MaskedTextBox.CUTCOPYINCLUDELITERALS] = true;
					return;
				}
				bool value2 = value == MaskFormat.IncludePromptAndLiterals;
				this.flagState[MaskedTextBox.CUTCOPYINCLUDEPROMPT] = value2;
				this.flagState[MaskedTextBox.CUTCOPYINCLUDELITERALS] = value2;
			}
		}

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x06002B91 RID: 11153 RVA: 0x000CB830 File Offset: 0x000C9A30
		// (set) Token: 0x06002B92 RID: 11154 RVA: 0x000CB838 File Offset: 0x000C9A38
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IFormatProvider FormatProvider
		{
			get
			{
				return this.formatProvider;
			}
			set
			{
				this.formatProvider = value;
			}
		}

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x06002B93 RID: 11155 RVA: 0x000CB841 File Offset: 0x000C9A41
		// (set) Token: 0x06002B94 RID: 11156 RVA: 0x000CB854 File Offset: 0x000C9A54
		[SRCategory("CatBehavior")]
		[SRDescription("MaskedTextBoxHidePromptOnLeaveDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		[DefaultValue(false)]
		public bool HidePromptOnLeave
		{
			get
			{
				return this.flagState[MaskedTextBox.HIDE_PROMPT_ON_LEAVE];
			}
			set
			{
				if (this.flagState[MaskedTextBox.HIDE_PROMPT_ON_LEAVE] != value)
				{
					this.flagState[MaskedTextBox.HIDE_PROMPT_ON_LEAVE] = value;
					if (!this.flagState[MaskedTextBox.IS_NULL_MASK] && !this.Focused && !this.MaskFull && !base.DesignMode)
					{
						this.SetWindowText();
					}
				}
			}
		}

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x06002B95 RID: 11157 RVA: 0x000CB8B5 File Offset: 0x000C9AB5
		// (set) Token: 0x06002B96 RID: 11158 RVA: 0x000CB8C2 File Offset: 0x000C9AC2
		private bool IncludeLiterals
		{
			get
			{
				return this.maskedTextProvider.IncludeLiterals;
			}
			set
			{
				this.maskedTextProvider.IncludeLiterals = value;
			}
		}

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x06002B97 RID: 11159 RVA: 0x000CB8D0 File Offset: 0x000C9AD0
		// (set) Token: 0x06002B98 RID: 11160 RVA: 0x000CB8DD File Offset: 0x000C9ADD
		private bool IncludePrompt
		{
			get
			{
				return this.maskedTextProvider.IncludePrompt;
			}
			set
			{
				this.maskedTextProvider.IncludePrompt = value;
			}
		}

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x06002B99 RID: 11161 RVA: 0x000CB8EB File Offset: 0x000C9AEB
		// (set) Token: 0x06002B9A RID: 11162 RVA: 0x000CB8F4 File Offset: 0x000C9AF4
		[SRCategory("CatBehavior")]
		[SRDescription("MaskedTextBoxInsertKeyModeDescr")]
		[DefaultValue(InsertKeyMode.Default)]
		public InsertKeyMode InsertKeyMode
		{
			get
			{
				return this.insertMode;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(InsertKeyMode));
				}
				if (this.insertMode != value)
				{
					bool isOverwriteMode = this.IsOverwriteMode;
					this.insertMode = value;
					if (isOverwriteMode != this.IsOverwriteMode)
					{
						this.OnIsOverwriteModeChanged(EventArgs.Empty);
					}
				}
			}
		}

		// Token: 0x06002B9B RID: 11163 RVA: 0x000CB952 File Offset: 0x000C9B52
		protected override bool IsInputKey(Keys keyData)
		{
			return (keyData & Keys.KeyCode) != Keys.Return && base.IsInputKey(keyData);
		}

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x06002B9C RID: 11164 RVA: 0x000CB968 File Offset: 0x000C9B68
		[Browsable(false)]
		public bool IsOverwriteMode
		{
			get
			{
				if (this.flagState[MaskedTextBox.IS_NULL_MASK])
				{
					return false;
				}
				switch (this.insertMode)
				{
				case InsertKeyMode.Default:
					return this.flagState[MaskedTextBox.INSERT_TOGGLED];
				case InsertKeyMode.Insert:
					return false;
				case InsertKeyMode.Overwrite:
					return true;
				default:
					return false;
				}
			}
		}

		// Token: 0x14000208 RID: 520
		// (add) Token: 0x06002B9D RID: 11165 RVA: 0x000CB9BA File Offset: 0x000C9BBA
		// (remove) Token: 0x06002B9E RID: 11166 RVA: 0x000CB9CD File Offset: 0x000C9BCD
		[SRCategory("CatPropertyChanged")]
		[SRDescription("MaskedTextBoxIsOverwriteModeChangedDescr")]
		public event EventHandler IsOverwriteModeChanged
		{
			add
			{
				base.Events.AddHandler(MaskedTextBox.EVENT_ISOVERWRITEMODECHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(MaskedTextBox.EVENT_ISOVERWRITEMODECHANGED, value);
			}
		}

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x06002B9F RID: 11167 RVA: 0x000CB9E0 File Offset: 0x000C9BE0
		// (set) Token: 0x06002BA0 RID: 11168 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new string[] Lines
		{
			get
			{
				this.flagState[MaskedTextBox.QUERY_BASE_TEXT] = true;
				string[] lines;
				try
				{
					lines = base.Lines;
				}
				finally
				{
					this.flagState[MaskedTextBox.QUERY_BASE_TEXT] = false;
				}
				return lines;
			}
			set
			{
			}
		}

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x06002BA1 RID: 11169 RVA: 0x000CBA2C File Offset: 0x000C9C2C
		// (set) Token: 0x06002BA2 RID: 11170 RVA: 0x000CBA54 File Offset: 0x000C9C54
		[SRCategory("CatBehavior")]
		[SRDescription("MaskedTextBoxMaskDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		[DefaultValue("")]
		[MergableProperty(false)]
		[Localizable(true)]
		[Editor("System.Windows.Forms.Design.MaskPropertyEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		public string Mask
		{
			get
			{
				if (!this.flagState[MaskedTextBox.IS_NULL_MASK])
				{
					return this.maskedTextProvider.Mask;
				}
				return string.Empty;
			}
			set
			{
				if (this.flagState[MaskedTextBox.IS_NULL_MASK] == string.IsNullOrEmpty(value) && (this.flagState[MaskedTextBox.IS_NULL_MASK] || value == this.maskedTextProvider.Mask))
				{
					return;
				}
				string textOnInitializingMask = null;
				string mask = value;
				if (string.IsNullOrEmpty(value))
				{
					string textOutput = this.TextOutput;
					string text = this.maskedTextProvider.ToString(false, false);
					this.flagState[MaskedTextBox.IS_NULL_MASK] = true;
					if (this.maskedTextProvider.IsPassword)
					{
						this.SetEditControlPasswordChar(this.maskedTextProvider.PasswordChar);
					}
					this.SetWindowText(text, false, false);
					EventArgs empty = EventArgs.Empty;
					this.OnMaskChanged(empty);
					if (text != textOutput)
					{
						this.OnTextChanged(empty);
					}
					mask = "<>";
				}
				else
				{
					for (int i = 0; i < value.Length; i++)
					{
						char c = value[i];
						if (!MaskedTextProvider.IsValidMaskChar(c))
						{
							throw new ArgumentException(SR.GetString("MaskedTextBoxMaskInvalidChar"));
						}
					}
					if (this.flagState[MaskedTextBox.IS_NULL_MASK])
					{
						textOnInitializingMask = this.Text;
					}
				}
				MaskedTextProvider newProvider = new MaskedTextProvider(mask, this.maskedTextProvider.Culture, this.maskedTextProvider.AllowPromptAsInput, this.maskedTextProvider.PromptChar, this.maskedTextProvider.PasswordChar, this.maskedTextProvider.AsciiOnly);
				this.SetMaskedTextProvider(newProvider, textOnInitializingMask);
			}
		}

		// Token: 0x14000209 RID: 521
		// (add) Token: 0x06002BA3 RID: 11171 RVA: 0x000CBBBF File Offset: 0x000C9DBF
		// (remove) Token: 0x06002BA4 RID: 11172 RVA: 0x000CBBD2 File Offset: 0x000C9DD2
		[SRCategory("CatPropertyChanged")]
		[SRDescription("MaskedTextBoxMaskChangedDescr")]
		public event EventHandler MaskChanged
		{
			add
			{
				base.Events.AddHandler(MaskedTextBox.EVENT_MASKCHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(MaskedTextBox.EVENT_MASKCHANGED, value);
			}
		}

		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x06002BA5 RID: 11173 RVA: 0x000CBBE5 File Offset: 0x000C9DE5
		[Browsable(false)]
		public bool MaskCompleted
		{
			get
			{
				return this.maskedTextProvider.MaskCompleted;
			}
		}

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x06002BA6 RID: 11174 RVA: 0x000CBBF2 File Offset: 0x000C9DF2
		[Browsable(false)]
		public bool MaskFull
		{
			get
			{
				return this.maskedTextProvider.MaskFull;
			}
		}

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x06002BA7 RID: 11175 RVA: 0x000CBBFF File Offset: 0x000C9DFF
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public MaskedTextProvider MaskedTextProvider
		{
			get
			{
				if (!this.flagState[MaskedTextBox.IS_NULL_MASK])
				{
					return (MaskedTextProvider)this.maskedTextProvider.Clone();
				}
				return null;
			}
		}

		// Token: 0x1400020A RID: 522
		// (add) Token: 0x06002BA8 RID: 11176 RVA: 0x000CBC25 File Offset: 0x000C9E25
		// (remove) Token: 0x06002BA9 RID: 11177 RVA: 0x000CBC38 File Offset: 0x000C9E38
		[SRCategory("CatBehavior")]
		[SRDescription("MaskedTextBoxMaskInputRejectedDescr")]
		public event MaskInputRejectedEventHandler MaskInputRejected
		{
			add
			{
				base.Events.AddHandler(MaskedTextBox.EVENT_MASKINPUTREJECTED, value);
			}
			remove
			{
				base.Events.RemoveHandler(MaskedTextBox.EVENT_MASKINPUTREJECTED, value);
			}
		}

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x06002BAA RID: 11178 RVA: 0x000CBC4B File Offset: 0x000C9E4B
		// (set) Token: 0x06002BAB RID: 11179 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override int MaxLength
		{
			get
			{
				return base.MaxLength;
			}
			set
			{
			}
		}

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x06002BAC RID: 11180 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		// (set) Token: 0x06002BAD RID: 11181 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override bool Multiline
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x1400020B RID: 523
		// (add) Token: 0x06002BAE RID: 11182 RVA: 0x0000704A File Offset: 0x0000524A
		// (remove) Token: 0x06002BAF RID: 11183 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new event EventHandler MultilineChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x06002BB0 RID: 11184 RVA: 0x000CBC53 File Offset: 0x000C9E53
		// (set) Token: 0x06002BB1 RID: 11185 RVA: 0x000CBC60 File Offset: 0x000C9E60
		[SRCategory("CatBehavior")]
		[SRDescription("MaskedTextBoxPasswordCharDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		[DefaultValue('\0')]
		public char PasswordChar
		{
			get
			{
				return this.maskedTextProvider.PasswordChar;
			}
			set
			{
				if (!MaskedTextProvider.IsValidPasswordChar(value))
				{
					throw new ArgumentException(SR.GetString("MaskedTextBoxInvalidCharError"));
				}
				if (this.passwordChar != value)
				{
					if (value == this.maskedTextProvider.PromptChar)
					{
						throw new InvalidOperationException(SR.GetString("MaskedTextBoxPasswordAndPromptCharError"));
					}
					this.passwordChar = value;
					if (!this.UseSystemPasswordChar)
					{
						this.maskedTextProvider.PasswordChar = value;
						if (this.flagState[MaskedTextBox.IS_NULL_MASK])
						{
							this.SetEditControlPasswordChar(value);
						}
						else
						{
							this.SetWindowText();
						}
						base.VerifyImeRestrictedModeChanged();
					}
				}
			}
		}

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x06002BB2 RID: 11186 RVA: 0x000CBCEE File Offset: 0x000C9EEE
		internal override bool PasswordProtect
		{
			get
			{
				if (this.maskedTextProvider != null)
				{
					return this.maskedTextProvider.IsPassword;
				}
				return base.PasswordProtect;
			}
		}

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x06002BB3 RID: 11187 RVA: 0x000CBD0A File Offset: 0x000C9F0A
		// (set) Token: 0x06002BB4 RID: 11188 RVA: 0x000CBD18 File Offset: 0x000C9F18
		[SRCategory("CatAppearance")]
		[SRDescription("MaskedTextBoxPromptCharDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		[Localizable(true)]
		[DefaultValue('_')]
		public char PromptChar
		{
			get
			{
				return this.maskedTextProvider.PromptChar;
			}
			set
			{
				if (!MaskedTextProvider.IsValidInputChar(value))
				{
					throw new ArgumentException(SR.GetString("MaskedTextBoxInvalidCharError"));
				}
				if (this.maskedTextProvider.PromptChar != value)
				{
					if (value == this.passwordChar || value == this.maskedTextProvider.PasswordChar)
					{
						throw new InvalidOperationException(SR.GetString("MaskedTextBoxPasswordAndPromptCharError"));
					}
					MaskedTextProvider maskedTextProvider = new MaskedTextProvider(this.maskedTextProvider.Mask, this.maskedTextProvider.Culture, this.maskedTextProvider.AllowPromptAsInput, value, this.maskedTextProvider.PasswordChar, this.maskedTextProvider.AsciiOnly);
					this.SetMaskedTextProvider(maskedTextProvider);
				}
			}
		}

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x06002BB5 RID: 11189 RVA: 0x000CBDB7 File Offset: 0x000C9FB7
		// (set) Token: 0x06002BB6 RID: 11190 RVA: 0x000CBDBF File Offset: 0x000C9FBF
		public new bool ReadOnly
		{
			get
			{
				return base.ReadOnly;
			}
			set
			{
				if (this.ReadOnly != value)
				{
					base.ReadOnly = value;
					if (!this.flagState[MaskedTextBox.IS_NULL_MASK])
					{
						this.SetWindowText();
					}
				}
			}
		}

		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x06002BB7 RID: 11191 RVA: 0x000CBDE9 File Offset: 0x000C9FE9
		// (set) Token: 0x06002BB8 RID: 11192 RVA: 0x000CBDFB File Offset: 0x000C9FFB
		[SRCategory("CatBehavior")]
		[SRDescription("MaskedTextBoxRejectInputOnFirstFailureDescr")]
		[DefaultValue(false)]
		public bool RejectInputOnFirstFailure
		{
			get
			{
				return this.flagState[MaskedTextBox.REJECT_INPUT_ON_FIRST_FAILURE];
			}
			set
			{
				this.flagState[MaskedTextBox.REJECT_INPUT_ON_FIRST_FAILURE] = value;
			}
		}

		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x06002BB9 RID: 11193 RVA: 0x000CBE0E File Offset: 0x000CA00E
		// (set) Token: 0x06002BBA RID: 11194 RVA: 0x000CBE1B File Offset: 0x000CA01B
		[SRCategory("CatBehavior")]
		[SRDescription("MaskedTextBoxResetOnPrompt")]
		[DefaultValue(true)]
		public bool ResetOnPrompt
		{
			get
			{
				return this.maskedTextProvider.ResetOnPrompt;
			}
			set
			{
				this.maskedTextProvider.ResetOnPrompt = value;
			}
		}

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x06002BBB RID: 11195 RVA: 0x000CBE29 File Offset: 0x000CA029
		// (set) Token: 0x06002BBC RID: 11196 RVA: 0x000CBE36 File Offset: 0x000CA036
		[SRCategory("CatBehavior")]
		[SRDescription("MaskedTextBoxResetOnSpace")]
		[DefaultValue(true)]
		public bool ResetOnSpace
		{
			get
			{
				return this.maskedTextProvider.ResetOnSpace;
			}
			set
			{
				this.maskedTextProvider.ResetOnSpace = value;
			}
		}

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x06002BBD RID: 11197 RVA: 0x000CBE44 File Offset: 0x000CA044
		// (set) Token: 0x06002BBE RID: 11198 RVA: 0x000CBE51 File Offset: 0x000CA051
		[SRCategory("CatBehavior")]
		[SRDescription("MaskedTextBoxSkipLiterals")]
		[DefaultValue(true)]
		public bool SkipLiterals
		{
			get
			{
				return this.maskedTextProvider.SkipLiterals;
			}
			set
			{
				this.maskedTextProvider.SkipLiterals = value;
			}
		}

		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x06002BBF RID: 11199 RVA: 0x000CBE5F File Offset: 0x000CA05F
		// (set) Token: 0x06002BC0 RID: 11200 RVA: 0x000CBE80 File Offset: 0x000CA080
		public override string SelectedText
		{
			get
			{
				if (this.flagState[MaskedTextBox.IS_NULL_MASK])
				{
					return base.SelectedText;
				}
				return this.GetSelectedText();
			}
			set
			{
				this.SetSelectedTextInternal(value, true);
			}
		}

		// Token: 0x06002BC1 RID: 11201 RVA: 0x000CBE8A File Offset: 0x000CA08A
		internal override void SetSelectedTextInternal(string value, bool clearUndo)
		{
			if (this.flagState[MaskedTextBox.IS_NULL_MASK])
			{
				base.SetSelectedTextInternal(value, true);
				return;
			}
			this.PasteInt(value);
		}

		// Token: 0x06002BC2 RID: 11202 RVA: 0x000CBEAE File Offset: 0x000CA0AE
		private void ImeComplete()
		{
			this.flagState[MaskedTextBox.IME_COMPLETING] = true;
			this.ImeNotify(1);
		}

		// Token: 0x06002BC3 RID: 11203 RVA: 0x000CBEC8 File Offset: 0x000CA0C8
		private void ImeNotify(int action)
		{
			HandleRef hWnd = new HandleRef(this, base.Handle);
			IntPtr intPtr = UnsafeNativeMethods.ImmGetContext(hWnd);
			if (intPtr != IntPtr.Zero)
			{
				try
				{
					UnsafeNativeMethods.ImmNotifyIME(new HandleRef(null, intPtr), 21, action, 0);
				}
				finally
				{
					UnsafeNativeMethods.ImmReleaseContext(hWnd, new HandleRef(null, intPtr));
				}
			}
		}

		// Token: 0x06002BC4 RID: 11204 RVA: 0x000CBF2C File Offset: 0x000CA12C
		private void SetEditControlPasswordChar(char pwdChar)
		{
			if (base.IsHandleCreated)
			{
				base.SendMessage(204, (int)pwdChar, 0);
				base.Invalidate();
			}
		}

		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x06002BC5 RID: 11205 RVA: 0x000CBF4C File Offset: 0x000CA14C
		private char SystemPasswordChar
		{
			get
			{
				if (MaskedTextBox.systemPwdChar == '\0')
				{
					TextBox textBox = new TextBox();
					textBox.UseSystemPasswordChar = true;
					MaskedTextBox.systemPwdChar = textBox.PasswordChar;
					textBox.Dispose();
				}
				return MaskedTextBox.systemPwdChar;
			}
		}

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x06002BC6 RID: 11206 RVA: 0x000CBF83 File Offset: 0x000CA183
		// (set) Token: 0x06002BC7 RID: 11207 RVA: 0x000CBFB8 File Offset: 0x000CA1B8
		[Editor("System.Windows.Forms.Design.MaskedTextBoxTextEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[SRCategory("CatAppearance")]
		[RefreshProperties(RefreshProperties.Repaint)]
		[Bindable(true)]
		[DefaultValue("")]
		[Localizable(true)]
		public override string Text
		{
			get
			{
				if (this.flagState[MaskedTextBox.IS_NULL_MASK] || this.flagState[MaskedTextBox.QUERY_BASE_TEXT])
				{
					return base.Text;
				}
				return this.TextOutput;
			}
			set
			{
				if (this.flagState[MaskedTextBox.IS_NULL_MASK])
				{
					base.Text = value;
					return;
				}
				if (string.IsNullOrEmpty(value))
				{
					this.Delete(Keys.Delete, 0, this.maskedTextProvider.Length);
					return;
				}
				if (!this.RejectInputOnFirstFailure)
				{
					this.Replace(value, 0, this.maskedTextProvider.Length);
					return;
				}
				string textOutput = this.TextOutput;
				MaskedTextResultHint rejectionHint;
				if (this.maskedTextProvider.Set(value, out this.caretTestPos, out rejectionHint))
				{
					if (this.TextOutput != textOutput)
					{
						this.SetText();
					}
					int selectionStart = this.caretTestPos + 1;
					this.caretTestPos = selectionStart;
					base.SelectionStart = selectionStart;
					return;
				}
				this.OnMaskInputRejected(new MaskInputRejectedEventArgs(this.caretTestPos, rejectionHint));
			}
		}

		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x06002BC8 RID: 11208 RVA: 0x000CC073 File Offset: 0x000CA273
		[Browsable(false)]
		public override int TextLength
		{
			get
			{
				if (this.flagState[MaskedTextBox.IS_NULL_MASK])
				{
					return base.TextLength;
				}
				return this.GetFormattedDisplayString().Length;
			}
		}

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x06002BC9 RID: 11209 RVA: 0x000CC099 File Offset: 0x000CA299
		private string TextOutput
		{
			get
			{
				return this.maskedTextProvider.ToString();
			}
		}

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x06002BCA RID: 11210 RVA: 0x000CC0A6 File Offset: 0x000CA2A6
		// (set) Token: 0x06002BCB RID: 11211 RVA: 0x000CC0B0 File Offset: 0x000CA2B0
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

		// Token: 0x1400020C RID: 524
		// (add) Token: 0x06002BCC RID: 11212 RVA: 0x000CC104 File Offset: 0x000CA304
		// (remove) Token: 0x06002BCD RID: 11213 RVA: 0x000CC117 File Offset: 0x000CA317
		[SRCategory("CatPropertyChanged")]
		[SRDescription("RadioButtonOnTextAlignChangedDescr")]
		public event EventHandler TextAlignChanged
		{
			add
			{
				base.Events.AddHandler(MaskedTextBox.EVENT_TEXTALIGNCHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(MaskedTextBox.EVENT_TEXTALIGNCHANGED, value);
			}
		}

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x06002BCE RID: 11214 RVA: 0x000CC12A File Offset: 0x000CA32A
		// (set) Token: 0x06002BCF RID: 11215 RVA: 0x000CC14C File Offset: 0x000CA34C
		[SRCategory("CatBehavior")]
		[SRDescription("MaskedTextBoxTextMaskFormat")]
		[RefreshProperties(RefreshProperties.Repaint)]
		[DefaultValue(MaskFormat.IncludeLiterals)]
		public MaskFormat TextMaskFormat
		{
			get
			{
				if (this.IncludePrompt)
				{
					if (this.IncludeLiterals)
					{
						return MaskFormat.IncludePromptAndLiterals;
					}
					return MaskFormat.IncludePrompt;
				}
				else
				{
					if (this.IncludeLiterals)
					{
						return MaskFormat.IncludeLiterals;
					}
					return MaskFormat.ExcludePromptAndLiterals;
				}
			}
			set
			{
				if (this.TextMaskFormat == value)
				{
					return;
				}
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 3))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(MaskFormat));
				}
				string text = this.flagState[MaskedTextBox.IS_NULL_MASK] ? null : this.TextOutput;
				if (value == MaskFormat.IncludePrompt)
				{
					this.IncludePrompt = true;
					this.IncludeLiterals = false;
				}
				else if (value == MaskFormat.IncludeLiterals)
				{
					this.IncludePrompt = false;
					this.IncludeLiterals = true;
				}
				else
				{
					bool flag = value == MaskFormat.IncludePromptAndLiterals;
					this.IncludePrompt = flag;
					this.IncludeLiterals = flag;
				}
				if (text != null && text != this.TextOutput)
				{
					this.OnTextChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x06002BD0 RID: 11216 RVA: 0x000CC1FC File Offset: 0x000CA3FC
		public override string ToString()
		{
			if (this.flagState[MaskedTextBox.IS_NULL_MASK])
			{
				return base.ToString();
			}
			bool includePrompt = this.IncludePrompt;
			bool includeLiterals = this.IncludeLiterals;
			string result;
			try
			{
				this.IncludePrompt = (this.IncludeLiterals = true);
				result = base.ToString();
			}
			finally
			{
				this.IncludePrompt = includePrompt;
				this.IncludeLiterals = includeLiterals;
			}
			return result;
		}

		// Token: 0x1400020D RID: 525
		// (add) Token: 0x06002BD1 RID: 11217 RVA: 0x000CC26C File Offset: 0x000CA46C
		// (remove) Token: 0x06002BD2 RID: 11218 RVA: 0x000CC27F File Offset: 0x000CA47F
		[SRCategory("CatFocus")]
		[SRDescription("MaskedTextBoxTypeValidationCompletedDescr")]
		public event TypeValidationEventHandler TypeValidationCompleted
		{
			add
			{
				base.Events.AddHandler(MaskedTextBox.EVENT_VALIDATIONCOMPLETED, value);
			}
			remove
			{
				base.Events.RemoveHandler(MaskedTextBox.EVENT_VALIDATIONCOMPLETED, value);
			}
		}

		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x06002BD3 RID: 11219 RVA: 0x000CC292 File Offset: 0x000CA492
		// (set) Token: 0x06002BD4 RID: 11220 RVA: 0x000CC2A4 File Offset: 0x000CA4A4
		[SRCategory("CatBehavior")]
		[SRDescription("MaskedTextBoxUseSystemPasswordCharDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		[DefaultValue(false)]
		public bool UseSystemPasswordChar
		{
			get
			{
				return this.flagState[MaskedTextBox.USE_SYSTEM_PASSWORD_CHAR];
			}
			set
			{
				if (value != this.flagState[MaskedTextBox.USE_SYSTEM_PASSWORD_CHAR])
				{
					if (value)
					{
						if (this.SystemPasswordChar == this.PromptChar)
						{
							throw new InvalidOperationException(SR.GetString("MaskedTextBoxPasswordAndPromptCharError"));
						}
						this.maskedTextProvider.PasswordChar = this.SystemPasswordChar;
					}
					else
					{
						this.maskedTextProvider.PasswordChar = this.passwordChar;
					}
					this.flagState[MaskedTextBox.USE_SYSTEM_PASSWORD_CHAR] = value;
					if (this.flagState[MaskedTextBox.IS_NULL_MASK])
					{
						this.SetEditControlPasswordChar(this.maskedTextProvider.PasswordChar);
					}
					else
					{
						this.SetWindowText();
					}
					base.VerifyImeRestrictedModeChanged();
				}
			}
		}

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x06002BD5 RID: 11221 RVA: 0x000CC34E File Offset: 0x000CA54E
		// (set) Token: 0x06002BD6 RID: 11222 RVA: 0x000CC356 File Offset: 0x000CA556
		[Browsable(false)]
		[DefaultValue(null)]
		public Type ValidatingType
		{
			get
			{
				return this.validatingType;
			}
			set
			{
				if (this.validatingType != value)
				{
					this.validatingType = value;
				}
			}
		}

		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x06002BD7 RID: 11223 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		// (set) Token: 0x06002BD8 RID: 11224 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new bool WordWrap
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x06002BD9 RID: 11225 RVA: 0x0000704A File Offset: 0x0000524A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new void ClearUndo()
		{
		}

		// Token: 0x06002BDA RID: 11226 RVA: 0x000CC36D File Offset: 0x000CA56D
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[UIPermission(SecurityAction.InheritanceDemand, Window = UIPermissionWindow.AllWindows)]
		protected override void CreateHandle()
		{
			if (!this.flagState[MaskedTextBox.IS_NULL_MASK] && base.RecreatingHandle)
			{
				this.SetWindowText(this.GetFormattedDisplayString(), false, false);
			}
			base.CreateHandle();
		}

		// Token: 0x06002BDB RID: 11227 RVA: 0x000CC3A0 File Offset: 0x000CA5A0
		private void Delete(Keys keyCode, int startPosition, int selectionLen)
		{
			this.caretTestPos = startPosition;
			if (selectionLen == 0)
			{
				if (keyCode == Keys.Back)
				{
					if (startPosition == 0)
					{
						return;
					}
					startPosition--;
				}
				else if (startPosition + selectionLen == this.maskedTextProvider.Length)
				{
					return;
				}
			}
			int endPosition = (selectionLen > 0) ? (startPosition + selectionLen - 1) : startPosition;
			string textOutput = this.TextOutput;
			int position;
			MaskedTextResultHint maskedTextResultHint;
			if (this.maskedTextProvider.RemoveAt(startPosition, endPosition, out position, out maskedTextResultHint))
			{
				if (this.TextOutput != textOutput)
				{
					this.SetText();
					this.caretTestPos = startPosition;
				}
				else if (selectionLen > 0)
				{
					this.caretTestPos = startPosition;
				}
				else if (maskedTextResultHint == MaskedTextResultHint.NoEffect)
				{
					if (keyCode == Keys.Delete)
					{
						this.caretTestPos = this.maskedTextProvider.FindEditPositionFrom(startPosition, true);
					}
					else
					{
						if (this.maskedTextProvider.FindAssignedEditPositionFrom(startPosition, true) == MaskedTextProvider.InvalidIndex)
						{
							this.caretTestPos = this.maskedTextProvider.FindAssignedEditPositionFrom(startPosition, false);
						}
						else
						{
							this.caretTestPos = this.maskedTextProvider.FindEditPositionFrom(startPosition, false);
						}
						if (this.caretTestPos != MaskedTextProvider.InvalidIndex)
						{
							this.caretTestPos++;
						}
					}
					if (this.caretTestPos == MaskedTextProvider.InvalidIndex)
					{
						this.caretTestPos = startPosition;
					}
				}
				else if (keyCode == Keys.Back)
				{
					this.caretTestPos = startPosition;
				}
			}
			else
			{
				this.OnMaskInputRejected(new MaskInputRejectedEventArgs(position, maskedTextResultHint));
			}
			base.SelectInternal(this.caretTestPos, 0, this.maskedTextProvider.Length);
		}

		// Token: 0x06002BDC RID: 11228 RVA: 0x000CC4F4 File Offset: 0x000CA6F4
		public override char GetCharFromPosition(Point pt)
		{
			this.flagState[MaskedTextBox.QUERY_BASE_TEXT] = true;
			char charFromPosition;
			try
			{
				charFromPosition = base.GetCharFromPosition(pt);
			}
			finally
			{
				this.flagState[MaskedTextBox.QUERY_BASE_TEXT] = false;
			}
			return charFromPosition;
		}

		// Token: 0x06002BDD RID: 11229 RVA: 0x000CC540 File Offset: 0x000CA740
		public override int GetCharIndexFromPosition(Point pt)
		{
			this.flagState[MaskedTextBox.QUERY_BASE_TEXT] = true;
			int charIndexFromPosition;
			try
			{
				charIndexFromPosition = base.GetCharIndexFromPosition(pt);
			}
			finally
			{
				this.flagState[MaskedTextBox.QUERY_BASE_TEXT] = false;
			}
			return charIndexFromPosition;
		}

		// Token: 0x06002BDE RID: 11230 RVA: 0x000CC58C File Offset: 0x000CA78C
		internal override int GetEndPosition()
		{
			if (this.flagState[MaskedTextBox.IS_NULL_MASK])
			{
				return base.GetEndPosition();
			}
			int num = this.maskedTextProvider.FindEditPositionFrom(this.maskedTextProvider.LastAssignedPosition + 1, true);
			if (num == MaskedTextProvider.InvalidIndex)
			{
				num = this.maskedTextProvider.LastAssignedPosition + 1;
			}
			return num;
		}

		// Token: 0x06002BDF RID: 11231 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new int GetFirstCharIndexOfCurrentLine()
		{
			return 0;
		}

		// Token: 0x06002BE0 RID: 11232 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new int GetFirstCharIndexFromLine(int lineNumber)
		{
			return 0;
		}

		// Token: 0x06002BE1 RID: 11233 RVA: 0x000CC5E4 File Offset: 0x000CA7E4
		private string GetFormattedDisplayString()
		{
			bool includePrompt = !this.ReadOnly && (base.DesignMode || !this.HidePromptOnLeave || this.Focused);
			return this.maskedTextProvider.ToString(false, includePrompt, true, 0, this.maskedTextProvider.Length);
		}

		// Token: 0x06002BE2 RID: 11234 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetLineFromCharIndex(int index)
		{
			return 0;
		}

		// Token: 0x06002BE3 RID: 11235 RVA: 0x000CC638 File Offset: 0x000CA838
		public override Point GetPositionFromCharIndex(int index)
		{
			this.flagState[MaskedTextBox.QUERY_BASE_TEXT] = true;
			Point positionFromCharIndex;
			try
			{
				positionFromCharIndex = base.GetPositionFromCharIndex(index);
			}
			finally
			{
				this.flagState[MaskedTextBox.QUERY_BASE_TEXT] = false;
			}
			return positionFromCharIndex;
		}

		// Token: 0x06002BE4 RID: 11236 RVA: 0x000CC684 File Offset: 0x000CA884
		internal override Size GetPreferredSizeCore(Size proposedConstraints)
		{
			this.flagState[MaskedTextBox.QUERY_BASE_TEXT] = true;
			Size preferredSizeCore;
			try
			{
				preferredSizeCore = base.GetPreferredSizeCore(proposedConstraints);
			}
			finally
			{
				this.flagState[MaskedTextBox.QUERY_BASE_TEXT] = false;
			}
			return preferredSizeCore;
		}

		// Token: 0x06002BE5 RID: 11237 RVA: 0x000CC6D0 File Offset: 0x000CA8D0
		private string GetSelectedText()
		{
			int startPosition;
			int num;
			base.GetSelectionStartAndLength(out startPosition, out num);
			if (num == 0)
			{
				return string.Empty;
			}
			bool includePrompt = (this.CutCopyMaskFormat & MaskFormat.IncludePrompt) > MaskFormat.ExcludePromptAndLiterals;
			bool includeLiterals = (this.CutCopyMaskFormat & MaskFormat.IncludeLiterals) > MaskFormat.ExcludePromptAndLiterals;
			return this.maskedTextProvider.ToString(true, includePrompt, includeLiterals, startPosition, num);
		}

		// Token: 0x06002BE6 RID: 11238 RVA: 0x000CC718 File Offset: 0x000CA918
		protected override void OnBackColorChanged(EventArgs e)
		{
			base.OnBackColorChanged(e);
			if (Application.RenderWithVisualStyles && base.IsHandleCreated && base.BorderStyle == BorderStyle.Fixed3D)
			{
				SafeNativeMethods.RedrawWindow(new HandleRef(this, base.Handle), null, NativeMethods.NullHandleRef, 1025);
			}
		}

		// Token: 0x06002BE7 RID: 11239 RVA: 0x000CC756 File Offset: 0x000CA956
		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			base.SetSelectionOnHandle();
			if (this.flagState[MaskedTextBox.IS_NULL_MASK] && this.maskedTextProvider.IsPassword)
			{
				this.SetEditControlPasswordChar(this.maskedTextProvider.PasswordChar);
			}
		}

		// Token: 0x06002BE8 RID: 11240 RVA: 0x000CC798 File Offset: 0x000CA998
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void OnIsOverwriteModeChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[MaskedTextBox.EVENT_ISOVERWRITEMODECHANGED] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06002BE9 RID: 11241 RVA: 0x000CC7C8 File Offset: 0x000CA9C8
		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (this.flagState[MaskedTextBox.IS_NULL_MASK])
			{
				return;
			}
			Keys keys = e.KeyCode;
			if (keys == Keys.Return || keys == Keys.Escape)
			{
				this.flagState[MaskedTextBox.HANDLE_KEY_PRESS] = false;
			}
			if (keys == Keys.Insert && e.Modifiers == Keys.None && this.insertMode == InsertKeyMode.Default)
			{
				this.flagState[MaskedTextBox.INSERT_TOGGLED] = !this.flagState[MaskedTextBox.INSERT_TOGGLED];
				this.OnIsOverwriteModeChanged(EventArgs.Empty);
				return;
			}
			if (e.Control && char.IsLetter((char)keys))
			{
				if (keys != Keys.H)
				{
					this.flagState[MaskedTextBox.HANDLE_KEY_PRESS] = false;
					return;
				}
				keys = Keys.Back;
			}
			if ((keys == Keys.Delete || keys == Keys.Back) && !this.ReadOnly)
			{
				int num;
				int num2;
				base.GetSelectionStartAndLength(out num, out num2);
				Keys modifiers = e.Modifiers;
				if (modifiers != Keys.Shift)
				{
					if (modifiers == Keys.Control)
					{
						if (num2 == 0)
						{
							if (keys == Keys.Delete)
							{
								num2 = this.maskedTextProvider.Length - num;
							}
							else
							{
								num2 = ((num == this.maskedTextProvider.Length) ? num : (num + 1));
								num = 0;
							}
						}
					}
				}
				else if (keys == Keys.Delete)
				{
					keys = Keys.Back;
				}
				if (!this.flagState[MaskedTextBox.HANDLE_KEY_PRESS])
				{
					this.flagState[MaskedTextBox.HANDLE_KEY_PRESS] = true;
				}
				this.Delete(keys, num, num2);
				e.SuppressKeyPress = true;
			}
		}

		// Token: 0x06002BEA RID: 11242 RVA: 0x000CC928 File Offset: 0x000CAB28
		protected override void OnKeyPress(KeyPressEventArgs e)
		{
			base.OnKeyPress(e);
			if (this.flagState[MaskedTextBox.IS_NULL_MASK])
			{
				return;
			}
			if (!this.flagState[MaskedTextBox.HANDLE_KEY_PRESS])
			{
				this.flagState[MaskedTextBox.HANDLE_KEY_PRESS] = true;
				if (!char.IsLetter(e.KeyChar))
				{
					return;
				}
			}
			if (!this.ReadOnly)
			{
				int startPosition;
				int num;
				base.GetSelectionStartAndLength(out startPosition, out num);
				string textOutput = this.TextOutput;
				MaskedTextResultHint rejectionHint;
				if (this.PlaceChar(e.KeyChar, startPosition, num, this.IsOverwriteMode, out rejectionHint))
				{
					if (this.TextOutput != textOutput)
					{
						this.SetText();
					}
					int selectionStart = this.caretTestPos + 1;
					this.caretTestPos = selectionStart;
					base.SelectionStart = selectionStart;
					if (ImeModeConversion.InputLanguageTable == ImeModeConversion.KoreanTable)
					{
						int num2 = this.maskedTextProvider.FindUnassignedEditPositionFrom(this.caretTestPos, true);
						if (num2 == MaskedTextProvider.InvalidIndex)
						{
							this.ImeComplete();
						}
					}
				}
				else
				{
					this.OnMaskInputRejected(new MaskInputRejectedEventArgs(this.caretTestPos, rejectionHint));
				}
				if (num > 0)
				{
					this.SelectionLength = 0;
				}
				e.Handled = true;
			}
		}

		// Token: 0x06002BEB RID: 11243 RVA: 0x000CCA38 File Offset: 0x000CAC38
		protected override void OnKeyUp(KeyEventArgs e)
		{
			base.OnKeyUp(e);
			if (this.flagState[MaskedTextBox.IME_COMPLETING])
			{
				this.flagState[MaskedTextBox.IME_COMPLETING] = false;
			}
			if (this.flagState[MaskedTextBox.IME_ENDING_COMPOSITION])
			{
				this.flagState[MaskedTextBox.IME_ENDING_COMPOSITION] = false;
			}
		}

		// Token: 0x06002BEC RID: 11244 RVA: 0x000CCA94 File Offset: 0x000CAC94
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void OnMaskChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[MaskedTextBox.EVENT_MASKCHANGED] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06002BED RID: 11245 RVA: 0x000CCAC4 File Offset: 0x000CACC4
		private void OnMaskInputRejected(MaskInputRejectedEventArgs e)
		{
			if (this.BeepOnError)
			{
				SoundPlayer soundPlayer = new SoundPlayer();
				soundPlayer.Play();
			}
			MaskInputRejectedEventHandler maskInputRejectedEventHandler = base.Events[MaskedTextBox.EVENT_MASKINPUTREJECTED] as MaskInputRejectedEventHandler;
			if (maskInputRejectedEventHandler != null)
			{
				maskInputRejectedEventHandler(this, e);
			}
		}

		// Token: 0x06002BEE RID: 11246 RVA: 0x0000704A File Offset: 0x0000524A
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected override void OnMultilineChanged(EventArgs e)
		{
		}

		// Token: 0x06002BEF RID: 11247 RVA: 0x000CCB08 File Offset: 0x000CAD08
		protected virtual void OnTextAlignChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[MaskedTextBox.EVENT_TEXTALIGNCHANGED] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06002BF0 RID: 11248 RVA: 0x000CCB38 File Offset: 0x000CAD38
		private void OnTypeValidationCompleted(TypeValidationEventArgs e)
		{
			TypeValidationEventHandler typeValidationEventHandler = base.Events[MaskedTextBox.EVENT_VALIDATIONCOMPLETED] as TypeValidationEventHandler;
			if (typeValidationEventHandler != null)
			{
				typeValidationEventHandler(this, e);
			}
		}

		// Token: 0x06002BF1 RID: 11249 RVA: 0x000CCB66 File Offset: 0x000CAD66
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override void OnValidating(CancelEventArgs e)
		{
			this.PerformTypeValidation(e);
			base.OnValidating(e);
		}

		// Token: 0x06002BF2 RID: 11250 RVA: 0x000CCB78 File Offset: 0x000CAD78
		protected override void OnTextChanged(EventArgs e)
		{
			bool value = this.flagState[MaskedTextBox.QUERY_BASE_TEXT];
			this.flagState[MaskedTextBox.QUERY_BASE_TEXT] = false;
			try
			{
				base.OnTextChanged(e);
			}
			finally
			{
				this.flagState[MaskedTextBox.QUERY_BASE_TEXT] = value;
			}
		}

		// Token: 0x06002BF3 RID: 11251 RVA: 0x000CCBD4 File Offset: 0x000CADD4
		private void Replace(string text, int startPosition, int selectionLen)
		{
			MaskedTextProvider maskedTextProvider = (MaskedTextProvider)this.maskedTextProvider.Clone();
			int num = this.caretTestPos;
			MaskedTextResultHint maskedTextResultHint = MaskedTextResultHint.NoEffect;
			int num2 = startPosition + selectionLen - 1;
			if (this.RejectInputOnFirstFailure)
			{
				if (!((startPosition > num2) ? maskedTextProvider.InsertAt(text, startPosition, out this.caretTestPos, out maskedTextResultHint) : maskedTextProvider.Replace(text, startPosition, num2, out this.caretTestPos, out maskedTextResultHint)))
				{
					this.OnMaskInputRejected(new MaskInputRejectedEventArgs(this.caretTestPos, maskedTextResultHint));
				}
			}
			else
			{
				MaskedTextResultHint maskedTextResultHint2 = maskedTextResultHint;
				int i = 0;
				while (i < text.Length)
				{
					char c = text[i];
					if (this.maskedTextProvider.VerifyEscapeChar(c, startPosition))
					{
						goto IL_BF;
					}
					int num3 = maskedTextProvider.FindEditPositionFrom(startPosition, true);
					if (num3 != MaskedTextProvider.InvalidIndex)
					{
						startPosition = num3;
						goto IL_BF;
					}
					this.OnMaskInputRejected(new MaskInputRejectedEventArgs(startPosition, MaskedTextResultHint.UnavailableEditPosition));
					IL_109:
					i++;
					continue;
					IL_BF:
					int num4 = (num2 >= startPosition) ? 1 : 0;
					bool overwrite = num4 > 0;
					if (!this.PlaceChar(maskedTextProvider, c, startPosition, num4, overwrite, out maskedTextResultHint2))
					{
						this.OnMaskInputRejected(new MaskInputRejectedEventArgs(startPosition, maskedTextResultHint2));
						goto IL_109;
					}
					startPosition = this.caretTestPos + 1;
					if (maskedTextResultHint2 == MaskedTextResultHint.Success && maskedTextResultHint != maskedTextResultHint2)
					{
						maskedTextResultHint = maskedTextResultHint2;
						goto IL_109;
					}
					goto IL_109;
				}
				if (selectionLen > 0 && startPosition <= num2)
				{
					if (!maskedTextProvider.RemoveAt(startPosition, num2, out this.caretTestPos, out maskedTextResultHint2))
					{
						this.OnMaskInputRejected(new MaskInputRejectedEventArgs(this.caretTestPos, maskedTextResultHint2));
					}
					if (maskedTextResultHint == MaskedTextResultHint.NoEffect && maskedTextResultHint != maskedTextResultHint2)
					{
						maskedTextResultHint = maskedTextResultHint2;
					}
				}
			}
			bool flag = this.TextOutput != maskedTextProvider.ToString();
			this.maskedTextProvider = maskedTextProvider;
			if (flag)
			{
				this.SetText();
				this.caretTestPos = startPosition;
				base.SelectInternal(this.caretTestPos, 0, this.maskedTextProvider.Length);
				return;
			}
			this.caretTestPos = num;
		}

		// Token: 0x06002BF4 RID: 11252 RVA: 0x000CCD84 File Offset: 0x000CAF84
		private void PasteInt(string text)
		{
			int startPosition;
			int selectionLen;
			base.GetSelectionStartAndLength(out startPosition, out selectionLen);
			if (string.IsNullOrEmpty(text))
			{
				this.Delete(Keys.Delete, startPosition, selectionLen);
				return;
			}
			this.Replace(text, startPosition, selectionLen);
		}

		// Token: 0x06002BF5 RID: 11253 RVA: 0x000CCDB8 File Offset: 0x000CAFB8
		private object PerformTypeValidation(CancelEventArgs e)
		{
			object obj = null;
			if (this.validatingType != null)
			{
				string text = null;
				if (!this.flagState[MaskedTextBox.IS_NULL_MASK] && !this.maskedTextProvider.MaskCompleted)
				{
					text = SR.GetString("MaskedTextBoxIncompleteMsg");
				}
				else
				{
					string value;
					if (!this.flagState[MaskedTextBox.IS_NULL_MASK])
					{
						value = this.maskedTextProvider.ToString(false, this.IncludeLiterals);
					}
					else
					{
						value = base.Text;
					}
					try
					{
						obj = Formatter.ParseObject(value, this.validatingType, typeof(string), null, null, this.formatProvider, null, Formatter.GetDefaultDataSourceNullValue(this.validatingType));
					}
					catch (Exception innerException)
					{
						if (ClientUtils.IsSecurityOrCriticalException(innerException))
						{
							throw;
						}
						if (innerException.InnerException != null)
						{
							innerException = innerException.InnerException;
						}
						text = innerException.GetType().ToString() + ": " + innerException.Message;
					}
				}
				bool isValidInput = false;
				if (text == null)
				{
					isValidInput = true;
					text = SR.GetString("MaskedTextBoxTypeValidationSucceeded");
				}
				TypeValidationEventArgs typeValidationEventArgs = new TypeValidationEventArgs(this.validatingType, isValidInput, obj, text);
				this.OnTypeValidationCompleted(typeValidationEventArgs);
				if (e != null)
				{
					e.Cancel = typeValidationEventArgs.Cancel;
				}
			}
			return obj;
		}

		// Token: 0x06002BF6 RID: 11254 RVA: 0x000CCEF0 File Offset: 0x000CB0F0
		private bool PlaceChar(char ch, int startPosition, int length, bool overwrite, out MaskedTextResultHint hint)
		{
			return this.PlaceChar(this.maskedTextProvider, ch, startPosition, length, overwrite, out hint);
		}

		// Token: 0x06002BF7 RID: 11255 RVA: 0x000CCF08 File Offset: 0x000CB108
		private bool PlaceChar(MaskedTextProvider provider, char ch, int startPosition, int length, bool overwrite, out MaskedTextResultHint hint)
		{
			this.caretTestPos = startPosition;
			if (startPosition >= this.maskedTextProvider.Length)
			{
				hint = MaskedTextResultHint.UnavailableEditPosition;
				return false;
			}
			if (length > 0)
			{
				int endPosition = startPosition + length - 1;
				return provider.Replace(ch, startPosition, endPosition, out this.caretTestPos, out hint);
			}
			if (overwrite)
			{
				return provider.Replace(ch, startPosition, out this.caretTestPos, out hint);
			}
			return provider.InsertAt(ch, startPosition, out this.caretTestPos, out hint);
		}

		// Token: 0x06002BF8 RID: 11256 RVA: 0x000CCF74 File Offset: 0x000CB174
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			bool flag = base.ProcessCmdKey(ref msg, keyData);
			if (!flag && keyData == (Keys)131137)
			{
				base.SelectAll();
				flag = true;
			}
			return flag;
		}

		// Token: 0x06002BF9 RID: 11257 RVA: 0x000CCFA0 File Offset: 0x000CB1A0
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected internal override bool ProcessKeyMessage(ref Message m)
		{
			bool flag = base.ProcessKeyMessage(ref m);
			if (this.flagState[MaskedTextBox.IS_NULL_MASK])
			{
				return flag;
			}
			return (m.Msg == 258 && base.ImeWmCharsToIgnore > 0) || flag;
		}

		// Token: 0x06002BFA RID: 11258 RVA: 0x000CCFE2 File Offset: 0x000CB1E2
		private void ResetCulture()
		{
			this.Culture = CultureInfo.CurrentCulture;
		}

		// Token: 0x06002BFB RID: 11259 RVA: 0x0000704A File Offset: 0x0000524A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new void ScrollToCaret()
		{
		}

		// Token: 0x06002BFC RID: 11260 RVA: 0x000CCFEF File Offset: 0x000CB1EF
		private void SetMaskedTextProvider(MaskedTextProvider newProvider)
		{
			this.SetMaskedTextProvider(newProvider, null);
		}

		// Token: 0x06002BFD RID: 11261 RVA: 0x000CCFFC File Offset: 0x000CB1FC
		private void SetMaskedTextProvider(MaskedTextProvider newProvider, string textOnInitializingMask)
		{
			newProvider.IncludePrompt = this.maskedTextProvider.IncludePrompt;
			newProvider.IncludeLiterals = this.maskedTextProvider.IncludeLiterals;
			newProvider.SkipLiterals = this.maskedTextProvider.SkipLiterals;
			newProvider.ResetOnPrompt = this.maskedTextProvider.ResetOnPrompt;
			newProvider.ResetOnSpace = this.maskedTextProvider.ResetOnSpace;
			if (this.flagState[MaskedTextBox.IS_NULL_MASK] && textOnInitializingMask == null)
			{
				this.maskedTextProvider = newProvider;
				return;
			}
			int position = 0;
			MaskedTextResultHint maskedTextResultHint = MaskedTextResultHint.NoEffect;
			MaskedTextProvider maskedTextProvider = this.maskedTextProvider;
			bool flag = maskedTextProvider.Mask == newProvider.Mask;
			string a;
			bool flag2;
			if (textOnInitializingMask != null)
			{
				a = textOnInitializingMask;
				flag2 = !newProvider.Set(textOnInitializingMask, out position, out maskedTextResultHint);
			}
			else
			{
				a = this.TextOutput;
				int i = maskedTextProvider.AssignedEditPositionCount;
				int num = 0;
				int num2 = 0;
				while (i > 0)
				{
					num = maskedTextProvider.FindAssignedEditPositionFrom(num, true);
					if (flag)
					{
						num2 = num;
					}
					else
					{
						num2 = newProvider.FindEditPositionFrom(num2, true);
						if (num2 == MaskedTextProvider.InvalidIndex)
						{
							newProvider.Clear();
							position = newProvider.Length;
							maskedTextResultHint = MaskedTextResultHint.UnavailableEditPosition;
							break;
						}
					}
					if (!newProvider.Replace(maskedTextProvider[num], num2, out position, out maskedTextResultHint))
					{
						flag = false;
						newProvider.Clear();
						break;
					}
					num++;
					num2++;
					i--;
				}
				flag2 = !MaskedTextProvider.GetOperationResultFromHint(maskedTextResultHint);
			}
			this.maskedTextProvider = newProvider;
			if (this.flagState[MaskedTextBox.IS_NULL_MASK])
			{
				this.flagState[MaskedTextBox.IS_NULL_MASK] = false;
			}
			if (flag2)
			{
				this.OnMaskInputRejected(new MaskInputRejectedEventArgs(position, maskedTextResultHint));
			}
			if (newProvider.IsPassword)
			{
				this.SetEditControlPasswordChar('\0');
			}
			EventArgs empty = EventArgs.Empty;
			if (textOnInitializingMask != null || maskedTextProvider.Mask != newProvider.Mask)
			{
				this.OnMaskChanged(empty);
			}
			this.SetWindowText(this.GetFormattedDisplayString(), a != this.TextOutput, flag);
		}

		// Token: 0x06002BFE RID: 11262 RVA: 0x000CD1D3 File Offset: 0x000CB3D3
		private void SetText()
		{
			this.SetWindowText(this.GetFormattedDisplayString(), true, false);
		}

		// Token: 0x06002BFF RID: 11263 RVA: 0x000CD1E3 File Offset: 0x000CB3E3
		private void SetWindowText()
		{
			this.SetWindowText(this.GetFormattedDisplayString(), false, true);
		}

		// Token: 0x06002C00 RID: 11264 RVA: 0x000CD1F4 File Offset: 0x000CB3F4
		private void SetWindowText(string text, bool raiseTextChangedEvent, bool preserveCaret)
		{
			this.flagState[MaskedTextBox.QUERY_BASE_TEXT] = true;
			try
			{
				if (preserveCaret)
				{
					this.caretTestPos = base.SelectionStart;
				}
				this.WindowText = text;
				if (raiseTextChangedEvent)
				{
					this.OnTextChanged(EventArgs.Empty);
				}
				if (preserveCaret)
				{
					base.SelectionStart = this.caretTestPos;
				}
			}
			finally
			{
				this.flagState[MaskedTextBox.QUERY_BASE_TEXT] = false;
			}
		}

		// Token: 0x06002C01 RID: 11265 RVA: 0x000CD26C File Offset: 0x000CB46C
		private bool ShouldSerializeCulture()
		{
			return !CultureInfo.CurrentCulture.Equals(this.Culture);
		}

		// Token: 0x06002C02 RID: 11266 RVA: 0x0000704A File Offset: 0x0000524A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new void Undo()
		{
		}

		// Token: 0x06002C03 RID: 11267 RVA: 0x000CD281 File Offset: 0x000CB481
		public object ValidateText()
		{
			return this.PerformTypeValidation(null);
		}

		// Token: 0x06002C04 RID: 11268 RVA: 0x000CD28C File Offset: 0x000CB48C
		private bool WmClear()
		{
			if (!this.ReadOnly)
			{
				int startPosition;
				int selectionLen;
				base.GetSelectionStartAndLength(out startPosition, out selectionLen);
				this.Delete(Keys.Delete, startPosition, selectionLen);
				return true;
			}
			return false;
		}

		// Token: 0x06002C05 RID: 11269 RVA: 0x000CD2B8 File Offset: 0x000CB4B8
		private bool WmCopy()
		{
			if (this.maskedTextProvider.IsPassword)
			{
				return false;
			}
			string selectedText = this.GetSelectedText();
			try
			{
				IntSecurity.ClipboardWrite.Assert();
				if (selectedText.Length == 0)
				{
					Clipboard.Clear();
				}
				else
				{
					Clipboard.SetText(selectedText);
				}
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsSecurityOrCriticalException(ex))
				{
					throw;
				}
			}
			return true;
		}

		// Token: 0x06002C06 RID: 11270 RVA: 0x000CD31C File Offset: 0x000CB51C
		private bool WmImeComposition(ref Message m)
		{
			if (ImeModeConversion.InputLanguageTable == ImeModeConversion.KoreanTable)
			{
				byte b = 0;
				if ((m.LParam.ToInt32() & 8) != 0)
				{
					b = 1;
				}
				else if ((m.LParam.ToInt32() & 2048) != 0)
				{
					b = 2;
				}
				if (b != 0 && this.flagState[MaskedTextBox.IME_ENDING_COMPOSITION])
				{
					return this.flagState[MaskedTextBox.IME_COMPLETING];
				}
			}
			return false;
		}

		// Token: 0x06002C07 RID: 11271 RVA: 0x000CD38C File Offset: 0x000CB58C
		private bool WmImeStartComposition()
		{
			int num;
			int num2;
			base.GetSelectionStartAndLength(out num, out num2);
			int num3 = this.maskedTextProvider.FindEditPositionFrom(num, true);
			if (num3 != MaskedTextProvider.InvalidIndex)
			{
				if (num2 > 0 && ImeModeConversion.InputLanguageTable == ImeModeConversion.KoreanTable)
				{
					int num4 = this.maskedTextProvider.FindEditPositionFrom(num + num2 - 1, false);
					if (num4 < num3)
					{
						this.ImeComplete();
						this.OnMaskInputRejected(new MaskInputRejectedEventArgs(num, MaskedTextResultHint.UnavailableEditPosition));
						return true;
					}
					num2 = num4 - num3 + 1;
					this.Delete(Keys.Delete, num3, num2);
				}
				if (num != num3)
				{
					this.caretTestPos = num3;
					base.SelectionStart = this.caretTestPos;
				}
				this.SelectionLength = 0;
				return false;
			}
			this.ImeComplete();
			this.OnMaskInputRejected(new MaskInputRejectedEventArgs(num, MaskedTextResultHint.UnavailableEditPosition));
			return true;
		}

		// Token: 0x06002C08 RID: 11272 RVA: 0x000CD440 File Offset: 0x000CB640
		private void WmPaste()
		{
			if (this.ReadOnly)
			{
				return;
			}
			string text;
			try
			{
				IntSecurity.ClipboardRead.Assert();
				text = Clipboard.GetText();
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsSecurityOrCriticalException(ex))
				{
					throw;
				}
				return;
			}
			this.PasteInt(text);
		}

		// Token: 0x06002C09 RID: 11273 RVA: 0x000CD490 File Offset: 0x000CB690
		private void WmPrint(ref Message m)
		{
			base.WndProc(ref m);
			if ((2 & (int)((long)m.LParam)) != 0 && Application.RenderWithVisualStyles && base.BorderStyle == BorderStyle.Fixed3D)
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

		// Token: 0x06002C0A RID: 11274 RVA: 0x000CD57C File Offset: 0x000CB77C
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg <= 183)
			{
				if (msg != 123)
				{
					if (msg != 183)
					{
						goto IL_5D;
					}
					return;
				}
			}
			else
			{
				switch (msg)
				{
				case 197:
				case 199:
					return;
				case 198:
					break;
				default:
					if (msg == 772)
					{
						return;
					}
					if (msg == 791)
					{
						this.WmPrint(ref m);
						return;
					}
					goto IL_5D;
				}
			}
			base.ClearUndo();
			base.WndProc(ref m);
			return;
			IL_5D:
			if (this.flagState[MaskedTextBox.IS_NULL_MASK])
			{
				base.WndProc(ref m);
				return;
			}
			msg = m.Msg;
			if (msg <= 8)
			{
				if (msg == 7)
				{
					this.WmSetFocus();
					base.WndProc(ref m);
					return;
				}
				if (msg == 8)
				{
					base.WndProc(ref m);
					this.WmKillFocus();
					return;
				}
			}
			else
			{
				switch (msg)
				{
				case 269:
					if (this.WmImeStartComposition())
					{
						return;
					}
					break;
				case 270:
					this.flagState[MaskedTextBox.IME_ENDING_COMPOSITION] = true;
					break;
				case 271:
					if (this.WmImeComposition(ref m))
					{
						return;
					}
					break;
				default:
					switch (msg)
					{
					case 768:
						if (!this.ReadOnly && this.WmCopy())
						{
							this.WmClear();
							return;
						}
						return;
					case 769:
						this.WmCopy();
						return;
					case 770:
						this.WmPaste();
						return;
					case 771:
						this.WmClear();
						return;
					}
					break;
				}
			}
			base.WndProc(ref m);
		}

		// Token: 0x06002C0B RID: 11275 RVA: 0x000CD6CC File Offset: 0x000CB8CC
		private void WmKillFocus()
		{
			base.GetSelectionStartAndLength(out this.caretTestPos, out this.lastSelLength);
			if (this.HidePromptOnLeave && !this.MaskFull)
			{
				this.SetWindowText();
				base.SelectInternal(this.caretTestPos, this.lastSelLength, this.maskedTextProvider.Length);
			}
		}

		// Token: 0x06002C0C RID: 11276 RVA: 0x000CD71E File Offset: 0x000CB91E
		private void WmSetFocus()
		{
			if (this.HidePromptOnLeave && !this.MaskFull)
			{
				this.SetWindowText();
			}
			base.SelectInternal(this.caretTestPos, this.lastSelLength, this.maskedTextProvider.Length);
		}

		// Token: 0x040012B2 RID: 4786
		private const bool forward = true;

		// Token: 0x040012B3 RID: 4787
		private const bool backward = false;

		// Token: 0x040012B4 RID: 4788
		private const string nullMask = "<>";

		// Token: 0x040012B5 RID: 4789
		private static readonly object EVENT_MASKINPUTREJECTED = new object();

		// Token: 0x040012B6 RID: 4790
		private static readonly object EVENT_VALIDATIONCOMPLETED = new object();

		// Token: 0x040012B7 RID: 4791
		private static readonly object EVENT_TEXTALIGNCHANGED = new object();

		// Token: 0x040012B8 RID: 4792
		private static readonly object EVENT_ISOVERWRITEMODECHANGED = new object();

		// Token: 0x040012B9 RID: 4793
		private static readonly object EVENT_MASKCHANGED = new object();

		// Token: 0x040012BA RID: 4794
		private static char systemPwdChar;

		// Token: 0x040012BB RID: 4795
		private const byte imeConvertionNone = 0;

		// Token: 0x040012BC RID: 4796
		private const byte imeConvertionUpdate = 1;

		// Token: 0x040012BD RID: 4797
		private const byte imeConvertionCompleted = 2;

		// Token: 0x040012BE RID: 4798
		private int lastSelLength;

		// Token: 0x040012BF RID: 4799
		private int caretTestPos;

		// Token: 0x040012C0 RID: 4800
		private static int IME_ENDING_COMPOSITION = BitVector32.CreateMask();

		// Token: 0x040012C1 RID: 4801
		private static int IME_COMPLETING = BitVector32.CreateMask(MaskedTextBox.IME_ENDING_COMPOSITION);

		// Token: 0x040012C2 RID: 4802
		private static int HANDLE_KEY_PRESS = BitVector32.CreateMask(MaskedTextBox.IME_COMPLETING);

		// Token: 0x040012C3 RID: 4803
		private static int IS_NULL_MASK = BitVector32.CreateMask(MaskedTextBox.HANDLE_KEY_PRESS);

		// Token: 0x040012C4 RID: 4804
		private static int QUERY_BASE_TEXT = BitVector32.CreateMask(MaskedTextBox.IS_NULL_MASK);

		// Token: 0x040012C5 RID: 4805
		private static int REJECT_INPUT_ON_FIRST_FAILURE = BitVector32.CreateMask(MaskedTextBox.QUERY_BASE_TEXT);

		// Token: 0x040012C6 RID: 4806
		private static int HIDE_PROMPT_ON_LEAVE = BitVector32.CreateMask(MaskedTextBox.REJECT_INPUT_ON_FIRST_FAILURE);

		// Token: 0x040012C7 RID: 4807
		private static int BEEP_ON_ERROR = BitVector32.CreateMask(MaskedTextBox.HIDE_PROMPT_ON_LEAVE);

		// Token: 0x040012C8 RID: 4808
		private static int USE_SYSTEM_PASSWORD_CHAR = BitVector32.CreateMask(MaskedTextBox.BEEP_ON_ERROR);

		// Token: 0x040012C9 RID: 4809
		private static int INSERT_TOGGLED = BitVector32.CreateMask(MaskedTextBox.USE_SYSTEM_PASSWORD_CHAR);

		// Token: 0x040012CA RID: 4810
		private static int CUTCOPYINCLUDEPROMPT = BitVector32.CreateMask(MaskedTextBox.INSERT_TOGGLED);

		// Token: 0x040012CB RID: 4811
		private static int CUTCOPYINCLUDELITERALS = BitVector32.CreateMask(MaskedTextBox.CUTCOPYINCLUDEPROMPT);

		// Token: 0x040012CC RID: 4812
		private char passwordChar;

		// Token: 0x040012CD RID: 4813
		private Type validatingType;

		// Token: 0x040012CE RID: 4814
		private IFormatProvider formatProvider;

		// Token: 0x040012CF RID: 4815
		private MaskedTextProvider maskedTextProvider;

		// Token: 0x040012D0 RID: 4816
		private InsertKeyMode insertMode;

		// Token: 0x040012D1 RID: 4817
		private HorizontalAlignment textAlign;

		// Token: 0x040012D2 RID: 4818
		private BitVector32 flagState;
	}
}
