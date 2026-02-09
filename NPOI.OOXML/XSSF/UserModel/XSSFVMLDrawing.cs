using System;
using System.Collections;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Vml;
using NPOI.OpenXmlFormats.Vml.Office;
using NPOI.OpenXmlFormats.Vml.Spreadsheet;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000092 RID: 146
	public class XSSFVMLDrawing : POIXMLDocumentPart
	{
		// Token: 0x0600084F RID: 2127 RVA: 0x00020167 File Offset: 0x0001E367
		public XSSFVMLDrawing()
		{
			this.newDrawing();
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x00020196 File Offset: 0x0001E396
		protected XSSFVMLDrawing(PackagePart part, PackageRelationship rel) : base(part, rel)
		{
			this.Read(base.GetPackagePart().GetInputStream());
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x000201D4 File Offset: 0x0001E3D4
		internal void Read(Stream is1)
		{
			XmlDocument xmlDocument = new XmlDocument();
			StreamReader streamReader = new StreamReader(is1);
			string text = streamReader.ReadToEnd();
			xmlDocument.LoadXml(text.Replace("<br>", ""));
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("o", "urn:schemas-microsoft-com:office:office");
			xmlNamespaceManager.AddNamespace("x", "urn:schemas-microsoft-com:office:excel");
			xmlNamespaceManager.AddNamespace("v", "urn:schemas-microsoft-com:vml");
			this._items = new ArrayList();
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/xml/*", xmlNamespaceManager);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string outerXml = xmlNode.OuterXml;
				if (xmlNode.LocalName == XSSFVMLDrawing.QNAME_SHAPE_LAYOUT.Name)
				{
					CT_ShapeLayout value = CT_ShapeLayout.Parse(xmlNode, xmlNamespaceManager);
					this._items.Add(value);
				}
				else if (xmlNode.LocalName == XSSFVMLDrawing.QNAME_SHAPE_TYPE.Name)
				{
					CT_Shapetype ct_Shapetype = CT_Shapetype.Parse(xmlNode, xmlNamespaceManager);
					string id = ct_Shapetype.id;
					if (id != null)
					{
						MatchCollection matchCollection = XSSFVMLDrawing.ptrn_shapeTypeId.Matches(id);
						if (matchCollection.Count > 0)
						{
							this._shapeTypeId = Math.Max(this._shapeTypeId, int.Parse(matchCollection[0].Groups[1].Value));
						}
					}
					this._items.Add(ct_Shapetype);
				}
				else if (xmlNode.LocalName == XSSFVMLDrawing.QNAME_SHAPE.Name)
				{
					CT_Shape ct_Shape = CT_Shape.Parse(xmlNode, xmlNamespaceManager);
					string id2 = ct_Shape.id;
					if (id2 != null)
					{
						MatchCollection matchCollection2 = XSSFVMLDrawing.ptrn_shapeId.Matches(id2);
						if (matchCollection2.Count > 0)
						{
							this._shapeId = Math.Max(this._shapeId, int.Parse(matchCollection2[0].Groups[1].Value));
						}
					}
					this._items.Add(ct_Shape);
				}
				else
				{
					this._items.Add(xmlNode);
				}
			}
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x00020414 File Offset: 0x0001E614
		internal ArrayList GetItems()
		{
			return this._items;
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x0002041C File Offset: 0x0001E61C
		internal void Write(Stream out1)
		{
			using (StreamWriter streamWriter = new StreamWriter(out1))
			{
				streamWriter.Write("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
				streamWriter.Write("<xml");
				streamWriter.Write(" xmlns:v=\"urn:schemas-microsoft-com:vml\"");
				streamWriter.Write(" xmlns:o=\"urn:schemas-microsoft-com:office:office\"");
				streamWriter.Write(" xmlns:x=\"urn:schemas-microsoft-com:office:excel\"");
				streamWriter.Write(" xmlns:w=\"urn:schemas-microsoft-com:office:word\"");
				streamWriter.Write(" xmlns:p=\"urn:schemas-microsoft-com:office:powerpoint\"");
				streamWriter.Write(">");
				for (int i = 0; i < this._items.Count; i++)
				{
					object obj = this._items[i];
					if (obj is XmlNode)
					{
						streamWriter.Write(((XmlNode)obj).OuterXml.Replace(" xmlns:v=\"urn:schemas-microsoft-com:vml\"", "").Replace(" xmlns:x=\"urn:schemas-microsoft-com:office:excel\"", "").Replace(" xmlns:o=\"urn:schemas-microsoft-com:office:office\"", "").Replace("&#xD;&#xA;", ""));
					}
					else if (obj is CT_Shapetype)
					{
						((CT_Shapetype)obj).Write(streamWriter, "shapetype");
					}
					else if (obj is CT_ShapeLayout)
					{
						((CT_ShapeLayout)obj).Write(streamWriter, "shapelayout");
					}
					else if (obj is CT_Shape)
					{
						((CT_Shape)obj).Write(streamWriter, "shape");
					}
					else
					{
						streamWriter.Write(obj.ToString().Replace(" xmlns:v=\"urn:schemas-microsoft-com:vml\"", "").Replace(" xmlns:x=\"urn:schemas-microsoft-com:office:excel\"", "").Replace(" xmlns:o=\"urn:schemas-microsoft-com:office:office\"", "").Replace("&#xD;&#xA;", ""));
					}
				}
				streamWriter.Write("</xml>");
			}
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x000205D8 File Offset: 0x0001E7D8
		protected internal override void Commit()
		{
			PackagePart packagePart = base.GetPackagePart();
			Stream outputStream = packagePart.GetOutputStream();
			this.Write(outputStream);
			outputStream.Close();
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x00020600 File Offset: 0x0001E800
		private void newDrawing()
		{
			CT_ShapeLayout ct_ShapeLayout = new CT_ShapeLayout();
			ct_ShapeLayout.ext = ST_Ext.edit;
			CT_IdMap ct_IdMap = ct_ShapeLayout.AddNewIdmap();
			ct_IdMap.ext = ST_Ext.edit;
			ct_IdMap.data = "1";
			this._items.Add(ct_ShapeLayout);
			CT_Shapetype ct_Shapetype = new CT_Shapetype();
			ct_Shapetype.id = "_x0000_t" + this._shapeTypeId;
			ct_Shapetype.coordsize = "21600,21600";
			ct_Shapetype.spt = 202f;
			ct_Shapetype.path2 = "m,l,21600r21600,l21600,xe";
			ct_Shapetype.AddNewStroke().joinstyle = ST_StrokeJoinStyle.miter;
			CT_Path ct_Path = ct_Shapetype.AddNewPath();
			ct_Path.gradientshapeok = NPOI.OpenXmlFormats.Vml.ST_TrueFalse.t;
			ct_Path.connecttype = ST_ConnectType.rect;
			this._items.Add(ct_Shapetype);
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x000206B0 File Offset: 0x0001E8B0
		internal CT_Shape newCommentShape()
		{
			CT_Shape ct_Shape = new CT_Shape();
			ct_Shape.id = "_x0000_s" + ++this._shapeId;
			ct_Shape.type = "#_x0000_t" + this._shapeTypeId;
			ct_Shape.style = "position:absolute; visibility:hidden";
			ct_Shape.fillcolor = "#ffffe1";
			ct_Shape.insetmode = ST_InsetMode.auto;
			ct_Shape.AddNewFill().color = "#ffffe1";
			CT_Shadow ct_Shadow = ct_Shape.AddNewShadow();
			ct_Shadow.on = NPOI.OpenXmlFormats.Vml.ST_TrueFalse.t;
			ct_Shadow.color = "black";
			ct_Shadow.obscured = NPOI.OpenXmlFormats.Vml.ST_TrueFalse.t;
			ct_Shape.AddNewPath().connecttype = ST_ConnectType.none;
			ct_Shape.AddNewTextbox().style = "mso-direction-alt:auto";
			CT_ClientData ct_ClientData = ct_Shape.AddNewClientData();
			ct_ClientData.ObjectType = ST_ObjectType.Note;
			ct_ClientData.AddNewMoveWithCells();
			ct_ClientData.AddNewSizeWithCells();
			ct_ClientData.AddNewAnchor("1, 15, 0, 2, 3, 15, 3, 16");
			ct_ClientData.AddNewAutoFill(ST_TrueFalseBlank.@false);
			ct_ClientData.AddNewRow(0);
			ct_ClientData.AddNewColumn(0);
			this._items.Add(ct_Shape);
			return ct_Shape;
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x000207B8 File Offset: 0x0001E9B8
		internal CT_Shape FindCommentShape(int row, int col)
		{
			foreach (object obj in this._items)
			{
				if (obj is CT_Shape)
				{
					CT_Shape ct_Shape = (CT_Shape)obj;
					if (ct_Shape.sizeOfClientDataArray() > 0)
					{
						CT_ClientData clientDataArray = ct_Shape.GetClientDataArray(0);
						if (clientDataArray.ObjectType == ST_ObjectType.Note)
						{
							int rowArray = clientDataArray.GetRowArray(0);
							int columnArray = clientDataArray.GetColumnArray(0);
							if (rowArray == row && columnArray == col)
							{
								return ct_Shape;
							}
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x0002085C File Offset: 0x0001EA5C
		internal bool RemoveCommentShape(int row, int col)
		{
			CT_Shape ct_Shape = this.FindCommentShape(row, col);
			if (ct_Shape == null)
			{
				return false;
			}
			this._items.Remove(ct_Shape);
			return true;
		}

		// Token: 0x040001D4 RID: 468
		private static XmlQualifiedName QNAME_SHAPE_LAYOUT = new XmlQualifiedName("shapelayout", "urn:schemas-microsoft-com:office:office");

		// Token: 0x040001D5 RID: 469
		private static XmlQualifiedName QNAME_SHAPE_TYPE = new XmlQualifiedName("shapetype", "urn:schemas-microsoft-com:vml");

		// Token: 0x040001D6 RID: 470
		private static XmlQualifiedName QNAME_SHAPE = new XmlQualifiedName("shape", "urn:schemas-microsoft-com:vml");

		// Token: 0x040001D7 RID: 471
		private static Regex ptrn_shapeId = new Regex("_x0000_s(\\d+)");

		// Token: 0x040001D8 RID: 472
		private static Regex ptrn_shapeTypeId = new Regex("_x0000_[tm](\\d+)");

		// Token: 0x040001D9 RID: 473
		private ArrayList _items = new ArrayList();

		// Token: 0x040001DA RID: 474
		private int _shapeTypeId = 202;

		// Token: 0x040001DB RID: 475
		private int _shapeId = 1024;
	}
}
