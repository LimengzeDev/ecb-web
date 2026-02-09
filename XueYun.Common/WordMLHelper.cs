using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Web;
using System.Xml;

namespace XueYun.Common
{
	// Token: 0x02000033 RID: 51
	public class WordMLHelper
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600016B RID: 363 RVA: 0x0000F2EC File Offset: 0x0000D4EC
		public string WordWidth
		{
			get
			{
				return ConfigurationManager.AppSettings["WordWidth"].ToString();
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600016C RID: 364 RVA: 0x0000F314 File Offset: 0x0000D514
		public string WordHeight
		{
			get
			{
				return ConfigurationManager.AppSettings["WordHeight"].ToString();
			}
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000F33C File Offset: 0x0000D53C
		public void CreateXmlDom(string xmlPath)
		{
			this.xdoc = new XmlDocument();
			this.xdoc.Load(xmlPath);
			this.nsmgr = new XmlNamespaceManager(this.xdoc.NameTable);
			this.nsmgr.AddNamespace("w", "http://schemas.microsoft.com/office/word/2003/wordml");
			this.nsmgr.AddNamespace("v", "urn:schemas-microsoft-com:vml");
			this.nsmgr.AddNamespace("aml", "http://schemas.microsoft.com/aml/2001/core");
			this.nsmgr.AddNamespace("wx", "http://schemas.microsoft.com/office/word/2003/auxHint");
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0000F3D0 File Offset: 0x0000D5D0
		public string GetDocSection()
		{
			XmlNodeList xmlNodeList = this.xdoc.SelectNodes("//w:body", this.nsmgr);
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				stringBuilder.Append(xmlNode.InnerXml);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0000F46C File Offset: 0x0000D66C
		private void SetTablesHorizontal(XmlDocument xdoc, XmlNode node, Dictionary<string, WordMLHelper.WordTable> wordtables, string currKey)
		{
			XmlElement xmlElement = xdoc.CreateElement("w:tbl", this.nsmgr.LookupNamespace("w"));
			node.AppendChild(xmlElement);
			this.SetImportTableBorder(ref xdoc, ref xmlElement);
			XmlElement newChild = xdoc.CreateElement("w:tr", this.nsmgr.LookupNamespace("w"));
			xmlElement.AppendChild(newChild);
			foreach (string headstr in wordtables[currKey].TableHeads)
			{
				this.SetTableTitle(ref newChild, headstr);
			}
			for (int j = 0; j < wordtables[currKey].TableValues.GetLength(0); j++)
			{
				newChild = xdoc.CreateElement("w:tr", this.nsmgr.LookupNamespace("w"));
				xmlElement.AppendChild(newChild);
				for (int k = 0; k < wordtables[currKey].TableValues.GetLength(1); k++)
				{
					string content = wordtables[currKey].TableValues[j, k];
					this.SetTableContent(ref newChild, content);
				}
			}
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000F5A4 File Offset: 0x0000D7A4
		public void MerginDoc(ArrayList sectList)
		{
			XmlNode xmlNode = this.xdoc.SelectSingleNode("//w:body", this.nsmgr);
			if (xmlNode != null)
			{
				xmlNode.RemoveAll();
				foreach (object obj in sectList)
				{
					string str = (string)obj;
					XmlNode xmlNode2 = xmlNode;
					xmlNode2.InnerXml += str;
				}
			}
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000F63C File Offset: 0x0000D83C
		public void ReplaceNodeText(Dictionary<string, string> bookNameValues)
		{
			XmlNodeList xmlNodeList = this.xdoc.SelectNodes("//w:t", this.nsmgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.InnerText.Trim() != "" && bookNameValues.ContainsKey(xmlNode.InnerText.Trim()))
				{
					string text = xmlNode.InnerText.Trim();
					bookNameValues.TryGetValue(xmlNode.InnerText.Trim(), out text);
					string[] array = text.Split(new string[]
					{
						"\n"
					}, StringSplitOptions.RemoveEmptyEntries);
					if (array.Length > 1)
					{
						xmlNode.InnerText = "";
						for (int i = 0; i < array.Length; i++)
						{
							XmlNode xmlNode2 = this.xdoc.CreateNode(XmlNodeType.Text, "w:t", this.nsmgr.LookupNamespace("w"));
							xmlNode2.Value = array[i];
							xmlNode.AppendChild(xmlNode2);
							if (i != array.Length - 1)
							{
								XmlNode newChild = this.xdoc.CreateElement("w:br", "http://schemas.microsoft.com/office/word/2003/wordml");
								xmlNode.AppendChild(newChild);
							}
						}
					}
					else
					{
						xmlNode.InnerText = text;
					}
				}
			}
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000F7F0 File Offset: 0x0000D9F0
		private string ReplaceNodeText(XmlNode rootNode, Dictionary<string, string> bookNameValues)
		{
			XmlNodeList xmlNodeList = rootNode.SelectNodes("//w:t", this.nsmgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.InnerText.Trim() != "" && bookNameValues.ContainsKey(xmlNode.InnerText.Trim()))
				{
					string innerText = xmlNode.InnerText.Trim();
					bookNameValues.TryGetValue(xmlNode.InnerText.Trim(), out innerText);
					xmlNode.InnerText = innerText;
				}
			}
			return rootNode.OuterXml;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000F8D0 File Offset: 0x0000DAD0
		public void DeleteNode(string key)
		{
			XmlNodeList xmlNodeList = this.xdoc.SelectNodes("//w:t", this.nsmgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.InnerText.Trim() != "" && xmlNode.InnerText.Trim() == key)
				{
					XmlNode parentNode = xmlNode.ParentNode;
					while (parentNode.Name != "w:tr")
					{
						parentNode = parentNode.ParentNode;
					}
					if (parentNode.Name == "w:tr")
					{
						XmlNode parentNode2 = parentNode.ParentNode;
						parentNode2.RemoveChild(parentNode);
					}
				}
			}
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000F9DC File Offset: 0x0000DBDC
		public void ReplaceNodeTable(DataTable dtStudents, Dictionary<string, string> bookmarks)
		{
			XmlNodeList xmlNodeList = this.xdoc.SelectNodes("//w:tbl", this.nsmgr);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				foreach (object obj2 in xmlNode.ChildNodes)
				{
					XmlNode xmlNode2 = (XmlNode)obj2;
					if (xmlNode2.Name == "w:tr")
					{
						string innerXml = xmlNode2.InnerXml;
						foreach (object obj3 in dtStudents.Rows)
						{
							DataRow dataRow = (DataRow)obj3;
							dictionary.Clear();
							foreach (KeyValuePair<string, string> keyValuePair in bookmarks)
							{
								dictionary.Add(keyValuePair.Key, dataRow[keyValuePair.Value].ToString());
							}
							XmlNode xmlNode3 = xmlNode;
							xmlNode3.InnerXml += this.ReplaceNodeText(xmlNode2, dictionary);
							xmlNode2.InnerXml = innerXml;
						}
					}
				}
			}
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000FC04 File Offset: 0x0000DE04
		public void InsertImage(string ImagePath, Dictionary<string, WordMLHelper.WordPic> wordPic, bool ExistsPicture, string defaultPicName)
		{
			XmlNameTable nameTable = this.xdoc.NameTable;
			XmlNodeList xmlNodeList = this.xdoc.DocumentElement.SelectNodes("//w:t", this.nsmgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.InnerText.Trim() != "" && wordPic.ContainsKey(xmlNode.InnerText))
				{
					if (ExistsPicture)
					{
						XmlNode parentNode = xmlNode.ParentNode;
						while (parentNode.Name != "w:r")
						{
							parentNode = parentNode.ParentNode;
						}
						if (parentNode.Name == "w:r")
						{
							parentNode.RemoveAll();
							XmlNode newChild = this.CreateBarCode(parentNode, wordPic[xmlNode.InnerText].PicPath, wordPic[xmlNode.InnerText].Height, wordPic[xmlNode.InnerText].Width, this.nsmgr.LookupNamespace("w"));
							parentNode.AppendChild(newChild);
						}
					}
					else
					{
						xmlNode.InnerText = defaultPicName;
					}
				}
			}
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000FD94 File Offset: 0x0000DF94
		public void InsertImage(string ImagePath, Dictionary<string, WordMLHelper.WordPic> wordPic, bool ExistsPicture, string defaultPicName, int i)
		{
			XmlNameTable nameTable = this.xdoc.NameTable;
			XmlNodeList xmlNodeList = this.xdoc.DocumentElement.SelectNodes("//w:t", this.nsmgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.InnerText.Trim() != "" && wordPic.ContainsKey(xmlNode.InnerText))
				{
					if (ExistsPicture)
					{
						XmlNode parentNode = xmlNode.ParentNode;
						while (parentNode.Name != "w:r")
						{
							parentNode = parentNode.ParentNode;
						}
						if (parentNode.Name == "w:r")
						{
							parentNode.RemoveAll();
							XmlNode newChild = this.CreateBarCode(parentNode, wordPic[xmlNode.InnerText].PicPath, wordPic[xmlNode.InnerText].Height, wordPic[xmlNode.InnerText].Width, this.nsmgr.LookupNamespace("w"), i);
							parentNode.AppendChild(newChild);
						}
					}
					else
					{
						xmlNode.InnerText = defaultPicName;
					}
				}
			}
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000FF28 File Offset: 0x0000E128
		public void InsertImage(XmlNode rootNode, string ImagePath, Dictionary<string, WordMLHelper.WordPic> wordPic, bool ExistsPicture, string defaultPicName, int i)
		{
			XmlNameTable nameTable = this.xdoc.NameTable;
			XmlNodeList xmlNodeList = rootNode.SelectNodes("//w:t", this.nsmgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.InnerText.Trim() != "" && wordPic.ContainsKey(xmlNode.InnerText))
				{
					if (ExistsPicture)
					{
						XmlNode parentNode = xmlNode.ParentNode;
						while (parentNode.Name != "w:r")
						{
							parentNode = parentNode.ParentNode;
						}
						if (parentNode.Name == "w:r")
						{
							parentNode.RemoveAll();
							XmlNode newChild = this.CreateBarCode(parentNode, wordPic[xmlNode.InnerText].PicPath, wordPic[xmlNode.InnerText].Height, wordPic[xmlNode.InnerText].Width, this.nsmgr.LookupNamespace("w"), i);
							parentNode.AppendChild(newChild);
						}
					}
					else
					{
						xmlNode.InnerText = defaultPicName;
					}
				}
			}
		}

		// Token: 0x06000178 RID: 376 RVA: 0x000100B0 File Offset: 0x0000E2B0
		private XmlNode CreateBarCode(XmlNode node, string spath, int height, int width, string strURI, int index)
		{
			XmlNode result;
			if (spath != "")
			{
				string innerText = this.Module64String(spath);
				Image image = Image.FromFile(spath);
				image.Dispose();
				XmlElement xmlElement = node.OwnerDocument.CreateElement("w:pict", strURI);
				XmlElement xmlElement2 = node.OwnerDocument.CreateElement("v", "shapetype", "urn:schemas-microsoft-com:vml");
				XmlAttribute xmlAttribute = node.OwnerDocument.CreateAttribute("id");
				xmlAttribute.Value = "_x0000_t" + index.ToString();
				xmlElement2.Attributes.Append(xmlAttribute);
				XmlElement xmlElement3 = node.OwnerDocument.CreateElement("w:binData", strURI);
				XmlAttribute xmlAttribute2 = node.OwnerDocument.CreateAttribute("w:name", strURI);
				xmlAttribute2.Value = "wordml://0300000" + index.ToString() + ".png";
				xmlElement3.Attributes.Append(xmlAttribute2);
				xmlElement3.InnerText = innerText;
				XmlElement xmlElement4 = node.OwnerDocument.CreateElement("v", "shape", "urn:schemas-microsoft-com:vml");
				XmlAttribute xmlAttribute3 = node.OwnerDocument.CreateAttribute("style");
				xmlAttribute3.Value = string.Concat(new object[]
				{
					"width:",
					width,
					"px;height:",
					height,
					"px"
				});
				XmlElement xmlElement5 = node.OwnerDocument.CreateElement("v", "imagedata", "urn:schemas-microsoft-com:vml");
				XmlAttribute xmlAttribute4 = node.OwnerDocument.CreateAttribute("src");
				xmlAttribute4.Value = "wordml://0300000" + index.ToString() + ".png";
				xmlElement5.Attributes.Append(xmlAttribute4);
				XmlAttribute xmlAttribute5 = node.OwnerDocument.CreateAttribute("id");
				xmlAttribute5.Value = "_x0000_t" + index.ToString();
				xmlElement4.Attributes.Append(xmlAttribute5);
				xmlElement4.Attributes.Append(xmlAttribute3);
				xmlElement4.AppendChild(xmlElement5);
				xmlElement.AppendChild(xmlElement2);
				xmlElement.AppendChild(xmlElement3);
				xmlElement.AppendChild(xmlElement4);
				try
				{
				}
				catch
				{
				}
				result = xmlElement;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00010324 File Offset: 0x0000E524
		private XmlNode CreateBarCode(XmlNode node, string spath, int height, int width, string strURI)
		{
			XmlNode result;
			if (spath != "")
			{
				string innerText = this.Module64String(spath);
				Image image = Image.FromFile(spath);
				image.Dispose();
				XmlElement xmlElement = node.OwnerDocument.CreateElement("w:pict", strURI);
				XmlElement xmlElement2 = node.OwnerDocument.CreateElement("v", "shapetype", "urn:schemas-microsoft-com:vml");
				XmlAttribute xmlAttribute = node.OwnerDocument.CreateAttribute("id");
				xmlAttribute.Value = "_x0000_t75";
				xmlElement2.Attributes.Append(xmlAttribute);
				XmlElement xmlElement3 = node.OwnerDocument.CreateElement("w:binData", strURI);
				XmlAttribute xmlAttribute2 = node.OwnerDocument.CreateAttribute("w:name", strURI);
				xmlAttribute2.Value = "wordml://03000001.png";
				xmlElement3.Attributes.Append(xmlAttribute2);
				xmlElement3.InnerText = innerText;
				XmlElement xmlElement4 = node.OwnerDocument.CreateElement("v", "shape", "urn:schemas-microsoft-com:vml");
				XmlAttribute xmlAttribute3 = node.OwnerDocument.CreateAttribute("style");
				xmlAttribute3.Value = string.Concat(new object[]
				{
					"width:",
					width,
					"px;height:",
					height,
					"px"
				});
				XmlElement xmlElement5 = node.OwnerDocument.CreateElement("v", "imagedata", "urn:schemas-microsoft-com:vml");
				XmlAttribute xmlAttribute4 = node.OwnerDocument.CreateAttribute("src");
				xmlAttribute4.Value = "wordml://03000001.png";
				xmlElement5.Attributes.Append(xmlAttribute4);
				XmlAttribute xmlAttribute5 = node.OwnerDocument.CreateAttribute("id");
				xmlAttribute5.Value = "_x0000_t75";
				xmlElement4.Attributes.Append(xmlAttribute5);
				xmlElement4.Attributes.Append(xmlAttribute3);
				xmlElement4.AppendChild(xmlElement5);
				xmlElement.AppendChild(xmlElement2);
				xmlElement.AppendChild(xmlElement3);
				xmlElement.AppendChild(xmlElement4);
				try
				{
				}
				catch
				{
				}
				result = xmlElement;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0001055C File Offset: 0x0000E75C
		private string Module64String(string strPath)
		{
			FileStream fileStream = new FileStream(strPath, FileMode.Open);
			byte[] array = new byte[fileStream.Length];
			fileStream.Position = 0L;
			long num = (long)fileStream.Read(array, 0, (int)fileStream.Length);
			fileStream.Close();
			string text = Convert.ToBase64String(array);
			fileStream.Close();
			fileStream.Dispose();
			return text.ToString();
		}

		// Token: 0x0600017B RID: 379 RVA: 0x000105C4 File Offset: 0x0000E7C4
		public void AddCell(int count, int nCount = 2)
		{
			XmlNode xmlNode = this.xdoc.DocumentElement.SelectSingleNode("//w:body//w:tbl", this.nsmgr);
			if (xmlNode.SelectNodes("w:tc", this.nsmgr).Count < count)
			{
				XmlNodeList xmlNodeList = xmlNode.SelectNodes("w:tr", this.nsmgr);
				XmlNode xmlNode2 = xmlNodeList[0];
				count -= nCount;
				if (count % nCount == 0)
				{
					count /= nCount;
				}
				else
				{
					count = count / nCount + 1;
				}
				for (int i = 0; i < count; i++)
				{
					XmlNode newChild = xmlNode2.Clone();
					xmlNode.AppendChild(newChild);
				}
			}
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0001067C File Offset: 0x0000E87C
		public void InsertStudentInfo(List<WordMLHelper.BM_UserPicInfos> userpicinfoList, string studentinfoTemplate)
		{
			int num = 0;
			foreach (WordMLHelper.BM_UserPicInfos bm_UserPicInfos in userpicinfoList)
			{
				XmlNode currentNode = this.GetCurrentNode(num, 2);
				currentNode.InnerXml = studentinfoTemplate;
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				Dictionary<string, WordMLHelper.WordPic> dictionary2 = new Dictionary<string, WordMLHelper.WordPic>();
				WordMLHelper.WordPic wordPic = new WordMLHelper.WordPic();
				dictionary.Clear();
				dictionary.Add("cnname", bm_UserPicInfos.CnName);
				dictionary.Add("entranceid", bm_UserPicInfos.EntranceId);
				dictionary.Add("cardid", bm_UserPicInfos.CardId);
				dictionary.Add("seatnumber", bm_UserPicInfos.SeatNumber.ToString());
				dictionary.Add("course", bm_UserPicInfos.Courses);
				this.ReplaceNodeText(dictionary);
				string photoPath = bm_UserPicInfos.PhotoPath;
				wordPic.Height = int.Parse(this.WordHeight);
				wordPic.Width = int.Parse(this.WordWidth);
				wordPic.PicPath = photoPath;
				dictionary2.Clear();
				dictionary2.Add("studentphoto", wordPic);
				if (File.Exists(photoPath))
				{
					this.InsertImage(currentNode, photoPath, dictionary2, true, "", num + 1);
				}
				else
				{
					this.InsertImage(currentNode, photoPath, dictionary2, false, "照片", num + 1);
				}
				num++;
			}
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00010818 File Offset: 0x0000EA18
		public void InsertStudentInfos(List<WordMLHelper.PKC_UserPicInfos> userpicinfoList, string studentinfoTemplate)
		{
			int num = 0;
			foreach (WordMLHelper.PKC_UserPicInfos pkc_UserPicInfos in userpicinfoList)
			{
				XmlNode currentNode = this.GetCurrentNode(num, 2);
				currentNode.InnerXml = studentinfoTemplate;
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				Dictionary<string, WordMLHelper.WordPic> dictionary2 = new Dictionary<string, WordMLHelper.WordPic>();
				WordMLHelper.WordPic wordPic = new WordMLHelper.WordPic();
				dictionary.Clear();
				dictionary.Add("TestName", pkc_UserPicInfos.TestName);
				dictionary.Add("StudentName", pkc_UserPicInfos.StudentName);
				dictionary.Add("TicketNumber", pkc_UserPicInfos.TicketNumber);
				dictionary.Add("RoomTitle", pkc_UserPicInfos.RoomTitle);
				dictionary.Add("SeatNumber", pkc_UserPicInfos.SeatNumber.ToString());
				this.ReplaceNodeText(dictionary);
				string photoPath = pkc_UserPicInfos.PhotoPath;
				wordPic.Height = int.Parse(this.WordHeight);
				wordPic.Width = int.Parse(this.WordWidth);
				wordPic.PicPath = photoPath;
				dictionary2.Clear();
				dictionary2.Add("Pic", wordPic);
				if (File.Exists(photoPath))
				{
					this.InsertImage(currentNode, photoPath, dictionary2, true, "", num + 1);
				}
				else
				{
					this.InsertImage(currentNode, photoPath, dictionary2, false, "照片", num + 1);
				}
				num++;
			}
		}

		// Token: 0x0600017E RID: 382 RVA: 0x000109B4 File Offset: 0x0000EBB4
		public void InsertStudentInfoss(DataTable tbl, string studentinfoTemplate)
		{
			Dictionary<string, WordMLHelper.WordTable> dictionary = new Dictionary<string, WordMLHelper.WordTable>();
			int cellindex = 0;
			XmlNode currentNode = this.GetCurrentNode(cellindex, 2);
			currentNode.InnerXml = studentinfoTemplate;
			dictionary.Clear();
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			foreach (object obj in tbl.Columns)
			{
				DataColumn dataColumn = (DataColumn)obj;
				dictionary2.Add(dataColumn.ColumnName, dataColumn.ColumnName);
			}
			this.ReplaceNodeTable(tbl, dictionary2);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00010A64 File Offset: 0x0000EC64
		public XmlNode GetCurrentNode(int cellindex, int nCount = 2)
		{
			XmlNodeList xmlNodeList = this.xdoc.DocumentElement.SelectSingleNode("//w:body//w:tbl", this.nsmgr).SelectNodes("w:tr", this.nsmgr);
			int num = 1;
			int num2 = cellindex;
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (cellindex < num * nCount)
				{
					foreach (object obj2 in xmlNode.SelectNodes("w:tc", this.nsmgr))
					{
						XmlNode xmlNode2 = (XmlNode)obj2;
						XmlNode result = xmlNode2;
						if (num2 % nCount == 0)
						{
							return result;
						}
						num2++;
					}
					break;
				}
				num++;
			}
			return null;
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00010BA4 File Offset: 0x0000EDA4
		public void SetNodeText(Dictionary<string, string> bookmarks)
		{
			XmlNodeList xmlNodeList = this.xdoc.SelectNodes("//aml:annotation[@w:type='Word.Bookmark.Start']", this.nsmgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode node = (XmlNode)obj;
				this.SetBookMarkTexts(this.xdoc, node, bookmarks);
			}
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00010C28 File Offset: 0x0000EE28
		public void SetNodeTextDataSet(DataSet ds)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (object obj in ds.Tables)
			{
				DataTable dataTable = (DataTable)obj;
				foreach (object obj2 in dataTable.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj2;
					if (dataTable.Rows.Count > 0)
					{
						dictionary.Add(dataTable.TableName + "_" + dataColumn.ColumnName, dataTable.Rows[0][dataColumn.ColumnName].ToString());
					}
				}
			}
			this.SetNodeText(dictionary);
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00010D4C File Offset: 0x0000EF4C
		public void SetNodeTextDataTable(DataTable dt)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (object obj in dt.Columns)
			{
				DataColumn dataColumn = (DataColumn)obj;
				if (dt.Rows.Count > 0)
				{
					dictionary.Add(dt.TableName + "_" + dataColumn.ColumnName, dt.Rows[0][dataColumn.ColumnName].ToString());
				}
			}
			this.SetNodeText(dictionary);
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00010E0C File Offset: 0x0000F00C
		public void SetNodeTable(Dictionary<string, DataTable> tables)
		{
			Dictionary<string, WordMLHelper.WordTable> dictionary = new Dictionary<string, WordMLHelper.WordTable>();
			foreach (KeyValuePair<string, DataTable> keyValuePair in tables)
			{
				dictionary.Add(keyValuePair.Key, WordMLHelper.WordTable.GetWordTabelFromDataTable(keyValuePair.Value));
			}
			XmlNodeList xmlNodeList = this.xdoc.SelectNodes("//aml:annotation[@w:type='Word.Bookmark.Start']", this.nsmgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode node = (XmlNode)obj;
				this.SetBookMarkTablesHorizontal(this.xdoc, node, dictionary);
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00010EF8 File Offset: 0x0000F0F8
		public void SetNodeTable(Dictionary<string, WordMLHelper.WordTable> wordtables)
		{
			XmlNodeList xmlNodeList = this.xdoc.SelectNodes("//aml:annotation[@w:type='Word.Bookmark.Start']", this.nsmgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode node = (XmlNode)obj;
				this.SetBookMarkTablesHorizontal(this.xdoc, node, wordtables);
			}
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00010F7C File Offset: 0x0000F17C
		public void SetNodeTable(Dictionary<string, DataTable> tables, bool IsHorizontal)
		{
			Dictionary<string, WordMLHelper.WordTable> dictionary = new Dictionary<string, WordMLHelper.WordTable>();
			foreach (KeyValuePair<string, DataTable> keyValuePair in tables)
			{
				dictionary.Add(keyValuePair.Key, WordMLHelper.WordTable.GetWordTabelFromDataTable(keyValuePair.Value));
			}
			XmlNodeList xmlNodeList = this.xdoc.SelectNodes("//aml:annotation[@w:type='Word.Bookmark.Start']", this.nsmgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode node = (XmlNode)obj;
				if (IsHorizontal)
				{
					this.SetBookMarkTablesHorizontal(this.xdoc, node, dictionary);
				}
				else
				{
					this.SetBookMarkTablesVertical(this.xdoc, node, dictionary);
				}
			}
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00011084 File Offset: 0x0000F284
		public void SetNodeTable(Dictionary<string, WordMLHelper.WordTable> wordtables, bool IsHorizontal)
		{
			XmlNodeList xmlNodeList = this.xdoc.SelectNodes("//aml:annotation[@w:type='Word.Bookmark.Start']", this.nsmgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode node = (XmlNode)obj;
				if (IsHorizontal)
				{
					this.SetBookMarkTablesHorizontal(this.xdoc, node, wordtables);
				}
				else
				{
					this.SetBookMarkTablesVertical(this.xdoc, node, wordtables);
				}
			}
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00011120 File Offset: 0x0000F320
		public void SetNodeTable(Dictionary<string, DataTable> tables, bool IsHorizontal, bool ExistPicture)
		{
			Dictionary<string, WordMLHelper.WordTable> dictionary = new Dictionary<string, WordMLHelper.WordTable>();
			foreach (KeyValuePair<string, DataTable> keyValuePair in tables)
			{
				dictionary.Add(keyValuePair.Key, WordMLHelper.WordTable.GetWordTabelFromDataTable(keyValuePair.Value));
			}
			XmlNodeList xmlNodeList = this.xdoc.SelectNodes("//aml:annotation[@w:type='Word.Bookmark.Start']", this.nsmgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode node = (XmlNode)obj;
				if (ExistPicture)
				{
					if (IsHorizontal)
					{
						this.SetBookMarkTablesPictureHorizontal(this.xdoc, node, dictionary);
					}
					else
					{
						this.SetBookMarkTablesPictureVertical(this.xdoc, node, dictionary);
					}
				}
				else if (IsHorizontal)
				{
					this.SetBookMarkTablesHorizontal(this.xdoc, node, dictionary);
				}
				else
				{
					this.SetBookMarkTablesVertical(this.xdoc, node, dictionary);
				}
			}
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00011260 File Offset: 0x0000F460
		public void SetNodeTable(Dictionary<string, WordMLHelper.WordTable> wordtables, bool IsHorizontal, bool ExistPicture)
		{
			XmlNodeList xmlNodeList = this.xdoc.SelectNodes("//aml:annotation[@w:type='Word.Bookmark.Start']", this.nsmgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode node = (XmlNode)obj;
				if (ExistPicture)
				{
					if (IsHorizontal)
					{
						this.SetBookMarkTablesPictureHorizontal(this.xdoc, node, wordtables);
					}
					else
					{
						this.SetBookMarkTablesPictureVertical(this.xdoc, node, wordtables);
					}
				}
				else if (IsHorizontal)
				{
					this.SetBookMarkTablesHorizontal(this.xdoc, node, wordtables);
				}
				else
				{
					this.SetBookMarkTablesVertical(this.xdoc, node, wordtables);
				}
			}
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00011334 File Offset: 0x0000F534
		public void SetNodePic(Dictionary<string, WordMLHelper.WordPic> picpaths)
		{
			XmlNodeList xmlNodeList = this.xdoc.SelectNodes("//aml:annotation[@w:type='Word.Bookmark.Start']", this.nsmgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode node = (XmlNode)obj;
				this.SetBookMarkPics(this.xdoc, node, picpaths);
			}
		}

		// Token: 0x0600018A RID: 394 RVA: 0x000113B8 File Offset: 0x0000F5B8
		public void Save(string docPath)
		{
			this.xdoc.Save(docPath);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x000113C8 File Offset: 0x0000F5C8
		private void SetBookMarkTexts(XmlDocument xdoc, XmlNode node, Dictionary<string, string> bookmarks)
		{
			if (node.NextSibling.Name.ToString() == "aml:annotation")
			{
				if (bookmarks.ContainsKey(node.Attributes["w:name"].Value))
				{
					XmlNode xmlNode;
					if (node.PreviousSibling != null)
					{
						xmlNode = node.PreviousSibling.CloneNode(true);
					}
					else
					{
						xmlNode = node.ParentNode.SelectNodes("//w:r", this.nsmgr)[0].CloneNode(true);
					}
					XmlNode parentNode = node.ParentNode;
					XmlElement xmlElement = xdoc.CreateElement("w:r", this.nsmgr.LookupNamespace("w"));
					parentNode.AppendChild(xmlElement);
					if (xmlNode.SelectSingleNode("//w:rPr", this.nsmgr) != null)
					{
						xmlElement.AppendChild(xmlNode.SelectSingleNode("//w:rPr", this.nsmgr));
					}
					XmlElement xmlElement2 = xdoc.CreateElement("w:t", this.nsmgr.LookupNamespace("w"));
					xmlElement.AppendChild(xmlElement2);
					if (bookmarks[node.Attributes["w:name"].Value] != null)
					{
						XmlNode xmlNode2 = xdoc.CreateNode(XmlNodeType.Text, "w:t", this.nsmgr.LookupNamespace("w"));
						xmlNode2.Value = bookmarks[node.Attributes["w:name"].Value].ToString();
						xmlElement2.AppendChild(xmlNode2);
					}
				}
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00011564 File Offset: 0x0000F764
		private void SetBookMarkTablesHorizontal(XmlDocument xdoc, XmlNode node, Dictionary<string, WordMLHelper.WordTable> wordtables)
		{
			if (node.NextSibling.Name.ToString() == "aml:annotation")
			{
				if (wordtables.ContainsKey(node.Attributes["w:name"].Value))
				{
					XmlNode parentNode = node.ParentNode;
					XmlNode parentNode2 = node.ParentNode.ParentNode;
					XmlElement xmlElement = xdoc.CreateElement("w:tbl", this.nsmgr.LookupNamespace("w"));
					parentNode2.InsertAfter(xmlElement, parentNode);
					XmlElement xmlElement2 = xdoc.CreateElement("w:p", this.nsmgr.LookupNamespace("w"));
					parentNode2.InsertAfter(xmlElement2, xmlElement);
					XmlElement xmlElement3 = xdoc.CreateElement("w:r", this.nsmgr.LookupNamespace("w"));
					xmlElement2.AppendChild(xmlElement3);
					XmlElement xmlElement4 = xdoc.CreateElement("w:br", this.nsmgr.LookupNamespace("w"));
					xmlElement3.AppendChild(xmlElement4);
					XmlAttribute xmlAttribute = xdoc.CreateAttribute("w:type", this.nsmgr.LookupNamespace("w"));
					xmlAttribute.Value = "page";
					xmlElement4.Attributes.Append(xmlAttribute);
					XmlElement xmlElement5 = xdoc.CreateElement("w:tblW", this.nsmgr.LookupNamespace("w"));
					xmlElement.AppendChild(xmlElement5);
					XmlAttribute xmlAttribute2 = xdoc.CreateAttribute("w:w", this.nsmgr.LookupNamespace("w"));
					xmlAttribute2.Value = "5000";
					xmlElement5.Attributes.Append(xmlAttribute2);
					XmlAttribute xmlAttribute3 = xdoc.CreateAttribute("w:type", this.nsmgr.LookupNamespace("w"));
					xmlAttribute3.Value = "pct";
					xmlElement5.Attributes.Append(xmlAttribute3);
					this.SetImportTableBorder(ref xdoc, ref xmlElement);
					XmlElement newChild = xdoc.CreateElement("w:tr", this.nsmgr.LookupNamespace("w"));
					xmlElement.AppendChild(newChild);
					foreach (string headstr in wordtables[node.Attributes["w:name"].Value].TableHeads)
					{
						this.SetTableTitle(ref newChild, headstr);
					}
					for (int j = 0; j < wordtables[node.Attributes["w:name"].Value].TableValues.GetLength(0); j++)
					{
						newChild = xdoc.CreateElement("w:tr", this.nsmgr.LookupNamespace("w"));
						xmlElement.AppendChild(newChild);
						for (int k = 0; k < wordtables[node.Attributes["w:name"].Value].TableValues.GetLength(1); k++)
						{
							string content = wordtables[node.Attributes["w:name"].Value].TableValues[j, k];
							this.SetTableContent(ref newChild, content);
						}
					}
				}
			}
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0001189C File Offset: 0x0000FA9C
		private void SetBookMarkTablesVertical(XmlDocument xdoc, XmlNode node, Dictionary<string, WordMLHelper.WordTable> wordtables)
		{
			if (node.NextSibling.Name.ToString() == "aml:annotation")
			{
				if (wordtables.ContainsKey(node.Attributes["w:name"].Value))
				{
					XmlNode parentNode = node.ParentNode;
					XmlNode parentNode2 = node.ParentNode.ParentNode;
					XmlElement xmlElement = xdoc.CreateElement("w:tbl", this.nsmgr.LookupNamespace("w"));
					parentNode2.InsertAfter(xmlElement, parentNode);
					this.SetImportTableBorder(ref xdoc, ref xmlElement);
					for (int i = 0; i < wordtables[node.Attributes["w:name"].Value].TableValues.GetLength(0); i++)
					{
						for (int j = 0; j < wordtables[node.Attributes["w:name"].Value].TableValues.GetLength(1); j++)
						{
							XmlElement newChild = xdoc.CreateElement("w:tr", this.nsmgr.LookupNamespace("w"));
							xmlElement.AppendChild(newChild);
							if (wordtables[node.Attributes["w:name"].Value].TableHeads[j] == null)
							{
								return;
							}
							string headstr = wordtables[node.Attributes["w:name"].Value].TableHeads[j];
							this.SetTableTitle(ref newChild, headstr);
							if (wordtables[node.Attributes["w:name"].Value].TableValues[i, j] == null)
							{
								return;
							}
							string content = wordtables[node.Attributes["w:name"].Value].TableValues[i, j];
							this.SetTableContent(ref newChild, content);
						}
					}
				}
			}
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00011AB8 File Offset: 0x0000FCB8
		private void SetBookMarkTablesPictureHorizontal(XmlDocument xdoc, XmlNode node, Dictionary<string, WordMLHelper.WordTable> wordtables)
		{
			if (node.NextSibling.Name.ToString() == "aml:annotation")
			{
				if (wordtables.ContainsKey(node.Attributes["w:name"].Value))
				{
					XmlNode parentNode = node.ParentNode;
					XmlNode parentNode2 = node.ParentNode.ParentNode;
					XmlElement xmlElement = xdoc.CreateElement("w:tbl", this.nsmgr.LookupNamespace("w"));
					parentNode2.InsertAfter(xmlElement, parentNode);
					this.SetImportTableBorder(ref xdoc, ref xmlElement);
					XmlElement newChild = xdoc.CreateElement("w:tr", this.nsmgr.LookupNamespace("w"));
					xmlElement.AppendChild(newChild);
					for (int i = 0; i < wordtables[node.Attributes["w:name"].Value].TableHeads.Length - 1; i++)
					{
						string headstr = wordtables[node.Attributes["w:name"].Value].TableHeads[i];
						this.SetTableTitle(ref newChild, headstr);
					}
					for (int i = 0; i < wordtables[node.Attributes["w:name"].Value].TableValues.GetLength(0); i++)
					{
						newChild = xdoc.CreateElement("w:tr", this.nsmgr.LookupNamespace("w"));
						xmlElement.AppendChild(newChild);
						int length = wordtables[node.Attributes["w:name"].Value].TableValues.GetLength(1);
						for (int j = 0; j < length - 1; j++)
						{
							string content = wordtables[node.Attributes["w:name"].Value].TableValues[i, j];
							this.SetTableContent(ref newChild, content);
						}
						newChild = xdoc.CreateElement("w:tr", this.nsmgr.LookupNamespace("w"));
						xmlElement.AppendChild(newChild);
						this.SetTablePicture(ref newChild, wordtables[node.Attributes["w:name"].Value].TableValues[i, length - 1], (length - 1).ToString());
					}
				}
			}
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00011D30 File Offset: 0x0000FF30
		private void SetBookMarkTablesPictureVertical(XmlDocument xdoc, XmlNode node, Dictionary<string, WordMLHelper.WordTable> wordtables)
		{
			if (node.NextSibling.Name.ToString() == "aml:annotation")
			{
				if (wordtables.ContainsKey(node.Attributes["w:name"].Value))
				{
					XmlNode parentNode = node.ParentNode;
					XmlNode parentNode2 = node.ParentNode.ParentNode;
					XmlElement xmlElement = xdoc.CreateElement("w:tbl", this.nsmgr.LookupNamespace("w"));
					parentNode2.InsertAfter(xmlElement, parentNode);
					this.SetImportTableBorder(ref xdoc, ref xmlElement);
					for (int i = 0; i < wordtables[node.Attributes["w:name"].Value].TableValues.GetLength(0); i++)
					{
						int length = wordtables[node.Attributes["w:name"].Value].TableValues.GetLength(1);
						XmlElement newChild;
						for (int j = 0; j < length - 1; j++)
						{
							newChild = xdoc.CreateElement("w:tr", this.nsmgr.LookupNamespace("w"));
							xmlElement.AppendChild(newChild);
							string headstr = wordtables[node.Attributes["w:name"].Value].TableHeads[j];
							this.SetTableTitle(ref newChild, headstr);
							string content = wordtables[node.Attributes["w:name"].Value].TableValues[i, j];
							this.SetTableContent(ref newChild, content);
						}
						newChild = xdoc.CreateElement("w:tr", this.nsmgr.LookupNamespace("w"));
						xmlElement.AppendChild(newChild);
						this.SetTablePicture(ref newChild, wordtables[node.Attributes["w:name"].Value].TableValues[i, length - 1]);
					}
				}
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00011F40 File Offset: 0x00010140
		private void SetTableTitle(ref XmlElement tagtr, string headstr)
		{
			XmlElement xmlElement = this.xdoc.CreateElement("w:tc", this.nsmgr.LookupNamespace("w"));
			tagtr.AppendChild(xmlElement);
			XmlElement xmlElement2 = this.xdoc.CreateElement("w:p", this.nsmgr.LookupNamespace("w"));
			xmlElement.AppendChild(xmlElement2);
			XmlElement xmlElement3 = this.xdoc.CreateElement("w:pPr", this.nsmgr.LookupNamespace("w"));
			xmlElement2.AppendChild(xmlElement3);
			XmlElement xmlElement4 = this.xdoc.CreateElement("w:jc", this.nsmgr.LookupNamespace("w"));
			xmlElement4.SetAttribute("val", this.nsmgr.LookupNamespace("w"), "center");
			xmlElement3.AppendChild(xmlElement4);
			XmlElement xmlElement5 = this.xdoc.CreateElement("w:spacing", this.nsmgr.LookupNamespace("w"));
			xmlElement3.AppendChild(xmlElement5);
			XmlAttribute xmlAttribute = this.xdoc.CreateAttribute("w:line", this.nsmgr.LookupNamespace("w"));
			xmlAttribute.Value = "280";
			xmlElement5.Attributes.Append(xmlAttribute);
			XmlAttribute xmlAttribute2 = this.xdoc.CreateAttribute("w:line-rule", this.nsmgr.LookupNamespace("w"));
			xmlAttribute2.Value = "exact";
			xmlElement5.Attributes.Append(xmlAttribute2);
			XmlElement xmlElement6 = this.xdoc.CreateElement("w:r", this.nsmgr.LookupNamespace("w"));
			xmlElement2.AppendChild(xmlElement6);
			XmlElement xmlElement7 = this.xdoc.CreateElement("w:rPr", this.nsmgr.LookupNamespace("w"));
			xmlElement6.AppendChild(xmlElement7);
			XmlElement newChild = this.xdoc.CreateElement("w:b", this.nsmgr.LookupNamespace("w"));
			xmlElement7.AppendChild(newChild);
			XmlElement xmlElement8 = this.xdoc.CreateElement("w:t", this.nsmgr.LookupNamespace("w"));
			xmlElement6.AppendChild(xmlElement8);
			XmlNode xmlNode = this.xdoc.CreateNode(XmlNodeType.Text, "w:t", this.nsmgr.LookupNamespace("w"));
			xmlNode.Value = headstr;
			xmlElement8.AppendChild(xmlNode);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x000121A0 File Offset: 0x000103A0
		private void SetTableContent(ref XmlElement tagtr, string content)
		{
			XmlElement xmlElement = this.xdoc.CreateElement("w:tc", this.nsmgr.LookupNamespace("w"));
			tagtr.AppendChild(xmlElement);
			XmlElement xmlElement2 = this.xdoc.CreateElement("w:p", this.nsmgr.LookupNamespace("w"));
			xmlElement.AppendChild(xmlElement2);
			XmlElement xmlElement3 = this.xdoc.CreateElement("w:pPr", this.nsmgr.LookupNamespace("w"));
			xmlElement2.AppendChild(xmlElement3);
			XmlElement xmlElement4 = this.xdoc.CreateElement("w:jc", this.nsmgr.LookupNamespace("w"));
			xmlElement4.SetAttribute("val", this.nsmgr.LookupNamespace("w"), "center");
			xmlElement3.AppendChild(xmlElement4);
			XmlElement xmlElement5 = this.xdoc.CreateElement("w:spacing", this.nsmgr.LookupNamespace("w"));
			xmlElement3.AppendChild(xmlElement5);
			XmlAttribute xmlAttribute = this.xdoc.CreateAttribute("w:line", this.nsmgr.LookupNamespace("w"));
			xmlAttribute.Value = "260";
			xmlElement5.Attributes.Append(xmlAttribute);
			XmlAttribute xmlAttribute2 = this.xdoc.CreateAttribute("w:line-rule", this.nsmgr.LookupNamespace("w"));
			xmlAttribute2.Value = "exact";
			xmlElement5.Attributes.Append(xmlAttribute2);
			XmlElement xmlElement6 = this.xdoc.CreateElement("w:r", this.nsmgr.LookupNamespace("w"));
			xmlElement2.AppendChild(xmlElement6);
			XmlElement xmlElement7 = this.xdoc.CreateElement("w:rPr", this.nsmgr.LookupNamespace("w"));
			xmlElement6.AppendChild(xmlElement7);
			XmlElement xmlElement8 = this.xdoc.CreateElement("w:sz", this.nsmgr.LookupNamespace("w"));
			xmlElement7.AppendChild(xmlElement8);
			XmlAttribute xmlAttribute3 = this.xdoc.CreateAttribute("w:val", this.nsmgr.LookupNamespace("w"));
			xmlAttribute3.Value = "18";
			xmlElement8.Attributes.Append(xmlAttribute3);
			XmlElement xmlElement9 = this.xdoc.CreateElement("w:sz-cs", this.nsmgr.LookupNamespace("w"));
			xmlElement7.AppendChild(xmlElement9);
			XmlAttribute xmlAttribute4 = this.xdoc.CreateAttribute("w:val", this.nsmgr.LookupNamespace("w"));
			xmlAttribute4.Value = "18";
			xmlElement9.Attributes.Append(xmlAttribute4);
			XmlElement xmlElement10 = this.xdoc.CreateElement("w:t", this.nsmgr.LookupNamespace("w"));
			xmlElement6.AppendChild(xmlElement10);
			string[] array = content.Split(new string[]
			{
				"\n"
			}, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				XmlNode xmlNode = this.xdoc.CreateNode(XmlNodeType.Text, "w:t", this.nsmgr.LookupNamespace("w"));
				xmlNode.Value = array[i];
				xmlElement10.AppendChild(xmlNode);
				if (i != array.Length - 1)
				{
					XmlNode newChild = this.xdoc.CreateElement("w:br", "http://schemas.microsoft.com/office/word/2003/wordml");
					xmlElement10.AppendChild(newChild);
				}
			}
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0001251C File Offset: 0x0001071C
		private void SetTablePicture(ref XmlElement tagtr, string path)
		{
			path = this.serverPath + path.Replace("../", "\\").Replace("/", "\\");
			XmlElement xmlElement = this.xdoc.CreateElement("w:tc", this.nsmgr.LookupNamespace("w"));
			tagtr.AppendChild(xmlElement);
			XmlElement xmlElement2 = this.xdoc.CreateElement("w:p", this.nsmgr.LookupNamespace("w"));
			xmlElement.AppendChild(xmlElement2);
			XmlElement xmlElement3 = this.xdoc.CreateElement("w:r", this.nsmgr.LookupNamespace("w"));
			xmlElement2.AppendChild(xmlElement3);
			XmlElement newChild = this.xdoc.CreateElement("w:t", this.nsmgr.LookupNamespace("w"));
			xmlElement3.AppendChild(newChild);
			if (File.Exists(path))
			{
				Bitmap bitmap = new Bitmap(path);
				XmlElement xmlElement4 = this.xdoc.CreateElement("w:pict", this.nsmgr.LookupNamespace("w"));
				xmlElement3.AppendChild(xmlElement4);
				XmlElement xmlElement5 = this.xdoc.CreateElement("w:binData", this.nsmgr.LookupNamespace("w"));
				xmlElement4.AppendChild(xmlElement5);
				XmlAttribute xmlAttribute = this.xdoc.CreateAttribute("w:name", this.nsmgr.LookupNamespace("w"));
				xmlAttribute.Value = "wordml://" + Path.GetFileName(path);
				xmlElement5.Attributes.Append(xmlAttribute);
				xmlAttribute = this.xdoc.CreateAttribute("xml:space");
				xmlAttribute.Value = "preserve";
				xmlElement5.Attributes.Append(xmlAttribute);
				XmlNode xmlNode = this.xdoc.CreateNode(XmlNodeType.Text, "w:binData", this.nsmgr.LookupNamespace("w"));
				xmlNode.Value = this.ImgToBase64String(path);
				xmlElement5.AppendChild(xmlNode);
				XmlElement xmlElement6 = this.xdoc.CreateElement("v:shape", this.nsmgr.LookupNamespace("v"));
				xmlElement4.AppendChild(xmlElement6);
				XmlAttribute xmlAttribute2 = this.xdoc.CreateAttribute("style");
				xmlAttribute2.Value = string.Concat(new string[]
				{
					"width:",
					this.WordWidth,
					"pt;height:",
					this.WordHeight,
					"pt;"
				});
				xmlElement6.Attributes.Append(xmlAttribute2);
				XmlElement xmlElement7 = this.xdoc.CreateElement("v:imagedata", this.nsmgr.LookupNamespace("v"));
				xmlElement6.AppendChild(xmlElement7);
				xmlAttribute = this.xdoc.CreateAttribute("src");
				xmlAttribute.Value = "wordml://" + Path.GetFileName(path);
				xmlElement7.Attributes.Append(xmlAttribute);
			}
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0001281C File Offset: 0x00010A1C
		private void SetTablePicture(ref XmlElement tagtr, string path, string colNum)
		{
			path = this.serverPath + path.Replace("../", "\\").Replace("/", "\\");
			XmlElement xmlElement = this.xdoc.CreateElement("w:tc", this.nsmgr.LookupNamespace("w"));
			tagtr.AppendChild(xmlElement);
			if (colNum != string.Empty)
			{
				XmlElement xmlElement2 = this.xdoc.CreateElement("w:tcPr", this.nsmgr.LookupNamespace("w"));
				xmlElement.AppendChild(xmlElement2);
				XmlElement xmlElement3 = this.xdoc.CreateElement("w:tcW", this.nsmgr.LookupNamespace("w"));
				xmlElement2.AppendChild(xmlElement3);
				XmlAttribute xmlAttribute = this.xdoc.CreateAttribute("w:w", this.nsmgr.LookupNamespace("w"));
				xmlAttribute.Value = "0";
				xmlElement3.Attributes.Append(xmlAttribute);
				XmlAttribute xmlAttribute2 = this.xdoc.CreateAttribute("w:type", this.nsmgr.LookupNamespace("w"));
				xmlAttribute2.Value = "auto";
				xmlElement3.Attributes.Append(xmlAttribute2);
				XmlElement xmlElement4 = this.xdoc.CreateElement("w:gridSpan", this.nsmgr.LookupNamespace("w"));
				xmlElement2.AppendChild(xmlElement4);
				XmlAttribute xmlAttribute3 = this.xdoc.CreateAttribute("w:val", this.nsmgr.LookupNamespace("w"));
				xmlAttribute3.Value = colNum;
				xmlElement4.Attributes.Append(xmlAttribute3);
			}
			XmlElement xmlElement5 = this.xdoc.CreateElement("w:p", this.nsmgr.LookupNamespace("w"));
			xmlElement.AppendChild(xmlElement5);
			XmlElement xmlElement6 = this.xdoc.CreateElement("w:r", this.nsmgr.LookupNamespace("w"));
			xmlElement5.AppendChild(xmlElement6);
			XmlElement newChild = this.xdoc.CreateElement("w:t", this.nsmgr.LookupNamespace("w"));
			xmlElement6.AppendChild(newChild);
			if (File.Exists(path))
			{
				Bitmap bitmap = new Bitmap(path);
				XmlElement xmlElement7 = this.xdoc.CreateElement("w:pict", this.nsmgr.LookupNamespace("w"));
				xmlElement6.AppendChild(xmlElement7);
				XmlElement xmlElement8 = this.xdoc.CreateElement("w:binData", this.nsmgr.LookupNamespace("w"));
				xmlElement7.AppendChild(xmlElement8);
				XmlAttribute xmlAttribute4 = this.xdoc.CreateAttribute("w:name", this.nsmgr.LookupNamespace("w"));
				xmlAttribute4.Value = "wordml://" + Path.GetFileName(path);
				xmlElement8.Attributes.Append(xmlAttribute4);
				xmlAttribute4 = this.xdoc.CreateAttribute("xml:space");
				xmlAttribute4.Value = "preserve";
				xmlElement8.Attributes.Append(xmlAttribute4);
				XmlNode xmlNode = this.xdoc.CreateNode(XmlNodeType.Text, "w:binData", this.nsmgr.LookupNamespace("w"));
				xmlNode.Value = this.ImgToBase64String(path);
				xmlElement8.AppendChild(xmlNode);
				XmlElement xmlElement9 = this.xdoc.CreateElement("v:shape", this.nsmgr.LookupNamespace("v"));
				xmlElement7.AppendChild(xmlElement9);
				XmlAttribute xmlAttribute5 = this.xdoc.CreateAttribute("style");
				xmlAttribute5.Value = string.Concat(new string[]
				{
					"width:",
					this.WordWidth,
					"pt;height:",
					this.WordHeight,
					"pt;"
				});
				xmlElement9.Attributes.Append(xmlAttribute5);
				XmlElement xmlElement10 = this.xdoc.CreateElement("v:imagedata", this.nsmgr.LookupNamespace("v"));
				xmlElement9.AppendChild(xmlElement10);
				xmlAttribute4 = this.xdoc.CreateAttribute("src");
				xmlAttribute4.Value = "wordml://" + Path.GetFileName(path);
				xmlElement10.Attributes.Append(xmlAttribute4);
			}
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00012C6C File Offset: 0x00010E6C
		private void SetImportTableBorder(ref XmlDocument xdoc, ref XmlElement tagtable)
		{
			XmlElement xmlElement = xdoc.CreateElement("w:tblBorders", this.nsmgr.LookupNamespace("w"));
			tagtable.AppendChild(xmlElement);
			XmlElement xmlElement2 = xdoc.CreateElement("w:top", this.nsmgr.LookupNamespace("w"));
			xmlElement.AppendChild(xmlElement2);
			XmlAttribute xmlAttribute = xdoc.CreateAttribute("w:val", this.nsmgr.LookupNamespace("w"));
			xmlAttribute.Value = "single";
			xmlElement2.Attributes.Append(xmlAttribute);
			XmlAttribute xmlAttribute2 = xdoc.CreateAttribute("w:sz", this.nsmgr.LookupNamespace("w"));
			xmlAttribute2.Value = "4";
			xmlElement2.Attributes.Append(xmlAttribute2);
			XmlAttribute xmlAttribute3 = xdoc.CreateAttribute("wx:bdrwidth", this.nsmgr.LookupNamespace("wx"));
			xmlAttribute3.Value = "10";
			xmlElement2.Attributes.Append(xmlAttribute3);
			XmlAttribute xmlAttribute4 = xdoc.CreateAttribute("w:space", this.nsmgr.LookupNamespace("w"));
			xmlAttribute4.Value = "0";
			xmlElement2.Attributes.Append(xmlAttribute4);
			XmlAttribute xmlAttribute5 = xdoc.CreateAttribute("w:color", this.nsmgr.LookupNamespace("w"));
			xmlAttribute5.Value = "auto";
			xmlElement2.Attributes.Append(xmlAttribute5);
			XmlElement xmlElement3 = xdoc.CreateElement("w:left", this.nsmgr.LookupNamespace("w"));
			xmlElement.AppendChild(xmlElement3);
			xmlElement3.Attributes.Append(xmlAttribute.Clone() as XmlAttribute);
			xmlElement3.Attributes.Append(xmlAttribute2.Clone() as XmlAttribute);
			xmlElement3.Attributes.Append(xmlAttribute3.Clone() as XmlAttribute);
			xmlElement3.Attributes.Append(xmlAttribute4.Clone() as XmlAttribute);
			xmlElement3.Attributes.Append(xmlAttribute5.Clone() as XmlAttribute);
			XmlElement xmlElement4 = xdoc.CreateElement("w:bottom", this.nsmgr.LookupNamespace("w"));
			xmlElement.AppendChild(xmlElement4);
			xmlElement4.Attributes.Append(xmlAttribute.Clone() as XmlAttribute);
			xmlElement4.Attributes.Append(xmlAttribute2.Clone() as XmlAttribute);
			xmlElement4.Attributes.Append(xmlAttribute3.Clone() as XmlAttribute);
			xmlElement4.Attributes.Append(xmlAttribute4.Clone() as XmlAttribute);
			xmlElement4.Attributes.Append(xmlAttribute5.Clone() as XmlAttribute);
			XmlElement xmlElement5 = xdoc.CreateElement("w:right", this.nsmgr.LookupNamespace("w"));
			xmlElement.AppendChild(xmlElement5);
			xmlElement5.Attributes.Append(xmlAttribute.Clone() as XmlAttribute);
			xmlElement5.Attributes.Append(xmlAttribute2.Clone() as XmlAttribute);
			xmlElement5.Attributes.Append(xmlAttribute3.Clone() as XmlAttribute);
			xmlElement5.Attributes.Append(xmlAttribute4.Clone() as XmlAttribute);
			xmlElement5.Attributes.Append(xmlAttribute5.Clone() as XmlAttribute);
			XmlElement xmlElement6 = xdoc.CreateElement("w:insideH", this.nsmgr.LookupNamespace("w"));
			xmlElement.AppendChild(xmlElement6);
			xmlElement6.Attributes.Append(xmlAttribute.Clone() as XmlAttribute);
			xmlElement6.Attributes.Append(xmlAttribute2.Clone() as XmlAttribute);
			xmlElement6.Attributes.Append(xmlAttribute3.Clone() as XmlAttribute);
			xmlElement6.Attributes.Append(xmlAttribute4.Clone() as XmlAttribute);
			xmlElement6.Attributes.Append(xmlAttribute5.Clone() as XmlAttribute);
			XmlElement xmlElement7 = xdoc.CreateElement("w:insideV", this.nsmgr.LookupNamespace("w"));
			xmlElement.AppendChild(xmlElement7);
			xmlElement7.Attributes.Append(xmlAttribute.Clone() as XmlAttribute);
			xmlElement7.Attributes.Append(xmlAttribute2.Clone() as XmlAttribute);
			xmlElement7.Attributes.Append(xmlAttribute3.Clone() as XmlAttribute);
			xmlElement7.Attributes.Append(xmlAttribute4.Clone() as XmlAttribute);
			xmlElement7.Attributes.Append(xmlAttribute5.Clone() as XmlAttribute);
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00013108 File Offset: 0x00011308
		private void SetBookMarkPics(XmlDocument xdoc, XmlNode node, Dictionary<string, WordMLHelper.WordPic> picpaths)
		{
			if (node.NextSibling.Name.ToString() == "aml:annotation")
			{
				if (picpaths.ContainsKey(node.Attributes["w:name"].Value))
				{
					XmlNode parentNode = node.ParentNode;
					XmlNode parentNode2 = node.ParentNode.ParentNode;
					XmlElement xmlElement = xdoc.CreateElement("w:pict", this.nsmgr.LookupNamespace("w"));
					parentNode2.InsertAfter(xmlElement, parentNode);
					XmlElement xmlElement2 = xdoc.CreateElement("w:binData", this.nsmgr.LookupNamespace("w"));
					xmlElement.AppendChild(xmlElement2);
					XmlAttribute xmlAttribute = xdoc.CreateAttribute("w:name", this.nsmgr.LookupNamespace("w"));
					xmlAttribute.Value = "wordml://" + Path.GetFileName(picpaths[node.Attributes["w:name"].Value].PicPath);
					xmlElement2.Attributes.Append(xmlAttribute);
					xmlAttribute = xdoc.CreateAttribute("xml:space");
					xmlAttribute.Value = "preserve";
					xmlElement2.Attributes.Append(xmlAttribute);
					XmlNode xmlNode = xdoc.CreateNode(XmlNodeType.Text, "w:binData", this.nsmgr.LookupNamespace("w"));
					xmlNode.Value = this.ImgToBase64String(picpaths[node.Attributes["w:name"].Value].PicPath);
					xmlElement2.AppendChild(xmlNode);
					XmlElement xmlElement3 = xdoc.CreateElement("v:shape", this.nsmgr.LookupNamespace("v"));
					xmlElement.AppendChild(xmlElement3);
					XmlAttribute xmlAttribute2 = xdoc.CreateAttribute("style");
					xmlAttribute2.Value = string.Concat(new object[]
					{
						"width:",
						picpaths[node.Attributes["w:name"].Value].Width,
						"pt;height:",
						picpaths[node.Attributes["w:name"].Value].Height,
						"pt;"
					});
					xmlElement3.Attributes.Append(xmlAttribute2);
					XmlElement xmlElement4 = xdoc.CreateElement("v:imagedata", this.nsmgr.LookupNamespace("v"));
					xmlElement3.AppendChild(xmlElement4);
					xmlAttribute = xdoc.CreateAttribute("src");
					xmlAttribute.Value = "wordml://" + Path.GetFileName(picpaths[node.Attributes["w:name"].Value].PicPath);
					xmlElement4.Attributes.Append(xmlAttribute);
				}
			}
		}

		// Token: 0x06000196 RID: 406 RVA: 0x000133E4 File Offset: 0x000115E4
		private string ImgToBase64String(string Imagefilename)
		{
			MemoryStream memoryStream = new MemoryStream();
			string result;
			try
			{
				Bitmap bitmap = new Bitmap(Imagefilename);
				bitmap.Save(memoryStream, ImageFormat.Jpeg);
				byte[] buffer = memoryStream.GetBuffer();
				result = Convert.ToBase64String(buffer);
			}
			finally
			{
				memoryStream.Close();
			}
			return result;
		}

		// Token: 0x040000B7 RID: 183
		private XmlNamespaceManager nsmgr;

		// Token: 0x040000B8 RID: 184
		public XmlDocument xdoc;

		// Token: 0x040000B9 RID: 185
		private string serverPath = HttpContext.Current.Server.MapPath("~");

		// Token: 0x02000034 RID: 52
		[Serializable]
		public class BM_UserPicInfos
		{
			// Token: 0x1700000C RID: 12
			// (get) Token: 0x0600019A RID: 410 RVA: 0x00013474 File Offset: 0x00011674
			// (set) Token: 0x06000199 RID: 409 RVA: 0x0001346A File Offset: 0x0001166A
			public string PhotoPath
			{
				get
				{
					return this._photopath;
				}
				set
				{
					this._photopath = value;
				}
			}

			// Token: 0x1700000D RID: 13
			// (get) Token: 0x0600019C RID: 412 RVA: 0x00013498 File Offset: 0x00011698
			// (set) Token: 0x0600019B RID: 411 RVA: 0x0001348C File Offset: 0x0001168C
			public string CnName
			{
				get
				{
					return this._cnname;
				}
				set
				{
					this._cnname = value;
				}
			}

			// Token: 0x1700000E RID: 14
			// (get) Token: 0x0600019E RID: 414 RVA: 0x000134BC File Offset: 0x000116BC
			// (set) Token: 0x0600019D RID: 413 RVA: 0x000134B0 File Offset: 0x000116B0
			public string EntranceId
			{
				get
				{
					return this._entranceid;
				}
				set
				{
					this._entranceid = value;
				}
			}

			// Token: 0x1700000F RID: 15
			// (get) Token: 0x060001A0 RID: 416 RVA: 0x000134E0 File Offset: 0x000116E0
			// (set) Token: 0x0600019F RID: 415 RVA: 0x000134D4 File Offset: 0x000116D4
			public string CardId
			{
				get
				{
					return this._cardid;
				}
				set
				{
					this._cardid = value;
				}
			}

			// Token: 0x17000010 RID: 16
			// (get) Token: 0x060001A2 RID: 418 RVA: 0x00013504 File Offset: 0x00011704
			// (set) Token: 0x060001A1 RID: 417 RVA: 0x000134F8 File Offset: 0x000116F8
			public int SeatNumber
			{
				get
				{
					return this._seatnumber;
				}
				set
				{
					this._seatnumber = value;
				}
			}

			// Token: 0x17000011 RID: 17
			// (get) Token: 0x060001A4 RID: 420 RVA: 0x00013528 File Offset: 0x00011728
			// (set) Token: 0x060001A3 RID: 419 RVA: 0x0001351C File Offset: 0x0001171C
			public string Courses
			{
				get
				{
					return this._courses;
				}
				set
				{
					this._courses = value;
				}
			}

			// Token: 0x040000BA RID: 186
			private string _photopath;

			// Token: 0x040000BB RID: 187
			private string _cardid;

			// Token: 0x040000BC RID: 188
			private string _cnname;

			// Token: 0x040000BD RID: 189
			private string _entranceid;

			// Token: 0x040000BE RID: 190
			private int _seatnumber;

			// Token: 0x040000BF RID: 191
			private string _courses;
		}

		// Token: 0x02000035 RID: 53
		[Serializable]
		public class PKC_UserPicInfos
		{
			// Token: 0x17000012 RID: 18
			// (get) Token: 0x060001A7 RID: 423 RVA: 0x00013558 File Offset: 0x00011758
			// (set) Token: 0x060001A6 RID: 422 RVA: 0x0001354B File Offset: 0x0001174B
			public string TestName
			{
				get
				{
					return this._testtitle;
				}
				set
				{
					this._testtitle = value;
				}
			}

			// Token: 0x17000013 RID: 19
			// (get) Token: 0x060001A9 RID: 425 RVA: 0x0001357C File Offset: 0x0001177C
			// (set) Token: 0x060001A8 RID: 424 RVA: 0x00013570 File Offset: 0x00011770
			public string PhotoPath
			{
				get
				{
					return this._photopath;
				}
				set
				{
					this._photopath = value;
				}
			}

			// Token: 0x17000014 RID: 20
			// (get) Token: 0x060001AB RID: 427 RVA: 0x000135A0 File Offset: 0x000117A0
			// (set) Token: 0x060001AA RID: 426 RVA: 0x00013594 File Offset: 0x00011794
			public string TicketNumber
			{
				get
				{
					return this._ticketnumber;
				}
				set
				{
					this._ticketnumber = value;
				}
			}

			// Token: 0x17000015 RID: 21
			// (get) Token: 0x060001AD RID: 429 RVA: 0x000135C4 File Offset: 0x000117C4
			// (set) Token: 0x060001AC RID: 428 RVA: 0x000135B8 File Offset: 0x000117B8
			public string RoomTitle
			{
				get
				{
					return this._roomtitle;
				}
				set
				{
					this._roomtitle = value;
				}
			}

			// Token: 0x17000016 RID: 22
			// (get) Token: 0x060001AF RID: 431 RVA: 0x000135E8 File Offset: 0x000117E8
			// (set) Token: 0x060001AE RID: 430 RVA: 0x000135DC File Offset: 0x000117DC
			public string StudentName
			{
				get
				{
					return this._studentname;
				}
				set
				{
					this._studentname = value;
				}
			}

			// Token: 0x17000017 RID: 23
			// (get) Token: 0x060001B1 RID: 433 RVA: 0x0001360C File Offset: 0x0001180C
			// (set) Token: 0x060001B0 RID: 432 RVA: 0x00013600 File Offset: 0x00011800
			public int SeatNumber
			{
				get
				{
					return this._seatnumber;
				}
				set
				{
					this._seatnumber = value;
				}
			}

			// Token: 0x040000C0 RID: 192
			private string _testtitle;

			// Token: 0x040000C1 RID: 193
			private string _photopath;

			// Token: 0x040000C2 RID: 194
			private string _studentname;

			// Token: 0x040000C3 RID: 195
			private string _ticketnumber;

			// Token: 0x040000C4 RID: 196
			private string _roomtitle;

			// Token: 0x040000C5 RID: 197
			private int _seatnumber;
		}

		// Token: 0x02000036 RID: 54
		[Serializable]
		public class PKC_UserTicket
		{
			// Token: 0x17000018 RID: 24
			// (get) Token: 0x060001B4 RID: 436 RVA: 0x0001363C File Offset: 0x0001183C
			// (set) Token: 0x060001B3 RID: 435 RVA: 0x0001362F File Offset: 0x0001182F
			public string RoomLoaction
			{
				get
				{
					return this._roomlocation;
				}
				set
				{
					this._roomlocation = value;
				}
			}

			// Token: 0x17000019 RID: 25
			// (get) Token: 0x060001B6 RID: 438 RVA: 0x00013660 File Offset: 0x00011860
			// (set) Token: 0x060001B5 RID: 437 RVA: 0x00013654 File Offset: 0x00011854
			public string PhotoPath
			{
				get
				{
					return this._photopath;
				}
				set
				{
					this._photopath = value;
				}
			}

			// Token: 0x1700001A RID: 26
			// (get) Token: 0x060001B8 RID: 440 RVA: 0x00013684 File Offset: 0x00011884
			// (set) Token: 0x060001B7 RID: 439 RVA: 0x00013678 File Offset: 0x00011878
			public string TicketNumber
			{
				get
				{
					return this._ticketnumber;
				}
				set
				{
					this._ticketnumber = value;
				}
			}

			// Token: 0x1700001B RID: 27
			// (get) Token: 0x060001BA RID: 442 RVA: 0x000136A8 File Offset: 0x000118A8
			// (set) Token: 0x060001B9 RID: 441 RVA: 0x0001369C File Offset: 0x0001189C
			public string RoomTitle
			{
				get
				{
					return this._roomtitle;
				}
				set
				{
					this._roomtitle = value;
				}
			}

			// Token: 0x1700001C RID: 28
			// (get) Token: 0x060001BC RID: 444 RVA: 0x000136CC File Offset: 0x000118CC
			// (set) Token: 0x060001BB RID: 443 RVA: 0x000136C0 File Offset: 0x000118C0
			public string StudentName
			{
				get
				{
					return this._studentname;
				}
				set
				{
					this._studentname = value;
				}
			}

			// Token: 0x1700001D RID: 29
			// (get) Token: 0x060001BE RID: 446 RVA: 0x000136F0 File Offset: 0x000118F0
			// (set) Token: 0x060001BD RID: 445 RVA: 0x000136E4 File Offset: 0x000118E4
			public int SeatNumber
			{
				get
				{
					return this._seatnumber;
				}
				set
				{
					this._seatnumber = value;
				}
			}

			// Token: 0x040000C6 RID: 198
			private string _roomlocation;

			// Token: 0x040000C7 RID: 199
			private string _photopath;

			// Token: 0x040000C8 RID: 200
			private string _studentname;

			// Token: 0x040000C9 RID: 201
			private string _ticketnumber;

			// Token: 0x040000CA RID: 202
			private string _roomtitle;

			// Token: 0x040000CB RID: 203
			private int _seatnumber;
		}

		// Token: 0x02000037 RID: 55
		public class WordTable
		{
			// Token: 0x1700001E RID: 30
			// (get) Token: 0x060001BF RID: 447 RVA: 0x00013708 File Offset: 0x00011908
			// (set) Token: 0x060001C0 RID: 448 RVA: 0x00013720 File Offset: 0x00011920
			public string[] TableHeads
			{
				get
				{
					return this._tableHeads;
				}
				set
				{
					this._tableHeads = value;
				}
			}

			// Token: 0x1700001F RID: 31
			// (get) Token: 0x060001C1 RID: 449 RVA: 0x0001372C File Offset: 0x0001192C
			// (set) Token: 0x060001C2 RID: 450 RVA: 0x00013744 File Offset: 0x00011944
			public string[,] TableValues
			{
				get
				{
					return this._tableValues;
				}
				set
				{
					this._tableValues = value;
				}
			}

			// Token: 0x060001C3 RID: 451 RVA: 0x00013750 File Offset: 0x00011950
			public static WordMLHelper.WordTable GetWordTabelFromDataTable(DataTable table)
			{
				WordMLHelper.WordTable wordTable = new WordMLHelper.WordTable();
				if (table != null)
				{
					string[] array = new string[table.Columns.Count];
					int num = 0;
					foreach (object obj in table.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj;
						array[num] = dataColumn.ColumnName;
						num++;
					}
					wordTable.TableHeads = array;
					string[,] array2 = new string[table.Rows.Count, table.Columns.Count];
					for (int i = 0; i < table.Rows.Count; i++)
					{
						for (int j = 0; j < table.Columns.Count; j++)
						{
							array2[i, j] = table.Rows[i][j].ToString();
						}
					}
					wordTable.TableValues = array2;
				}
				return wordTable;
			}

			// Token: 0x040000CC RID: 204
			private string[] _tableHeads;

			// Token: 0x040000CD RID: 205
			private string[,] _tableValues;
		}

		// Token: 0x02000038 RID: 56
		public class WordPic
		{
			// Token: 0x17000020 RID: 32
			// (get) Token: 0x060001C5 RID: 453 RVA: 0x00013898 File Offset: 0x00011A98
			// (set) Token: 0x060001C6 RID: 454 RVA: 0x000138B0 File Offset: 0x00011AB0
			public int Height
			{
				get
				{
					return this._height;
				}
				set
				{
					this._height = value;
				}
			}

			// Token: 0x17000021 RID: 33
			// (get) Token: 0x060001C7 RID: 455 RVA: 0x000138BC File Offset: 0x00011ABC
			// (set) Token: 0x060001C8 RID: 456 RVA: 0x000138D4 File Offset: 0x00011AD4
			public int Width
			{
				get
				{
					return this._width;
				}
				set
				{
					this._width = value;
				}
			}

			// Token: 0x17000022 RID: 34
			// (get) Token: 0x060001C9 RID: 457 RVA: 0x000138E0 File Offset: 0x00011AE0
			// (set) Token: 0x060001CA RID: 458 RVA: 0x000138F8 File Offset: 0x00011AF8
			public string PicPath
			{
				get
				{
					return this._picpath;
				}
				set
				{
					this._picpath = value;
				}
			}

			// Token: 0x040000CE RID: 206
			private int _height;

			// Token: 0x040000CF RID: 207
			private int _width;

			// Token: 0x040000D0 RID: 208
			private string _picpath;
		}
	}
}
