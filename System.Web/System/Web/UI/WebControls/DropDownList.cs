using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003EC RID: 1004
	[SupportsEventValidation]
	[ValidationProperty("SelectedItem")]
	public class DropDownList : ListControl, IPostBackDataHandler
	{
		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x06003082 RID: 12418 RVA: 0x0009E608 File Offset: 0x0009C808
		// (set) Token: 0x06003083 RID: 12419 RVA: 0x0009E610 File Offset: 0x0009C810
		[Browsable(false)]
		public override Color BorderColor
		{
			get
			{
				return base.BorderColor;
			}
			set
			{
				base.BorderColor = value;
			}
		}

		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x06003084 RID: 12420 RVA: 0x0009E619 File Offset: 0x0009C819
		// (set) Token: 0x06003085 RID: 12421 RVA: 0x0009E621 File Offset: 0x0009C821
		[Browsable(false)]
		public override BorderStyle BorderStyle
		{
			get
			{
				return base.BorderStyle;
			}
			set
			{
				base.BorderStyle = value;
			}
		}

		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x06003086 RID: 12422 RVA: 0x0009E62A File Offset: 0x0009C82A
		// (set) Token: 0x06003087 RID: 12423 RVA: 0x0009E632 File Offset: 0x0009C832
		[Browsable(false)]
		public override Unit BorderWidth
		{
			get
			{
				return base.BorderWidth;
			}
			set
			{
				base.BorderWidth = value;
			}
		}

		// Token: 0x17000E00 RID: 3584
		// (get) Token: 0x06003088 RID: 12424 RVA: 0x000098C3 File Offset: 0x00007AC3
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000E01 RID: 3585
		// (get) Token: 0x06003089 RID: 12425 RVA: 0x0009E63C File Offset: 0x0009C83C
		// (set) Token: 0x0600308A RID: 12426 RVA: 0x0009E677 File Offset: 0x0009C877
		[WebCategory("Behavior")]
		[DefaultValue(0)]
		[WebSysDescription("WebControl_SelectedIndex")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override int SelectedIndex
		{
			get
			{
				int num = base.SelectedIndex;
				if (num < 0 && this.Items.Count > 0)
				{
					this.Items[0].Selected = true;
					num = 0;
				}
				return num;
			}
			set
			{
				base.SelectedIndex = value;
			}
		}

		// Token: 0x17000E02 RID: 3586
		// (get) Token: 0x0600308B RID: 12427 RVA: 0x0009E680 File Offset: 0x0009C880
		internal override ArrayList SelectedIndicesInternal
		{
			get
			{
				int selectedIndex = this.SelectedIndex;
				return base.SelectedIndicesInternal;
			}
		}

		// Token: 0x0600308C RID: 12428 RVA: 0x0009E69C File Offset: 0x0009C89C
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			string uniqueID = this.UniqueID;
			if (uniqueID != null)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Name, uniqueID);
			}
			base.AddAttributesToRender(writer);
		}

		// Token: 0x0600308D RID: 12429 RVA: 0x0006099F File Offset: 0x0005EB9F
		protected override ControlCollection CreateControlCollection()
		{
			return new EmptyControlCollection(this);
		}

		// Token: 0x0600308E RID: 12430 RVA: 0x0009E6C3 File Offset: 0x0009C8C3
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		// Token: 0x0600308F RID: 12431 RVA: 0x0009E6D0 File Offset: 0x0009C8D0
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string[] values = postCollection.GetValues(postDataKey);
			base.EnsureDataBoundInLoadPostData();
			if (values != null)
			{
				base.ValidateEvent(postDataKey, values[0]);
				int num = this.Items.FindByValueInternal(values[0], false);
				if (this.SelectedIndex != num)
				{
					base.SetPostDataSelection(num);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003090 RID: 12432 RVA: 0x0009E71B File Offset: 0x0009C91B
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		// Token: 0x06003091 RID: 12433 RVA: 0x0009E724 File Offset: 0x0009C924
		protected virtual void RaisePostDataChangedEvent()
		{
			if (this.AutoPostBack && !this.Page.IsPostBackEventControlRegistered)
			{
				this.Page.AutoPostBackControl = this;
				if (this.CausesValidation)
				{
					this.Page.Validate(this.ValidationGroup);
				}
			}
			this.OnSelectedIndexChanged(EventArgs.Empty);
		}

		// Token: 0x06003092 RID: 12434 RVA: 0x0009E776 File Offset: 0x0009C976
		protected internal override void VerifyMultiSelect()
		{
			throw new HttpException(SR.GetString("Cant_Multiselect", new object[]
			{
				"DropDownList"
			}));
		}
	}
}
