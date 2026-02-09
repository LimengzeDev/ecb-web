using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003B3 RID: 947
	public class DataControlFieldCell : TableCell
	{
		// Token: 0x06002DCB RID: 11723 RVA: 0x00095AD6 File Offset: 0x00093CD6
		public DataControlFieldCell(DataControlField containingField)
		{
			this._containingField = containingField;
		}

		// Token: 0x06002DCC RID: 11724 RVA: 0x00095AE5 File Offset: 0x00093CE5
		protected DataControlFieldCell(HtmlTextWriterTag tagKey, DataControlField containingField) : base(tagKey)
		{
			this._containingField = containingField;
		}

		// Token: 0x17000D12 RID: 3346
		// (get) Token: 0x06002DCD RID: 11725 RVA: 0x00095AF5 File Offset: 0x00093CF5
		public DataControlField ContainingField
		{
			get
			{
				return this._containingField;
			}
		}

		// Token: 0x17000D13 RID: 3347
		// (get) Token: 0x06002DCE RID: 11726 RVA: 0x00095AFD File Offset: 0x00093CFD
		// (set) Token: 0x06002DCF RID: 11727 RVA: 0x00095B0A File Offset: 0x00093D0A
		public override ValidateRequestMode ValidateRequestMode
		{
			get
			{
				return this._containingField.ValidateRequestMode;
			}
			set
			{
				throw new InvalidOperationException(SR.GetString("DataControlFieldCell_ShouldNotSetValidateRequestMode"));
			}
		}

		// Token: 0x04001FAE RID: 8110
		private DataControlField _containingField;
	}
}
