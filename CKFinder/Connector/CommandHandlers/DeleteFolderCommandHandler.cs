using System;
using System.IO;
using System.Security;

namespace CKFinder.Connector.CommandHandlers
{
	// Token: 0x02000031 RID: 49
	internal class DeleteFolderCommandHandler : XmlCommandHandlerBase
	{
		// Token: 0x060000F6 RID: 246 RVA: 0x00008824 File Offset: 0x00007824
		protected override void BuildXml()
		{
			if (base.Request.Form["CKFinderCommand"] != "true")
			{
				ConnectorException.Throw(109);
			}
			if (!base.CurrentFolder.CheckAcl(AccessControlRules.FolderDelete))
			{
				ConnectorException.Throw(103);
			}
			if (base.CurrentFolder.ClientPath == "/")
			{
				ConnectorException.Throw(109);
			}
			else
			{
				if (!Directory.Exists(base.CurrentFolder.ServerPath))
				{
					ConnectorException.Throw(116);
				}
				try
				{
					Directory.Delete(base.CurrentFolder.ServerPath, true);
				}
				catch (UnauthorizedAccessException)
				{
					ConnectorException.Throw(104);
				}
				catch (SecurityException)
				{
					ConnectorException.Throw(104);
				}
				catch (ArgumentException)
				{
					ConnectorException.Throw(102);
				}
				catch (PathTooLongException)
				{
					ConnectorException.Throw(102);
				}
				catch (Exception)
				{
					throw;
				}
				try
				{
					Directory.Delete(base.CurrentFolder.ThumbsServerPath, true);
				}
				catch
				{
				}
			}
		}
	}
}
