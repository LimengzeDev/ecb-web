using System;
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using System.Text.RegularExpressions;

namespace System.Web.UI
{
	// Token: 0x0200026A RID: 618
	public sealed class CssStyleCollection
	{
		// Token: 0x06001D4F RID: 7503 RVA: 0x0005F15F File Offset: 0x0005D35F
		internal CssStyleCollection() : this(null)
		{
		}

		// Token: 0x06001D50 RID: 7504 RVA: 0x0005F168 File Offset: 0x0005D368
		internal CssStyleCollection(StateBag state)
		{
			this._state = state;
		}

		// Token: 0x17000849 RID: 2121
		public string this[string key]
		{
			get
			{
				if (this._table == null)
				{
					this.ParseString();
				}
				string text = (string)this._table[key];
				if (text == null)
				{
					HtmlTextWriterStyle styleKey = CssTextWriter.GetStyleKey(key);
					if (styleKey != (HtmlTextWriterStyle)(-1))
					{
						text = this[styleKey];
					}
				}
				return text;
			}
			set
			{
				this.Add(key, value);
			}
		}

		// Token: 0x1700084A RID: 2122
		public string this[HtmlTextWriterStyle key]
		{
			get
			{
				if (this._intTable == null)
				{
					return null;
				}
				return (string)this._intTable[(int)key];
			}
			set
			{
				this.Add(key, value);
			}
		}

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x06001D55 RID: 7509 RVA: 0x0005F1F4 File Offset: 0x0005D3F4
		public ICollection Keys
		{
			get
			{
				if (this._table == null)
				{
					this.ParseString();
				}
				if (this._intTable != null)
				{
					string[] array = new string[this._table.Count + this._intTable.Count];
					int num = 0;
					foreach (object obj in this._table.Keys)
					{
						string text = (string)obj;
						array[num] = text;
						num++;
					}
					foreach (object obj2 in this._intTable.Keys)
					{
						HtmlTextWriterStyle styleKey = (HtmlTextWriterStyle)obj2;
						array[num] = CssTextWriter.GetStyleName(styleKey);
						num++;
					}
					return array;
				}
				return this._table.Keys;
			}
		}

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x06001D56 RID: 7510 RVA: 0x0005F2F8 File Offset: 0x0005D4F8
		public int Count
		{
			get
			{
				if (this._table == null)
				{
					this.ParseString();
				}
				return this._table.Count + ((this._intTable != null) ? this._intTable.Count : 0);
			}
		}

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x06001D57 RID: 7511 RVA: 0x0005F32A File Offset: 0x0005D52A
		// (set) Token: 0x06001D58 RID: 7512 RVA: 0x0005F364 File Offset: 0x0005D564
		public string Value
		{
			get
			{
				if (this._state == null)
				{
					if (this._style == null)
					{
						this._style = this.BuildString();
					}
					return this._style;
				}
				return (string)this._state["style"];
			}
			set
			{
				if (this._state == null)
				{
					this._style = value;
				}
				else
				{
					this._state["style"] = value;
				}
				this._table = null;
			}
		}

		// Token: 0x06001D59 RID: 7513 RVA: 0x0005F390 File Offset: 0x0005D590
		public void Add(string key, string value)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			if (this._table == null)
			{
				this.ParseString();
			}
			this._table[key] = value;
			if (this._intTable != null)
			{
				HtmlTextWriterStyle styleKey = CssTextWriter.GetStyleKey(key);
				if (styleKey != (HtmlTextWriterStyle)(-1))
				{
					this._intTable.Remove(styleKey);
				}
			}
			if (this._state != null)
			{
				this._state["style"] = this.BuildString();
			}
			this._style = null;
		}

		// Token: 0x06001D5A RID: 7514 RVA: 0x0005F414 File Offset: 0x0005D614
		public void Add(HtmlTextWriterStyle key, string value)
		{
			if (this._intTable == null)
			{
				this._intTable = new HybridDictionary();
			}
			this._intTable[(int)key] = value;
			string styleName = CssTextWriter.GetStyleName(key);
			if (styleName.Length != 0)
			{
				if (this._table == null)
				{
					this.ParseString();
				}
				this._table.Remove(styleName);
			}
			if (this._state != null)
			{
				this._state["style"] = this.BuildString();
			}
			this._style = null;
		}

