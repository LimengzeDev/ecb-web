using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x02000353 RID: 851
	[DefaultEvent("")]
	[SupportsEventValidation]
	public class HtmlInputReset : HtmlInputButton
	{
		// Token: 0x06002733 RID: 10035 RVA: 0x0007FB0F File Offset: 0x0007DD0F
		public HtmlInputReset() : base("reset")
		{
		}

		// Token: 0x06002734 RID: 10036 RVA: 0x0007FB1C File Offset: 0x0007DD1C
		public HtmlInputReset(string type) : base(type)
		{
		}

		// Token: 0x17000AD0 RID: 2768
		// (get) Token: 0x06002735 RID: 10037 RVA: 0x0007FB25 File Offset: 0x0007DD25
		// (set) Token: 0x06002736 RID: 10038 RVA: 0x0007FB2D File Offset: 0x0007DD2D
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool CausesValidation
		{
			get
			{
				return base.CausesValidation;
			}
			set
			{
				base.CausesValidation = value;
			}
		}

		// Token: 0x17000AD1 RID: 2769
		// (get) Token: 0x06002737 RID: 10039 RVA: 0x0007FB36 File Offset: 0x0007DD36
		// (set) Token: 0x06002738 RID: 10040 RVA: 0x0007FB3E File Offset: 0x0007DD3E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ValidationGroup
		{
			get
			{
				return base.ValidationGroup;
			}
			set
			{
				base.ValidationGroup = value;
			}
		}

		// Token: 0x14000046 RID: 70
		// (add) Token: 0x06002739 RID: 10041 RVA: 0x0007FB47 File Offset: 0x0007DD47
		// (remove) Token: 0x0600273A RID: 10042 RVA: 0x0007FB50 File Offset: 0x0007DD50
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler ServerClick
		{
			add
			{
				base.ServerClick += value;
			}
			remove
			{
				base.ServerClick -= value;
			}
		}

		// Token: 0x0600273B RID: 10043 RVA: 0x00003A85 File Offset: 0x00001C85
		internal override void RenderAttributesInternal(HtmlTextWriter writer)
		{
		}
	}
}
