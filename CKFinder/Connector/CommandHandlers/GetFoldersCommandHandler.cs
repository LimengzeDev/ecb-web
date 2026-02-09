using System;
using System.IO;
using System.Xml;

namespace CKFinder.Connector.CommandHandlers
{
	// Token: 0x02000014 RID: 20
	internal class GetFoldersCommandHandler : XmlCommandHandlerBase
	{
		// Token: 0x06000084 RID: 132 RVA: 0x00004984 File Offset: 0x00003984
		protected override void BuildXml()
		{
			if (!base.CurrentFolder.CheckAcl(AccessControlRules.FolderView))
			{
				ConnectorException.Throw(103);
			}
			string serverPath = base.CurrentFolder.ServerPath;
			DirectoryInfo directoryInfo = new DirectoryInfo(serverPath);
			if (!directoryInfo.Exists)
			{
				ConnectorException.Throw(116);
			}
			else
			{
				XmlNode node = XmlUtil.AppendElement(base.ConnectorNode, "Folders");
				DirectoryInfo[] directories = directoryInfo.GetDirectories();
				for (int i = 0; i < directories.Length; i++)
				{
					string name = directories[i].Name;
					if (!Config.Current.CheckIsHiddenFolder(name))
					{
						int computedMask = Config.Current.AccessControl.GetComputedMask(base.CurrentFolder.ResourceTypeName, base.CurrentFolder.ClientPath + name + "/");
						if ((computedMask & 1) == 1)
						{
							XmlNode node2 = XmlUtil.AppendElement(node, "Folder");
							XmlUtil.SetAttribute(node2, "name", name);
							try
							{
								XmlUtil.SetAttribute(node2, "hasChildren", (directories[i].GetDirectories().Length > 0) ? "true" : "false");
							}
							catch
							{
								XmlUtil.SetAttribute(node2, "hasChildren", "true");
							}
							XmlUtil.SetAttribute(node2, "acl", computedMask.ToString());
						}
					}
				}
			}
		}
	}
}
