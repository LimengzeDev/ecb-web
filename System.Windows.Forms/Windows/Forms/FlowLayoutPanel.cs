using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x02000248 RID: 584
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ProvideProperty("FlowBreak", typeof(Control))]
	[DefaultProperty("FlowDirection")]
	[Designer("System.Windows.Forms.Design.FlowLayoutPanelDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[Docking(DockingBehavior.Ask)]
	[SRDescription("DescriptionFlowLayoutPanel")]
	public class FlowLayoutPanel : Panel, IExtenderProvider
	{
		// Token: 0x0600226C RID: 8812 RVA: 0x000A7930 File Offset: 0x000A5B30
		public FlowLayoutPanel()
		{
			this._flowLayoutSettings = FlowLayout.CreateSettings(this);
		}

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x0600226D RID: 8813 RVA: 0x000A7944 File Offset: 0x000A5B44
		public override LayoutEngine LayoutEngine
		{
			get
			{
				return FlowLayout.Instance;
			}
		}

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x0600226E RID: 8814 RVA: 0x000A794B File Offset: 0x000A5B4B
		// (set) Token: 0x0600226F RID: 8815 RVA: 0x000A7958 File Offset: 0x000A5B58
		[SRDescription("FlowPanelFlowDirectionDescr")]
		[DefaultValue(FlowDirection.LeftToRight)]
		[SRCategory("CatLayout")]
		[Localizable(true)]
		public FlowDirection FlowDirection
		{
			get
			{
				return this._flowLayoutSettings.FlowDirection;
			}
			set
			{
				this._flowLayoutSettings.FlowDirection = value;
			}
		}

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x06002270 RID: 8816 RVA: 0x000A7966 File Offset: 0x000A5B66
		// (set) Token: 0x06002271 RID: 8817 RVA: 0x000A7973 File Offset: 0x000A5B73
		[SRDescription("FlowPanelWrapContentsDescr")]
		[DefaultValue(true)]
		[SRCategory("CatLayout")]
		[Localizable(true)]
		public bool WrapContents
		{
			get
			{
				return this._flowLayoutSettings.WrapContents;
			}
			set
			{
				this._flowLayoutSettings.WrapContents = value;
			}
		}

		// Token: 0x06002272 RID: 8818 RVA: 0x000A7984 File Offset: 0x000A5B84
		bool IExtenderProvider.CanExtend(object obj)
		{
			Control control = obj as Control;
			return control != null && control.Parent == this;
		}

		// Token: 0x06002273 RID: 8819 RVA: 0x000A79A6 File Offset: 0x000A5BA6
		[DefaultValue(false)]
		[DisplayName("FlowBreak")]
		public bool GetFlowBreak(Control control)
		{
			return this._flowLayoutSettings.GetFlowBreak(control);
		}

		// Token: 0x06002274 RID: 8820 RVA: 0x000A79B4 File Offset: 0x000A5BB4
		[DisplayName("FlowBreak")]
		public void SetFlowBreak(Control control, bool value)
		{
			this._flowLayoutSettings.SetFlowBreak(control, value);
		}

		// Token: 0x04000EFF RID: 3839
		private FlowLayoutSettings _flowLayoutSettings;
	}
}
