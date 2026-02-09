using System;
using System.ComponentModel;
using System.Drawing;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000316 RID: 790
	internal class MaskedTextBoxTextEditorDropDown : UserControl
	{
		// Token: 0x06001F35 RID: 7989 RVA: 0x000BB600 File Offset: 0x000B9800
		public MaskedTextBoxTextEditorDropDown(MaskedTextBox maskedTextBox)
		{
			this.cloneMtb = MaskedTextBoxDesigner.GetDesignMaskedTextBox(maskedTextBox);
			this.errorProvider = new ErrorProvider();
			((ISupportInitialize)this.errorProvider).BeginInit();
			base.SuspendLayout();
			this.cloneMtb.Dock = DockStyle.Fill;
			this.cloneMtb.TextMaskFormat = MaskFormat.IncludePromptAndLiterals;
			this.cloneMtb.ResetOnPrompt = true;
			this.cloneMtb.SkipLiterals = true;
			this.cloneMtb.ResetOnSpace = true;
			this.cloneMtb.Name = "MaskedTextBoxClone";
			this.cloneMtb.TabIndex = 0;
			this.cloneMtb.MaskInputRejected += this.maskedTextBox_MaskInputRejected;
			this.cloneMtb.KeyDown += this.maskedTextBox_KeyDown;
			this.errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
			this.errorProvider.ContainerControl = this;
			base.Controls.Add(this.cloneMtb);
			this.BackColor = SystemColors.Control;
			base.BorderStyle = BorderStyle.FixedSingle;
			base.Name = "MaskedTextBoxTextEditorDropDown";
			base.Padding = new Padding(16);
			base.Size = new Size(100, 52);
			((ISupportInitialize)this.errorProvider).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06001F36 RID: 7990 RVA: 0x000BB73B File Offset: 0x000B993B
		public string Value
		{
			get
			{
				if (this.cancel)
				{
					return null;
				}
				return this.cloneMtb.Text;
			}
		}

		// Token: 0x06001F37 RID: 7991 RVA: 0x000BB752 File Offset: 0x000B9952
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (keyData == Keys.Escape)
			{
				this.cancel = true;
			}
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x06001F38 RID: 7992 RVA: 0x000BB767 File Offset: 0x000B9967
		private void maskedTextBox_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
		{
			this.errorProvider.SetError(this.cloneMtb, MaskedTextBoxDesigner.GetMaskInputRejectedErrorMessage(e));
		}

		// Token: 0x06001F39 RID: 7993 RVA: 0x000BB780 File Offset: 0x000B9980
		private void maskedTextBox_KeyDown(object sender, KeyEventArgs e)
		{
			this.errorProvider.Clear();
		}

		// Token: 0x04001803 RID: 6147
		private bool cancel;

		// Token: 0x04001804 RID: 6148
		private MaskedTextBox cloneMtb;

		// Token: 0x04001805 RID: 6149
		private ErrorProvider errorProvider;
	}
}
