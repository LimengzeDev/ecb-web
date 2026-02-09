using System;
using System.Globalization;
using System.IO;
using System.Xml;

namespace CKFinder.Connector.CommandHandlers
{
	// Token: 0x02000021 RID: 33
	internal class GetFilesCommandHandler : XmlCommandHandlerBase
	{
		// Token: 0x060000A7 RID: 167 RVA: 0x00006A44 File Offset: 0x00005A44
		protected override void BuildXml()
		{
			if (!base.CurrentFolder.CheckAcl(AccessControlRules.FileView))
			{
				ConnectorException.Throw(103);
			}
			string serverPath = base.CurrentFolder.ServerPath;
			bool flag = base.Request.QueryString["showThumbs"] != null && base.Request.QueryString["showThumbs"].ToString().Equals("1");
			XmlNode node = XmlUtil.AppendElement(base.ConnectorNode, "Files");
			DirectoryInfo directoryInfo = new DirectoryInfo(serverPath);
			foreach (FileInfo fileInfo in directoryInfo.GetFiles())
			{
				string extension = Path.GetExtension(fileInfo.Name);
				if (!Config.Current.CheckIsHiddenFile(fileInfo.Name))
				{
					if (base.CurrentFolder.ResourceTypeInfo.CheckExtension(extension))
					{
						decimal d = Math.Round(fileInfo.Length / 1024m);
						if (d < 1m && fileInfo.Length != 0L)
						{
							d = 1m;
						}
						XmlNode node2 = XmlUtil.AppendElement(node, "File");
						XmlUtil.SetAttribute(node2, "name", fileInfo.Name);
						XmlUtil.SetAttribute(node2, "date", fileInfo.LastWriteTime.ToString("yyyyMMddHHmm"));
						if (Config.Current.Thumbnails.Enabled && (Config.Current.Thumbnails.DirectAccess || flag) && ImageTools.IsImageExtension(extension.TrimStart(new char[]
						{
							'.'
						})))
						{
							bool flag2 = false;
							try
							{
								flag2 = File.Exists(Path.Combine(base.CurrentFolder.ThumbsServerPath, fileInfo.Name));
							}
							catch
							{
							}
							if (flag2)
							{
								XmlUtil.SetAttribute(node2, "thumb", fileInfo.Name);
							}
							else if (flag)
							{
								XmlUtil.SetAttribute(node2, "thumb", "?" + fileInfo.Name);
							}
						}
						XmlUtil.SetAttribute(node2, "size", d.ToString(CultureInfo.InvariantCulture));
					}
				}
			}
		}
	}
}
