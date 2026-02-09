using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000550 RID: 1360
	[Designer("System.Web.UI.Design.WebControls.WebParts.PartDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ParseChildren(true)]
	[PersistChildren(false)]
	public abstract class Part : Panel, INamingContainer, ICompositeControlDesignerAccessor
	{
		// Token: 0x06004540 RID: 17728 RVA: 0x000E4920 File Offset: 0x000E2B20
		internal Part()
		{
		}

		// Token: 0x1700146D RID: 5229
		// (get) Token: 0x06004541 RID: 17729 RVA: 0x000E4928 File Offset: 0x000E2B28
		// (set) Token: 0x06004542 RID: 17730 RVA: 0x000E4951 File Offset: 0x000E2B51
		[DefaultValue(PartChromeState.Normal)]
		[WebCategory("WebPartAppearance")]
		[WebSysDescription("Part_ChromeState")]
		public virtual PartChromeState ChromeState
		{
			get
			{
				object obj = this.ViewState["ChromeState"];
				if (obj == null)
				{
					return PartChromeState.Normal;
				}
				return (PartChromeState)obj;
			}
			set
			{
				if (value < PartChromeState.Normal || value > PartChromeState.Minimized)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["ChromeState"] = value;
			}
		}

		// Token: 0x1700146E RID: 5230
		// (get) Token: 0x06004543 RID: 17731 RVA: 0x000E497C File Offset: 0x000E2B7C
		// (set) Token: 0x06004544 RID: 17732 RVA: 0x000E49A5 File Offset: 0x000E2BA5
		[DefaultValue(PartChromeType.Default)]
		[WebCategory("WebPartAppearance")]
		[WebSysDescription("Part_ChromeType")]
		public virtual PartChromeType ChromeType
		{
			get
			{
				object obj = this.ViewState["ChromeType"];
				if (obj == null)
				{
					return PartChromeType.Default;
				}
				return (PartChromeType)((int)obj);
			}
			set
			{
				if (value < PartChromeType.Default || value > PartChromeType.BorderOnly)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["ChromeType"] = (int)value;
			}
		}

		// Token: 0x1700146F RID: 5231
		// (get) Token: 0x06004545 RID: 17733 RVA: 0x0008550A File Offset: 0x0008370A
		public override ControlCollection Controls
		{
			get
			{
				this.EnsureChildControls();
				return base.Controls;
			}
		}

		// Token: 0x17001470 RID: 5232
		// (get) Token: 0x06004546 RID: 17734 RVA: 0x000E49D0 File Offset: 0x000E2BD0
		// (set) Token: 0x06004547 RID: 17735 RVA: 0x000E49FD File Offset: 0x000E2BFD
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("WebPartAppearance")]
		[WebSysDescription("Part_Description")]
		public virtual string Description
		{
			get
			{
				string text = (string)this.ViewState["Description"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["Description"] = value;
			}
		}

		// Token: 0x17001471 RID: 5233
		// (get) Token: 0x06004548 RID: 17736 RVA: 0x000E4A10 File Offset: 0x000E2C10
		// (set) Token: 0x06004549 RID: 17737 RVA: 0x000D9D7E File Offset: 0x000D7F7E
		[Localizable(true)]
		[WebSysDefaultValue("")]
		[WebCategory("WebPartAppearance")]
		[WebSysDescription("Part_Title")]
		public virtual string Title
		{
			get
			{
				string text = (string)this.ViewState["Title"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["Title"] = value;
			}
		}

		// Token: 0x0600454A RID: 17738 RVA: 0x00090528 File Offset: 0x0008E728
		public override void DataBind()
		{
			this.OnDataBinding(EventArgs.Empty);
			this.EnsureChildControls();
			this.DataBindChildren();
		}

		// Token: 0x0600454B RID: 17739 RVA: 0x00090541 File Offset: 0x0008E741
		void ICompositeControlDesignerAccessor.RecreateChildControls()
		{
			base.ChildControlsCreated = false;
			this.EnsureChildControls();
		}
	}
}
