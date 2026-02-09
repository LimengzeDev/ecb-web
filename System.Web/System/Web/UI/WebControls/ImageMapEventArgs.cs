using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000445 RID: 1093
	public class ImageMapEventArgs : EventArgs
	{
		// Token: 0x06003506 RID: 13574 RVA: 0x000AC41D File Offset: 0x000AA61D
		public ImageMapEventArgs(string value)
		{
			this._postBackValue = value;
		}

		// Token: 0x17000F65 RID: 3941
		// (get) Token: 0x06003507 RID: 13575 RVA: 0x000AC42C File Offset: 0x000AA62C
		public string PostBackValue
		{
			get
			{
				return this._postBackValue;
			}
		}

		// Token: 0x040021B5 RID: 8629
		private string _postBackValue;
	}
}
