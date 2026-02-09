using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004F2 RID: 1266
	[Bindable(false)]
	[ControlBuilder(typeof(WizardStepControlBuilder))]
	[ParseChildren(true)]
	[PersistChildren(false)]
	[ToolboxItem(false)]
	[Themeable(true)]
	public class TemplatedWizardStep : WizardStepBase
	{
		// Token: 0x17001262 RID: 4706
		// (get) Token: 0x06003F0F RID: 16143 RVA: 0x000CAA4F File Offset: 0x000C8C4F
		// (set) Token: 0x06003F10 RID: 16144 RVA: 0x000CAA57 File Offset: 0x000C8C57
		[Browsable(false)]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(Wizard))]
		[WebSysDescription("TemplatedWizardStep_ContentTemplate")]
		public virtual ITemplate ContentTemplate
		{
			get
			{
				return this._contentTemplate;
			}
			set
			{
				this._contentTemplate = value;
				if (this.Owner != null && base.ControlState > ControlState.Constructed)
				{
					this.Owner.RequiresControlsRecreation();
				}
			}
		}

		// Token: 0x17001263 RID: 4707
		// (get) Token: 0x06003F11 RID: 16145 RVA: 0x000CAA7C File Offset: 0x000C8C7C
		// (set) Token: 0x06003F12 RID: 16146 RVA: 0x000CAA84 File Offset: 0x000C8C84
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Control ContentTemplateContainer
		{
			get
			{
				return this._contentContainer;
			}
			internal set
			{
				this._contentContainer = value;
			}
		}

		// Token: 0x17001264 RID: 4708
		// (get) Token: 0x06003F13 RID: 16147 RVA: 0x000CAA8D File Offset: 0x000C8C8D
		// (set) Token: 0x06003F14 RID: 16148 RVA: 0x000CAA95 File Offset: 0x000C8C95
		[Browsable(false)]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(Wizard))]
		[WebSysDescription("TemplatedWizardStep_CustomNavigationTemplate")]
		public virtual ITemplate CustomNavigationTemplate
		{
			get
			{
				return this._navigationTemplate;
			}
			set
			{
				this._navigationTemplate = value;
				if (this.Owner != null && base.ControlState > ControlState.Constructed)
				{
					this.Owner.RequiresControlsRecreation();
				}
			}
		}

		// Token: 0x17001265 RID: 4709
		// (get) Token: 0x06003F15 RID: 16149 RVA: 0x000CAABA File Offset: 0x000C8CBA
		// (set) Token: 0x06003F16 RID: 16150 RVA: 0x000CAAC2 File Offset: 0x000C8CC2
		[Browsable(false)]
		[Bindable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Control CustomNavigationTemplateContainer
		{
			get
			{
				return this._navigationContainer;
			}
			internal set
			{
				this._navigationContainer = value;
			}
		}

		// Token: 0x17001266 RID: 4710
		// (get) Token: 0x06003F17 RID: 16151 RVA: 0x000B0F68 File Offset: 0x000AF168
		// (set) Token: 0x06003F18 RID: 16152 RVA: 0x000B0F70 File Offset: 0x000AF170
		[Browsable(true)]
		public override string SkinID
		{
			get
			{
				return base.SkinID;
			}
			set
			{
				base.SkinID = value;
			}
		}

		// Token: 0x04002429 RID: 9257
		private ITemplate _contentTemplate;

		// Token: 0x0400242A RID: 9258
		private Control _contentContainer;

		// Token: 0x0400242B RID: 9259
		private ITemplate _navigationTemplate;

		// Token: 0x0400242C RID: 9260
		private Control _navigationContainer;
	}
}
