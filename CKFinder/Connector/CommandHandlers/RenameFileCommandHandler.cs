using System;
using System.IO;
using System.Security;
using System.Xml;

namespace CKFinder.Connector.CommandHandlers
{
	// Token: 0x0200002F RID: 47
	internal class RenameFileCommandHandler : XmlCommandHandlerBase
	{
		// Token: 0x060000DF RID: 223 RVA: 0x000082A4 File Offset: 0x000072A4
		protected override void BuildXml()
		{
			if (base.Request.Form["CKFinderCommand"] != "true")
			{
				ConnectorException.Throw(109);
			}
			if (!base.CurrentFolder.CheckAcl(AccessControlRules.FileRename))
			{
				ConnectorException.Throw(103);
			}
			string text = base.Request["fileName"];
			string text2 = base.Request["newFileName"];
			XmlNode node = XmlUtil.AppendElement(base.ConnectorNode, "RenamedFile");
			XmlUtil.SetAttribute(node, "name", text);
			if (!Connector.CheckFileName(text) || Config.Current.CheckIsHiddenFile(text))
			{
				ConnectorException.Throw(109);
			}
			else if (!base.CurrentFolder.ResourceTypeInfo.CheckExtension(Path.GetExtension(text)))
			{
				ConnectorException.Throw(109);
			}
			else if (!Connector.CheckFileName(text2) || Config.Current.CheckIsHiddenFile(text2))
			{
				ConnectorException.Throw(102);
			}
			else
			{
				if (!base.CurrentFolder.ResourceTypeInfo.CheckExtension(Path.GetExtension(text2)))
				{
					ConnectorException.Throw(105);
				}
				string text3 = Path.Combine(base.CurrentFolder.ServerPath, text);
				string text4 = Path.Combine(base.CurrentFolder.ServerPath, text2);
				bool flag = false;
				if (!File.Exists(text3))
				{
					ConnectorException.Throw(117);
				}
				if (File.Exists(text4) || Directory.Exists(text4))
				{
					ConnectorException.Throw(115);
				}
				try
				{
					File.Move(text3, text4);
					flag = true;
					XmlUtil.SetAttribute(node, "newName", text2);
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
				catch (NotSupportedException)
				{
					ConnectorException.Throw(102);
				}
				catch (PathTooLongException)
				{
					ConnectorException.Throw(102);
				}
				catch (IOException)
				{
					ConnectorException.Throw(110);
				}
				catch
				{
					throw;
				}
				if (flag)
				{
					try
					{
						string path = Path.Combine(base.CurrentFolder.ThumbsServerPath, text);
						File.Delete(path);
					}
					catch
					{
					}
				}
			}
		}
	}
}
