using System;

namespace System.Web.Http.ModelBinding
{
	// Token: 0x020000C0 RID: 192
	[Serializable]
	public class ModelError
	{
		// Token: 0x06000466 RID: 1126 RVA: 0x000106F8 File Offset: 0x0000E8F8
		public ModelError(Exception exception)
		{
			string errorMessage = null;
			this..ctor(exception, errorMessage);
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x0001070F File Offset: 0x0000E90F
		public ModelError(Exception exception, string errorMessage) : this(errorMessage)
		{
			if (exception == null)
			{
				throw Error.ArgumentNull("exception");
			}
			this.Exception = exception;
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x0001072D File Offset: 0x0000E92D
		public ModelError(string errorMessage)
		{
			this.ErrorMessage = (errorMessage ?? string.Empty);
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x00010745 File Offset: 0x0000E945
		// (set) Token: 0x0600046A RID: 1130 RVA: 0x0001074D File Offset: 0x0000E94D
		public Exception Exception { get; private set; }

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x00010756 File Offset: 0x0000E956
		// (set) Token: 0x0600046C RID: 1132 RVA: 0x0001075E File Offset: 0x0000E95E
		public string ErrorMessage { get; private set; }
	}
}
