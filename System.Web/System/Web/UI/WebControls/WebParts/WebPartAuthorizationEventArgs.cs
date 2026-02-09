using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200057A RID: 1402
	public class WebPartAuthorizationEventArgs : EventArgs
	{
		// Token: 0x06004739 RID: 18233 RVA: 0x000EA66B File Offset: 0x000E886B
		public WebPartAuthorizationEventArgs(Type type, string path, string authorizationFilter, bool isShared)
		{
			this._type = type;
			this._path = path;
			this._authorizationFilter = authorizationFilter;
			this._isShared = isShared;
			this._isAuthorized = true;
		}

		// Token: 0x170014FE RID: 5374
		// (get) Token: 0x0600473A RID: 18234 RVA: 0x000EA697 File Offset: 0x000E8897
		public string AuthorizationFilter
		{
			get
			{
				return this._authorizationFilter;
			}
		}

		// Token: 0x170014FF RID: 5375
		// (get) Token: 0x0600473B RID: 18235 RVA: 0x000EA69F File Offset: 0x000E889F
		// (set) Token: 0x0600473C RID: 18236 RVA: 0x000EA6A7 File Offset: 0x000E88A7
		public bool IsAuthorized
		{
			get
			{
				return this._isAuthorized;
			}
			set
			{
				this._isAuthorized = value;
			}
		}

		// Token: 0x17001500 RID: 5376
		// (get) Token: 0x0600473D RID: 18237 RVA: 0x000EA6B0 File Offset: 0x000E88B0
		public bool IsShared
		{
			get
			{
				return this._isShared;
			}
		}

		// Token: 0x17001501 RID: 5377
		// (get) Token: 0x0600473E RID: 18238 RVA: 0x000EA6B8 File Offset: 0x000E88B8
		public string Path
		{
			get
			{
				return this._path;
			}
		}

		// Token: 0x17001502 RID: 5378
		// (get) Token: 0x0600473F RID: 18239 RVA: 0x000EA6C0 File Offset: 0x000E88C0
		public Type Type
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x040026E2 RID: 9954
		private Type _type;

		// Token: 0x040026E3 RID: 9955
		private string _path;

		// Token: 0x040026E4 RID: 9956
		private string _authorizationFilter;

		// Token: 0x040026E5 RID: 9957
		private bool _isShared;

		// Token: 0x040026E6 RID: 9958
		private bool _isAuthorized;
	}
}
