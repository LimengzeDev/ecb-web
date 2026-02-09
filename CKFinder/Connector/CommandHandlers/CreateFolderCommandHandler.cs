using System;
using System.IO;
using System.Security;
using System.Web;
using System.Xml;

namespace CKFinder.Connector.CommandHandlers
{
	// Token: 0x0200001A RID: 26
	internal class CreateFolderCommandHandler : XmlCommandHandlerBase
	{
		// Token: 0x06000098 RID: 152 RVA: 0x00005FDC File Offset: 0x00004FDC
		protected override void BuildXml()
		{
			if (base.Request.Form["CKFinderCommand"] != "true")
			{
				ConnectorException.Throw(109);
			}
			if (!base.CurrentFolder.CheckAcl(AccessControlRules.FolderCreate))
			{
				ConnectorException.Throw(103);
			}
			string text = HttpContext.Current.Request.QueryString["newFolderName"];
			if (!Connector.CheckFileName(text) || Config.Current.CheckIsHiddenFolder(text))
			{
				ConnectorException.Throw(102);
			}
			else
			{
				string path = Path.Combine(base.CurrentFolder.ServerPath, text);
				bool flag = false;
				if (Directory.Exists(path))
				{
					ConnectorException.Throw(115);
				}
				try
				{
					Util.CreateDirectory(path);
					flag = true;
				}
				catch (ArgumentException)
				{
					ConnectorException.Throw(102);
				}
				catch (PathTooLongException)
				{
					ConnectorException.Throw(102);
				}
				catch (SecurityException)
				{
					ConnectorException.Throw(104);
				}
				catch (ConnectorException ex)
				{
					throw ex;
				}
				catch (Exception)
				{
					throw;
				}
				if (flag)
				{
					XmlNode node = XmlUtil.AppendElement(base.ConnectorNode, "NewFolder");
					XmlUtil.SetAttribute(node, "name", text);
				}
			}
		}
	}
}
