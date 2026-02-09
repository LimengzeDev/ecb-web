using System;
using System.ComponentModel;
using System.Text;

namespace System.Web.UI
{
	// Token: 0x02000272 RID: 626
	[ToolboxItem(false)]
	public sealed class DataBoundLiteralControl : Control, ITextControl
	{
		// Token: 0x06001DC9 RID: 7625 RVA: 0x000608F1 File Offset: 0x0005EAF1
		public DataBoundLiteralControl(int staticLiteralsCount, int dataBoundLiteralCount)
		{
			this._staticLiterals = new string[staticLiteralsCount];
			this._dataBoundLiteral = new string[dataBoundLiteralCount];
			base.PreventAutoID();
		}

		// Token: 0x06001DCA RID: 7626 RVA: 0x00060917 File Offset: 0x0005EB17
		public void SetStaticString(int index, string s)
		{
			this._staticLiterals[index] = s;
		}

		// Token: 0x06001DCB RID: 7627 RVA: 0x00060922 File Offset: 0x0005EB22
		public void SetDataBoundString(int index, string s)
		{
			this._dataBoundLiteral[index] = s;
			this._hasDataBoundStrings = true;
		}

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x06001DCC RID: 7628 RVA: 0x00060934 File Offset: 0x0005EB34
		public string Text
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				int num = this._dataBoundLiteral.Length;
				for (int i = 0; i < this._staticLiterals.Length; i++)
				{
					if (this._staticLiterals[i] != null)
					{
						stringBuilder.Append(this._staticLiterals[i]);
					}
					if (i < num && this._dataBoundLiteral[i] != null)
					{
						stringBuilder.Append(this._dataBoundLiteral[i]);
					}
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06001DCD RID: 7629 RVA: 0x0006099F File Offset: 0x0005EB9F
		protected override ControlCollection CreateControlCollection()
		{
			return new EmptyControlCollection(this);
		}

		// Token: 0x06001DCE RID: 7630 RVA: 0x000609A7 File Offset: 0x0005EBA7
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				this._dataBoundLiteral = (string[])savedState;
				this._hasDataBoundStrings = true;
			}
		}

		// Token: 0x06001DCF RID: 7631 RVA: 0x000609BF File Offset: 0x0005EBBF
		protected override object SaveViewState()
		{
			if (!this._hasDataBoundStrings)
			{
				return null;
			}
			return this._dataBoundLiteral;
		}

		// Token: 0x06001DD0 RID: 7632 RVA: 0x000609D4 File Offset: 0x0005EBD4
		protected internal override void Render(HtmlTextWriter output)
		{
			int num = this._dataBoundLiteral.Length;
			for (int i = 0; i < this._staticLiterals.Length; i++)
			{
				if (this._staticLiterals[i] != null)
				{
					output.Write(this._staticLiterals[i]);
				}
				if (i < num && this._dataBoundLiteral[i] != null)
				{
					output.Write(this._dataBoundLiteral[i]);
				}
			}
		}

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x06001DD1 RID: 7633 RVA: 0x00060A31 File Offset: 0x0005EC31
		// (set) Token: 0x06001DD2 RID: 7634 RVA: 0x00010EB4 File Offset: 0x0000F0B4
		string ITextControl.Text
		{
			get
			{
				return this.Text;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x04001967 RID: 6503
		private string[] _staticLiterals;

		// Token: 0x04001968 RID: 6504
		private string[] _dataBoundLiteral;

		// Token: 0x04001969 RID: 6505
		private bool _hasDataBoundStrings;
	}
}