		// Token: 0x06001D5B RID: 7515 RVA: 0x0005F494 File Offset: 0x0005D694
		public void Remove(string key)
		{
			if (this._table == null)
			{
				this.ParseString();
			}
			if (this._table[key] != null)
			{
				this._table.Remove(key);
				if (this._state != null)
				{
					this._state["style"] = this.BuildString();
				}
				this._style = null;
			}
		}

		// Token: 0x06001D5C RID: 7516 RVA: 0x0005F4F0 File Offset: 0x0005D6F0
		public void Remove(HtmlTextWriterStyle key)
		{
			if (this._intTable == null)
			{
				return;
			}
			this._intTable.Remove((int)key);
			if (this._state != null)
			{
				this._state["style"] = this.BuildString();
			}
			this._style = null;
		}

		// Token: 0x06001D5D RID: 7517 RVA: 0x0005F53C File Offset: 0x0005D73C
		public void Clear()
		{
			this._table = null;
			this._intTable = null;
			if (this._state != null)
			{
				this._state.Remove("style");
			}
			this._style = null;
		}

		// Token: 0x06001D5E RID: 7518 RVA: 0x0005F56C File Offset: 0x0005D76C
		private string BuildString()
		{
			if ((this._table == null || this._table.Count == 0) && (this._intTable == null || this._intTable.Count == 0))
			{
				return null;
			}
			StringWriter stringWriter = new StringWriter();
			CssTextWriter writer = new CssTextWriter(stringWriter);
			this.Render(writer);
			return stringWriter.ToString();
		}

		// Token: 0x06001D5F RID: 7519 RVA: 0x0005F5C0 File Offset: 0x0005D7C0
		private void ParseString()
		{
			this._table = new HybridDictionary(true);
			string text = (this._state == null) ? this._style : ((string)this._state["style"]);
			Match match;
			if (text != null && (match = CssStyleCollection._styleAttribRegex.Match(text, 0)).Success)
			{
				CaptureCollection captures = match.Groups["stylename"].Captures;
				CaptureCollection captures2 = match.Groups["styleval"].Captures;
				for (int i = 0; i < captures.Count; i++)
				{
					string key = captures[i].ToString();
					string value = captures2[i].ToString();
					this._table[key] = value;
				}
			}
		}

		// Token: 0x06001D60 RID: 7520 RVA: 0x0005F688 File Offset: 0x0005D888
		internal void Render(CssTextWriter writer)
		{
			if (this._table != null && this._table.Count > 0)
			{
				foreach (object obj in this._table)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					writer.WriteAttribute((string)dictionaryEntry.Key, (string)dictionaryEntry.Value);
				}
			}
			if (this._intTable != null && this._intTable.Count > 0)
			{
				foreach (object obj2 in this._intTable)
				{
					DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
					writer.WriteAttribute((HtmlTextWriterStyle)dictionaryEntry2.Key, (string)dictionaryEntry2.Value);
				}
			}
		}

		// Token: 0x06001D61 RID: 7521 RVA: 0x0005F784 File Offset: 0x0005D984
		internal void Render(HtmlTextWriter writer)
		{
			if (this._table != null && this._table.Count > 0)
			{
				foreach (object obj in this._table)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					writer.AddStyleAttribute((string)dictionaryEntry.Key, (string)dictionaryEntry.Value);
				}
			}
			if (this._intTable != null && this._intTable.Count > 0)
			{
				foreach (object obj2 in this._intTable)
				{
					DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
					writer.AddStyleAttribute((HtmlTextWriterStyle)dictionaryEntry2.Key, (string)dictionaryEntry2.Value);
				}
			}
		}

		// Token: 0x0400194F RID: 6479
		private static readonly Regex _styleAttribRegex = new Regex("\\G(\\s*(;\\s*)*(?<stylename>[^:]+?)\\s*:\\s*(?<styleval>[^;]*))*\\s*(;\\s*)*$", RegexOptions.Multiline | RegexOptions.ExplicitCapture | RegexOptions.Singleline);

		// Token: 0x04001950 RID: 6480
		private StateBag _state;

		// Token: 0x04001951 RID: 6481
		private string _style;

		// Token: 0x04001952 RID: 6482
		private IDictionary _table;

		// Token: 0x04001953 RID: 6483
		private IDictionary _intTable;
	}
}
