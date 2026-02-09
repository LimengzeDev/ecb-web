using System;
using System.Collections;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml;
using CKFinder.Settings;

namespace CKFinder.Connector.CommandHandlers
{
	// Token: 0x02000016 RID: 22
	internal class MoveFilesCommandHandler : XmlCommandHandlerBase
	{
		// Token: 0x0600008A RID: 138 RVA: 0x000051D4 File Offset: 0x000041D4
		private void appendErrorNode(int errorCode, string name, string type, string path)
		{
			if (this.ErrorsNode == null)
			{
				this.ErrorsNode = XmlUtil.AppendElement(base.ConnectorNode, "Errors");
			}
			XmlNode node = XmlUtil.AppendElement(this.ErrorsNode, "Error");
			XmlUtil.SetAttribute(node, "code", errorCode.ToString());
			XmlUtil.SetAttribute(node, "name", name);
			XmlUtil.SetAttribute(node, "type", type);
			XmlUtil.SetAttribute(node, "folder", path);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00005254 File Offset: 0x00004254
		protected override void BuildXml()
		{
			if (base.Request.Form["CKFinderCommand"] != "true")
			{
				ConnectorException.Throw(109);
			}
			if (!base.CurrentFolder.CheckAcl((AccessControlRules)224))
			{
				ConnectorException.Throw(103);
			}
			if (base.Request.Form["files[0][type]"] == null)
			{
				ConnectorException.Throw(109);
			}
			int num = 0;
			int num2 = 0;
			if (base.Request.Form["moved"] != null)
			{
				num2 = int.Parse(base.Request.Form["moved"]);
			}
			Hashtable hashtable = new Hashtable();
			Hashtable hashtable2 = new Hashtable();
			int num3 = 0;
			while (base.Request.Form["files[" + num3.ToString() + "][type]"] != null && base.Request.Form["files[" + num3.ToString() + "][type]"].Length > 0)
			{
				string text = base.Request.Form["files[" + num3.ToString() + "][name]"];
				string text2 = base.Request.Form["files[" + num3.ToString() + "][type]"];
				string text3 = base.Request.Form["files[" + num3.ToString() + "][folder]"];
				string text4 = "";
				if (text == null || text.Length < 1 || text2 == null || text2.Length < 1 || text3 == null || text3.Length < 1)
				{
					ConnectorException.Throw(109);
				}
				else
				{
					if (base.Request.Form["files[" + num3.ToString() + "][options]"] != null)
					{
						text4 = base.Request.Form["files[" + num3.ToString() + "][options]"];
					}
					num3++;
					if (!Connector.CheckFileName(text) || Regex.IsMatch(text3, "(/\\.)|(\\.\\.)|(//)|([\\\\:\\*\\?\"\\<\\>\\|])"))
					{
						ConnectorException.Throw(109);
					}
					else
					{
						if (!hashtable.ContainsKey(text2))
						{
							hashtable[text2] = Config.Current.GetResourceTypeConfig(text2);
						}
						if (hashtable[text2] == null)
						{
							ConnectorException.Throw(109);
						}
						else
						{
							ResourceType resourceType = (ResourceType)hashtable[text2];
							FolderHandler folderHandler = new FolderHandler(text2, text3);
							string text5 = Path.Combine(folderHandler.ServerPath, text);
							if (!resourceType.CheckExtension(Path.GetExtension(text)))
							{
								this.appendErrorNode(105, text, text2, text3);
								continue;
							}
							if (base.CurrentFolder.ResourceTypeName != text2)
							{
								if (!base.CurrentFolder.ResourceTypeInfo.CheckExtension(Path.GetExtension(text)))
								{
									this.appendErrorNode(105, text, text2, text3);
									continue;
								}
							}
							if (!hashtable2.ContainsKey(text3))
							{
								hashtable2[text3] = true;
								if (Config.Current.CheckIsHidenPath(text3))
								{
									ConnectorException.Throw(109);
									return;
								}
							}
							if (Config.Current.CheckIsHiddenFile(text))
							{
								ConnectorException.Throw(109);
							}
							else if (!folderHandler.CheckAcl(AccessControlRules.FileView))
							{
								ConnectorException.Throw(103);
							}
							else
							{
								if (!File.Exists(text5) || Directory.Exists(text5))
								{
									this.appendErrorNode(117, text, text2, text3);
									continue;
								}
								if (base.CurrentFolder.ResourceTypeName != text2)
								{
									FileInfo fileInfo = new FileInfo(text5);
									if (base.CurrentFolder.ResourceTypeInfo.MaxSize > 0 && fileInfo.Length > (long)base.CurrentFolder.ResourceTypeInfo.MaxSize)
									{
										this.appendErrorNode(203, text, text2, text3);
										continue;
									}
								}
								string text6 = Path.Combine(base.CurrentFolder.ServerPath, text);
								if (text5 == text6)
								{
									this.appendErrorNode(118, text, text2, text3);
									continue;
								}
								if (File.Exists(text6))
								{
									if (text4.Contains("overwrite"))
									{
										try
										{
											File.Delete(text6);
										}
										catch (Exception)
										{
											this.appendErrorNode(104, text, text2, text3);
											continue;
										}
										try
										{
											File.Move(text5, text6);
											num++;
										}
										catch (Exception)
										{
											this.appendErrorNode(104, text, text2, text3);
										}
									}
									else if (text4.Contains("autorename"))
									{
										int num4 = 1;
										string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
										for (;;)
										{
											string path = string.Concat(new string[]
											{
												fileNameWithoutExtension,
												"(",
												num4.ToString(),
												")",
												Path.GetExtension(text)
											});
											text6 = Path.Combine(base.CurrentFolder.ServerPath, path);
											if (!File.Exists(text6))
											{
												break;
											}
											num4++;
										}
										try
										{
											File.Move(text5, text6);
											num++;
										}
										catch (ArgumentException)
										{
											this.appendErrorNode(102, text, text2, text3);
										}
										catch (PathTooLongException)
										{
											this.appendErrorNode(102, text, text2, text3);
										}
										catch (Exception)
										{
											throw;
										}
									}
									else
									{
										this.appendErrorNode(115, text, text2, text3);
									}
								}
								else
								{
									try
									{
										File.Move(text5, text6);
										num++;
									}
									catch (ArgumentException)
									{
										this.appendErrorNode(102, text, text2, text3);
									}
									catch (PathTooLongException)
									{
										this.appendErrorNode(102, text, text2, text3);
									}
									catch (Exception)
									{
										throw;
									}
								}
								continue;
							}
						}
					}
				}
				return;
			}
			XmlNode node = XmlUtil.AppendElement(base.ConnectorNode, "MoveFiles");
			XmlUtil.SetAttribute(node, "moved", num.ToString());
			XmlUtil.SetAttribute(node, "movedTotal", (num2 + num).ToString());
			if (this.ErrorsNode != null)
			{
				ConnectorException.Throw(300);
				return;
			}
		}

		// Token: 0x04000067 RID: 103
		private XmlNode ErrorsNode;
	}
}
