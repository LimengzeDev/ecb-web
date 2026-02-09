using System;
using System.IO;
using System.Security;
using System.Xml;

namespace CKFinder.Connector.CommandHandlers
{
	// Token: 0x02000020 RID: 32
	internal class DeleteFileCommandHandler : XmlCommandHandlerBase
	{
		// Token: 0x060000A5 RID: 165 RVA: 0x00006864 File Offset: 0x00005864
		protected override void BuildXml()
		{
			if (base.Request.Form["CKFinderCommand"] != "true")
			{
				ConnectorException.Throw(109);
			}
			if (!base.CurrentFolder.CheckAcl(AccessControlRules.FileDelete))
			{
				ConnectorException.Throw(103);
			}
			string text = base.Request["FileName"];
			if (!Connector.CheckFileName(text) || Config.Current.CheckIsHiddenFile(text))
			{
				ConnectorException.Throw(109);
			}
			else if (!base.CurrentFolder.ResourceTypeInfo.CheckExtension(Path.GetExtension(text)))
			{
				ConnectorException.Throw(109);
			}
			else
			{
				string path = Path.Combine(base.CurrentFolder.ServerPath, text);
				bool flag = false;
				if (!File.Exists(path))
				{
					ConnectorException.Throw(117);
				}
				try
				{
					File.Delete(path);
					flag = true;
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
					ConnectorException.Throw(117);
				}
				catch (PathTooLongException)
				{
					ConnectorException.Throw(117);
				}
				catch
				{
					throw;
				}
				try
				{
					string path2 = Path.Combine(base.CurrentFolder.ThumbsServerPath, text);
					File.Delete(path2);
				}
				catch
				{
				}
				if (flag)
				{
					XmlNode node = XmlUtil.AppendElement(base.ConnectorNode, "DeletedFile");
					XmlUtil.SetAttribute(node, "name", text);
				}
			}
		}
	}
}
