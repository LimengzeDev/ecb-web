using System;

namespace CKFinder.Connector.CommandHandlers
{
	// Token: 0x02000012 RID: 18
	internal class ErrorCommandHandler : XmlCommandHandlerBase
	{
		// Token: 0x06000079 RID: 121 RVA: 0x0000456B File Offset: 0x0000356B
		public ErrorCommandHandler()
		{
			this._ErrorNumber = 110;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x0000457E File Offset: 0x0000357E
		public ErrorCommandHandler(ConnectorException connectorException)
		{
			this._ErrorNumber = connectorException.Number;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00004598 File Offset: 0x00003598
		protected override bool MustCheckRequest()
		{
			return false;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000045AC File Offset: 0x000035AC
		protected override bool MustIncludeCurrentFolder()
		{
			return false;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000045BF File Offset: 0x000035BF
		protected override void BuildXml()
		{
			ConnectorException.Throw(this._ErrorNumber);
		}

		// Token: 0x04000063 RID: 99
		private int _ErrorNumber;
	}
}
