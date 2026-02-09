using System;
using System.Configuration;
using System.Globalization;
using System.Xml;

namespace System.Data.Common
{
	// Token: 0x020002F9 RID: 761
	public class DbProviderFactoriesConfigurationHandler : IConfigurationSectionHandler
	{
		// Token: 0x06003088 RID: 12424 RVA: 0x0012FF80 File Offset: 0x0012F380
		public virtual object Create(object parent, object configContext, XmlNode section)
		{
			return DbProviderFactoriesConfigurationHandler.CreateStatic(parent, configContext, section);
		}

		// Token: 0x06003089 RID: 12425 RVA: 0x0012FF98 File Offset: 0x0012F398
		internal static object CreateStatic(object parent, object configContext, XmlNode section)
		{
			object obj = parent;
			if (section != null)
			{
				obj = HandlerBase.CloneParent(parent as DataSet, false);
				bool flag = false;
				HandlerBase.CheckForUnrecognizedAttributes(section);
				foreach (object obj2 in section.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj2;
					if (!HandlerBase.IsIgnorableAlsoCheckForNonElement(xmlNode))
					{
						string name = xmlNode.Name;
						if (!(name == "DbProviderFactories"))
						{
							throw ADP.ConfigUnrecognizedElement(xmlNode);
						}
						if (flag)
						{
							throw ADP.ConfigSectionsUnique("DbProviderFactories");
						}
						flag = true;
						DbProviderFactoriesConfigurationHandler.HandleProviders(obj as DataSet, configContext, xmlNode, name);
					}
				}
			}
			return obj;
		}

		// Token: 0x0600308A RID: 12426 RVA: 0x00130060 File Offset: 0x0012F460
		private static void HandleProviders(DataSet config, object configContext, XmlNode section, string sectionName)
		{
			DataTableCollection tables = config.Tables;
			DataTable dataTable = tables[sectionName];
			bool flag = dataTable != null;
			dataTable = DbProviderFactoriesConfigurationHandler.DbProviderDictionarySectionHandler.CreateStatic(dataTable, configContext, section);
			if (!flag)
			{
				tables.Add(dataTable);
			}
		}

		// Token: 0x0600308B RID: 12427 RVA: 0x00130094 File Offset: 0x0012F494
		internal static DataTable CreateProviderDataTable()
		{
			DataColumn dataColumn = new DataColumn("Name", typeof(string));
			dataColumn.ReadOnly = true;
			DataColumn dataColumn2 = new DataColumn("Description", typeof(string));
			dataColumn2.ReadOnly = true;
			DataColumn dataColumn3 = new DataColumn("InvariantName", typeof(string));
			dataColumn3.ReadOnly = true;
			DataColumn dataColumn4 = new DataColumn("AssemblyQualifiedName", typeof(string));
			dataColumn4.ReadOnly = true;
			DataColumn[] primaryKey = new DataColumn[]
			{
				dataColumn3
			};
			DataColumn[] columns = new DataColumn[]
			{
				dataColumn,
				dataColumn2,
				dataColumn3,
				dataColumn4
			};
			DataTable dataTable = new DataTable("DbProviderFactories");
			dataTable.Locale = CultureInfo.InvariantCulture;
			dataTable.Columns.AddRange(columns);
			dataTable.PrimaryKey = primaryKey;
			return dataTable;
		}

		// Token: 0x04001D39 RID: 7481
		internal const string sectionName = "system.data";

		// Token: 0x04001D3A RID: 7482
		internal const string providerGroup = "DbProviderFactories";

		// Token: 0x04001D3B RID: 7483
		internal const string odbcProviderName = "Odbc Data Provider";

		// Token: 0x04001D3C RID: 7484
		internal const string odbcProviderDescription = ".Net Framework Data Provider for Odbc";

		// Token: 0x04001D3D RID: 7485
		internal const string oledbProviderName = "OleDb Data Provider";

		// Token: 0x04001D3E RID: 7486
		internal const string oledbProviderDescription = ".Net Framework Data Provider for OleDb";

		// Token: 0x04001D3F RID: 7487
		internal const string oracleclientProviderName = "OracleClient Data Provider";

