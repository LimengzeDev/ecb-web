using System;
using System.Collections;
using System.ComponentModel;
using System.Configuration.Install;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Xml;
using Microsoft.Win32;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000054 RID: 84
	[RunInstaller(true)]
	public class CustomInstaller : Installer
	{
		// Token: 0x06000489 RID: 1161 RVA: 0x0001D448 File Offset: 0x0001C448
		public CustomInstaller()
		{
			PerformanceCounterInstaller performanceCounterInstaller = new PerformanceCounterInstaller();
			performanceCounterInstaller.CategoryName = Resources.PerfMonCategoryName;
			performanceCounterInstaller.CategoryHelp = Resources.PerfMonCategoryHelp;
			performanceCounterInstaller.CategoryType = PerformanceCounterCategoryType.SingleInstance;
			CounterCreationData value = new CounterCreationData(Resources.PerfMonHardProcName, Resources.PerfMonHardProcHelp, PerformanceCounterType.NumberOfItems32);
			CounterCreationData value2 = new CounterCreationData(Resources.PerfMonSoftProcName, Resources.PerfMonSoftProcHelp, PerformanceCounterType.RateOfCountsPerSecond32);
			performanceCounterInstaller.Counters.Add(value);
			performanceCounterInstaller.Counters.Add(value2);
			this.perfMonIndex = base.Installers.Add(performanceCounterInstaller);
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x0001D4D4 File Offset: 0x0001C4D4
		public override void Install(IDictionary stateSaver)
		{
			base.Install(stateSaver);
			CustomInstaller.AddProviderToMachineConfig();
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0001D4E4 File Offset: 0x0001C4E4
		private static void AddProviderToMachineConfig()
		{
			object value = Registry.GetValue("HKEY_LOCAL_MACHINE\\Software\\Microsoft\\.NETFramework\\", "InstallRoot", null);
			if (value == null)
			{
				throw new Exception("Unable to retrieve install root for .NET framework");
			}
			CustomInstaller.AddProviderToMachineConfigInDir(value.ToString());
			string text = value.ToString();
			text = text.Substring(0, text.Length - 1);
			text = string.Format("{0}64{1}", text, Path.DirectorySeparatorChar);
			if (Directory.Exists(text))
			{
				CustomInstaller.AddProviderToMachineConfigInDir(text);
			}
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0001D558 File Offset: 0x0001C558
		private static void AddProviderToMachineConfigInDir(string path)
		{
			string text = string.Format("{0}v2.0.50727\\CONFIG\\machine.config", path);
			StreamReader streamReader = new StreamReader(text);
			string xml = streamReader.ReadToEnd();
			streamReader.Close();
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(xml);
			XmlElement xmlElement = (XmlElement)xmlDocument.CreateNode(XmlNodeType.Element, "add", "");
			xmlElement.SetAttribute("name", "MySQL Data Provider");
			xmlElement.SetAttribute("invariant", "MySql.Data.MySqlClient");
			xmlElement.SetAttribute("description", ".Net Framework Data Provider for MySQL");
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			string value = string.Format("MySql.Data.MySqlClient.MySqlClientFactory, {0}", executingAssembly.FullName);
			xmlElement.SetAttribute("type", value);
			XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("DbProviderFactories");
			foreach (object obj in elementsByTagName[0].ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.Attributes != null)
				{
					foreach (object obj2 in xmlNode.Attributes)
					{
						XmlAttribute xmlAttribute = (XmlAttribute)obj2;
						if (xmlAttribute.Name == "invariant" && xmlAttribute.Value == "MySql.Data.MySqlClient")
						{
							elementsByTagName[0].RemoveChild(xmlNode);
							break;
						}
					}
				}
			}
			elementsByTagName[0].AppendChild(xmlElement);
			XmlTextWriter xmlTextWriter = new XmlTextWriter(text, null);
			xmlTextWriter.Formatting = Formatting.Indented;
			xmlDocument.Save(xmlTextWriter);
			xmlTextWriter.Flush();
			xmlTextWriter.Close();
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0001D730 File Offset: 0x0001C730
		public override void Uninstall(IDictionary savedState)
		{
			if (!PerformanceCounterCategory.Exists(Resources.PerfMonCategoryName))
			{
				base.Installers.RemoveAt(this.perfMonIndex);
			}
			base.Uninstall(savedState);
			CustomInstaller.RemoveProviderFromMachineConfig();
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0001D75C File Offset: 0x0001C75C
		private static void RemoveProviderFromMachineConfig()
		{
			object value = Registry.GetValue("HKEY_LOCAL_MACHINE\\Software\\Microsoft\\.NETFramework\\", "InstallRoot", null);
			if (value == null)
			{
				throw new Exception("Unable to retrieve install root for .NET framework");
			}
			CustomInstaller.RemoveProviderFromMachineConfigInDir(value.ToString());
			string text = value.ToString();
			text = text.Substring(0, text.Length - 1);
			text = string.Format("{0}64{1}", text, Path.DirectorySeparatorChar);
			if (Directory.Exists(text))
			{
				CustomInstaller.RemoveProviderFromMachineConfigInDir(text);
			}
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0001D7D0 File Offset: 0x0001C7D0
		private static void RemoveProviderFromMachineConfigInDir(string path)
		{
			string text = string.Format("{0}v2.0.50727\\CONFIG\\machine.config", path);
			StreamReader streamReader = new StreamReader(text);
			string xml = streamReader.ReadToEnd();
			streamReader.Close();
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(xml);
			XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("DbProviderFactories");
			foreach (object obj in elementsByTagName[0].ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.Attributes != null)
				{
					string value = xmlNode.Attributes["name"].Value;
					if (value == "MySQL Data Provider")
					{
						elementsByTagName[0].RemoveChild(xmlNode);
						break;
					}
				}
			}
			XmlTextWriter xmlTextWriter = new XmlTextWriter(text, null);
			xmlTextWriter.Formatting = Formatting.Indented;
			xmlDocument.Save(xmlTextWriter);
			xmlTextWriter.Flush();
			xmlTextWriter.Close();
		}

		// Token: 0x0400032C RID: 812
		private int perfMonIndex;
	}
}
