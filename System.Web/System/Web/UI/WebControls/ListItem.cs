using System;
using System.ComponentModel;
using System.Globalization;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000455 RID: 1109
	[ControlBuilder(typeof(ListItemControlBuilder))]
	[TypeConverter(typeof(ExpandableObjectConverter))]
	[ParseChildren(true, "Text")]
	public sealed class ListItem : IStateManager, IParserAccessor, IAttributeAccessor
	{
		// Token: 0x060035A8 RID: 13736 RVA: 0x000ADE58 File Offset: 0x000AC058
		public ListItem() : this(null, null)
		{
		}

		// Token: 0x060035A9 RID: 13737 RVA: 0x000ADE62 File Offset: 0x000AC062
		public ListItem(string text) : this(text, null)
		{
		}

		// Token: 0x060035AA RID: 13738 RVA: 0x000ADE6C File Offset: 0x000AC06C
		public ListItem(string text, string value) : this(text, value, true)
		{
		}

		// Token: 0x060035AB RID: 13739 RVA: 0x000ADE77 File Offset: 0x000AC077
		public ListItem(string text, string value, bool enabled)
		{
			this.text = text;
			this.value = value;
			this.enabled = enabled;
		}

		// Token: 0x17000F97 RID: 3991
		// (get) Token: 0x060035AC RID: 13740 RVA: 0x000ADE94 File Offset: 0x000AC094
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public AttributeCollection Attributes
		{
			get
			{
				if (this._attributes == null)
				{
					this._attributes = new AttributeCollection(new StateBag(true));
				}
				return this._attributes;
			}
		}

		// Token: 0x17000F98 RID: 3992
		// (get) Token: 0x060035AD RID: 13741 RVA: 0x000ADEB5 File Offset: 0x000AC0B5
		// (set) Token: 0x060035AE RID: 13742 RVA: 0x000ADECF File Offset: 0x000AC0CF
		internal bool Dirty
		{
			get
			{
				return this.textisdirty || this.valueisdirty || this.enabledisdirty;
			}
			set
			{
				this.textisdirty = value;
				this.valueisdirty = value;
				this.enabledisdirty = value;
			}
		}

		// Token: 0x17000F99 RID: 3993
		// (get) Token: 0x060035AF RID: 13743 RVA: 0x000ADEE6 File Offset: 0x000AC0E6
		// (set) Token: 0x060035B0 RID: 13744 RVA: 0x000ADEEE File Offset: 0x000AC0EE
		[DefaultValue(true)]
		public bool Enabled
		{
			get
			{
				return this.enabled;
			}
			set
			{
				this.enabled = value;
				if (((IStateManager)this).IsTrackingViewState)
				{
					this.enabledisdirty = true;
				}
			}
		}

		// Token: 0x17000F9A RID: 3994
		// (get) Token: 0x060035B1 RID: 13745 RVA: 0x000ADF06 File Offset: 0x000AC106
		internal bool HasAttributes
		{
			get
			{
				return this._attributes != null && this._attributes.Count > 0;
			}
		}

		// Token: 0x17000F9B RID: 3995
		// (get) Token: 0x060035B2 RID: 13746 RVA: 0x000ADF20 File Offset: 0x000AC120
		// (set) Token: 0x060035B3 RID: 13747 RVA: 0x000ADF28 File Offset: 0x000AC128
		[DefaultValue(false)]
		[TypeConverter(typeof(MinimizableAttributeTypeConverter))]
		public bool Selected
		{
			get
			{
				return this.selected;
			}
			set
			{
				this.selected = value;
			}
		}

		// Token: 0x17000F9C RID: 3996
		// (get) Token: 0x060035B4 RID: 13748 RVA: 0x000ADF31 File Offset: 0x000AC131
		// (set) Token: 0x060035B5 RID: 13749 RVA: 0x000ADF56 File Offset: 0x000AC156
		[Localizable(true)]
		[DefaultValue("")]
		[PersistenceMode(PersistenceMode.EncodedInnerDefaultProperty)]
		public string Text
		{
			get
			{
				if (this.text != null)
				{
					return this.text;
				}
				if (this.value != null)
				{
					return this.value;
				}
				return string.Empty;
			}
			set
			{
				this.text = value;
				if (((IStateManager)this).IsTrackingViewState)
				{
					this.textisdirty = true;
				}
			}
		}

		// Token: 0x17000F9D RID: 3997
		// (get) Token: 0x060035B6 RID: 13750 RVA: 0x000ADF6E File Offset: 0x000AC16E
		// (set) Token: 0x060035B7 RID: 13751 RVA: 0x000ADF93 File Offset: 0x000AC193
		[Localizable(true)]
		[DefaultValue("")]
		public string Value
		{
			get
			{
				if (this.value != null)
				{
					return this.value;
				}
				if (this.text != null)
				{
					return this.text;
				}
				return string.Empty;
			}
			set
			{
				this.value = value;
				if (((IStateManager)this).IsTrackingViewState)
				{
					this.valueisdirty = true;
				}
			}
		}

		// Token: 0x060035B8 RID: 13752 RVA: 0x000ADFAB File Offset: 0x000AC1AB
		public override int GetHashCode()
		{
			return HashCodeCombiner.CombineHashCodes(this.Value.GetHashCode(), this.Text.GetHashCode());
		}

		// Token: 0x060035B9 RID: 13753 RVA: 0x000ADFC8 File Offset: 0x000AC1C8
		public override bool Equals(object o)
		{
			ListItem listItem = o as ListItem;
			return listItem != null && this.Value.Equals(listItem.Value) && this.Text.Equals(listItem.Text);
		}

		// Token: 0x060035BA RID: 13754 RVA: 0x000AE007 File Offset: 0x000AC207
		public static ListItem FromString(string s)
		{
			return new ListItem(s);
		}

		// Token: 0x060035BB RID: 13755 RVA: 0x000AE00F File Offset: 0x000AC20F
		public override string ToString()
		{
			return this.Text;
		}

		// Token: 0x17000F9E RID: 3998
		// (get) Token: 0x060035BC RID: 13756 RVA: 0x000AE017 File Offset: 0x000AC217
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.marked;
			}
		}

		// Token: 0x060035BD RID: 13757 RVA: 0x000AE01F File Offset: 0x000AC21F
		void IStateManager.LoadViewState(object state)
		{
			this.LoadViewState(state);
		}

		// Token: 0x060035BE RID: 13758 RVA: 0x000AE028 File Offset: 0x000AC228
		internal void LoadViewState(object state)
		{
			if (state != null)
			{
				if (state is Triplet)
				{
					Triplet triplet = (Triplet)state;
					if (triplet.First != null)
					{
						this.Text = (string)triplet.First;
					}
					if (triplet.Second != null)
					{
						this.Value = (string)triplet.Second;
					}
					if (triplet.Third == null)
					{
						return;
					}
					try
					{
						this.Enabled = (bool)triplet.Third;
						return;
					}
					catch
					{
						return;
					}
				}
				if (state is Pair)
				{
					Pair pair = (Pair)state;
					if (pair.First != null)
					{
						this.Text = (string)pair.First;
					}
					this.Value = (string)pair.Second;
					return;
				}
				this.Text = (string)state;
			}
		}

		// Token: 0x060035BF RID: 13759 RVA: 0x000AE0F0 File Offset: 0x000AC2F0
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		// Token: 0x060035C0 RID: 13760 RVA: 0x000AE0F8 File Offset: 0x000AC2F8
		internal void TrackViewState()
		{
			this.marked = true;
		}

		// Token: 0x060035C1 RID: 13761 RVA: 0x000AE101 File Offset: 0x000AC301
		internal void RenderAttributes(HtmlTextWriter writer)
		{
			if (this._attributes != null)
			{
				this._attributes.AddAttributes(writer);
			}
		}

		// Token: 0x060035C2 RID: 13762 RVA: 0x000AE117 File Offset: 0x000AC317
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		// Token: 0x060035C3 RID: 13763 RVA: 0x000AE120 File Offset: 0x000AC320
		internal object SaveViewState()
		{
			string text = null;
			string y = null;
			if (this.textisdirty)
			{
				text = this.Text;
			}
			if (this.valueisdirty)
			{
				y = this.Value;
			}
			if (this.enabledisdirty)
			{
				return new Triplet(text, y, this.Enabled);
			}
			if (this.valueisdirty)
			{
				return new Pair(text, y);
			}
			if (this.textisdirty)
			{
				return text;
			}
			return null;
		}

		// Token: 0x060035C4 RID: 13764 RVA: 0x000AE185 File Offset: 0x000AC385
		string IAttributeAccessor.GetAttribute(string name)
		{
			return this.Attributes[name];
		}

		// Token: 0x060035C5 RID: 13765 RVA: 0x000AE193 File Offset: 0x000AC393
		void IAttributeAccessor.SetAttribute(string name, string value)
		{
			this.Attributes[name] = value;
		}

		// Token: 0x060035C6 RID: 13766 RVA: 0x000AE1A4 File Offset: 0x000AC3A4
		void IParserAccessor.AddParsedSubObject(object obj)
		{
			if (obj is LiteralControl)
			{
				this.Text = ((LiteralControl)obj).Text;
				return;
			}
			if (obj is DataBoundLiteralControl)
			{
				throw new HttpException(SR.GetString("Control_Cannot_Databind", new object[]
				{
					"ListItem"
				}));
			}
			throw new HttpException(SR.GetString("Cannot_Have_Children_Of_Type", new object[]
			{
				"ListItem",
				obj.GetType().Name.ToString(CultureInfo.InvariantCulture)
			}));
		}

		// Token: 0x060035C7 RID: 13767 RVA: 0x000AE226 File Offset: 0x000AC426
		private void ResetText()
		{
			this.Text = null;
		}

		// Token: 0x060035C8 RID: 13768 RVA: 0x000AE22F File Offset: 0x000AC42F
		private void ResetValue()
		{
			this.Value = null;
		}

		// Token: 0x060035C9 RID: 13769 RVA: 0x000AE238 File Offset: 0x000AC438
		private bool ShouldSerializeText()
		{
			return this.text != null && this.text.Length != 0;
		}

		// Token: 0x060035CA RID: 13770 RVA: 0x000AE252 File Offset: 0x000AC452
		private bool ShouldSerializeValue()
		{
			return this.value != null && this.value.Length != 0;
		}

		// Token: 0x040021C5 RID: 8645
		private bool selected;

		// Token: 0x040021C6 RID: 8646
		private bool marked;

		// Token: 0x040021C7 RID: 8647
		private bool textisdirty;

		// Token: 0x040021C8 RID: 8648
		private bool valueisdirty;

		// Token: 0x040021C9 RID: 8649
		private bool enabled;

		// Token: 0x040021CA RID: 8650
		private bool enabledisdirty;

		// Token: 0x040021CB RID: 8651
		private string text;

		// Token: 0x040021CC RID: 8652
		private string value;

		// Token: 0x040021CD RID: 8653
		private AttributeCollection _attributes;
	}
}
