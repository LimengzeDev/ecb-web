using System;
using System.ComponentModel;
using System.Drawing;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005A6 RID: 1446
	public sealed class WebPartMenuStyle : TableStyle, ICustomTypeDescriptor
	{
		// Token: 0x0600493A RID: 18746 RVA: 0x000F3A44 File Offset: 0x000F1C44
		public WebPartMenuStyle() : this(null)
		{
		}

		// Token: 0x0600493B RID: 18747 RVA: 0x000F3A4D File Offset: 0x000F1C4D
		public WebPartMenuStyle(StateBag bag) : base(bag)
		{
			this.CellPadding = 1;
			this.CellSpacing = 0;
		}

		// Token: 0x17001581 RID: 5505
		// (get) Token: 0x0600493C RID: 18748 RVA: 0x000F3A64 File Offset: 0x000F1C64
		// (set) Token: 0x0600493D RID: 18749 RVA: 0x000F3A8E File Offset: 0x000F1C8E
		[WebCategory("Appearance")]
		[DefaultValue(typeof(Color), "")]
		[TypeConverter(typeof(WebColorConverter))]
		[WebSysDescription("WebPartMenuStyle_ShadowColor")]
		public Color ShadowColor
		{
			get
			{
				if (base.IsSet(2097152))
				{
					return (Color)base.ViewState["ShadowColor"];
				}
				return Color.Empty;
			}
			set
			{
				base.ViewState["ShadowColor"] = value;
				this.SetBit(2097152);
			}
		}

		// Token: 0x17001582 RID: 5506
		// (get) Token: 0x0600493E RID: 18750 RVA: 0x000F3AB1 File Offset: 0x000F1CB1
		// (set) Token: 0x0600493F RID: 18751 RVA: 0x00003A85 File Offset: 0x00001C85
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override HorizontalAlign HorizontalAlign
		{
			get
			{
				return base.HorizontalAlign;
			}
			set
			{
			}
		}

		// Token: 0x06004940 RID: 18752 RVA: 0x000F3ABC File Offset: 0x000F1CBC
		protected override void FillStyleAttributes(CssStyleCollection attributes, IUrlResolutionService urlResolver)
		{
			base.FillStyleAttributes(attributes, urlResolver);
			Color shadowColor = this.ShadowColor;
			if (!shadowColor.IsEmpty)
			{
				string str = ColorTranslator.ToHtml(shadowColor);
				string value = "progid:DXImageTransform.Microsoft.Shadow(color='" + str + "', Direction=135, Strength=3)";
				attributes.Add(HtmlTextWriterStyle.Filter, value);
			}
		}

		// Token: 0x06004941 RID: 18753 RVA: 0x000F3B04 File Offset: 0x000F1D04
		public override void CopyFrom(Style s)
		{
			if (s != null && !s.IsEmpty)
			{
				base.CopyFrom(s);
				if (s is WebPartMenuStyle)
				{
					WebPartMenuStyle webPartMenuStyle = (WebPartMenuStyle)s;
					if (s.RegisteredCssClass.Length != 0)
					{
						if (webPartMenuStyle.IsSet(2097152))
						{
							base.ViewState.Remove("ShadowColor");
							base.ClearBit(2097152);
							return;
						}
					}
					else if (webPartMenuStyle.IsSet(2097152))
					{
						this.ShadowColor = webPartMenuStyle.ShadowColor;
					}
				}
			}
		}

		// Token: 0x06004942 RID: 18754 RVA: 0x000F3B84 File Offset: 0x000F1D84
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
				if (s is WebPartMenuStyle)
				{
					WebPartMenuStyle webPartMenuStyle = (WebPartMenuStyle)s;
					if (s.RegisteredCssClass.Length == 0 && webPartMenuStyle.IsSet(2097152) && !base.IsSet(2097152))
					{
						this.ShadowColor = webPartMenuStyle.ShadowColor;
					}
				}
			}
		}

		// Token: 0x06004943 RID: 18755 RVA: 0x000F3BF5 File Offset: 0x000F1DF5
		public override void Reset()
		{
			if (base.IsSet(2097152))
			{
				base.ViewState.Remove("ShadowColor");
			}
			base.Reset();
		}

		// Token: 0x06004944 RID: 18756 RVA: 0x0009EB52 File Offset: 0x0009CD52
		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return TypeDescriptor.GetAttributes(this, true);
		}

		// Token: 0x06004945 RID: 18757 RVA: 0x0009EB5B File Offset: 0x0009CD5B
		string ICustomTypeDescriptor.GetClassName()
		{
			return TypeDescriptor.GetClassName(this, true);
		}

		// Token: 0x06004946 RID: 18758 RVA: 0x0009EB64 File Offset: 0x0009CD64
		string ICustomTypeDescriptor.GetComponentName()
		{
			return TypeDescriptor.GetComponentName(this, true);
		}

		// Token: 0x06004947 RID: 18759 RVA: 0x0009EB6D File Offset: 0x0009CD6D
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return TypeDescriptor.GetConverter(this, true);
		}

		// Token: 0x06004948 RID: 18760 RVA: 0x0009EB76 File Offset: 0x0009CD76
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return TypeDescriptor.GetDefaultEvent(this, true);
		}

		// Token: 0x06004949 RID: 18761 RVA: 0x0009EB7F File Offset: 0x0009CD7F
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return TypeDescriptor.GetDefaultProperty(this, true);
		}

		// Token: 0x0600494A RID: 18762 RVA: 0x0009EB88 File Offset: 0x0009CD88
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return TypeDescriptor.GetEditor(this, editorBaseType, true);
		}

		// Token: 0x0600494B RID: 18763 RVA: 0x0009EB92 File Offset: 0x0009CD92
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return TypeDescriptor.GetEvents(this, true);
		}

		// Token: 0x0600494C RID: 18764 RVA: 0x0009EB9B File Offset: 0x0009CD9B
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
		{
			return TypeDescriptor.GetEvents(this, attributes, true);
		}

		// Token: 0x0600494D RID: 18765 RVA: 0x0009EBA5 File Offset: 0x0009CDA5
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return ((ICustomTypeDescriptor)this).GetProperties(null);
		}

		// Token: 0x0600494E RID: 18766 RVA: 0x000F3C1C File Offset: 0x000F1E1C
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
		{
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(base.GetType(), attributes);
			PropertyDescriptor[] array = new PropertyDescriptor[properties.Count];
			PropertyDescriptor propertyDescriptor = properties["CellPadding"];
			PropertyDescriptor propertyDescriptor2 = TypeDescriptor.CreateProperty(base.GetType(), propertyDescriptor, new Attribute[]
			{
				new DefaultValueAttribute(1)
			});
			PropertyDescriptor propertyDescriptor3 = properties["CellSpacing"];
			PropertyDescriptor propertyDescriptor4 = TypeDescriptor.CreateProperty(base.GetType(), propertyDescriptor3, new Attribute[]
			{
				new DefaultValueAttribute(0)
			});
			PropertyDescriptor propertyDescriptor5 = properties["Font"];
			PropertyDescriptor propertyDescriptor6 = TypeDescriptor.CreateProperty(base.GetType(), propertyDescriptor5, new Attribute[]
			{
				new BrowsableAttribute(false),
				new ThemeableAttribute(false),
				new EditorBrowsableAttribute(EditorBrowsableState.Never)
			});
			PropertyDescriptor propertyDescriptor7 = properties["ForeColor"];
			PropertyDescriptor propertyDescriptor8 = TypeDescriptor.CreateProperty(base.GetType(), propertyDescriptor7, new Attribute[]
			{
				new BrowsableAttribute(false),
				new ThemeableAttribute(false),
				new EditorBrowsableAttribute(EditorBrowsableState.Never)
			});
			for (int i = 0; i < properties.Count; i++)
			{
				PropertyDescriptor propertyDescriptor9 = properties[i];
				if (propertyDescriptor9 == propertyDescriptor)
				{
					array[i] = propertyDescriptor2;
				}
				else if (propertyDescriptor9 == propertyDescriptor3)
				{
					array[i] = propertyDescriptor4;
				}
				else if (propertyDescriptor9 == propertyDescriptor5)
				{
					array[i] = propertyDescriptor6;
				}
				else if (propertyDescriptor9 == propertyDescriptor7)
				{
					array[i] = propertyDescriptor8;
				}
				else
				{
					array[i] = propertyDescriptor9;
				}
			}
			return new PropertyDescriptorCollection(array, true);
		}

		// Token: 0x0600494F RID: 18767 RVA: 0x00004441 File Offset: 0x00002641
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			return this;
		}

		// Token: 0x04002796 RID: 10134
		private const int PROP_SHADOWCOLOR = 2097152;
	}
}
