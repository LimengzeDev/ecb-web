using System;
using System.ComponentModel.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002DA RID: 730
	internal class DesignerVerbToolStripMenuItem : ToolStripMenuItem
	{
		// Token: 0x06001D1D RID: 7453 RVA: 0x000AFA0B File Offset: 0x000ADC0B
		public DesignerVerbToolStripMenuItem(DesignerVerb verb)
		{
			this.verb = verb;
			this.Text = verb.Text;
			this.RefreshItem();
		}

		// Token: 0x06001D1E RID: 7454 RVA: 0x000AFA2C File Offset: 0x000ADC2C
		public void RefreshItem()
		{
			if (this.verb != null)
			{
				base.Visible = this.verb.Visible;
				this.Enabled = this.verb.Enabled;
				base.Checked = this.verb.Checked;
			}
		}

		// Token: 0x06001D1F RID: 7455 RVA: 0x000AFA69 File Offset: 0x000ADC69
		protected override void OnClick(EventArgs e)
		{
			if (this.verb != null)
			{
				this.verb.Invoke();
			}
		}

		// Token: 0x0400174C RID: 5964
		private DesignerVerb verb;
	}
}
