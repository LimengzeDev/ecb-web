using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000021 RID: 33
	[ParseChildren(true, "Items")]
	[PersistChildren(true)]
	public class ToolbarDropDownList : ToolbarItem, IPostBackDataHandler
	{
		// Token: 0x1400000B RID: 11
		// (add) Token: 0x060001E2 RID: 482 RVA: 0x000096E0 File Offset: 0x000086E0
		// (remove) Token: 0x060001E3 RID: 483 RVA: 0x00009704 File Offset: 0x00008704
		public event EventHandler SelectedIndexChanged;

		// Token: 0x060001E4 RID: 484 RVA: 0x00009728 File Offset: 0x00008728
		public ToolbarDropDownList()
		{
			this._List = new InternalDropDownList();
			this._List.SelectedIndexChanged += this.OnSelectedIndexChanged;
			this._IsTrackingVS = false;
			this._HelperID = null;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0000976C File Offset: 0x0000876C
		public override object Clone()
		{
			ToolbarDropDownList toolbarDropDownList = (ToolbarDropDownList)base.Clone();
			toolbarDropDownList.SelectedIndexChanged = this.SelectedIndexChanged;
			toolbarDropDownList._List = new InternalDropDownList();
			if (this._IsTrackingVS)
			{
				((IStateManager)toolbarDropDownList).TrackViewState();
			}
			foreach (object obj in this._List.Items)
			{
				ListItem listItem = (ListItem)obj;
				ListItem listItem2 = new ListItem(listItem.Text, listItem.Value);
				if (listItem.Selected)
				{
					listItem2.Selected = true;
				}
				toolbarDropDownList._List.Items.Add(listItem2);
			}
			foreach (object obj2 in this._List.Attributes.Keys)
			{
				string key = (string)obj2;
				toolbarDropDownList._List.Attributes.Add(key, this._List.Attributes[key]);
			}
			foreach (object obj3 in this._List.VS.Keys)
			{
				string text = (string)obj3;
				PropertyInfo property = toolbarDropDownList._List.GetType().GetProperty(text);
				if (property != null && property.CanRead && property.CanWrite)
				{
					object value = property.GetValue(this._List, null);
					property.SetValue(toolbarDropDownList._List, value, null);
				}
				else
				{
					object obj4 = this._List.VS[text];
					if (obj4 is ICloneable)
					{
						obj4 = ((ICloneable)obj4).Clone();
					}
					toolbarDropDownList._List.VS[text] = obj4;
				}
			}
			toolbarDropDownList._List.Font.CopyFrom(this._List.Font);
			return toolbarDropDownList;
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x000099C8 File Offset: 0x000089C8
		protected internal override void SetViewStateDirty()
		{
			base.SetViewStateDirty();
			Hashtable hashtable = new Hashtable();
			foreach (object obj in this._List.Attributes.Keys)
			{
				string key = (string)obj;
				hashtable[key] = this._List.Attributes[key];
			}
			this._List.Attributes.Clear();
			foreach (object obj2 in hashtable.Keys)
			{
				string key2 = (string)obj2;
				this._List.Attributes[key2] = (string)hashtable[key2];
			}
			foreach (object obj3 in this._List.VS.Keys)
			{
				string name = (string)obj3;
				PropertyInfo property = this._List.GetType().GetProperty(name);
				if (property != null && property.CanRead && property.CanWrite)
				{
					object value = property.GetValue(this._List, null);
					property.SetValue(this._List, value, null);
				}
			}
			this._List.Font.CopyFrom(this._List.Font);
			foreach (object obj4 in this._List.VS.Values)
			{
				StateItem stateItem = (StateItem)obj4;
				stateItem.IsDirty = true;
			}
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00009C08 File Offset: 0x00008C08
		protected virtual void OnSelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.SelectedIndexChanged != null)
			{
				this.SelectedIndexChanged(this, e);
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x00009C2C File Offset: 0x00008C2C
		// (set) Token: 0x060001E9 RID: 489 RVA: 0x00009C58 File Offset: 0x00008C58
		[ResDescription("InnerControlStyle")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[Browsable(false)]
		[DefaultValue(typeof(CssCollection), "")]
		public CssCollection Style
		{
			get
			{
				if (this._CssWrapper == null)
				{
					this._CssWrapper = new CssWrapper(this._List);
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

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001EA RID: 490 RVA: 0x00009C7C File Offset: 0x00008C7C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Style ControlStyle
		{
			get
			{
				return this._List.ControlStyle;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001EB RID: 491 RVA: 0x00009C94 File Offset: 0x00008C94
		// (set) Token: 0x060001EC RID: 492 RVA: 0x00009CAC File Offset: 0x00008CAC
		[Category("Appearance")]
		[DefaultValue(typeof(Color), "")]
		[TypeConverter(typeof(WebColorConverter))]
		[ResDescription("InnerControlBackColor")]
		[Bindable(true)]
		public virtual Color BackColor
		{
			get
			{
				return this._List.BackColor;
			}
			set
			{
				this._List.BackColor = value;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001ED RID: 493 RVA: 0x00009CC8 File Offset: 0x00008CC8
		// (set) Token: 0x060001EE RID: 494 RVA: 0x00009CE0 File Offset: 0x00008CE0
		[Bindable(true)]
		[Category("Appearance")]
		[DefaultValue("")]
		[ResDescription("InnerControlCssClass")]
		public virtual string CssClass
		{
			get
			{
				return this._List.CssClass;
			}
			set
			{
				this._List.CssClass = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001EF RID: 495 RVA: 0x00009CFC File Offset: 0x00008CFC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[ResDescription("InnerControlFont")]
		[NotifyParentProperty(true)]
		[Category("Appearance")]
		[DefaultValue(null)]
		public virtual FontInfo Font
		{
			get
			{
				return this._List.Font;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x00009D14 File Offset: 0x00008D14
		// (set) Token: 0x060001F1 RID: 497 RVA: 0x00009D2C File Offset: 0x00008D2C
		[Category("Appearance")]
		[DefaultValue(typeof(Color), "")]
		[TypeConverter(typeof(WebColorConverter))]
		[ResDescription("InnerControlForeColor")]
		[Bindable(true)]
		public virtual Color ForeColor
		{
			get
			{
				return this._List.ForeColor;
			}
			set
			{
				this._List.ForeColor = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001F2 RID: 498 RVA: 0x00009D48 File Offset: 0x00008D48
		// (set) Token: 0x060001F3 RID: 499 RVA: 0x00009D60 File Offset: 0x00008D60
		[ResDescription("InnerControlWidth")]
		[Bindable(true)]
		[Category("Layout")]
		[DefaultValue(typeof(Unit), "")]
		public virtual Unit Width
		{
			get
			{
				return this._List.Width;
			}
			set
			{
				this._List.Width = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x00009D7C File Offset: 0x00008D7C
		// (set) Token: 0x060001F5 RID: 501 RVA: 0x00009DBC File Offset: 0x00008DBC
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("AutoPostBack")]
		[Category("Behavior")]
		[DefaultValue(false)]
		public virtual bool AutoPostBack
		{
			get
			{
				if (base.ViewState["AutoPostBack"] != null)
				{
					return this._List.AutoPostBack;
				}
				Toolbar parentToolbar = this.ParentToolbar;
				return parentToolbar != null && parentToolbar.AutoPostBack;
			}
			set
			{
				base.ViewState["AutoPostBack"] = value;
				this._List.AutoPostBack = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x00009DEC File Offset: 0x00008DEC
		// (set) Token: 0x060001F7 RID: 503 RVA: 0x00009E04 File Offset: 0x00008E04
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Category("Behavior")]
		[Browsable(false)]
		[DefaultValue(0)]
		public virtual int SelectedIndex
		{
			get
			{
				return this._List.SelectedIndex;
			}
			set
			{
				this._List.SelectedIndex = value;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x00009E20 File Offset: 0x00008E20
		[MergableProperty(false)]
		[ResDescription("DropDownItems")]
		[DefaultValue(null)]
		[Category("Data")]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public virtual ListItemCollection Items
		{
			get
			{
				return this._List.Items;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x00009E38 File Offset: 0x00008E38
		[Category("Behavior")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual ListItem SelectedItem
		{
			get
			{
				return this._List.SelectedItem;
			}
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00009E50 File Offset: 0x00008E50
		public virtual void ClearSelection()
		{
			this._List.ClearSelection();
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001FB RID: 507 RVA: 0x00009E68 File Offset: 0x00008E68
		// (set) Token: 0x060001FC RID: 508 RVA: 0x00009E80 File Offset: 0x00008E80
		public override string AccessKey
		{
			get
			{
				return this._List.AccessKey;
			}
			set
			{
				this._List.AccessKey = value;
				base.AccessKey = value;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001FD RID: 509 RVA: 0x00009EA4 File Offset: 0x00008EA4
		// (set) Token: 0x060001FE RID: 510 RVA: 0x00009EBC File Offset: 0x00008EBC
		public override bool Enabled
		{
			get
			{
				return this._List.Enabled;
			}
			set
			{
				this._List.Enabled = value;
				base.Enabled = value;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001FF RID: 511 RVA: 0x00009EE0 File Offset: 0x00008EE0
		// (set) Token: 0x06000200 RID: 512 RVA: 0x00009EF8 File Offset: 0x00008EF8
		public override short TabIndex
		{
			get
			{
				return this._List.TabIndex;
			}
			set
			{
				this._List.TabIndex = value;
				base.TabIndex = value;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000201 RID: 513 RVA: 0x00009F1C File Offset: 0x00008F1C
		// (set) Token: 0x06000202 RID: 514 RVA: 0x00009F34 File Offset: 0x00008F34
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Bindable(false)]
		[Browsable(false)]
		public override string ToolTip
		{
			get
			{
				return this._List.ToolTip;
			}
			set
			{
				this._List.ToolTip = value;
				base.ToolTip = value;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000203 RID: 515 RVA: 0x00009F58 File Offset: 0x00008F58
		// (set) Token: 0x06000204 RID: 516 RVA: 0x00009F70 File Offset: 0x00008F70
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Bindable(true)]
		[Category("Data")]
		[DefaultValue(null)]
		public virtual object DataSource
		{
			get
			{
				return this._List.DataSource;
			}
			set
			{
				this._List.DataSource = value;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000205 RID: 517 RVA: 0x00009F8C File Offset: 0x00008F8C
		// (set) Token: 0x06000206 RID: 518 RVA: 0x00009FA4 File Offset: 0x00008FA4
		[Category("Data")]
		[DefaultValue("")]
		[ResDescription("DropDownDataMember")]
		public virtual string DataMember
		{
			get
			{
				return this._List.DataMember;
			}
			set
			{
				this._List.DataMember = value;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000207 RID: 519 RVA: 0x00009FC0 File Offset: 0x00008FC0
		// (set) Token: 0x06000208 RID: 520 RVA: 0x00009FD8 File Offset: 0x00008FD8
		[Category("Data")]
		[DefaultValue("")]
		[ResDescription("DropDownDataTextFormatString")]
		public virtual string DataTextFormatString
		{
			get
			{
				return this._List.DataTextFormatString;
			}
			set
			{
				this._List.DataTextFormatString = value;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000209 RID: 521 RVA: 0x00009FF4 File Offset: 0x00008FF4
		// (set) Token: 0x0600020A RID: 522 RVA: 0x0000A00C File Offset: 0x0000900C
		[Category("Data")]
		[ResDescription("DropDownDataTextField")]
		[DefaultValue("")]
		public virtual string DataTextField
		{
			get
			{
				return this._List.DataTextField;
			}
			set
			{
				this._List.DataTextField = value;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600020B RID: 523 RVA: 0x0000A028 File Offset: 0x00009028
		// (set) Token: 0x0600020C RID: 524 RVA: 0x0000A040 File Offset: 0x00009040
		[ResDescription("DropDownDataValueField")]
		[Category("Data")]
		[DefaultValue("")]
		public virtual string DataValueField
		{
			get
			{
				return this._List.DataValueField;
			}
			set
			{
				this._List.DataValueField = value;
			}
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0000A05C File Offset: 0x0000905C
		public void DataBind()
		{
			this._List.DataBind();
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600020E RID: 526 RVA: 0x0000A074 File Offset: 0x00009074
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

		// Token: 0x0600020F RID: 527 RVA: 0x0000A0E4 File Offset: 0x000090E4
		private bool ProcessData(string data)
		{
			try
			{
				ListItem listItem = this.Items.FindByValue(data);
				if (listItem != null)
				{
					int num = this.Items.IndexOf(listItem);
					if (num != this.SelectedIndex)
					{
						this.SelectedIndex = num;
						return true;
					}
				}
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0000A148 File Offset: 0x00009148
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string text = postCollection[this.HelperID];
			return text != null && this.ProcessData(text);
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0000A170 File Offset: 0x00009170
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.OnSelectedIndexChanged(this, EventArgs.Empty);
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0000A18C File Offset: 0x0000918C
		internal void SetupHiddenHelper(bool isUpLevel)
		{
			this._List.ID = this.HelperID;
			Toolbar parentToolbar = this.ParentToolbar;
			if (isUpLevel && parentToolbar != null && parentToolbar.Page != null && this._List.SelectedItem != null)
			{
				parentToolbar.Page.RegisterHiddenField(this.HelperID, this._List.SelectedItem.Value);
			}
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0000A1F0 File Offset: 0x000091F0
		private void ResolveSelectedIndex()
		{
			try
			{
				int selectedIndex = this.SelectedIndex;
				if (selectedIndex >= 0 && selectedIndex < this.Items.Count)
				{
					this._List.SelectedIndex = selectedIndex;
				}
			}
			catch
			{
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000214 RID: 532 RVA: 0x0000A244 File Offset: 0x00009244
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

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000215 RID: 533 RVA: 0x0000A340 File Offset: 0x00009340
		protected override string UpLevelTag
		{
			get
			{
				return "ToolbarDropDownList";
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000216 RID: 534 RVA: 0x0000A354 File Offset: 0x00009354
		protected override bool HasUpLevelContent
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0000A364 File Offset: 0x00009364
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
			Unit width = this.Width;
			if (!width.IsEmpty)
			{
				text = text + "width:" + width.ToString(CultureInfo.InvariantCulture) + ";";
			}
			text += this.Style.CssText;
			writer.WriteAttribute("style", text);
			if (this.Enabled)
			{
				string text3 = "if ((event.propertyName!=null)&&(event.propertyName.toLowerCase()=='selectedindex')){window.document.all." + this.HelperID + ".value=options[selectedIndex].value;";
				Toolbar parentToolbar = this.ParentToolbar;
				if (this.AutoPostBack && parentToolbar != null)
				{
					string text4 = text3;
					text3 = string.Concat(new string[]
					{
						text4,
						"if (",
						parentToolbar.ClientID,
						".getAttribute('_submitting') == null){",
						parentToolbar.ClientID,
						".setAttribute('_submitting', 'true');window.setTimeout('",
						parentToolbar.Page.GetPostBackEventReference(this._List).Replace("'", "\\'"),
						"', 0, 'JScript');}"
					});
				}
				text3 += "}";
				writer.WriteAttribute("onpropertychange", text3);
			}
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000A620 File Offset: 0x00009620
		protected override void UpLevelContent(HtmlTextWriter writer)
		{
			this.ResolveSelectedIndex();
			writer.WriteLine();
			writer.Indent++;
			foreach (object obj in this._List.Items)
			{
				ListItem listItem = (ListItem)obj;
				writer.WriteBeginTag("option");
				if (listItem.Selected)
				{
					writer.WriteAttribute("selected", "selected", false);
				}
				writer.WriteAttribute("value", listItem.Value, true);
				writer.Write('>');
				HttpUtility.HtmlEncode(listItem.Text, writer);
				writer.WriteEndTag("option");
				writer.WriteLine();
			}
			writer.Indent--;
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000A708 File Offset: 0x00009708
		protected override void DownLevelContent(HtmlTextWriter inlineWriter)
		{
			HtmlTextWriter htmlTextWriter = (HtmlTextWriter)inlineWriter.InnerWriter;
			this.ResolveSelectedIndex();
			Toolbar parentToolbar = this.ParentToolbar;
			if (this.Enabled && this.AutoPostBack && parentToolbar != null && parentToolbar.Page != null)
			{
				htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Onchange, parentToolbar.Page.GetPostBackEventReference(this._List));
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
					this._List.Style["font"] = text;
				}
				if (text2 != null)
				{
					this._List.Style["font-family"] = text2;
				}
				if (text3 != null)
				{
					this._List.Style["font-size"] = text3;
				}
				if (text4 != null)
				{
					this._List.Style["font-weight"] = text4;
				}
				if (text5 != null)
				{
					this._List.Style["font-style"] = text5;
				}
			}
			this._List.RenderControl(htmlTextWriter);
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000A85C File Offset: 0x0000985C
		protected override void DesignerContent(HtmlTextWriter writer)
		{
			this.ResolveSelectedIndex();
			bool flag = this._List.Items.Count == 0;
			if (flag)
			{
				ListItem listItem = new ListItem();
				listItem.Text = Util.GetStringResource("Unbound");
				this._List.Items.Add(listItem);
			}
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			bool flag6 = false;
			if (this.Font.Names.Length == 0)
			{
				string text = this.CurrentStyle["font"];
				string text2 = this.CurrentStyle["font-family"];
				string text3 = this.CurrentStyle["font-size"];
				string text4 = this.CurrentStyle["font-weight"];
				string text5 = this.CurrentStyle["font-style"];
				if (text != null && this._List.Style["font"] == null)
				{
					this._List.Style["font"] = text;
					flag2 = true;
				}
				if (text2 != null && this._List.Style["font-family"] == null)
				{
					this._List.Style["font-family"] = text2;
					flag3 = true;
				}
				if (text3 != null && this._List.Style["font-size"] == null)
				{
					this._List.Style["font-size"] = text3;
					flag4 = true;
				}
				if (text4 != null && this._List.Style["font-weight"] == null)
				{
					this._List.Style["font-weight"] = text4;
					flag5 = true;
				}
				if (text5 != null && this._List.Style["font-style"] == null)
				{
					this._List.Style["font-style"] = text5;
					flag6 = true;
				}
			}
			this._List.RenderControl(writer);
			if (flag2)
			{
				this._List.Style.Remove("font");
			}
			if (flag3)
			{
				this._List.Style.Remove("font-family");
			}
			if (flag4)
			{
				this._List.Style.Remove("font-size");
			}
			if (flag5)
			{
				this._List.Style.Remove("font-weight");
			}
			if (flag6)
			{
				this._List.Style.Remove("font-style");
			}
			if (flag)
			{
				this._List.Items.Clear();
			}
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000AAC8 File Offset: 0x00009AC8
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				object[] array = (object[])savedState;
				base.LoadViewState(array[0]);
				if (array.Length > 1)
				{
					this._List.LoadVS(array[1]);
				}
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000AAFC File Offset: 0x00009AFC
		protected override object SaveViewState()
		{
			object obj = base.SaveViewState();
			object obj2 = this._List.SaveVS();
			if (obj2 != null)
			{
				return new object[]
				{
					obj,
					obj2
				};
			}
			if (obj != null)
			{
				return new object[]
				{
					obj
				};
			}
			return null;
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0000AB44 File Offset: 0x00009B44
		protected override void TrackViewState()
		{
			base.TrackViewState();
			this._IsTrackingVS = true;
			this._List.TrackVS();
		}

		// Token: 0x04000056 RID: 86
		private InternalDropDownList _List;

		// Token: 0x04000057 RID: 87
		private CssWrapper _CssWrapper;

		// Token: 0x04000058 RID: 88
		private bool _IsTrackingVS;

		// Token: 0x04000059 RID: 89
		private string _HelperID;
	}
}
