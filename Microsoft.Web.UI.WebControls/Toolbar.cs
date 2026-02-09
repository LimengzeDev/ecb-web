using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Web.UI.WebControls.Design;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000014 RID: 20
	[Designer(typeof(ToolbarDesigner))]
	[ToolboxBitmap(typeof(Toolbar))]
	[ParseChildren(true, "Items")]
	public class Toolbar : BasePostBackControl
	{
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060000D2 RID: 210 RVA: 0x00004B78 File Offset: 0x00003B78
		// (remove) Token: 0x060000D3 RID: 211 RVA: 0x00004B9C File Offset: 0x00003B9C
		[ResDescription("ToolbarButtonClick")]
		public event EventHandler ButtonClick;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060000D4 RID: 212 RVA: 0x00004BC0 File Offset: 0x00003BC0
		// (remove) Token: 0x060000D5 RID: 213 RVA: 0x00004BE4 File Offset: 0x00003BE4
		[ResDescription("ToolbarCheckChange")]
		public event EventHandler CheckChange;

		// Token: 0x060000D6 RID: 214 RVA: 0x00004C08 File Offset: 0x00003C08
		public Toolbar()
		{
			this._Items = new ToolbarItemCollection(this);
			this._DefaultStyle = new CssCollection();
			this._HoverStyle = new CssCollection();
			this._SelectedStyle = new CssCollection();
			this._Changed = new ArrayList();
			this._DataChanged = new ArrayList();
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00004C60 File Offset: 0x00003C60
		[ResDescription("ToolbarItems")]
		[DefaultValue(null)]
		[MergableProperty(false)]
		[Category("Data")]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public virtual ToolbarItemCollection Items
		{
			get
			{
				return this._Items;
			}
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00004C74 File Offset: 0x00003C74
		protected override ControlCollection CreateControlCollection()
		{
			return new EmptyControlCollection(this);
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00004C88 File Offset: 0x00003C88
		// (set) Token: 0x060000DA RID: 218 RVA: 0x00004CB4 File Offset: 0x00003CB4
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("AutoPostBack")]
		[Category("Behavior")]
		[DefaultValue(false)]
		public bool AutoPostBack
		{
			get
			{
				object obj = this.ViewState["AutoPostBack"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["AutoPostBack"] = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00004CD8 File Offset: 0x00003CD8
		// (set) Token: 0x060000DC RID: 220 RVA: 0x00004D04 File Offset: 0x00003D04
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("ToolbarOrientation")]
		[Category("Appearance")]
		[DefaultValue(Orientation.Horizontal)]
		public Orientation Orientation
		{
			get
			{
				object obj = this.ViewState["Orientation"];
				if (obj != null)
				{
					return (Orientation)obj;
				}
				return Orientation.Horizontal;
			}
			set
			{
				this.ViewState["Orientation"] = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00004D28 File Offset: 0x00003D28
		// (set) Token: 0x060000DE RID: 222 RVA: 0x00004D3C File Offset: 0x00003D3C
		[Category("Styles")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("ParentDefaultStyle")]
		[DefaultValue(typeof(CssCollection), "")]
		public CssCollection DefaultStyle
		{
			get
			{
				return this._DefaultStyle;
			}
			set
			{
				this._DefaultStyle = value;
				if (base.IsTrackingViewState)
				{
					((IStateManager)this._DefaultStyle).TrackViewState();
					this._DefaultStyle.Dirty = true;
				}
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00004D70 File Offset: 0x00003D70
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x00004D84 File Offset: 0x00003D84
		[ResDescription("ParentHoverStyle")]
		[Category("Styles")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[DefaultValue(typeof(CssCollection), "")]
		public CssCollection HoverStyle
		{
			get
			{
				return this._HoverStyle;
			}
			set
			{
				this._HoverStyle = value;
				if (base.IsTrackingViewState)
				{
					((IStateManager)this._HoverStyle).TrackViewState();
					this._HoverStyle.Dirty = true;
				}
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00004DB8 File Offset: 0x00003DB8
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x00004DCC File Offset: 0x00003DCC
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("ParentSelectedStyle")]
		[DefaultValue(typeof(CssCollection), "")]
		[Category("Styles")]
		public CssCollection SelectedStyle
		{
			get
			{
				return this._SelectedStyle;
			}
			set
			{
				this._SelectedStyle = value;
				if (base.IsTrackingViewState)
				{
					((IStateManager)this._SelectedStyle).TrackViewState();
					this._SelectedStyle.Dirty = true;
				}
			}
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00004E00 File Offset: 0x00003E00
		protected virtual void OnButtonClick(object sender, EventArgs e)
		{
			if (this.ButtonClick != null)
			{
				this.ButtonClick(sender, e);
			}
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00004E24 File Offset: 0x00003E24
		protected virtual void OnCheckChange(object sender, EventArgs e)
		{
			if (this.CheckChange != null)
			{
				this.CheckChange(sender, e);
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00004E48 File Offset: 0x00003E48
		protected override bool NeedHelper
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00004E58 File Offset: 0x00003E58
		private void PostButtonClickEvent(ToolbarItem item)
		{
			bool flag = true;
			EventArgs e = new EventArgs();
			if (item is ToolbarButton)
			{
				flag = ((ToolbarButton)item).OnButtonClick(e);
			}
			if (flag && item is ToolbarCheckButton)
			{
				ToolbarCheckGroup group = ((ToolbarCheckButton)item).Group;
				if (group != null)
				{
					flag = group.OnButtonClick(item, e);
				}
			}
			if (flag)
			{
				this.OnButtonClick(item, e);
			}
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00004EB0 File Offset: 0x00003EB0
		protected void PostCheckChangeEvent(ToolbarCheckButton btn)
		{
			EventArgs e = new EventArgs();
			bool flag = btn.OnCheckChange(e);
			if (flag && btn.Group != null)
			{
				flag = btn.Group.OnCheckChange(btn, e);
			}
			if (flag)
			{
				this.OnCheckChange(btn, e);
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00004EF4 File Offset: 0x00003EF4
		private ArrayList ParseDataString(string szData)
		{
			ArrayList arrayList = new ArrayList();
			int num;
			for (int i = 0; i < szData.Length; i = num + 1)
			{
				num = szData.IndexOf(';', i);
				if (num <= i)
				{
					break;
				}
				string value = szData.Substring(i, num - i);
				arrayList.Add(value);
			}
			return arrayList;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00004F3C File Offset: 0x00003F3C
		protected override bool ProcessData(string szData)
		{
			if (szData == null || szData == string.Empty)
			{
				return false;
			}
			ArrayList arrayList = this.ParseDataString(szData);
			ArrayList arrayList2 = new ArrayList();
			ArrayList arrayList3 = new ArrayList();
			foreach (object obj in arrayList)
			{
				string text = (string)obj;
				int index = Convert.ToInt32(text.Substring(1, text.Length - 1));
				ToolbarItem toolbarItem = this.Items.FlatIndexItem(index);
				if (toolbarItem != null && toolbarItem is ToolbarCheckButton)
				{
					ToolbarCheckButton toolbarCheckButton = (ToolbarCheckButton)toolbarItem;
					if (toolbarCheckButton.Group != null)
					{
						ToolbarCheckButton selectedCheckButton = toolbarCheckButton.Group.SelectedCheckButton;
						if (selectedCheckButton != null && !arrayList2.Contains(selectedCheckButton))
						{
							arrayList2.Add(selectedCheckButton);
							arrayList3.Add(selectedCheckButton.Selected);
						}
					}
					if (!arrayList2.Contains(toolbarCheckButton))
					{
						arrayList2.Add(toolbarCheckButton);
						arrayList3.Add(toolbarCheckButton.Selected);
					}
					toolbarCheckButton.Selected = (text.Length > 0 && text[0] == '+');
				}
			}
			for (int i = 0; i < arrayList2.Count; i++)
			{
				ToolbarCheckButton toolbarCheckButton2 = (ToolbarCheckButton)arrayList2[i];
				if (toolbarCheckButton2.Selected != (bool)arrayList3[i])
				{
					this._Changed.Add(toolbarCheckButton2);
				}
			}
			return this._Changed.Count > 0;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x000050E8 File Offset: 0x000040E8
		protected override bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			bool flag = base.LoadPostData(postDataKey, postCollection);
			foreach (object obj in this.Items)
			{
				ToolbarItem toolbarItem = (ToolbarItem)obj;
				if (toolbarItem is IPostBackDataHandler && ((IPostBackDataHandler)toolbarItem).LoadPostData(postDataKey, postCollection))
				{
					this._DataChanged.Add(toolbarItem);
				}
			}
			return flag || this._DataChanged.Count > 0;
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00005188 File Offset: 0x00004188
		protected override void RaisePostDataChangedEvent()
		{
			foreach (object obj in this._Changed)
			{
				ToolbarCheckButton btn = (ToolbarCheckButton)obj;
				this.PostCheckChangeEvent(btn);
			}
			this._Changed.Clear();
			foreach (object obj2 in this._DataChanged)
			{
				IPostBackDataHandler postBackDataHandler = (IPostBackDataHandler)obj2;
				postBackDataHandler.RaisePostDataChangedEvent();
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0000524C File Offset: 0x0000424C
		protected override void RaisePostBackEvent(string eventArgument)
		{
			if (eventArgument != null && eventArgument != string.Empty)
			{
				ToolbarItem toolbarItem = this.Items.FlatIndexItem(Convert.ToInt32(eventArgument));
				if (toolbarItem != null)
				{
					this.PostButtonClickEvent(toolbarItem);
				}
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00005288 File Offset: 0x00004288
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			foreach (object obj in this.Items)
			{
				ToolbarItem toolbarItem = (ToolbarItem)obj;
				if (toolbarItem is ToolbarCheckGroup)
				{
					((ToolbarCheckGroup)toolbarItem).ResolveSelectedItems();
				}
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00005300 File Offset: 0x00004300
		protected override void OnPreRender(EventArgs e)
		{
			bool isUpLevel = this.RenderPath == RenderPathID.UpLevelPath;
			foreach (object obj in this.Items)
			{
				ToolbarItem toolbarItem = (ToolbarItem)obj;
				if (toolbarItem is ToolbarDropDownList)
				{
					((ToolbarDropDownList)toolbarItem).SetupHiddenHelper(isUpLevel);
				}
				else if (toolbarItem is ToolbarTextBox)
				{
					((ToolbarTextBox)toolbarItem).SetupHiddenHelper(isUpLevel);
				}
			}
			if (this.ID == null)
			{
				this.ID = this.UniqueID;
			}
			base.OnPreRender(e);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x000053B0 File Offset: 0x000043B0
		protected override void RenderContents(HtmlTextWriter writer)
		{
			foreach (object obj in this.Items)
			{
				ToolbarItem toolbarItem = (ToolbarItem)obj;
				toolbarItem.Render(writer, this.RenderPath);
			}
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000541C File Offset: 0x0000441C
		protected override void RenderUpLevelPath(HtmlTextWriter writer)
		{
			writer.Write("<?XML:NAMESPACE PREFIX=\"TBNS\" /><?IMPORT NAMESPACE=\"TBNS\" IMPLEMENTATION=\"" + base.AddPathToFilename("toolbar.htc") + "\" />");
			writer.WriteLine();
			this.AddAttributesToRender(writer);
			if (this.Orientation == Orientation.Vertical)
			{
				writer.AddAttribute("orientation", "vertical");
			}
			if (this.Page != null)
			{
				string str = "{setAttribute('_submitting', 'true');try{" + this.Page.GetPostBackEventReference(this, "<replaceme>").Replace("'<replaceme>'", "event.flatIndex") + ";}catch(e){setAttribute('_submitting', 'false');}}";
				string str2 = "if (event.srcNode != null) ";
				string str3 = "if ((event.srcNode.getType() != 'checkbutton') || (event.srcNode.getAttribute('_autopostback') != null)) if (getAttribute('_submitting') != 'true')";
				string str4 = this.HelperID + ".value+=((event.srcNode.getAttribute('selected')=='true')?'+':'-')+event.flatIndex+';';";
				writer.AddAttribute("oncheckchange", "JScript:" + str2 + str4);
				writer.AddAttribute("onbuttonclick", "JScript:" + str2 + str3 + str);
				string text = "JScript:try{" + this.HelperID + ".value = ''}catch(e){}";
				foreach (object obj in this.Items)
				{
					ToolbarItem toolbarItem = (ToolbarItem)obj;
					ToolbarDropDownList toolbarDropDownList = toolbarItem as ToolbarDropDownList;
					ToolbarTextBox toolbarTextBox = toolbarItem as ToolbarTextBox;
					if (toolbarDropDownList != null)
					{
						ListItem selectedItem = toolbarDropDownList.SelectedItem;
						object obj2 = text;
						text = string.Concat(new object[]
						{
							obj2,
							"try{",
							toolbarDropDownList.HelperID,
							".value = getItem(",
							toolbarDropDownList.Index,
							").getAttribute('value');}catch(e){}"
						});
					}
					else if (toolbarTextBox != null)
					{
						object obj2 = text;
						text = string.Concat(new object[]
						{
							obj2,
							"try{",
							toolbarTextBox.HelperID,
							".value = getItem(",
							toolbarTextBox.Index,
							").getAttribute('value');}catch(e){}"
						});
					}
				}
				writer.AddAttribute("onwcready", text);
			}
			string cssText = this.DefaultStyle.CssText;
			if (cssText != string.Empty)
			{
				writer.AddAttribute("defaultstyle", cssText);
			}
			cssText = this.HoverStyle.CssText;
			if (cssText != string.Empty)
			{
				writer.AddAttribute("hoverstyle", cssText);
			}
			cssText = this.SelectedStyle.CssText;
			if (cssText != string.Empty)
			{
				writer.AddAttribute("selectedstyle", cssText);
			}
			writer.RenderBeginTag("TBNS:Toolbar");
			writer.WriteLine();
			base.RenderUpLevelPath(writer);
			writer.RenderEndTag();
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x000056D8 File Offset: 0x000046D8
		private string GetStyle(string name)
		{
			string text = base.Style[name];
			if (text != null)
			{
				return text;
			}
			foreach (object obj in base.Style.Keys)
			{
				string text2 = (string)obj;
				if (string.Compare(text2, name, true) == 0)
				{
					return base.Style[text2];
				}
			}
			return null;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x0000576C File Offset: 0x0000476C
		private bool NotExistBorder(string type)
		{
			return this.GetStyle("border") == null && this.GetStyle("border-" + type) == null && this.GetStyle("border-top") == null && this.GetStyle("border-top-" + type) == null && this.GetStyle("border-bottom") == null && this.GetStyle("border-bottom-" + type) == null && this.GetStyle("border-left") == null && this.GetStyle("border-left-" + type) == null && this.GetStyle("border-right") == null && this.GetStyle("border-right-" + type) == null;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00005824 File Offset: 0x00004824
		private void RenderBeginTable(HtmlTextWriter writer, bool isDesignMode)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			if (this.BackColor == Color.Empty && this.GetStyle("background-color") == null)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.BackgroundColor, "#D0D0D0");
			}
			if (!isDesignMode && this.Width == Unit.Empty && this.GetStyle("width") == null && string.Compare(this.GetStyle("position"), "absolute", true) != 0)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
			}
			if (this.BorderWidth == Unit.Empty && this.NotExistBorder("width"))
			{
				base.Style["border-width"] = "1";
				flag = true;
			}
			if (this.BorderStyle == BorderStyle.NotSet && this.NotExistBorder("style"))
			{
				base.Style["border-style"] = "solid";
				flag2 = true;
			}
			if (this.BorderColor == Color.Empty && this.NotExistBorder("color"))
			{
				base.Style["border-top-color"] = "#FFFFFF";
				base.Style["border-left-color"] = "#FFFFFF";
				base.Style["border-bottom-color"] = "#999999";
				base.Style["border-right-color"] = "#999999";
				flag3 = true;
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			string text = Util.ExtractNumberString(this.GetStyle("padding"));
			if (text == string.Empty)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "1");
			}
			else
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, text);
			}
			this.AddAttributesToRender(writer);
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			writer.AddAttribute(HtmlTextWriterAttribute.Valign, "top");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			if (this.DefaultStyle["border-width"] == null)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Border, "1");
			}
			else
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Border, this.DefaultStyle["border-width"]);
			}
			text = Util.ExtractNumberString(this.DefaultStyle["padding"]);
			if (text == string.Empty)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "1");
			}
			else
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, text);
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Style, "border-width:0");
			FontInfo font = this.Font;
			string[] names = font.Names;
			if (names.Length > 0)
			{
				string text2 = string.Empty;
				for (int i = 0; i < names.Length; i++)
				{
					if (i > 0)
					{
						text2 += ",";
					}
					text2 += names[i];
				}
				writer.AddStyleAttribute(HtmlTextWriterStyle.FontFamily, text2);
			}
			FontUnit size = font.Size;
			if (!size.IsEmpty)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.FontSize, size.ToString(CultureInfo.InvariantCulture));
			}
			if (font.Bold)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.FontWeight, "bold");
			}
			if (font.Italic)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.FontStyle, "italic");
			}
			bool underline = font.Underline;
			bool overline = font.Overline;
			bool strikeout = font.Strikeout;
			string text3 = string.Empty;
			if (underline)
			{
				text3 = "underline";
			}
			if (overline)
			{
				text3 += " overline";
			}
			if (strikeout)
			{
				text3 += " line-through";
			}
			if (text3.Length > 0)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.TextDecoration, text3);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			if (this.Orientation == Orientation.Horizontal)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			}
			if (flag)
			{
				base.Style.Remove("border-width");
			}
			if (flag2)
			{
				base.Style.Remove("border-style");
			}
			if (flag3)
			{
				base.Style.Remove("border-top-color");
				base.Style.Remove("border-left-color");
				base.Style.Remove("border-bottom-color");
				base.Style.Remove("border-right-color");
			}
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00005C14 File Offset: 0x00004C14
		private void RenderEndTable(HtmlTextWriter writer)
		{
			if (this.Orientation == Orientation.Horizontal)
			{
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00005C48 File Offset: 0x00004C48
		protected override void RenderDownLevelPath(HtmlTextWriter writer)
		{
			writer.WriteLine("<script language=\"javascript\">" + this.ClientHelperID + ".value='';</script>");
			this.RenderBeginTable(writer, false);
			base.RenderDownLevelPath(writer);
			this.RenderEndTable(writer);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00005C88 File Offset: 0x00004C88
		protected override void RenderDesignerPath(HtmlTextWriter writer)
		{
			this.RenderBeginTable(writer, true);
			base.RenderDesignerPath(writer);
			this.RenderEndTable(writer);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00005CAC File Offset: 0x00004CAC
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				object[] array = (object[])savedState;
				base.LoadViewState(array[0]);
				((IStateManager)this.Items).LoadViewState(array[1]);
				((IStateManager)this.DefaultStyle).LoadViewState(array[2]);
				((IStateManager)this.HoverStyle).LoadViewState(array[3]);
				((IStateManager)this.SelectedStyle).LoadViewState(array[4]);
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00005D04 File Offset: 0x00004D04
		protected override object SaveViewState()
		{
			object[] array = new object[]
			{
				base.SaveViewState(),
				((IStateManager)this.Items).SaveViewState(),
				((IStateManager)this.DefaultStyle).SaveViewState(),
				((IStateManager)this.HoverStyle).SaveViewState(),
				((IStateManager)this.SelectedStyle).SaveViewState()
			};
			foreach (object obj in array)
			{
				if (obj != null)
				{
					return array;
				}
			}
			return null;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00005D80 File Offset: 0x00004D80
		protected override void TrackViewState()
		{
			base.TrackViewState();
			((IStateManager)this.DefaultStyle).TrackViewState();
			((IStateManager)this.HoverStyle).TrackViewState();
			((IStateManager)this.SelectedStyle).TrackViewState();
			((IStateManager)this.Items).TrackViewState();
		}

		// Token: 0x0400002E RID: 46
		public const string TagNamespace = "TBNS";

		// Token: 0x0400002F RID: 47
		public const string ToolbarTagName = "Toolbar";

		// Token: 0x04000030 RID: 48
		public const string ButtonTagName = "ToolbarButton";

		// Token: 0x04000031 RID: 49
		public const string CheckButtonTagName = "ToolbarCheckButton";

		// Token: 0x04000032 RID: 50
		public const string CheckGroupTagName = "ToolbarCheckGroup";

		// Token: 0x04000033 RID: 51
		public const string SeparatorTagName = "ToolbarSeparator";

		// Token: 0x04000034 RID: 52
		public const string LabelTagName = "ToolbarLabel";

		// Token: 0x04000035 RID: 53
		public const string DropDownListTagName = "ToolbarDropDownList";

		// Token: 0x04000036 RID: 54
		public const string TextBoxTagName = "ToolbarTextBox";

		// Token: 0x04000039 RID: 57
		private ToolbarItemCollection _Items;

		// Token: 0x0400003A RID: 58
		private CssCollection _DefaultStyle;

		// Token: 0x0400003B RID: 59
		private CssCollection _HoverStyle;

		// Token: 0x0400003C RID: 60
		private CssCollection _SelectedStyle;

		// Token: 0x0400003D RID: 61
		private ArrayList _Changed;

		// Token: 0x0400003E RID: 62
		private ArrayList _DataChanged;
	}
}
