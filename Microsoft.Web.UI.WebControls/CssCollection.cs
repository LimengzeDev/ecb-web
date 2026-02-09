using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing.Design;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Web.UI.WebControls.Design;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000006 RID: 6
	[TypeConverter(typeof(CssCollectionConverter))]
	[Editor(typeof(CssCollectionEditor), typeof(UITypeEditor))]
	public class CssCollection : NameObjectCollectionBase, ICloneable, IStateManager, IList, ICollection, IEnumerable
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000027 RID: 39 RVA: 0x00002858 File Offset: 0x00001858
		// (remove) Token: 0x06000028 RID: 40 RVA: 0x0000287C File Offset: 0x0000187C
		public event CssEventHandler ItemAdded;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000029 RID: 41 RVA: 0x000028A0 File Offset: 0x000018A0
		// (remove) Token: 0x0600002A RID: 42 RVA: 0x000028C4 File Offset: 0x000018C4
		public event CssEventHandler ItemRemoved;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x0600002B RID: 43 RVA: 0x000028E8 File Offset: 0x000018E8
		// (remove) Token: 0x0600002C RID: 44 RVA: 0x0000290C File Offset: 0x0000190C
		public event EventHandler Cleared;

		// Token: 0x0600002D RID: 45 RVA: 0x00002930 File Offset: 0x00001930
		public CssCollection()
		{
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002960 File Offset: 0x00001960
		public CssCollection(CssCollection col)
		{
			this.Merge(col, true);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002998 File Offset: 0x00001998
		public CssCollection(CssStyleCollection style)
		{
			this.Merge(style, true);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000029D0 File Offset: 0x000019D0
		public CssCollection(string cssText)
		{
			this.CssText = cssText;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002A08 File Offset: 0x00001A08
		public static CssCollection FromString(string cssText)
		{
			return new CssCollection(cssText);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002A1C File Offset: 0x00001A1C
		public virtual object Clone()
		{
			CssCollection cssCollection = (CssCollection)Activator.CreateInstance(base.GetType(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.CreateInstance, null, new object[]
			{
				this
			}, null);
			cssCollection._bRenderFontTag = this._bRenderFontTag;
			cssCollection._bRenderBoldTag = this._bRenderBoldTag;
			cssCollection._bRenderItalicTag = this._bRenderItalicTag;
			cssCollection._IsTrackingViewState = this._IsTrackingViewState;
			cssCollection._Dirty = this._Dirty;
			cssCollection.ItemAdded = this.ItemAdded;
			cssCollection.ItemRemoved = this.ItemRemoved;
			cssCollection.Cleared = this.Cleared;
			return cssCollection;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002AB0 File Offset: 0x00001AB0
		public void Add(string name, string value)
		{
			name = name.ToLower().Trim();
			if (this[name] != null)
			{
				base.BaseRemove(name);
			}
			base.BaseAdd((string)name.Clone(), value.Clone());
			this.Dirty = true;
			if (this.ItemAdded != null)
			{
				CssEventArgs e = new CssEventArgs(name, value);
				this.ItemAdded(this, e);
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002B18 File Offset: 0x00001B18
		public void Clear()
		{
			base.BaseClear();
			this.Dirty = true;
			if (this.Cleared != null)
			{
				this.Cleared(this, EventArgs.Empty);
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002B4C File Offset: 0x00001B4C
		public void Remove(string name)
		{
			string value = this[name];
			base.BaseRemove(name.ToLower());
			this.Dirty = true;
			if (this.ItemRemoved != null)
			{
				CssEventArgs e = new CssEventArgs(name, value);
				this.ItemRemoved(this, e);
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002B94 File Offset: 0x00001B94
		public void Merge(CssCollection src, bool overwrite)
		{
			foreach (object obj in src)
			{
				string name = (string)obj;
				if (this[name] == null || overwrite)
				{
					this.Add(name, src[name]);
				}
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002C08 File Offset: 0x00001C08
		public void Merge(CssStyleCollection src, bool overwrite)
		{
			foreach (object obj in src.Keys)
			{
				string text = (string)obj;
				if (this[text] == null || overwrite)
				{
					this.Add(text, src[text]);
				}
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002C80 File Offset: 0x00001C80
		public void MergeInto(CssStyleCollection dest, bool overwrite)
		{
			foreach (object obj in this)
			{
				string text = (string)obj;
				if (dest[text] == null)
				{
					dest.Add(text, this[text]);
				}
				else if (overwrite)
				{
					dest[text] = this[text];
				}
			}
		}

		// Token: 0x17000004 RID: 4
		[Browsable(false)]
		public string this[string name]
		{
			get
			{
				if (name != null)
				{
					return (string)base.BaseGet(name.ToLower());
				}
				return null;
			}
			set
			{
				this.Add(name, value);
			}
		}

		// Token: 0x17000005 RID: 5
		[Browsable(false)]
		public string this[int index]
		{
			get
			{
				return this[this.Keys[index]];
			}
			set
			{
				this[this.Keys[index]] = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00002D80 File Offset: 0x00001D80
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00002E1C File Offset: 0x00001E1C
		[Browsable(false)]
		public string CssText
		{
			get
			{
				string text = string.Empty;
				foreach (object obj in this)
				{
					string text2 = (string)obj;
					string text3 = text;
					text = string.Concat(new string[]
					{
						text3,
						text2,
						":",
						this[text2],
						";"
					});
				}
				return text;
			}
			set
			{
				this.Clear();
				this.AppendCssText(value);
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002E38 File Offset: 0x00001E38
		public void AppendCssText(string cssText)
		{
			Match match;
			if (cssText != null && (match = CssCollection._StyleAttribRegex.Match(cssText, 0)).Success)
			{
				CaptureCollection captures = match.Groups["stylename"].Captures;
				CaptureCollection captures2 = match.Groups["styleval"].Captures;
				for (int i = 0; i < captures.Count; i++)
				{
					string name = captures[i].ToString();
					string value = captures2[i].ToString();
					this.Add(name, value);
				}
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002EC0 File Offset: 0x00001EC0
		public override string ToString()
		{
			return this.CssText;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002ED4 File Offset: 0x00001ED4
		public string GetColor()
		{
			string text = this["color"];
			if (text != null)
			{
				try
				{
					return Util.ColorToHexString(text);
				}
				catch
				{
				}
			}
			return null;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002F1C File Offset: 0x00001F1C
		public string GetFontWeight()
		{
			string text = this["font-weight"];
			if (text != null)
			{
				return text.ToLower();
			}
			return null;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002F40 File Offset: 0x00001F40
		public string GetFontStyle()
		{
			string text = this["font-style"];
			if (text != null)
			{
				return text.ToLower();
			}
			return null;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002F64 File Offset: 0x00001F64
		public string GetFontFace()
		{
			string text = this["font-family"];
			if (text != null)
			{
				return text;
			}
			return null;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002F84 File Offset: 0x00001F84
		public string GetFontSize()
		{
			string text = this["font-size"];
			if (text == null)
			{
				return null;
			}
			FontUnit fu = new FontUnit(text);
			if (fu.Type == FontSize.NotSet)
			{
				return text;
			}
			return Util.ConvertToHtmlFontSize(fu);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002FBC File Offset: 0x00001FBC
		public string GetBackColor()
		{
			string text = this["background-color"];
			if (text == null)
			{
				text = this["background"];
			}
			if (text == null)
			{
				return null;
			}
			return Util.ColorToHexString(text);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002FF0 File Offset: 0x00001FF0
		public bool IsBorderSet()
		{
			foreach (object obj in this.Keys)
			{
				string text = (string)obj;
				if (text.IndexOf("border") == 0 && text != string.Empty)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003070 File Offset: 0x00002070
		public void RenderBeginFontTag(HtmlTextWriter writer)
		{
			bool flag = false;
			string color = this.GetColor();
			string fontFace = this.GetFontFace();
			string fontSize = this.GetFontSize();
			if (color != null)
			{
				writer.AddAttribute("COLOR", color);
				flag = true;
			}
			if (fontFace != null)
			{
				writer.AddAttribute("FACE", fontFace);
				flag = true;
			}
			if (fontSize != null)
			{
				writer.AddAttribute("SIZE", fontSize);
				flag = true;
			}
			if (flag)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Font);
				this._bRenderFontTag = true;
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000030DC File Offset: 0x000020DC
		public void RenderEndFontTag(HtmlTextWriter writer)
		{
			if (this._bRenderFontTag)
			{
				writer.RenderEndTag();
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000030F8 File Offset: 0x000020F8
		public void RenderBeginModalTags(HtmlTextWriter writer)
		{
			string fontWeight = this.GetFontWeight();
			string fontStyle = this.GetFontStyle();
			if (fontWeight == "bold" || fontWeight == "bolder" || fontWeight == "700" || fontWeight == "800" || fontWeight == "900")
			{
				writer.RenderBeginTag(HtmlTextWriterTag.B);
				this._bRenderBoldTag = true;
			}
			if (fontStyle == "italic" || fontStyle == "oblique")
			{
				writer.RenderBeginTag(HtmlTextWriterTag.I);
				this._bRenderItalicTag = true;
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x0000318C File Offset: 0x0000218C
		public void RenderEndModalTags(HtmlTextWriter writer)
		{
			if (this._bRenderItalicTag)
			{
				writer.RenderEndTag();
			}
			if (this._bRenderBoldTag)
			{
				writer.RenderEndTag();
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000031B8 File Offset: 0x000021B8
		public void AddAttributesToRender(HtmlTextWriter writer)
		{
			foreach (object obj in this)
			{
				string name = (string)obj;
				writer.AddStyleAttribute(name, this[name]);
			}
			if (writer is Html32TextWriter)
			{
				string cssText = this.CssText;
				if (cssText != string.Empty)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Style, cssText);
				}
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003244 File Offset: 0x00002244
		void IStateManager.LoadViewState(object state)
		{
			if (state != null)
			{
				this.CssText = (string)state;
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00003260 File Offset: 0x00002260
		object IStateManager.SaveViewState()
		{
			if (this._Dirty)
			{
				return this.CssText;
			}
			return null;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003280 File Offset: 0x00002280
		void IStateManager.TrackViewState()
		{
			this._IsTrackingViewState = true;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003294 File Offset: 0x00002294
		bool IStateManager.get_IsTrackingViewState()
		{
			return this._IsTrackingViewState;
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000051 RID: 81 RVA: 0x000032A8 File Offset: 0x000022A8
		// (set) Token: 0x06000052 RID: 82 RVA: 0x000032BC File Offset: 0x000022BC
		protected internal virtual bool Dirty
		{
			get
			{
				return this._Dirty;
			}
			set
			{
				if (((IStateManager)this).IsTrackingViewState)
				{
					this._Dirty = value;
				}
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000032D8 File Offset: 0x000022D8
		public override bool Equals(object obj)
		{
			return obj is CssCollection && this.CssText == ((CssCollection)obj).CssText;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003308 File Offset: 0x00002308
		public override int GetHashCode()
		{
			return this.CssText.GetHashCode();
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003320 File Offset: 0x00002320
		bool IList.get_IsFixedSize()
		{
			return false;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003330 File Offset: 0x00002330
		bool IList.get_IsReadOnly()
		{
			return base.IsReadOnly;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003344 File Offset: 0x00002344
		object IList.get_Item(int index)
		{
			return this[index];
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003358 File Offset: 0x00002358
		void IList.set_Item(int index, object value)
		{
			this[index] = (string)value;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003374 File Offset: 0x00002374
		int IList.Add(object value)
		{
			this.Add((string)value, string.Empty);
			return ((IList)this).IndexOf(value);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x0000339C File Offset: 0x0000239C
		void IList.Clear()
		{
			this.Clear();
		}

		// Token: 0x0600005B RID: 91 RVA: 0x000033B0 File Offset: 0x000023B0
		bool IList.Contains(object value)
		{
			return this[(string)value] != null;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000033D0 File Offset: 0x000023D0
		int IList.IndexOf(object value)
		{
			int num = 0;
			foreach (object obj in this.Keys)
			{
				string a = (string)obj;
				if (a == (string)value)
				{
					return num;
				}
				num++;
			}
			return -1;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x0000344C File Offset: 0x0000244C
		void IList.Insert(int index, object value)
		{
			((IList)this).Add(value);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003464 File Offset: 0x00002464
		void IList.Remove(object value)
		{
			this.Remove((string)value);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003480 File Offset: 0x00002480
		void IList.RemoveAt(int index)
		{
			((IList)this).Remove(((IList)this)[index]);
		}

		// Token: 0x0400000A RID: 10
		private bool _bRenderFontTag = false;

		// Token: 0x0400000B RID: 11
		private bool _bRenderBoldTag = false;

		// Token: 0x0400000C RID: 12
		private bool _bRenderItalicTag = false;

		// Token: 0x0400000D RID: 13
		private bool _IsTrackingViewState = false;

		// Token: 0x0400000E RID: 14
		private bool _Dirty;

		// Token: 0x0400000F RID: 15
		private static readonly Regex _StyleAttribRegex = new Regex("\\G(\\s*(?(stylename);\\s*)(?<stylename>[^:]+?)\\s*:\\s*(?<styleval>[^;]+?))*\\s*;?\\s*$", RegexOptions.Multiline | RegexOptions.Singleline);
	}
}
