using System;
using System.Globalization;
using System.IO;
using System.Security;
using System.Xml;

namespace FredCK.FCKeditorV2.FileBrowser
{
	// Token: 0x0200000E RID: 14
	public class Connector : FileWorkerBase
	{
		// Token: 0x0600006C RID: 108 RVA: 0x00004000 File Offset: 0x00003000
		protected override void OnLoad(EventArgs e)
		{
			this.Config.LoadConfig();
			if (!this.Config.Enabled)
			{
				XmlResponseHandler.SendError(base.Response, 1, "您是普通用户,没有文件上传功能!");
				return;
			}
			string text = base.Request.QueryString["Command"];
			string text2 = base.Request.QueryString["Type"];
			string text3 = base.Request.QueryString["CurrentFolder"];
			if (text == null || text2 == null || text3 == null)
			{
				XmlResponseHandler.SendError(base.Response, 1, "Invalid request.");
				return;
			}
			if (!this.Config.CheckIsTypeAllowed(text2))
			{
				XmlResponseHandler.SendError(base.Response, 1, "Invalid resource type specified.");
				return;
			}
			if (!text3.EndsWith("/"))
			{
				text3 += "/";
			}
			if (!text3.StartsWith("/"))
			{
				text3 = "/" + text3;
			}
			if (text3.IndexOf("..") >= 0 || text3.IndexOf("\\") >= 0)
			{
				XmlResponseHandler.SendError(base.Response, 102, "");
				return;
			}
			if (text == "FileUpload")
			{
				base.FileUpload(text2, text3, false);
				return;
			}
			XmlResponseHandler xmlResponseHandler = new XmlResponseHandler(this, base.Response);
			XmlNode connectorNode = xmlResponseHandler.CreateBaseXml(text, text2, text3);
			string a;
			if ((a = text) != null)
			{
				if (!(a == "GetFolders"))
				{
					if (!(a == "GetFoldersAndFiles"))
					{
						if (a == "CreateFolder")
						{
							this.CreateFolder(connectorNode, text2, text3);
						}
					}
					else
					{
						this.GetFolders(connectorNode, text2, text3);
						this.GetFiles(connectorNode, text2, text3);
					}
				}
				else
				{
					this.GetFolders(connectorNode, text2, text3);
				}
			}
			xmlResponseHandler.SendResponse();
		}

		// Token: 0x0600006D RID: 109 RVA: 0x000041A8 File Offset: 0x000031A8
		private void GetFolders(XmlNode connectorNode, string resourceType, string currentFolder)
		{
			string path = base.ServerMapFolder(resourceType, currentFolder, false);
			XmlNode node = XmlUtil.AppendElement(connectorNode, "Folders");
			DirectoryInfo directoryInfo = new DirectoryInfo(path);
			DirectoryInfo[] directories = directoryInfo.GetDirectories();
			for (int i = 0; i < directories.Length; i++)
			{
				XmlNode node2 = XmlUtil.AppendElement(node, "Folder");
				XmlUtil.SetAttribute(node2, "name", directories[i].Name);
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00004210 File Offset: 0x00003210
		private void GetFiles(XmlNode connectorNode, string resourceType, string currentFolder)
		{
			string path = base.ServerMapFolder(resourceType, currentFolder, false);
			XmlNode node = XmlUtil.AppendElement(connectorNode, "Files");
			DirectoryInfo directoryInfo = new DirectoryInfo(path);
			FileInfo[] files = directoryInfo.GetFiles();
			for (int i = 0; i < files.Length; i++)
			{
				decimal d = Math.Round(files[i].Length / 1024m);
				if (d < 1m && files[i].Length != 0L)
				{
					d = 1m;
				}
				XmlNode node2 = XmlUtil.AppendElement(node, "File");
				XmlUtil.SetAttribute(node2, "name", files[i].Name);
				XmlUtil.SetAttribute(node2, "size", d.ToString(CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000042DC File Offset: 0x000032DC
		private void CreateFolder(XmlNode connectorNode, string resourceType, string currentFolder)
		{
			string attributeValue = "0";
			string text = base.Request.QueryString["NewFolderName"];
			text = base.SanitizeFolderName(text);
			if (text == null || text.Length == 0)
			{
				attributeValue = "102";
			}
			else
			{
				string path = base.ServerMapFolder(resourceType, currentFolder, false);
				try
				{
					Util.CreateDirectory(Path.Combine(path, text));
				}
				catch (ArgumentException)
				{
					attributeValue = "102";
				}
				catch (PathTooLongException)
				{
					attributeValue = "102";
				}
				catch (IOException)
				{
					attributeValue = "101";
				}
				catch (SecurityException)
				{
					attributeValue = "103";
				}
				catch (Exception)
				{
					attributeValue = "110";
				}
			}
			XmlNode node = XmlUtil.AppendElement(connectorNode, "Error");
			XmlUtil.SetAttribute(node, "number", attributeValue);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000043C0 File Offset: 0x000033C0
		internal string GetUrlFromPath(string resourceType, string folderPath)
		{
			if (resourceType == null || resourceType.Length == 0)
			{
				return this.Config.UserFilesPath.TrimEnd(new char[]
				{
					'/'
				}) + folderPath;
			}
			return this.Config.TypeConfig[resourceType].GetFilesPath().TrimEnd(new char[]
			{
				'/'
			}) + folderPath;
		}
	}
}
