using System;
using System.IO;
using System.Security;
using System.Text.RegularExpressions;
using System.Xml;

namespace CKFinder.Connector.CommandHandlers
{
	// Token: 0x0200001B RID: 27
	internal class RenameFolderCommandHandler : XmlCommandHandlerBase
	{
		// Token: 0x0600009A RID: 154 RVA: 0x00006160 File Offset: 0x00005160
		protected override void BuildXml()
		{
			if (base.Request.Form["CKFinderCommand"] != "true")
			{
				ConnectorException.Throw(109);
			}
			if (!base.CurrentFolder.CheckAcl(AccessControlRules.FolderRename))
			{
				ConnectorException.Throw(103);
			}
			if (base.CurrentFolder.ClientPath == "/")
			{
				ConnectorException.Throw(109);
			}
			else
			{
				string text = base.Request["NewFolderName"];
				if (!Connector.CheckFileName(text) || Config.Current.CheckIsHiddenFolder(text))
				{
					ConnectorException.Throw(102);
				}
				else
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(base.CurrentFolder.ServerPath);
					bool flag = false;
					try
					{
						if (!directoryInfo.Exists)
						{
							ConnectorException.Throw(109);
						}
						else
						{
							string text2 = Path.Combine(directoryInfo.Parent.FullName, text);
							if (Directory.Exists(text2) || File.Exists(text2))
							{
								ConnectorException.Throw(115);
							}
							directoryInfo.MoveTo(text2);
							flag = true;
						}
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
					catch (ConnectorException ex)
					{
						throw ex;
					}
					catch
					{
						throw;
					}
					if (flag)
					{
						try
						{
							DirectoryInfo directoryInfo2 = new DirectoryInfo(base.CurrentFolder.ThumbsServerPath);
							string text3 = Path.Combine(directoryInfo2.Parent.FullName, text);
							if (Directory.Exists(text3))
							{
								File.Delete(base.CurrentFolder.ThumbsServerPath);
							}
							else
							{
								try
								{
									directoryInfo2.MoveTo(text3);
								}
								catch
								{
									File.Delete(base.CurrentFolder.ThumbsServerPath);
								}
							}
						}
						catch
						{
						}
						string text2 = Regex.Replace(base.CurrentFolder.ClientPath, "[^/]+/?$", text) + "/";
						string attributeValue = base.CurrentFolder.ResourceTypeInfo.Url + text2.TrimStart(new char[]
						{
							'/'
						});
						XmlNode node = XmlUtil.AppendElement(base.ConnectorNode, "RenamedFolder");
						XmlUtil.SetAttribute(node, "newName", text);
						XmlUtil.SetAttribute(node, "newPath", text2);
						XmlUtil.SetAttribute(node, "newUrl", attributeValue);
					}
				}
			}
		}
	}
}
