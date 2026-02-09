using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000657 RID: 1623
	[Serializable]
	public class ModelError
	{
		// Token: 0x06004FC0 RID: 20416 RVA: 0x001147E4 File Offset: 0x001129E4
		public ModelError(Exception exception) : this(exception, null)
		{
		}

		// Token: 0x06004FC1 RID: 20417 RVA: 0x001147EE File Offset: 0x001129EE
		public ModelError(Exception exception, string errorMessage) : this(errorMessage)
		{
			if (exception == null)
			{
				throw new ArgumentNullException("exception");
			}
			this.Exception = exception;
		}

		// Token: 0x06004FC2 RID: 20418 RVA: 0x0011480C File Offset: 0x00112A0C
		public ModelError(string errorMessage)
		{
			this.ErrorMessage = (errorMessage ?? string.Empty);
		}

		// Token: 0x170016F8 RID: 5880
		// (get) Token: 0x06004FC3 RID: 20419 RVA: 0x00114824 File Offset: 0x00112A24
		// (set) Token: 0x06004FC4 RID: 20420 RVA: 0x0011482C File Offset: 0x00112A2C
		public Exception Exception { get; private set; }

		// Token: 0x170016F9 RID: 5881
		// (get) Token: 0x06004FC5 RID: 20421 RVA: 0x00114835 File Offset: 0x00112A35
		// (set) Token: 0x06004FC6 RID: 20422 RVA: 0x0011483D File Offset: 0x00112A3D
		public string ErrorMessage { get; private set; }
	}
}
