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

namespace YunEdu.Common
{
	// Token: 0x0200003C RID: 60
	public class WordMLHelper
	{
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060001DE RID: 478 RVA: 0x00012954 File Offset: 0x00011954
		public string WordWidth
		{
			get
			{
				return ConfigurationSettings.AppSettings["WordWidth"].ToString();
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060001DF RID: 479 RVA: 0x0001297C File Offset: 0x0001197C
		public string WordHeight
		{
			get
			{
				return ConfigurationSettings.AppSettings["WordHeight"].ToString();
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x000129A4 File Offset: 0x000119A4
		public XmlNamespaceManager Nsmgr
		{
			get
			{
				return this.nsmgr;
			}
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x000129BC File Offset: 0x000119BC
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

		// Token: 0x060001E2 RID: 482 RVA: 0x00012A50 File Offset: 0x00011A50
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

		// Token: 0x060001E3 RID: 483 RVA: 0x00012ADC File Offset: 0x00011ADC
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

		// Token: 0x060001E4 RID: 484 RVA: 0x00012C0C File Offset: 0x00011C0C
		public void MerginDoc(ArrayList sectList)
		{
			XmlNode xmlNode = this.xdoc.SelectSingleNode("//w:body", this.nsmgr);
			bool flag = xmlNode != null;
			if (flag)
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

		// Token: 0x060001E5 RID: 485 RVA: 0x00012C9C File Offset: 0x00011C9C
		public void ReplaceNodeText(Dictionary<string, string> bookNameValues)
		{
			XmlNodeList xmlNodeList = this.xdoc.SelectNodes("//w:t", this.nsmgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				bool flag = xmlNode.InnerText.Trim() != "" && bookNameValues.ContainsKey(xmlNode.InnerText.Trim());
				if (flag)
				{
					string text = xmlNode.InnerText.Trim();
					bookNameValues.TryGetValue(xmlNode.InnerText.Trim(), out text);
					string[] array = text.Split(new string[]
					{
						"\n"
					}, StringSplitOptions.RemoveEmptyEntries);
					bool flag2 = array.Length > 1;
					if (flag2)
					{
						xmlNode.InnerText = "";
						for (int i = 0; i < array.Length; i++)
						{
							XmlNode xmlNode2 = this.xdoc.CreateNode(XmlNodeType.Text, "w:t", this.nsmgr.LookupNamespace("w"));
							xmlNode2.Value = array[i];
							xmlNode.AppendChild(xmlNode2);
							bool flag3 = i != array.Length - 1;
							if (flag3)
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

		// Token: 0x060001E6 RID: 486 RVA: 0x00012E40 File Offset: 0x00011E40
		public string ReplaceNodeText(XmlNode rootNode, Dictionary<string, string> bookNameValues)
		{
			XmlNodeList xmlNodeList = rootNode.SelectNodes("//w:t", this.nsmgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				bool flag = xmlNode.InnerText.Trim() != "" && bookNameValues.ContainsKey(xmlNode.InnerText.Trim());
				if (flag)
				{
					string innerText = xmlNode.InnerText.Trim();
					bookNameValues.TryGetValue(xmlNode.InnerText.Trim(), out innerText);
					xmlNode.InnerText = innerText;
				}
			}
			return rootNode.OuterXml;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00012F10 File Offset: 0x00011F10
		public void DeleteNode(string key)
		{
			XmlNodeList xmlNodeList = this.xdoc.SelectNodes("//w:t", this.nsmgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				bool flag = xmlNode.InnerText.Trim() != "" && xmlNode.InnerText.Trim() == key;
				if (flag)
				{
					XmlNode parentNode = xmlNode.ParentNode;
					while (parentNode.Name != "w:tr")
					{
						parentNode = parentNode.ParentNode;
					}
					bool flag2 = parentNode.Name == "w:tr";
					if (flag2)
					{
						XmlNode parentNode2 = parentNode.ParentNode;
						parentNode2.RemoveChild(parentNode);
					}
				}
			}
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0001300C File Offset: 0x0001200C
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
					bool flag = xmlNode2.Name == "w:tr";
					if (flag)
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

		// Token: 0x060001E9 RID: 489 RVA: 0x00013208 File Offset: 0x00012208
		public void InsertImage(string ImagePath, Dictionary<string, WordMLHelper.WordPic> wordPic, bool ExistsPicture, string defaultPicName)
		{
			XmlNameTable nameTable = this.xdoc.NameTable;
			XmlNodeList xmlNodeList = this.xdoc.DocumentElement.SelectNodes("//w:t", this.nsmgr);
			int num = 1;
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				bool flag = xmlNode.InnerText.Trim() != "" && wordPic.ContainsKey(xmlNode.InnerText);
				if (flag)
				{
					if (ExistsPicture)
					{
						XmlNode parentNode = xmlNode.ParentNode;
						while (parentNode.Name != "w:r")
						{
							parentNode = parentNode.ParentNode;
						}
						bool flag2 = parentNode.Name == "w:r";
						if (flag2)
						{
							parentNode.RemoveAll();
							XmlNode newChild = this.CreateBarCode(parentNode, wordPic[xmlNode.InnerText].PicPath, wordPic[xmlNode.InnerText].Height, wordPic[xmlNode.InnerText].Width, this.nsmgr.LookupNamespace("w"), num++);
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

		// Token: 0x060001EA RID: 490 RVA: 0x00013394 File Offset: 0x00012394
		public void InsertImage(string ImagePath, Dictionary<string, WordMLHelper.WordPic> wordPic, bool ExistsPicture, string defaultPicName, int i)
		{
			XmlNameTable nameTable = this.xdoc.NameTable;
			XmlNodeList xmlNodeList = this.xdoc.DocumentElement.SelectNodes("//w:t", this.nsmgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				bool flag = xmlNode.InnerText.Trim() != "" && wordPic.ContainsKey(xmlNode.InnerText);
				if (flag)
				{
					if (ExistsPicture)
					{
						XmlNode parentNode = xmlNode.ParentNode;
						while (parentNode.Name != "w:r")
						{
							parentNode = parentNode.ParentNode;
						}
						bool flag2 = parentNode.Name == "w:r";
						if (flag2)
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

		// Token: 0x060001EB RID: 491 RVA: 0x00013514 File Offset: 0x00012514
		public void InsertImage(XmlNode rootNode, string ImagePath, Dictionary<string, WordMLHelper.WordPic> wordPic, bool ExistsPicture, string defaultPicName, int i)
		{
			XmlNameTable nameTable = this.xdoc.NameTable;
			XmlNodeList xmlNodeList = rootNode.SelectNodes("//w:t", this.nsmgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				bool flag = xmlNode.InnerText.Trim() != "" && wordPic.ContainsKey(xmlNode.InnerText);
				if (flag)
				{
					if (ExistsPicture)
					{
						XmlNode parentNode = xmlNode.ParentNode;
						while (parentNode.Name != "w:r")
						{
							parentNode = parentNode.ParentNode;
						}
						bool flag2 = parentNode.Name == "w:r";
						if (flag2)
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

		// Token: 0x060001EC RID: 492 RVA: 0x0001368C File Offset: 0x0001268C
		private XmlNode CreateBarCode(XmlNode node, string spath, int height, int width, string strURI, int index)
		{
			bool flag = spath != "";
			XmlNode result;
			if (flag)
			{
				string innerText = this.Module64String(spath);
				Image image = Image.FromFile(spath);
				int num = width;
				int num2 = height;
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
				xmlAttribute3.Value = string.Concat(new string[]
				{
					"width:",
					num.ToString(),
					"px;height:",
					num2.ToString(),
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

		// Token: 0x060001ED RID: 493 RVA: 0x000138F4 File Offset: 0x000128F4
		private XmlNode CreateBarCode(XmlNode node, string spath, int height, int width, string strURI)
		{
			bool flag = spath != "";
			XmlNode result;
			if (flag)
			{
				string innerText = this.Module64String(spath);
				Image image = Image.FromFile(spath);
				int num = width;
				int num2 = height;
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
				xmlAttribute3.Value = string.Concat(new string[]
				{
					"width:",
					num.ToString(),
					"px;height:",
					num2.ToString(),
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

		// Token: 0x060001EE RID: 494 RVA: 0x00013B20 File Offset: 0x00012B20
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

		// Token: 0x060001EF RID: 495 RVA: 0x00013B88 File Offset: 0x00012B88
		public void AddCell(int count, int nCount = 2)
		{
			XmlNode xmlNode = this.xdoc.DocumentElement.SelectSingleNode("//w:body//w:tbl", this.nsmgr);
			bool flag = xmlNode.SelectNodes("w:tc", this.nsmgr).Count >= count;
			if (!flag)
			{
				XmlNodeList xmlNodeList = xmlNode.SelectNodes("w:tr", this.nsmgr);
				XmlNode xmlNode2 = xmlNodeList[0];
				count -= nCount;
				bool flag2 = count % nCount == 0;
				if (flag2)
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

		// Token: 0x060001F0 RID: 496 RVA: 0x00013C40 File Offset: 0x00012C40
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
				bool flag = File.Exists(photoPath);
				if (flag)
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

		// Token: 0x060001F1 RID: 497 RVA: 0x00013DD4 File Offset: 0x00012DD4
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
				bool flag = File.Exists(photoPath);
				if (flag)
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

		// Token: 0x060001F2 RID: 498 RVA: 0x00013F68 File Offset: 0x00012F68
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

		// Token: 0x060001F3 RID: 499 RVA: 0x0001400C File Offset: 0x0001300C
		public XmlNode GetCurrentNode(int cellindex, int nCount = 2)
		{
			XmlNodeList xmlNodeList = this.xdoc.DocumentElement.SelectSingleNode("//w:body//w:tbl", this.nsmgr).SelectNodes("w:tr", this.nsmgr);
			int num = 1;
			int num2 = cellindex;
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				bool flag = cellindex < num * nCount;
				if (flag)
				{
					foreach (object obj2 in xmlNode.SelectNodes("w:tc", this.nsmgr))
					{
						XmlNode xmlNode2 = (XmlNode)obj2;
						XmlNode result = xmlNode2;
						bool flag2 = num2 % nCount == 0;
						if (flag2)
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

		// Token: 0x060001F4 RID: 500 RVA: 0x0001412C File Offset: 0x0001312C
		public void SetNodeText(Dictionary<string, string> bookmarks)
		{
			XmlNodeList xmlNodeList = this.xdoc.SelectNodes("//aml:annotation[@w:type='Word.Bookmark.Start']", this.nsmgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode node = (XmlNode)obj;
				this.SetBookMarkTexts(this.xdoc, node, bookmarks);
			}
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x000141A4 File Offset: 0x000131A4
		public void SetNodeTextDataSet(DataSet ds)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (object obj in ds.Tables)
			{
				DataTable dataTable = (DataTable)obj;
				foreach (object obj2 in dataTable.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj2;
					bool flag = dataTable.Rows.Count > 0;
					if (flag)
					{
						dictionary.Add(dataTable.TableName + "_" + dataColumn.ColumnName, dataTable.Rows[0][dataColumn.ColumnName].ToString());
					}
				}
			}
			this.SetNodeText(dictionary);
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x000142AC File Offset: 0x000132AC
		public void SetNodeTextDataTable(DataTable dt)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (object obj in dt.Columns)
			{
				DataColumn dataColumn = (DataColumn)obj;
				bool flag = dt.Rows.Count > 0;
				if (flag)
				{
					dictionary.Add(dt.TableName + "_" + dataColumn.ColumnName, dt.Rows[0][dataColumn.ColumnName].ToString());
				}
			}
			this.SetNodeText(dictionary);
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00014364 File Offset: 0x00013364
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

		// Token: 0x060001F8 RID: 504 RVA: 0x00014440 File Offset: 0x00013440
		public void SetNodeTable(Dictionary<string, WordMLHelper.WordTable> wordtables)
		{
			XmlNodeList xmlNodeList = this.xdoc.SelectNodes("//aml:annotation[@w:type='Word.Bookmark.Start']", this.nsmgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode node = (XmlNode)obj;
				this.SetBookMarkTablesHorizontal(this.xdoc, node, wordtables);
			}
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x000144B8 File Offset: 0x000134B8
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

		// Token: 0x060001FA RID: 506 RVA: 0x000145AC File Offset: 0x000135AC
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

		// Token: 0x060001FB RID: 507 RVA: 0x00014640 File Offset: 0x00013640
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

		// Token: 0x060001FC RID: 508 RVA: 0x0001476C File Offset: 0x0001376C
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

		// Token: 0x060001FD RID: 509 RVA: 0x00014834 File Offset: 0x00013834
		public void SetNodePic(Dictionary<string, WordMLHelper.WordPic> picpaths)
		{
			XmlNodeList xmlNodeList = this.xdoc.SelectNodes("//aml:annotation[@w:type='Word.Bookmark.Start']", this.nsmgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode node = (XmlNode)obj;
				this.SetBookMarkPics(this.xdoc, node, picpaths);
			}
		}

		// Token: 0x060001FE RID: 510 RVA: 0x000148AC File Offset: 0x000138AC
		public void Save(string docPath)
		{
			this.xdoc.Save(docPath);
		}

		// Token: 0x060001FF RID: 511 RVA: 0x000148BC File Offset: 0x000138BC
		private void SetBookMarkTexts(XmlDocument xdoc, XmlNode node, Dictionary<string, string> bookmarks)
		{
			bool flag = node.NextSibling.Name.ToString() == "aml:annotation";
			if (flag)
			{
				bool flag2 = bookmarks.ContainsKey(node.Attributes["w:name"].Value);
				if (flag2)
				{
					bool flag3 = node.PreviousSibling != null;
					XmlNode xmlNode;
					if (flag3)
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
					bool flag4 = xmlNode.SelectSingleNode("//w:rPr", this.nsmgr) != null;
					if (flag4)
					{
						xmlElement.AppendChild(xmlNode.SelectSingleNode("//w:rPr", this.nsmgr));
					}
					XmlElement xmlElement2 = xdoc.CreateElement("w:t", this.nsmgr.LookupNamespace("w"));
					xmlElement.AppendChild(xmlElement2);
					bool flag5 = bookmarks[node.Attributes["w:name"].Value] == null;
					if (!flag5)
					{
						XmlNode xmlNode2 = xdoc.CreateNode(XmlNodeType.Text, "w:t", this.nsmgr.LookupNamespace("w"));
						xmlNode2.Value = bookmarks[node.Attributes["w:name"].Value].ToString();
						xmlElement2.AppendChild(xmlNode2);
					}
				}
			}
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00014A54 File Offset: 0x00013A54
		private void SetBookMarkTablesHorizontal(XmlDocument xdoc, XmlNode node, Dictionary<string, WordMLHelper.WordTable> wordtables)
		{
			bool flag = node.NextSibling.Name.ToString() == "aml:annotation";
			if (flag)
			{
				bool flag2 = wordtables.ContainsKey(node.Attributes["w:name"].Value);
				if (flag2)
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

		// Token: 0x06000201 RID: 513 RVA: 0x00014D84 File Offset: 0x00013D84
		private void SetBookMarkTablesVertical(XmlDocument xdoc, XmlNode node, Dictionary<string, WordMLHelper.WordTable> wordtables)
		{
			bool flag = node.NextSibling.Name.ToString() == "aml:annotation";
			if (flag)
			{
				bool flag2 = wordtables.ContainsKey(node.Attributes["w:name"].Value);
				if (flag2)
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
							bool flag3 = wordtables[node.Attributes["w:name"].Value].TableHeads[j] == null;
							if (flag3)
							{
								return;
							}
							string headstr = wordtables[node.Attributes["w:name"].Value].TableHeads[j];
							this.SetTableTitle(ref newChild, headstr);
							bool flag4 = wordtables[node.Attributes["w:name"].Value].TableValues[i, j] == null;
							if (flag4)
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

		// Token: 0x06000202 RID: 514 RVA: 0x00014F9C File Offset: 0x00013F9C
		private void SetBookMarkTablesPictureHorizontal(XmlDocument xdoc, XmlNode node, Dictionary<string, WordMLHelper.WordTable> wordtables)
		{
			bool flag = node.NextSibling.Name.ToString() == "aml:annotation";
			if (flag)
			{
				bool flag2 = wordtables.ContainsKey(node.Attributes["w:name"].Value);
				if (flag2)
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
					for (int j = 0; j < wordtables[node.Attributes["w:name"].Value].TableValues.GetLength(0); j++)
					{
						newChild = xdoc.CreateElement("w:tr", this.nsmgr.LookupNamespace("w"));
						xmlElement.AppendChild(newChild);
						int length = wordtables[node.Attributes["w:name"].Value].TableValues.GetLength(1);
						for (int k = 0; k < length - 1; k++)
						{
							string content = wordtables[node.Attributes["w:name"].Value].TableValues[j, k];
							this.SetTableContent(ref newChild, content);
						}
						newChild = xdoc.CreateElement("w:tr", this.nsmgr.LookupNamespace("w"));
						xmlElement.AppendChild(newChild);
						this.SetTablePicture(ref newChild, wordtables[node.Attributes["w:name"].Value].TableValues[j, length - 1], (length - 1).ToString());
					}
				}
			}
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00015214 File Offset: 0x00014214
		private void SetBookMarkTablesPictureVertical(XmlDocument xdoc, XmlNode node, Dictionary<string, WordMLHelper.WordTable> wordtables)
		{
			bool flag = node.NextSibling.Name.ToString() == "aml:annotation";
			if (flag)
			{
				bool flag2 = wordtables.ContainsKey(node.Attributes["w:name"].Value);
				if (flag2)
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

		// Token: 0x06000204 RID: 516 RVA: 0x00015424 File Offset: 0x00014424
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

		// Token: 0x06000205 RID: 517 RVA: 0x00015684 File Offset: 0x00014684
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
				bool flag = i != array.Length - 1;
				if (flag)
				{
					XmlNode newChild = this.xdoc.CreateElement("w:br", "http://schemas.microsoft.com/office/word/2003/wordml");
					xmlElement10.AppendChild(newChild);
				}
			}
		}

		// Token: 0x06000206 RID: 518 RVA: 0x000159FC File Offset: 0x000149FC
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
			bool flag = File.Exists(path);
			if (flag)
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

		// Token: 0x06000207 RID: 519 RVA: 0x00015CF0 File Offset: 0x00014CF0
		private void SetTablePicture(ref XmlElement tagtr, string path, string colNum)
		{
			path = this.serverPath + path.Replace("../", "\\").Replace("/", "\\");
			XmlElement xmlElement = this.xdoc.CreateElement("w:tc", this.nsmgr.LookupNamespace("w"));
			tagtr.AppendChild(xmlElement);
			bool flag = colNum != string.Empty;
			if (flag)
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
			bool flag2 = File.Exists(path);
			if (flag2)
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

		// Token: 0x06000208 RID: 520 RVA: 0x00016130 File Offset: 0x00015130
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

		// Token: 0x06000209 RID: 521 RVA: 0x000165CC File Offset: 0x000155CC
		private void SetBookMarkPics(XmlDocument xdoc, XmlNode node, Dictionary<string, WordMLHelper.WordPic> picpaths)
		{
			bool flag = node.NextSibling.Name.ToString() == "aml:annotation";
			if (flag)
			{
				bool flag2 = picpaths.ContainsKey(node.Attributes["w:name"].Value);
				if (flag2)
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
					xmlAttribute2.Value = string.Concat(new string[]
					{
						"width:",
						picpaths[node.Attributes["w:name"].Value].Width.ToString(),
						"pt;height:",
						picpaths[node.Attributes["w:name"].Value].Height.ToString(),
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

		// Token: 0x0600020A RID: 522 RVA: 0x000168A4 File Offset: 0x000158A4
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

		// Token: 0x04000096 RID: 150
		private XmlNamespaceManager nsmgr;

		// Token: 0x04000097 RID: 151
		public XmlDocument xdoc;

		// Token: 0x04000098 RID: 152
		private string serverPath = HttpContext.Current.Server.MapPath("~");

		// Token: 0x0200006B RID: 107
		[Serializable]
		public class BM_UserPicInfos
		{
			// Token: 0x17000042 RID: 66
			// (get) Token: 0x060002EE RID: 750 RVA: 0x0001B84C File Offset: 0x0001A84C
			// (set) Token: 0x060002ED RID: 749 RVA: 0x0001B842 File Offset: 0x0001A842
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

			// Token: 0x17000043 RID: 67
			// (get) Token: 0x060002F0 RID: 752 RVA: 0x0001B870 File Offset: 0x0001A870
			// (set) Token: 0x060002EF RID: 751 RVA: 0x0001B864 File Offset: 0x0001A864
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

			// Token: 0x17000044 RID: 68
			// (get) Token: 0x060002F2 RID: 754 RVA: 0x0001B894 File Offset: 0x0001A894
			// (set) Token: 0x060002F1 RID: 753 RVA: 0x0001B888 File Offset: 0x0001A888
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

			// Token: 0x17000045 RID: 69
			// (get) Token: 0x060002F4 RID: 756 RVA: 0x0001B8B8 File Offset: 0x0001A8B8
			// (set) Token: 0x060002F3 RID: 755 RVA: 0x0001B8AC File Offset: 0x0001A8AC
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

			// Token: 0x17000046 RID: 70
			// (get) Token: 0x060002F6 RID: 758 RVA: 0x0001B8DC File Offset: 0x0001A8DC
			// (set) Token: 0x060002F5 RID: 757 RVA: 0x0001B8D0 File Offset: 0x0001A8D0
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

			// Token: 0x17000047 RID: 71
			// (get) Token: 0x060002F8 RID: 760 RVA: 0x0001B900 File Offset: 0x0001A900
			// (set) Token: 0x060002F7 RID: 759 RVA: 0x0001B8F4 File Offset: 0x0001A8F4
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

			// Token: 0x04000151 RID: 337
			private string _photopath;

			// Token: 0x04000152 RID: 338
			private string _cardid;

			// Token: 0x04000153 RID: 339
			private string _cnname;

			// Token: 0x04000154 RID: 340
			private string _entranceid;

			// Token: 0x04000155 RID: 341
			private int _seatnumber;

			// Token: 0x04000156 RID: 342
			private string _courses;
		}

		// Token: 0x0200006C RID: 108
		[Serializable]
		public class PKC_UserPicInfos
		{
			// Token: 0x17000048 RID: 72
			// (get) Token: 0x060002FB RID: 763 RVA: 0x0001B924 File Offset: 0x0001A924
			// (set) Token: 0x060002FA RID: 762 RVA: 0x0001B918 File Offset: 0x0001A918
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

			// Token: 0x17000049 RID: 73
			// (get) Token: 0x060002FD RID: 765 RVA: 0x0001B948 File Offset: 0x0001A948
			// (set) Token: 0x060002FC RID: 764 RVA: 0x0001B93C File Offset: 0x0001A93C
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

			// Token: 0x1700004A RID: 74
			// (get) Token: 0x060002FF RID: 767 RVA: 0x0001B96C File Offset: 0x0001A96C
			// (set) Token: 0x060002FE RID: 766 RVA: 0x0001B960 File Offset: 0x0001A960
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

			// Token: 0x1700004B RID: 75
			// (get) Token: 0x06000301 RID: 769 RVA: 0x0001B990 File Offset: 0x0001A990
			// (set) Token: 0x06000300 RID: 768 RVA: 0x0001B984 File Offset: 0x0001A984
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

			// Token: 0x1700004C RID: 76
			// (get) Token: 0x06000303 RID: 771 RVA: 0x0001B9B4 File Offset: 0x0001A9B4
			// (set) Token: 0x06000302 RID: 770 RVA: 0x0001B9A8 File Offset: 0x0001A9A8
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

			// Token: 0x1700004D RID: 77
			// (get) Token: 0x06000305 RID: 773 RVA: 0x0001B9D8 File Offset: 0x0001A9D8
			// (set) Token: 0x06000304 RID: 772 RVA: 0x0001B9CC File Offset: 0x0001A9CC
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

			// Token: 0x04000157 RID: 343
			private string _testtitle;

			// Token: 0x04000158 RID: 344
			private string _photopath;

			// Token: 0x04000159 RID: 345
			private string _studentname;

			// Token: 0x0400015A RID: 346
			private string _ticketnumber;

			// Token: 0x0400015B RID: 347
			private string _roomtitle;

			// Token: 0x0400015C RID: 348
			private int _seatnumber;
		}

		// Token: 0x0200006D RID: 109
		[Serializable]
		public class PKC_UserTicket
		{
			// Token: 0x1700004E RID: 78
			// (get) Token: 0x06000308 RID: 776 RVA: 0x0001B9FC File Offset: 0x0001A9FC
			// (set) Token: 0x06000307 RID: 775 RVA: 0x0001B9F0 File Offset: 0x0001A9F0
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

			// Token: 0x1700004F RID: 79
			// (get) Token: 0x0600030A RID: 778 RVA: 0x0001BA20 File Offset: 0x0001AA20
			// (set) Token: 0x06000309 RID: 777 RVA: 0x0001BA14 File Offset: 0x0001AA14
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

			// Token: 0x17000050 RID: 80
			// (get) Token: 0x0600030C RID: 780 RVA: 0x0001BA44 File Offset: 0x0001AA44
			// (set) Token: 0x0600030B RID: 779 RVA: 0x0001BA38 File Offset: 0x0001AA38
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

			// Token: 0x17000051 RID: 81
			// (get) Token: 0x0600030E RID: 782 RVA: 0x0001BA68 File Offset: 0x0001AA68
			// (set) Token: 0x0600030D RID: 781 RVA: 0x0001BA5C File Offset: 0x0001AA5C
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

			// Token: 0x17000052 RID: 82
			// (get) Token: 0x06000310 RID: 784 RVA: 0x0001BA8C File Offset: 0x0001AA8C
			// (set) Token: 0x0600030F RID: 783 RVA: 0x0001BA80 File Offset: 0x0001AA80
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

			// Token: 0x17000053 RID: 83
			// (get) Token: 0x06000312 RID: 786 RVA: 0x0001BAB0 File Offset: 0x0001AAB0
			// (set) Token: 0x06000311 RID: 785 RVA: 0x0001BAA4 File Offset: 0x0001AAA4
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

			// Token: 0x0400015D RID: 349
			private string _roomlocation;

			// Token: 0x0400015E RID: 350
			private string _photopath;

			// Token: 0x0400015F RID: 351
			private string _studentname;

			// Token: 0x04000160 RID: 352
			private string _ticketnumber;

			// Token: 0x04000161 RID: 353
			private string _roomtitle;

			// Token: 0x04000162 RID: 354
			private int _seatnumber;
		}

		// Token: 0x0200006E RID: 110
		public class WordTable
		{
			// Token: 0x17000054 RID: 84
			// (get) Token: 0x06000313 RID: 787 RVA: 0x0001BAC8 File Offset: 0x0001AAC8
			// (set) Token: 0x06000314 RID: 788 RVA: 0x0001BAE0 File Offset: 0x0001AAE0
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

			// Token: 0x17000055 RID: 85
			// (get) Token: 0x06000315 RID: 789 RVA: 0x0001BAEC File Offset: 0x0001AAEC
			// (set) Token: 0x06000316 RID: 790 RVA: 0x0001BB04 File Offset: 0x0001AB04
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

			// Token: 0x06000317 RID: 791 RVA: 0x0001BB10 File Offset: 0x0001AB10
			public static WordMLHelper.WordTable GetWordTabelFromDataTable(DataTable table)
			{
				WordMLHelper.WordTable wordTable = new WordMLHelper.WordTable();
				bool flag = table != null;
				if (flag)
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

			// Token: 0x04000163 RID: 355
			private string[] _tableHeads;

			// Token: 0x04000164 RID: 356
			private string[,] _tableValues;
		}

		// Token: 0x0200006F RID: 111
		public class WordPic
		{
			// Token: 0x17000056 RID: 86
			// (get) Token: 0x06000319 RID: 793 RVA: 0x0001BC44 File Offset: 0x0001AC44
			// (set) Token: 0x0600031A RID: 794 RVA: 0x0001BC5C File Offset: 0x0001AC5C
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

			// Token: 0x17000057 RID: 87
			// (get) Token: 0x0600031B RID: 795 RVA: 0x0001BC68 File Offset: 0x0001AC68
			// (set) Token: 0x0600031C RID: 796 RVA: 0x0001BC80 File Offset: 0x0001AC80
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

			// Token: 0x17000058 RID: 88
			// (get) Token: 0x0600031D RID: 797 RVA: 0x0001BC8C File Offset: 0x0001AC8C
			// (set) Token: 0x0600031E RID: 798 RVA: 0x0001BCA4 File Offset: 0x0001ACA4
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

			// Token: 0x04000165 RID: 357
			private int _height;

			// Token: 0x04000166 RID: 358
			private int _width;

			// Token: 0x04000167 RID: 359
			private string _picpath;
		}
	}
}
