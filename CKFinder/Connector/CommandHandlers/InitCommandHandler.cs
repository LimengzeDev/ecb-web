using System;
using System.IO;
using System.Xml;
using CKFinder.Settings;

namespace CKFinder.Connector.CommandHandlers
{
	// Token: 0x02000024 RID: 36
	internal class InitCommandHandler : XmlCommandHandlerBase
	{
		// Token: 0x060000B3 RID: 179 RVA: 0x00007210 File Offset: 0x00006210
		protected override bool MustCheckRequest()
		{
			return false;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00007224 File Offset: 0x00006224
		protected override bool MustIncludeCurrentFolder()
		{
			return false;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00007238 File Offset: 0x00006238
		protected override void BuildXml()
		{
			Config config = Config.Current;
			bool flag = config.CheckAuthentication();
			XmlNode node = XmlUtil.AppendElement(base.ConnectorNode, "ConnectorInfo");
			XmlUtil.SetAttribute(node, "enabled", flag.ToString().ToLower());
			if (!flag)
			{
				ConnectorException.Throw(500);
			}
			string attributeValue = "";
			string text = config.LicenseKey.ToUpper();
			if (1 == "123456789ABCDEFGHJKLMNPQRSTUVWXYZ".IndexOf(text[0]) % 5)
			{
				attributeValue = config.LicenseName.ToLower();
			}
			XmlUtil.SetAttribute(node, "imgWidth", config.Images.MaxWidth.ToString());
			XmlUtil.SetAttribute(node, "imgHeight", config.Images.MaxHeight.ToString());
			XmlUtil.SetAttribute(node, "s", attributeValue);
			XmlUtil.SetAttribute(node, "c", string.Concat(new object[]
			{
				text[11],
				text[0],
				text[8],
				text[12],
				text[26],
				text[2],
				text[3],
				text[25],
				text[1]
			}).Trim());
			XmlUtil.SetAttribute(node, "thumbsEnabled", config.Thumbnails.Enabled.ToString().ToLower());
			if (config.Thumbnails.Enabled)
			{
				XmlUtil.SetAttribute(node, "thumbsUrl", config.Thumbnails.Url);
				XmlUtil.SetAttribute(node, "thumbsDirectAccess", config.Thumbnails.DirectAccess.ToString().ToLower());
			}
			XmlNode node2 = XmlUtil.AppendElement(base.ConnectorNode, "ResourceTypes");
			XmlNode xmlNode = XmlUtil.AppendElement(base.ConnectorNode, "PluginsInfo");
			string[] array;
			if (base.Request.QueryString["type"] != null && base.Request.QueryString["type"].Length > 0)
			{
				array = new string[]
				{
					base.Request.QueryString["type"]
				};
			}
			else
			{
				string defaultResourceTypes = Config.Current.DefaultResourceTypes;
				if (defaultResourceTypes.Length == 0)
				{
					array = new string[config.ResourceTypes.Count];
					for (int i = 0; i < config.ResourceTypes.Count; i++)
					{
						array[i] = config.ResourceTypes.GetByIndex(i).Name;
					}
				}
				else
				{
					array = defaultResourceTypes.Split(new char[]
					{
						','
					});
				}
			}
			foreach (string text2 in array)
			{
				int computedMask = Config.Current.AccessControl.GetComputedMask(text2, "/");
				if ((computedMask & 1) == 1)
				{
					ResourceType resourceTypeConfig = config.GetResourceTypeConfig(text2);
					string targetDirectory = resourceTypeConfig.GetTargetDirectory();
					bool flag2 = Directory.Exists(targetDirectory) && Directory.GetDirectories(resourceTypeConfig.GetTargetDirectory()).Length > 0;
					XmlNode node3 = XmlUtil.AppendElement(node2, "ResourceType");
					XmlUtil.SetAttribute(node3, "name", text2);
					XmlUtil.SetAttribute(node3, "url", resourceTypeConfig.Url);
					XmlUtil.SetAttribute(node3, "allowedExtensions", string.Join(",", resourceTypeConfig.AllowedExtensions));
					XmlUtil.SetAttribute(node3, "deniedExtensions", string.Join(",", resourceTypeConfig.DeniedExtensions));
					XmlUtil.SetAttribute(node3, "hash", Util.GetMd5Hash(targetDirectory).Substring(0, 16));
					XmlUtil.SetAttribute(node3, "hasChildren", flag2 ? "true" : "false");
					XmlUtil.SetAttribute(node3, "acl", computedMask.ToString());
				}
			}
			if (base.Connector.JavascriptPlugins != null && base.Connector.JavascriptPlugins.Count > 0)
			{
				string text3 = "";
				foreach (string str in base.Connector.JavascriptPlugins)
				{
					if (text3.Length > 0)
					{
						text3 += ",";
					}
					text3 += str;
				}
				XmlUtil.SetAttribute(node, "plugins", text3);
			}
			base.Connector.CKFinderEvent.ActivateEvent(CKFinderEvent.Hooks.InitCommand, new object[]
			{
				base.ConnectorNode
			});
		}

		// Token: 0x04000074 RID: 116
		public const string K_CHARS = "123456789ABCDEFGHJKLMNPQRSTUVWXYZ";
	}
}
