using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x0200001E RID: 30
	public class ToolbarTextBox : ToolbarItem, IPostBackDataHandler
	{
		// Token: 0x1400000A RID: 10
		// (add) Token: 0x060001A2 RID: 418 RVA: 0x00008138 File Offset: 0x00007138
		// (remove) Token: 0x060001A3 RID: 419 RVA: 0x0000815C File Offset: 0x0000715C
		public event EventHandler TextChanged;

		// Token: 0x060001A4 RID: 420 RVA: 0x00008180 File Offset: 0x00007180
		public ToolbarTextBox()
		{
			this._TextBox = new InternalTextBox();
			this._TextBox.TextChanged += this.OnTextChanged;
			this._IsTrackingVS = false;
			this._HelperID = null;
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x000081C4 File Offset: 0x000071C4
		public override object Clone()
		{
			ToolbarTextBox toolbarTextBox = (ToolbarTextBox)base.Clone();
			toolbarTextBox.TextChanged = this.TextChanged;
			toolbarTextBox._CssWrapper = this._CssWrapper;
			toolbarTextBox._TextBox = new InternalTextBox();
			if (this._IsTrackingVS)
			{
				((IStateManager)toolbarTextBox).TrackViewState();
			}
			foreach (object obj in this._TextBox.Attributes.Keys)
			{
				string key = (string)obj;
				toolbarTextBox._TextBox.Attributes.Add(key, this._TextBox.Attributes[key]);
			}
			foreach (object obj2 in this._TextBox.VS.Keys)
			{
				string text = (string)obj2;
				PropertyInfo property = toolbarTextBox._TextBox.GetType().GetProperty(text);
				if (property != null && property.CanRead && property.CanWrite)
				{
					object value = property.GetValue(this._TextBox, null);
					if (value != null)
					{
						property.SetValue(toolbarTextBox._TextBox, value, null);
					}
				}
				else
				{
					object obj3 = this._TextBox.VS[text];
					if (obj3 is ICloneable)
					{
						obj3 = ((ICloneable)obj3).Clone();
					}
					toolbarTextBox._TextBox.VS[text] = obj3;
				}
			}
			toolbarTextBox._TextBox.Font.CopyFrom(this._TextBox.Font);
			return toolbarTextBox;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00008398 File Offset: 0x00007398
		protected internal override void SetViewStateDirty()
		{
			base.SetViewStateDirty();
			Hashtable hashtable = new Hashtable();
			foreach (object obj in this._TextBox.Attributes.Keys)
			{
				string key = (string)obj;
				hashtable[key] = this._TextBox.Attributes[key];
			}
			this._TextBox.Attributes.Clear();
			foreach (object obj2 in hashtable.Keys)
			{
				string key2 = (string)obj2;
				this._TextBox.Attributes[key2] = (string)hashtable[key2];
			}
			foreach (object obj3 in this._TextBox.VS.Keys)
			{
				string name = (string)obj3;
				PropertyInfo property = this._TextBox.GetType().GetProperty(name);
				if (property != null && property.CanRead && property.CanWrite)
				{
					object value = property.GetValue(this._TextBox, null);
					property.SetValue(this._TextBox, value, null);
				}
			}
			this._TextBox.Font.CopyFrom(this._TextBox.Font);
			foreach (object obj4 in this._TextBox.VS.Values)
			{
				StateItem stateItem = (StateItem)obj4;
				stateItem.IsDirty = true;
			}
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x000085D8 File Offset: 0x000075D8
		protected virtual void OnTextChanged(object sender, EventArgs e)
		{
			if (this.TextChanged != null)
			{
				this.TextChanged(this, e);
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x000085FC File Offset: 0x000075FC
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x00008628 File Offset: 0x00007628
		[ResDescription("InnerControlStyle")]
		[DefaultValue(typeof(CssCollection), "")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[Browsable(false)]
		public CssCollection Style
		{
			get
			{
				if (this._CssWrapper == null)
				{
					this._CssWrapper = new CssWrapper(this._TextBox);
				}
				return this._CssWrapper;
			}
			set
			{
				CssCollection style = this.Style;
				style.Clear();
				style.Merge(value, true);
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001AA RID: 426 RVA: 0x0000864C File Offset: 0x0000764C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Style ControlStyle
		{
			get
			{
				return this._TextBox.ControlStyle;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00008664 File Offset: 0x00007664
		// (set) Token: 0x060001AC RID: 428 RVA: 0x0000867C File Offset: 0x0000767C
		[Bindable(true)]
		[TypeConverter(typeof(WebColorConverter))]
		[ResDescription("InnerControlBackColor")]
		[Category("Appearance")]
		[DefaultValue(typeof(Color), "")]
		public virtual Color BackColor
		{
			get
			{
				return this._TextBox.BackColor;
			}
			set
			{
				this._TextBox.BackColor = value;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060001AD RID: 429 RVA: 0x00008698 File Offset: 0x00007698
		// (set) Token: 0x060001AE RID: 430 RVA: 0x000086B0 File Offset: 0x000076B0
		[ResDescription("InnerControlBorderColor")]
		[TypeConverter(typeof(WebColorConverter))]
		[Bindable(true)]
		[Category("Appearance")]
		[DefaultValue(typeof(Color), "")]
		public virtual Color BorderColor
		{
			get
			{
				return this._TextBox.BorderColor;
			}
			set
			{
				this._TextBox.BorderColor = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001AF RID: 431 RVA: 0x000086CC File Offset: 0x000076CC
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x000086E4 File Offset: 0x000076E4
		[Category("Appearance")]
		[ResDescription("InnerControlBorderWidth")]
		[DefaultValue(typeof(Unit), "")]
		[Bindable(true)]
		public virtual Unit BorderWidth
		{
			get
			{
				return this._TextBox.BorderWidth;
			}
			set
			{
				this._TextBox.BorderWidth = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x00008700 File Offset: 0x00007700
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x00008718 File Offset: 0x00007718
		[Bindable(true)]
		[Category("Appearance")]
		[DefaultValue(BorderStyle.NotSet)]
		[ResDescription("InnerControlBorderStyle")]
		public virtual BorderStyle BorderStyle
		{
			get
			{
				return this._TextBox.BorderStyle;
			}
			set
			{
				this._TextBox.BorderStyle = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x00008734 File Offset: 0x00007734
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x0000874C File Offset: 0x0000774C
		[ResDescription("InnerControlCssClass")]
		[Bindable(true)]
		[Category("Appearance")]
		[DefaultValue("")]
		public virtual string CssClass
		{
			get
			{
				return this._TextBox.CssClass;
			}
			set
			{
				this._TextBox.CssClass = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x00008768 File Offset: 0x00007768
		[Category("Appearance")]
		[ResDescription("InnerControlFont")]
		[DefaultValue(null)]
		[NotifyParentProperty(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public virtual FontInfo Font
		{
			get
			{
				return this._TextBox.Font;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x00008780 File Offset: 0x00007780
		// (set) Token: 0x060001B7 RID: 439 RVA: 0x00008798 File Offset: 0x00007798
		[ResDescription("InnerControlForeColor")]
		[DefaultValue(typeof(Color), "")]
		[Category("Appearance")]
		[TypeConverter(typeof(WebColorConverter))]
		[Bindable(true)]
		public virtual Color ForeColor
		{
			get
			{
				return this._TextBox.ForeColor;
			}
			set
			{
				this._TextBox.ForeColor = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x000087B4 File Offset: 0x000077B4
		// (set) Token: 0x060001B9 RID: 441 RVA: 0x000087CC File Offset: 0x000077CC
		[Category("Layout")]
		[Bindable(true)]
		[DefaultValue(typeof(Unit), "")]
		[ResDescription("InnerControlHeight")]
		public virtual Unit Height
		{
			get
			{
				return this._TextBox.Height;
			}
			set
			{
				this._TextBox.Height = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001BA RID: 442 RVA: 0x000087E8 File Offset: 0x000077E8
		// (set) Token: 0x060001BB RID: 443 RVA: 0x00008800 File Offset: 0x00007800
		[ResDescription("InnerControlWidth")]
		[DefaultValue(typeof(Unit), "")]
		[Bindable(true)]
		[Category("Layout")]
		public virtual Unit Width
		{
			get
			{
				return this._TextBox.Width;
			}
			set
			{
				this._TextBox.Width = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001BC RID: 444 RVA: 0x0000881C File Offset: 0x0000781C
		// (set) Token: 0x060001BD RID: 445 RVA: 0x0000885C File Offset: 0x0000785C
		[DefaultValue(false)]
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("AutoPostBack")]
		[Category("Behavior")]
		public virtual bool AutoPostBack
		{
			get
			{
				if (base.ViewState["AutoPostBack"] != null)
				{
					return this._TextBox.AutoPostBack;
				}
				Toolbar parentToolbar = this.ParentToolbar;
				return parentToolbar != null && parentToolbar.AutoPostBack;
			}
			set
			{
				base.ViewState["AutoPostBack"] = value;
				this._TextBox.AutoPostBack = value;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001BE RID: 446 RVA: 0x0000888C File Offset: 0x0000788C
		// (set) Token: 0x060001BF RID: 447 RVA: 0x000088A4 File Offset: 0x000078A4
		[DefaultValue(0)]
		[ResDescription("TextBoxColumns")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[Category("Appearance")]
		public virtual int Columns
		{
			get
			{
				return this._TextBox.Columns;
			}
			set
			{
				this._TextBox.Columns = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x000088C0 File Offset: 0x000078C0
		// (set) Token: 0x060001C1 RID: 449 RVA: 0x000088D8 File Offset: 0x000078D8
		[Category("Behavior")]
		[ResDescription("TextBoxMaxLength")]
		[DefaultValue(0)]
		[PersistenceMode(PersistenceMode.Attribute)]
		public virtual int MaxLength
		{
			get
			{
				return this._TextBox.MaxLength;
			}
			set
			{
				this._TextBox.MaxLength = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x000088F4 File Offset: 0x000078F4
		// (set) Token: 0x060001C3 RID: 451 RVA: 0x00008914 File Offset: 0x00007914
		[DefaultValue(ToolbarTextBoxMode.SingleLine)]
		[Category("Behavior")]
		[ResDescription("TextBoxTextMode")]
		[PersistenceMode(PersistenceMode.Attribute)]
		public virtual ToolbarTextBoxMode TextMode
		{
			get
			{
				if (this._TextBox.TextMode != TextBoxMode.Password)
				{
					return ToolbarTextBoxMode.SingleLine;
				}
				return ToolbarTextBoxMode.Password;
			}
			set
			{
				this._TextBox.TextMode = ((value == ToolbarTextBoxMode.Password) ? TextBoxMode.Password : TextBoxMode.SingleLine);
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x00008934 File Offset: 0x00007934
		// (set) Token: 0x060001C5 RID: 453 RVA: 0x0000894C File Offset: 0x0000794C
		[Category("Appearance")]
		[ResDescription("TextBoxText")]
		[DefaultValue("")]
		[PersistenceMode(PersistenceMode.Attribute)]
		public virtual string Text
		{
			get
			{
				return this._TextBox.Text;
			}
			set
			{
				this._TextBox.Text = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x00008968 File Offset: 0x00007968
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x00008980 File Offset: 0x00007980
		[ResDescription("TextBoxReadOnly")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[Category("Behavior")]
		[DefaultValue(false)]
		public virtual bool ReadOnly
		{
			get
			{
				return this._TextBox.ReadOnly;
			}
			set
			{
				this._TextBox.ReadOnly = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x0000899C File Offset: 0x0000799C
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x000089B4 File Offset: 0x000079B4
		public override string AccessKey
		{
			get
			{
				return this._TextBox.AccessKey;
			}
			set
			{
				this._TextBox.AccessKey = value;
				base.AccessKey = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001CA RID: 458 RVA: 0x000089D8 File Offset: 0x000079D8
		// (set) Token: 0x060001CB RID: 459 RVA: 0x000089F0 File Offset: 0x000079F0
		public override bool Enabled
		{
			get
			{
				return this._TextBox.Enabled;
			}
			set
			{
				this._TextBox.Enabled = value;
				base.Enabled = value;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001CC RID: 460 RVA: 0x00008A14 File Offset: 0x00007A14
		// (set) Token: 0x060001CD RID: 461 RVA: 0x00008A2C File Offset: 0x00007A2C
		public override short TabIndex
		{
			get
			{
				return this._TextBox.TabIndex;
			}
			set
			{
				this._TextBox.TabIndex = value;
				base.TabIndex = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00008A50 File Offset: 0x00007A50
		// (set) Token: 0x060001CF RID: 463 RVA: 0x00008A68 File Offset: 0x00007A68
		public override string ToolTip
		{
			get
			{
				return this._TextBox.ToolTip;
			}
			set
			{
				this._TextBox.ToolTip = value;
				base.ToolTip = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00008A8C File Offset: 0x00007A8C
		internal string HelperID
		{
			get
			{
				if (this._HelperID == null)
				{
					Toolbar parentToolbar = this.ParentToolbar;
					if (parentToolbar == null)
					{
						return string.Empty;
					}
					this._HelperID = string.Concat(new string[]
					{
						"__",
						parentToolbar.ClientID,
						"_",
						this.Index.ToString(),
						"__"
					});
				}
				return this._HelperID;
			}
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00008AFC File Offset: 0x00007AFC
		private bool ProcessData(string newText)
		{
			if (this.Text != newText)
			{
				this.Text = newText;
				return true;
			}
			return false;
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x00008B24 File Offset: 0x00007B24
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string text = postCollection[this.HelperID];
			return text != null && this.ProcessData(text);
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00008B4C File Offset: 0x00007B4C
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.OnTextChanged(this, EventArgs.Empty);
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00008B68 File Offset: 0x00007B68
		internal void SetupHiddenHelper(bool isUpLevel)
		{
			this._TextBox.ID = this.HelperID;
			Toolbar parentToolbar = this.ParentToolbar;
			if (isUpLevel && parentToolbar != null && parentToolbar.Page != null)
			{
				parentToolbar.Page.RegisterHiddenField(this.HelperID, (this.TextMode != ToolbarTextBoxMode.Password) ? this._TextBox.Text : string.Empty);
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x00008BC8 File Offset: 0x00007BC8
		protected override CssCollection CurrentStyle
		{
			get
			{
				CssCollection currentStyle = base.CurrentStyle;
				if (currentStyle["font-family"] != null && base.DefaultStyle["font-family"] == null && this.Font.Names.Length > 0)
				{
					currentStyle.Remove("font-family");
				}
				if (currentStyle["font-size"] != null && base.DefaultStyle["font-size"] == null && !this.Font.Size.IsEmpty)
				{
					currentStyle.Remove("font-size");
				}
				if (currentStyle["font-weight"] != null && base.DefaultStyle["font-weight"] == null && this.Font.Bold)
				{
					currentStyle.Remove("font-weight");
				}
				if (currentStyle["font-style"] != null && base.DefaultStyle["font-style"] == null && this.Font.Italic)
				{
					currentStyle.Remove("font-style");
				}
				return currentStyle;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x00008CC4 File Offset: 0x00007CC4
		protected override string UpLevelTag
		{
			get
			{
				return "ToolbarTextBox";
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00008CD8 File Offset: 0x00007CD8
		protected override void WriteItemAttributes(HtmlTextWriter writer)
		{
			base.WriteItemAttributes(writer);
			string cssClass = this.CssClass;
			if (cssClass.Length > 0)
			{
				writer.WriteAttribute("class", cssClass);
			}
			string text = string.Empty;
			Color c = this.ForeColor;
			if (!c.IsEmpty)
			{
				text = text + "color:" + ColorTranslator.ToHtml(c) + ";";
			}
			c = this.BackColor;
			if (!c.IsEmpty)
			{
				text = text + "background-color:" + ColorTranslator.ToHtml(c) + ";";
			}
			c = this.BorderColor;
			if (!c.IsEmpty)
			{
				text = text + "border-color:" + ColorTranslator.ToHtml(c) + ";";
			}
			BorderStyle borderStyle = this.BorderStyle;
			Unit unit = this.BorderWidth;
			if (borderStyle != BorderStyle.NotSet)
			{
				text = text + "border-style:" + Enum.Format(typeof(BorderStyle), borderStyle, "G") + ";";
			}
			if (!unit.IsEmpty)
			{
				text = text + "border-width:" + unit.ToString(CultureInfo.InvariantCulture) + ";";
				if (borderStyle == BorderStyle.NotSet && unit.Value != 0.0)
				{
					text += "border-style:solid;";
				}
			}
			FontInfo font = this.Font;
			string[] names = font.Names;
			if (names.Length > 0)
			{
				text += "font-family:";
				for (int i = 0; i < names.Length; i++)
				{
					if (i > 0)
					{
						text += ",";
					}
					text += names[i];
				}
				text += ";";
			}
			FontUnit size = font.Size;
			if (!size.IsEmpty)
			{
				text = text + "font-size:" + size.ToString(CultureInfo.InvariantCulture) + ";";
			}
			if (font.Bold)
			{
				text += "font-weight:bold;";
			}
			if (font.Italic)
			{
				text += "font-style:italic;";
			}
			bool underline = font.Underline;
			bool overline = font.Overline;
			bool strikeout = font.Strikeout;
			string text2 = string.Empty;
			if (underline)
			{
				text2 = "underline";
			}
			if (overline)
			{
				text2 += " overline";
			}
			if (strikeout)
			{
				text2 += " line-through";
			}
			if (text2.Length > 0)
			{
				text = text + "text-decoration:" + text2 + ";";
			}
			unit = this.Height;
			if (!unit.IsEmpty)
			{
				text = text + "height:" + unit.ToString(CultureInfo.InvariantCulture) + ";";
			}
			unit = this.Width;
			if (!unit.IsEmpty)
			{
				text = text + "width:" + unit.ToString(CultureInfo.InvariantCulture) + ";";
			}
			text += this.Style.CssText;
			writer.WriteAttribute("style", text);
			writer.WriteAttribute("type", (this.TextMode == ToolbarTextBoxMode.Password) ? "password" : "text");
			if (this.Columns > 0)
			{
				writer.WriteAttribute("size", this.Columns.ToString());
			}
			if (this.MaxLength > 0)
			{
				writer.WriteAttribute("maxlength", this.MaxLength.ToString());
			}
			if (this.ReadOnly)
			{
				writer.WriteAttribute("readonly", this.ReadOnly.ToString());
			}
			if (this.Text != string.Empty && this.TextMode != ToolbarTextBoxMode.Password)
			{
				writer.WriteAttribute("value", this.Text, true);
			}
			if (this.Enabled)
			{
				writer.WriteAttribute("onpropertychange", "window.document.all." + this.HelperID + ".value=value");
				writer.WriteAttribute("onchange", string.Concat(new object[]
				{
					"window.document.all.",
					this.HelperID,
					".value=",
					this.ParentToolbar.ClientID,
					".getItem(",
					this.Index,
					").getAttribute('value')"
				}));
				writer.WriteAttribute("onkeyup", string.Concat(new object[]
				{
					"window.document.all.",
					this.HelperID,
					".value=",
					this.ParentToolbar.ClientID,
					".getItem(",
					this.Index,
					").getAttribute('value')"
				}));
			}
			else
			{
				writer.WriteAttribute("disabled", "true");
			}
			Toolbar parentToolbar = this.ParentToolbar;
			string text3 = "if (event.keyCode==13){event.returnValue=false;";
			if (this.Enabled && parentToolbar != null && parentToolbar.Page != null)
			{
				string str = string.Concat(new string[]
				{
					"if (",
					parentToolbar.ClientID,
					".getAttribute('_submitting') == null){",
					parentToolbar.ClientID,
					".setAttribute('_submitting', 'true');window.setTimeout('",
					parentToolbar.Page.GetPostBackEventReference(this._TextBox).Replace("'", "\\'"),
					"', 0, 'JScript');}"
				});
				if (this.AutoPostBack)
				{
					text3 += "blur();";
					writer.WriteAttribute("_origVal", (this.TextMode != ToolbarTextBoxMode.Password) ? this.Text : string.Empty, true);
					writer.WriteAttribute("onblur", "JScript:if (value != _origVal)" + str);
				}
				else
				{
					text3 = text3 + str + ";";
				}
			}
			text3 += "}";
			writer.WriteAttribute("onkeydown", text3);
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00009280 File Offset: 0x00008280
		protected override void DownLevelContent(HtmlTextWriter inlineWriter)
		{
			HtmlTextWriter htmlTextWriter = (HtmlTextWriter)inlineWriter.InnerWriter;
			Toolbar parentToolbar = this.ParentToolbar;
			if (this.Enabled && this.AutoPostBack && parentToolbar != null && parentToolbar.Page != null)
			{
				htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Onchange, parentToolbar.Page.GetPostBackEventReference(this._TextBox));
			}
			if (this.Font.Names.Length == 0)
			{
				string text = this.CurrentStyle["font"];
				string text2 = this.CurrentStyle["font-family"];
				string text3 = this.CurrentStyle["font-size"];
				string text4 = this.CurrentStyle["font-weight"];
				string text5 = this.CurrentStyle["font-style"];
				if (text != null)
				{
					this._TextBox.Style["font"] = text;
				}
				if (text2 != null)
				{
					this._TextBox.Style["font-family"] = text2;
				}
				if (text3 != null)
				{
					this._TextBox.Style["font-size"] = text3;
				}
				if (text4 != null)
				{
					this._TextBox.Style["font-weight"] = text4;
				}
				if (text5 != null)
				{
					this._TextBox.Style["font-style"] = text5;
				}
			}
			this._TextBox.RenderControl(htmlTextWriter);
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x000093D0 File Offset: 0x000083D0
		protected override void DesignerContent(HtmlTextWriter writer)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			if (this.Font.Names.Length == 0)
			{
				string text = this.CurrentStyle["font"];
				string text2 = this.CurrentStyle["font-family"];
				string text3 = this.CurrentStyle["font-size"];
				string text4 = this.CurrentStyle["font-weight"];
				string text5 = this.CurrentStyle["font-style"];
				if (text != null && this._TextBox.Style["font"] == null)
				{
					this._TextBox.Style["font"] = text;
					flag = true;
				}
				if (text2 != null && this._TextBox.Style["font-family"] == null)
				{
					this._TextBox.Style["font-family"] = text2;
					flag2 = true;
				}
				if (text3 != null && this._TextBox.Style["font-size"] == null)
				{
					this._TextBox.Style["font-size"] = text3;
					flag3 = true;
				}
				if (text4 != null && this._TextBox.Style["font-weight"] == null)
				{
					this._TextBox.Style["font-weight"] = text4;
					flag4 = true;
				}
				if (text5 != null && this._TextBox.Style["font-style"] == null)
				{
					this._TextBox.Style["font-style"] = text5;
					flag5 = true;
				}
			}
			this._TextBox.RenderControl(writer);
			if (flag)
			{
				this._TextBox.Style.Remove("font");
			}
			if (flag2)
			{
				this._TextBox.Style.Remove("font-family");
			}
			if (flag3)
			{
				this._TextBox.Style.Remove("font-size");
			}
			if (flag4)
			{
				this._TextBox.Style.Remove("font-weight");
			}
			if (flag5)
			{
				this._TextBox.Style.Remove("font-style");
			}
		}

		// Token: 0x060001DA RID: 474 RVA: 0x000095E0 File Offset: 0x000085E0
		protected override object SaveViewState()
		{
			object obj = base.SaveViewState();
			object obj2 = this._TextBox.SaveVS();
			if (obj != null || obj2 != null)
			{
				return new object[]
				{
					obj,
					obj2
				};
			}
			return null;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00009618 File Offset: 0x00008618
		protected override void LoadViewState(object savedState)
		{
			if (savedState == null)
			{
				return;
			}
			object[] array = (object[])savedState;
			if (array[0] != null)
			{
				base.LoadViewState(array[0]);
			}
			if (array[1] != null)
			{
				this._TextBox.LoadVS(array[1]);
			}
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00009654 File Offset: 0x00008654
		protected override void TrackViewState()
		{
			base.TrackViewState();
			this._TextBox.TrackVS();
			this._IsTrackingVS = true;
		}

		// Token: 0x0400004E RID: 78
		private InternalTextBox _TextBox;

		// Token: 0x0400004F RID: 79
		private CssWrapper _CssWrapper;

		// Token: 0x04000050 RID: 80
		private bool _IsTrackingVS;

		// Token: 0x04000051 RID: 81
		private string _HelperID;
	}
}