		// Token: 0x04001D40 RID: 7488
		internal const string oracleclientProviderNamespace = "System.Data.OracleClient";

		// Token: 0x04001D41 RID: 7489
		internal const string oracleclientProviderDescription = ".Net Framework Data Provider for Oracle";

		// Token: 0x04001D42 RID: 7490
		internal const string sqlclientProviderName = "SqlClient Data Provider";

		// Token: 0x04001D43 RID: 7491
		internal const string sqlclientProviderDescription = ".Net Framework Data Provider for SqlServer";

		// Token: 0x04001D44 RID: 7492
		internal const string sqlclientPartialAssemblyQualifiedName = "System.Data.SqlClient.SqlClientFactory, System.Data,";

		// Token: 0x04001D45 RID: 7493
		internal const string oracleclientPartialAssemblyQualifiedName = "System.Data.OracleClient.OracleClientFactory, System.Data.OracleClient,";

		// Token: 0x02000444 RID: 1092
		private static class DbProviderDictionarySectionHandler
		{
			// Token: 0x06003651 RID: 13905 RVA: 0x0014ABD4 File Offset: 0x00149FD4
			internal static DataTable CreateStatic(DataTable config, object context, XmlNode section)
			{
				if (section != null)
				{
					HandlerBase.CheckForUnrecognizedAttributes(section);
					if (config == null)
					{
						config = DbProviderFactoriesConfigurationHandler.CreateProviderDataTable();
					}
					foreach (object obj in section.ChildNodes)
					{
						XmlNode xmlNode = (XmlNode)obj;
						if (!HandlerBase.IsIgnorableAlsoCheckForNonElement(xmlNode))
						{
							string name = xmlNode.Name;
							if (!(name == "add"))
							{
								if (!(name == "remove"))
								{
									if (!(name == "clear"))
									{
										throw ADP.ConfigUnrecognizedElement(xmlNode);
									}
									DbProviderFactoriesConfigurationHandler.DbProviderDictionarySectionHandler.HandleClear(xmlNode, config);
								}
								else
								{
									DbProviderFactoriesConfigurationHandler.DbProviderDictionarySectionHandler.HandleRemove(xmlNode, config);
								}
							}
							else
							{
								DbProviderFactoriesConfigurationHandler.DbProviderDictionarySectionHandler.HandleAdd(xmlNode, config);
							}
						}
					}
					config.AcceptChanges();
				}
				return config;
			}

			// Token: 0x06003652 RID: 13906 RVA: 0x0014ACAC File Offset: 0x0014A0AC
			private static void HandleAdd(XmlNode child, DataTable config)
			{
				HandlerBase.CheckForChildNodes(child);
				DataRow dataRow = config.NewRow();
				dataRow[0] = HandlerBase.RemoveAttribute(child, "name", true, false);
				dataRow[1] = HandlerBase.RemoveAttribute(child, "description", true, false);
				dataRow[2] = HandlerBase.RemoveAttribute(child, "invariant", true, false);
				dataRow[3] = HandlerBase.RemoveAttribute(child, "type", true, false);
				HandlerBase.RemoveAttribute(child, "support", false, false);
				HandlerBase.CheckForUnrecognizedAttributes(child);
				config.Rows.Add(dataRow);
			}

			// Token: 0x06003653 RID: 13907 RVA: 0x0014AD38 File Offset: 0x0014A138
			private static void HandleRemove(XmlNode child, DataTable config)
			{
				HandlerBase.CheckForChildNodes(child);
				string key = HandlerBase.RemoveAttribute(child, "invariant", true, false);
				HandlerBase.CheckForUnrecognizedAttributes(child);
				DataRow dataRow = config.Rows.Find(key);
				if (dataRow != null)
				{
					dataRow.Delete();
				}
			}

			// Token: 0x06003654 RID: 13908 RVA: 0x0014AD78 File Offset: 0x0014A178
			private static void HandleClear(XmlNode child, DataTable config)
			{
				HandlerBase.CheckForChildNodes(child);
				HandlerBase.CheckForUnrecognizedAttributes(child);
				config.Clear();
			}
		}
	}
}
