using System;
using System.ComponentModel;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x02000249 RID: 585
	[DefaultProperty("FlowDirection")]
	public class FlowLayoutSettings : LayoutSettings
	{
		// Token: 0x06002275 RID: 8821 RVA: 0x000A79C3 File Offset: 0x000A5BC3
		internal FlowLayoutSettings(IArrangedElement owner) : base(owner)
		{
		}

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x06002276 RID: 8822 RVA: 0x000A7944 File Offset: 0x000A5B44
		public override LayoutEngine LayoutEngine
		{
			get
			{
				return FlowLayout.Instance;
			}
		}

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06002277 RID: 8823 RVA: 0x000A79CC File Offset: 0x000A5BCC
		// (set) Token: 0x06002278 RID: 8824 RVA: 0x000A79D9 File Offset: 0x000A5BD9
		[SRDescription("FlowPanelFlowDirectionDescr")]
		[DefaultValue(FlowDirection.LeftToRight)]
		[SRCategory("CatLayout")]
		public FlowDirection FlowDirection
		{
			get
			{
				return FlowLayout.GetFlowDirection(base.Owner);
			}
			set
			{
				FlowLayout.SetFlowDirection(base.Owner, value);
			}
		}

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x06002279 RID: 8825 RVA: 0x000A79E7 File Offset: 0x000A5BE7
		// (set) Token: 0x0600227A RID: 8826 RVA: 0x000A79F4 File Offset: 0x000A5BF4
		[SRDescription("FlowPanelWrapContentsDescr")]
		[DefaultValue(true)]
		[SRCategory("CatLayout")]
		public bool WrapContents
		{
			get
			{
				return FlowLayout.GetWrapContents(base.Owner);
			}
			set
			{
				FlowLayout.SetWrapContents(base.Owner, value);
			}
		}

		// Token: 0x0600227B RID: 8827 RVA: 0x000A7A04 File Offset: 0x000A5C04
		public void SetFlowBreak(object child, bool value)
		{
			IArrangedElement element = FlowLayout.Instance.CastToArrangedElement(child);
			if (this.GetFlowBreak(child) != value)
			{
				CommonProperties.SetFlowBreak(element, value);
			}
		}

		// Token: 0x0600227C RID: 8828 RVA: 0x000A7A30 File Offset: 0x000A5C30
		public bool GetFlowBreak(object child)
		{
			IArrangedElement element = FlowLayout.Instance.CastToArrangedElement(child);
			return CommonProperties.GetFlowBreak(element);
		}
	}
}
