using System;
using System.ComponentModel;
using System.Globalization;
using System.Web.Configuration;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004EA RID: 1258
	public class TableItemStyle : Style
	{
		// Token: 0x06003EBA RID: 16058 RVA: 0x000B7379 File Offset: 0x000B5579
		public TableItemStyle()
		{
		}

		// Token: 0x06003EBB RID: 16059 RVA: 0x000B7381 File Offset: 0x000B5581
		public TableItemStyle(StateBag bag) : base(bag)
		{
		}

		// Token: 0x17001248 RID: 4680
		// (get) Token: 0x06003EBC RID: 16060 RVA: 0x000C9CC7 File Offset: 0x000C7EC7
		private bool EnableLegacyRendering
		{
			get
			{
				return RuntimeConfig.GetAppConfig().XhtmlConformance.Mode == XhtmlConformanceMode.Legacy;
			}
		}

		// Token: 0x17001249 RID: 4681
		// (get) Token: 0x06003EBD RID: 16061 RVA: 0x000C9CDB File Offset: 0x000C7EDB
		// (set) Token: 0x06003EBE RID: 16062 RVA: 0x000C9D01 File Offset: 0x000C7F01
		[WebCategory("Layout")]
		[DefaultValue(HorizontalAlign.NotSet)]
		[WebSysDescription("TableItem_HorizontalAlign")]
		[NotifyParentProperty(true)]
		public virtual HorizontalAlign HorizontalAlign
		{
			get
			{
				if (base.IsSet(65536))
				{
					return (HorizontalAlign)base.ViewState["HorizontalAlign"];
				}
				return HorizontalAlign.NotSet;
			}
			set
			{
				if (value < HorizontalAlign.NotSet || value > HorizontalAlign.Justify)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["HorizontalAlign"] = value;
				this.SetBit(65536);
			}
		}

		// Token: 0x1700124A RID: 4682
		// (get) Token: 0x06003EBF RID: 16063 RVA: 0x000C9D37 File Offset: 0x000C7F37
		// (set) Token: 0x06003EC0 RID: 16064 RVA: 0x000C9D5D File Offset: 0x000C7F5D
		[WebCategory("Layout")]
		[DefaultValue(VerticalAlign.NotSet)]
		[WebSysDescription("TableItem_VerticalAlign")]
		[NotifyParentProperty(true)]
		public virtual VerticalAlign VerticalAlign
		{
			get
			{
				if (base.IsSet(131072))
				{
					return (VerticalAlign)base.ViewState["VerticalAlign"];
				}
				return VerticalAlign.NotSet;
			}
			set
			{
				if (value < VerticalAlign.NotSet || value > VerticalAlign.Bottom)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["VerticalAlign"] = value;
				this.SetBit(131072);
			}
		}

		// Token: 0x1700124B RID: 4683
		// (get) Token: 0x06003EC1 RID: 16065 RVA: 0x000C9D93 File Offset: 0x000C7F93
		// (set) Token: 0x06003EC2 RID: 16066 RVA: 0x000C9DB9 File Offset: 0x000C7FB9
		[WebCategory("Layout")]
		[DefaultValue(true)]
		[WebSysDescription("TableItemStyle_Wrap")]
		[NotifyParentProperty(true)]
		public virtual bool Wrap
		{
			get
			{
				return !base.IsSet(262144) || (bool)base.ViewState["Wrap"];
			}
			set
			{
				base.ViewState["Wrap"] = value;
				this.SetBit(262144);
			}
		}

		// Token: 0x06003EC3 RID: 16067 RVA: 0x000C9DDC File Offset: 0x000C7FDC
		public override void AddAttributesToRender(HtmlTextWriter writer, WebControl owner)
		{
			base.AddAttributesToRender(writer, owner);
			if (!this.Wrap)
			{
				if (this.IsControlEnableLegacyRendering(owner))
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Nowrap, "nowrap");
				}
				else
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.WhiteSpace, "nowrap");
				}
			}
			HorizontalAlign horizontalAlign = this.HorizontalAlign;
			if (horizontalAlign != HorizontalAlign.NotSet)
			{
				TypeConverter converter = TypeDescriptor.GetConverter(typeof(HorizontalAlign));
				writer.AddAttribute(HtmlTextWriterAttribute.Align, converter.ConvertToString(horizontalAlign).ToLower(CultureInfo.InvariantCulture));
			}
			VerticalAlign verticalAlign = this.VerticalAlign;
			if (verticalAlign != VerticalAlign.NotSet)
			{
				TypeConverter converter2 = TypeDescriptor.GetConverter(typeof(VerticalAlign));
				writer.AddAttribute(HtmlTextWriterAttribute.Valign, converter2.ConvertToString(verticalAlign).ToLower(CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x06003EC4 RID: 16068 RVA: 0x000C9E90 File Offset: 0x000C8090
		public override void CopyFrom(Style s)
		{
			if (s != null && !s.IsEmpty)
			{
				base.CopyFrom(s);
				if (s is TableItemStyle)
				{
					TableItemStyle tableItemStyle = (TableItemStyle)s;
					if (s.RegisteredCssClass.Length != 0)
					{
						if (tableItemStyle.IsSet(262144))
						{
							base.ViewState.Remove("Wrap");
							base.ClearBit(262144);
						}
					}
					else if (tableItemStyle.IsSet(262144))
					{
						this.Wrap = tableItemStyle.Wrap;
					}
					if (tableItemStyle.IsSet(65536))
					{
						this.HorizontalAlign = tableItemStyle.HorizontalAlign;
					}
					if (tableItemStyle.IsSet(131072))
					{
						this.VerticalAlign = tableItemStyle.VerticalAlign;
					}
				}
			}
		}

		// Token: 0x06003EC5 RID: 16069 RVA: 0x000C9F49 File Offset: 0x000C8149
		private bool IsControlEnableLegacyRendering(Control control)
		{
			if (control != null)
			{
				return control.EnableLegacyRendering;
			}
			return this.EnableLegacyRendering;
		}

		// Token: 0x06003EC6 RID: 16070 RVA: 0x000C9F5C File Offset: 0x000C815C
		public override void MergeWith(Style s)
		{
			if (s != null && !s.IsEmpty)
			{
				if (this.IsEmpty)
				{
					this.CopyFrom(s);
					return;
				}
				base.MergeWith(s);
				if (s is TableItemStyle)
				{
					TableItemStyle tableItemStyle = (TableItemStyle)s;
					if (s.RegisteredCssClass.Length == 0 && tableItemStyle.IsSet(262144) && !base.IsSet(262144))
					{
						this.Wrap = tableItemStyle.Wrap;
					}
					if (tableItemStyle.IsSet(65536) && !base.IsSet(65536))
					{
						this.HorizontalAlign = tableItemStyle.HorizontalAlign;
					}
					if (tableItemStyle.IsSet(131072) && !base.IsSet(131072))
					{
						this.VerticalAlign = tableItemStyle.VerticalAlign;
					}
				}
			}
		}

		// Token: 0x06003EC7 RID: 16071 RVA: 0x000CA024 File Offset: 0x000C8224
		public override void Reset()
		{
			if (base.IsSet(65536))
			{
				base.ViewState.Remove("HorizontalAlign");
			}
			if (base.IsSet(131072))
			{
				base.ViewState.Remove("VerticalAlign");
			}
			if (base.IsSet(262144))
			{
				base.ViewState.Remove("Wrap");
			}
			base.Reset();
		}

		// Token: 0x06003EC8 RID: 16072 RVA: 0x000CA08E File Offset: 0x000C828E
		private void ResetWrap()
		{
			base.ViewState.Remove("Wrap");
			base.ClearBit(262144);
		}

		// Token: 0x06003EC9 RID: 16073 RVA: 0x000CA0AB File Offset: 0x000C82AB
		private bool ShouldSerializeWrap()
		{
			return base.IsSet(262144);
		}

		// Token: 0x04002415 RID: 9237
		internal const int PROP_HORZALIGN = 65536;

		// Token: 0x04002416 RID: 9238
		internal const int PROP_VERTALIGN = 131072;

		// Token: 0x04002417 RID: 9239
		internal const int PROP_WRAP = 262144;
	}
}
