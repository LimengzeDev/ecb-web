using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.XPath;

namespace HtmlAgilityPack
{
	// Token: 0x02000016 RID: 22
	public class HtmlDocument : IXPathNavigable
	{
		// Token: 0x060000EF RID: 239 RVA: 0x000067BC File Offset: 0x000049BC
		public HtmlDocument()
		{
			this._documentnode = this.CreateNode(HtmlNodeType.Document, 0);
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x0000681B File Offset: 0x00004A1B
		public int CheckSum
		{
			get
			{
				if (this._crc32 == null)
				{
					return 0;
				}
				return (int)this._crc32.CheckSum;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00006832 File Offset: 0x00004A32
		public Encoding DeclaredEncoding
		{
			get
			{
				return this._declaredencoding;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x0000683A File Offset: 0x00004A3A
		public HtmlNode DocumentNode
		{
			get
			{
				return this._documentnode;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00006842 File Offset: 0x00004A42
		public Encoding Encoding
		{
			get
			{
				return this.GetOutEncoding();
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x0000684A File Offset: 0x00004A4A
		public IEnumerable<HtmlParseError> ParseErrors
		{
			get
			{
				return this._parseerrors;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00006852 File Offset: 0x00004A52
		public string Remainder
		{
			get
			{
				return this._remainder;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x0000685A File Offset: 0x00004A5A
		public int RemainderOffset
		{
			get
			{
				return this._remainderOffset;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00006862 File Offset: 0x00004A62
		public Encoding StreamEncoding
		{
			get
			{
				return this._streamencoding;
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000686A File Offset: 0x00004A6A
		public XPathNavigator CreateNavigator()
		{
			return new HtmlNodeNavigator(this, this._documentnode);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00006878 File Offset: 0x00004A78
		public static string GetXmlName(string name)
		{
			string text = string.Empty;
			bool flag = true;
			for (int i = 0; i < name.Length; i++)
			{
				if ((name[i] >= 'a' && name[i] <= 'z') || (name[i] >= '0' && name[i] <= '9') || name[i] == '_' || name[i] == '-' || name[i] == '.')
				{
					text += name[i];
				}
				else
				{
					flag = false;
					byte[] bytes = Encoding.UTF8.GetBytes(new char[]
					{
						name[i]
					});
					for (int j = 0; j < bytes.Length; j++)
					{
						text += bytes[j].ToString("x2");
					}
					text += "_";
				}
			}
			if (flag)
			{
				return text;
			}
			return "_" + text;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00006970 File Offset: 0x00004B70
		public static string HtmlEncode(string html)
		{
			if (html == null)
			{
				throw new ArgumentNullException("html");
			}
			Regex regex = new Regex("&(?!(amp;)|(lt;)|(gt;)|(quot;))", RegexOptions.IgnoreCase);
			return regex.Replace(html, "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");
		}

		// Token: 0x060000FB RID: 251 RVA: 0x000069D0 File Offset: 0x00004BD0
		public static bool IsWhiteSpace(int c)
		{
			return c == 10 || c == 13 || c == 32 || c == 9;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000069EC File Offset: 0x00004BEC
		public HtmlAttribute CreateAttribute(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			HtmlAttribute htmlAttribute = this.CreateAttribute();
			htmlAttribute.Name = name;
			return htmlAttribute;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00006A18 File Offset: 0x00004C18
		public HtmlAttribute CreateAttribute(string name, string value)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			HtmlAttribute htmlAttribute = this.CreateAttribute(name);
			htmlAttribute.Value = value;
			return htmlAttribute;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00006A43 File Offset: 0x00004C43
		public HtmlCommentNode CreateComment()
		{
			return (HtmlCommentNode)this.CreateNode(HtmlNodeType.Comment);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00006A54 File Offset: 0x00004C54
		public HtmlCommentNode CreateComment(string comment)
		{
			if (comment == null)
			{
				throw new ArgumentNullException("comment");
			}
			HtmlCommentNode htmlCommentNode = this.CreateComment();
			htmlCommentNode.Comment = comment;
			return htmlCommentNode;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00006A80 File Offset: 0x00004C80
		public HtmlNode CreateElement(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			HtmlNode htmlNode = this.CreateNode(HtmlNodeType.Element);
			htmlNode.Name = name;
			return htmlNode;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00006AAB File Offset: 0x00004CAB
		public HtmlTextNode CreateTextNode()
		{
			return (HtmlTextNode)this.CreateNode(HtmlNodeType.Text);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00006ABC File Offset: 0x00004CBC
		public HtmlTextNode CreateTextNode(string text)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			HtmlTextNode htmlTextNode = this.CreateTextNode();
			htmlTextNode.Text = text;
			return htmlTextNode;
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00006AE6 File Offset: 0x00004CE6
		public Encoding DetectEncoding(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			return this.DetectEncoding(new StreamReader(stream));
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00006B04 File Offset: 0x00004D04
		public Encoding DetectEncoding(string path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			StreamReader streamReader = new StreamReader(path, this.OptionDefaultStreamEncoding);
			Encoding result = this.DetectEncoding(streamReader);
			streamReader.Close();
			return result;
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00006B3C File Offset: 0x00004D3C
		public Encoding DetectEncoding(TextReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			this._onlyDetectEncoding = true;
			if (this.OptionCheckSyntax)
			{
				this._openednodes = new Hashtable();
			}
			else
			{
				this._openednodes = null;
			}
			if (this.OptionUseIdAttribute)
			{
				this._nodesid = new Hashtable();
			}
			else
			{
				this._nodesid = null;
			}
			StreamReader streamReader = reader as StreamReader;
			if (streamReader != null)
			{
				this._streamencoding = streamReader.CurrentEncoding;
			}
			else
			{
				this._streamencoding = null;
			}
			this._declaredencoding = null;
			this._text = reader.ReadToEnd();
			this._documentnode = this.CreateNode(HtmlNodeType.Document, 0);
			try
			{
				this.Parse();
			}
			catch (EncodingFoundException ex)
			{
				return ex.Encoding;
			}
			return null;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00006BFC File Offset: 0x00004DFC
		public void DetectEncodingAndLoad(string path)
		{
			this.DetectEncodingAndLoad(path, true);
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00006C08 File Offset: 0x00004E08
		public void DetectEncodingAndLoad(string path, bool detectEncoding)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			Encoding encoding;
			if (detectEncoding)
			{
				encoding = this.DetectEncoding(path);
			}
			else
			{
				encoding = null;
			}
			if (encoding == null)
			{
				this.Load(path);
				return;
			}
			this.Load(path, encoding);
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00006C48 File Offset: 0x00004E48
		public Encoding DetectEncodingHtml(string html)
		{
			if (html == null)
			{
				throw new ArgumentNullException("html");
			}
			StringReader stringReader = new StringReader(html);
			Encoding result = this.DetectEncoding(stringReader);
			stringReader.Close();
			return result;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00006C79 File Offset: 0x00004E79
		public HtmlNode GetElementbyId(string id)
		{
			if (id == null)
			{
				throw new ArgumentNullException("id");
			}
			if (this._nodesid == null)
			{
				throw new Exception(HtmlDocument.HtmlExceptionUseIdAttributeFalse);
			}
			return this._nodesid[id.ToLower()] as HtmlNode;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00006CB2 File Offset: 0x00004EB2
		public void Load(Stream stream)
		{
			this.Load(new StreamReader(stream, this.OptionDefaultStreamEncoding));
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00006CC6 File Offset: 0x00004EC6
		public void Load(Stream stream, bool detectEncodingFromByteOrderMarks)
		{
			this.Load(new StreamReader(stream, detectEncodingFromByteOrderMarks));
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00006CD5 File Offset: 0x00004ED5
		public void Load(Stream stream, Encoding encoding)
		{
			this.Load(new StreamReader(stream, encoding));
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00006CE4 File Offset: 0x00004EE4
		public void Load(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks)
		{
			this.Load(new StreamReader(stream, encoding, detectEncodingFromByteOrderMarks));
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00006CF4 File Offset: 0x00004EF4
		public void Load(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int buffersize)
		{
			this.Load(new StreamReader(stream, encoding, detectEncodingFromByteOrderMarks, buffersize));
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00006D08 File Offset: 0x00004F08
		public void Load(string path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			StreamReader streamReader = new StreamReader(path, this.OptionDefaultStreamEncoding);
			this.Load(streamReader);
			streamReader.Close();
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00006D40 File Offset: 0x00004F40
		public void Load(string path, bool detectEncodingFromByteOrderMarks)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			StreamReader streamReader = new StreamReader(path, detectEncodingFromByteOrderMarks);
			this.Load(streamReader);
			streamReader.Close();
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00006D70 File Offset: 0x00004F70
		public void Load(string path, Encoding encoding)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (encoding == null)
			{
				throw new ArgumentNullException("encoding");
			}
			StreamReader streamReader = new StreamReader(path, encoding);
			this.Load(streamReader);
			streamReader.Close();
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00006DB0 File Offset: 0x00004FB0
		public void Load(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (encoding == null)
			{
				throw new ArgumentNullException("encoding");
			}
			StreamReader streamReader = new StreamReader(path, encoding, detectEncodingFromByteOrderMarks);
			this.Load(streamReader);
			streamReader.Close();
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00006DF0 File Offset: 0x00004FF0
		public void Load(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks, int buffersize)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (encoding == null)
			{
				throw new ArgumentNullException("encoding");
			}
			StreamReader streamReader = new StreamReader(path, encoding, detectEncodingFromByteOrderMarks, buffersize);
			this.Load(streamReader);
			streamReader.Close();
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00006E34 File Offset: 0x00005034
		public void Load(TextReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			this._onlyDetectEncoding = false;
			if (this.OptionCheckSyntax)
			{
				this._openednodes = new Hashtable();
			}
			else
			{
				this._openednodes = null;
			}
			if (this.OptionUseIdAttribute)
			{
				this._nodesid = new Hashtable();
			}
			else
			{
				this._nodesid = null;
			}
			StreamReader streamReader = reader as StreamReader;
			if (streamReader != null)
			{
				try
				{
					streamReader.Peek();
				}
				catch (Exception)
				{
				}
				this._streamencoding = streamReader.CurrentEncoding;
			}
			else
			{
				this._streamencoding = null;
			}
			this._declaredencoding = null;
			this._text = reader.ReadToEnd();
			this._documentnode = this.CreateNode(HtmlNodeType.Document, 0);
			this.Parse();
			if (this.OptionCheckSyntax)
			{
				foreach (object obj in this._openednodes.Values)
				{
					HtmlNode htmlNode = (HtmlNode)obj;
					if (htmlNode._starttag)
					{
						string text;
						if (this.OptionExtractErrorSourceText)
						{
							text = htmlNode.OuterHtml;
							if (text.Length > this.OptionExtractErrorSourceTextMaxLength)
							{
								text = text.Substring(0, this.OptionExtractErrorSourceTextMaxLength);
							}
						}
						else
						{
							text = string.Empty;
						}
						this.AddError(HtmlParseErrorCode.TagNotClosed, htmlNode._line, htmlNode._lineposition, htmlNode._streamposition, text, "End tag </" + htmlNode.Name + "> was not found");
					}
				}
				this._openednodes.Clear();
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00006FBC File Offset: 0x000051BC
		public void LoadHtml(string html)
		{
			if (html == null)
			{
				throw new ArgumentNullException("html");
			}
			StringReader stringReader = new StringReader(html);
			this.Load(stringReader);
			stringReader.Close();
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00006FEC File Offset: 0x000051EC
		public void Save(Stream outStream)
		{
			StreamWriter writer = new StreamWriter(outStream, this.GetOutEncoding());
			this.Save(writer);
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00007010 File Offset: 0x00005210
		public void Save(Stream outStream, Encoding encoding)
		{
			if (outStream == null)
			{
				throw new ArgumentNullException("outStream");
			}
			if (encoding == null)
			{
				throw new ArgumentNullException("encoding");
			}
			StreamWriter writer = new StreamWriter(outStream, encoding);
			this.Save(writer);
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00007048 File Offset: 0x00005248
		public void Save(string filename)
		{
			StreamWriter streamWriter = new StreamWriter(filename, false, this.GetOutEncoding());
			this.Save(streamWriter);
			streamWriter.Close();
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00007070 File Offset: 0x00005270
		public void Save(string filename, Encoding encoding)
		{
			if (filename == null)
			{
				throw new ArgumentNullException("filename");
			}
			if (encoding == null)
			{
				throw new ArgumentNullException("encoding");
			}
			StreamWriter streamWriter = new StreamWriter(filename, false, encoding);
			this.Save(streamWriter);
			streamWriter.Close();
		}

		// Token: 0x0600011A RID: 282 RVA: 0x000070AF File Offset: 0x000052AF
		public void Save(StreamWriter writer)
		{
			this.Save(writer);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x000070B8 File Offset: 0x000052B8
		public void Save(TextWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			this.DocumentNode.WriteTo(writer);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x000070D4 File Offset: 0x000052D4
		public void Save(XmlWriter writer)
		{
			this.DocumentNode.WriteTo(writer);
			writer.Flush();
		}

		// Token: 0x0600011D RID: 285 RVA: 0x000070E8 File Offset: 0x000052E8
		internal HtmlAttribute CreateAttribute()
		{
			return new HtmlAttribute(this);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x000070F0 File Offset: 0x000052F0
		internal HtmlNode CreateNode(HtmlNodeType type)
		{
			return this.CreateNode(type, -1);
		}

		// Token: 0x0600011F RID: 287 RVA: 0x000070FC File Offset: 0x000052FC
		internal HtmlNode CreateNode(HtmlNodeType type, int index)
		{
			switch (type)
			{
			case HtmlNodeType.Comment:
				return new HtmlCommentNode(this, index);
			case HtmlNodeType.Text:
				return new HtmlTextNode(this, index);
			default:
				return new HtmlNode(type, this, index);
			}
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00007135 File Offset: 0x00005335
		internal Encoding GetOutEncoding()
		{
			if (this._declaredencoding != null)
			{
				return this._declaredencoding;
			}
			if (this._streamencoding != null)
			{
				return this._streamencoding;
			}
			return this.OptionDefaultStreamEncoding;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0000715C File Offset: 0x0000535C
		internal HtmlNode GetXmlDeclaration()
		{
			if (!this._documentnode.HasChildNodes)
			{
				return null;
			}
			foreach (HtmlNode htmlNode in ((IEnumerable<HtmlNode>)this._documentnode._childnodes))
			{
				if (htmlNode.Name == "?xml")
				{
					return htmlNode;
				}
			}
			return null;
		}

		// Token: 0x06000122 RID: 290 RVA: 0x000071D0 File Offset: 0x000053D0
		internal void SetIdForNode(HtmlNode node, string id)
		{
			if (!this.OptionUseIdAttribute)
			{
				return;
			}
			if (this._nodesid == null || id == null)
			{
				return;
			}
			if (node == null)
			{
				this._nodesid.Remove(id.ToLower());
				return;
			}
			this._nodesid[id.ToLower()] = node;
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00007210 File Offset: 0x00005410
		internal void UpdateLastParentNode()
		{
			do
			{
				if (this._lastparentnode.Closed)
				{
					this._lastparentnode = this._lastparentnode.ParentNode;
				}
			}
			while (this._lastparentnode != null && this._lastparentnode.Closed);
			if (this._lastparentnode == null)
			{
				this._lastparentnode = this._documentnode;
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00007264 File Offset: 0x00005464
		private HtmlParseError AddError(HtmlParseErrorCode code, int line, int linePosition, int streamPosition, string sourceText, string reason)
		{
			HtmlParseError htmlParseError = new HtmlParseError(code, line, linePosition, streamPosition, sourceText, reason);
			this._parseerrors.Add(htmlParseError);
			return htmlParseError;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00007290 File Offset: 0x00005490
		private void CloseCurrentNode()
		{
			if (this._currentnode.Closed)
			{
				return;
			}
			bool flag = false;
			HtmlNode htmlNode = (HtmlNode)this._lastnodes[this._currentnode.Name];
			if (htmlNode == null)
			{
				if (HtmlNode.IsClosedElement(this._currentnode.Name))
				{
					this._currentnode.CloseNode(this._currentnode);
					if (this._lastparentnode != null)
					{
						HtmlNode htmlNode2 = null;
						Stack stack = new Stack();
						for (HtmlNode htmlNode3 = this._lastparentnode.LastChild; htmlNode3 != null; htmlNode3 = htmlNode3.PreviousSibling)
						{
							if (htmlNode3.Name == this._currentnode.Name && !htmlNode3.HasChildNodes)
							{
								htmlNode2 = htmlNode3;
								break;
							}
							stack.Push(htmlNode3);
						}
						if (htmlNode2 != null)
						{
							while (stack.Count != 0)
							{
								HtmlNode htmlNode4 = (HtmlNode)stack.Pop();
								this._lastparentnode.RemoveChild(htmlNode4);
								htmlNode2.AppendChild(htmlNode4);
							}
						}
						else
						{
							this._lastparentnode.AppendChild(this._currentnode);
						}
					}
				}
				else if (HtmlNode.CanOverlapElement(this._currentnode.Name))
				{
					HtmlNode htmlNode5 = this.CreateNode(HtmlNodeType.Text, this._currentnode._outerstartindex);
					htmlNode5._outerlength = this._currentnode._outerlength;
					((HtmlTextNode)htmlNode5).Text = ((HtmlTextNode)htmlNode5).Text.ToLower();
					if (this._lastparentnode != null)
					{
						this._lastparentnode.AppendChild(htmlNode5);
					}
				}
				else if (HtmlNode.IsEmptyElement(this._currentnode.Name))
				{
					this.AddError(HtmlParseErrorCode.EndTagNotRequired, this._currentnode._line, this._currentnode._lineposition, this._currentnode._streamposition, this._currentnode.OuterHtml, "End tag </" + this._currentnode.Name + "> is not required");
				}
				else
				{
					this.AddError(HtmlParseErrorCode.TagNotOpened, this._currentnode._line, this._currentnode._lineposition, this._currentnode._streamposition, this._currentnode.OuterHtml, "Start tag <" + this._currentnode.Name + "> was not found");
					flag = true;
				}
			}
			else
			{
				if (this.OptionFixNestedTags && this.FindResetterNodes(htmlNode, this.GetResetters(this._currentnode.Name)))
				{
					this.AddError(HtmlParseErrorCode.EndTagInvalidHere, this._currentnode._line, this._currentnode._lineposition, this._currentnode._streamposition, this._currentnode.OuterHtml, "End tag </" + this._currentnode.Name + "> invalid here");
					flag = true;
				}
				if (!flag)
				{
					this._lastnodes[this._currentnode.Name] = htmlNode._prevwithsamename;
					htmlNode.CloseNode(this._currentnode);
				}
			}
			if (!flag && this._lastparentnode != null && (!HtmlNode.IsClosedElement(this._currentnode.Name) || this._currentnode._starttag))
			{
				this.UpdateLastParentNode();
			}
		}

		// Token: 0x06000126 RID: 294 RVA: 0x0000759D File Offset: 0x0000579D
		private string CurrentAttributeName()
		{
			return this._text.Substring(this._currentattribute._namestartindex, this._currentattribute._namelength);
		}

		// Token: 0x06000127 RID: 295 RVA: 0x000075C0 File Offset: 0x000057C0
		private string CurrentAttributeValue()
		{
			return this._text.Substring(this._currentattribute._valuestartindex, this._currentattribute._valuelength);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x000075E3 File Offset: 0x000057E3
		private string CurrentNodeInner()
		{
			return this._text.Substring(this._currentnode._innerstartindex, this._currentnode._innerlength);
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00007606 File Offset: 0x00005806
		private string CurrentNodeName()
		{
			return this._text.Substring(this._currentnode._namestartindex, this._currentnode._namelength);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00007629 File Offset: 0x00005829
		private string CurrentNodeOuter()
		{
			return this._text.Substring(this._currentnode._outerstartindex, this._currentnode._outerlength);
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000764C File Offset: 0x0000584C
		private void DecrementPosition()
		{
			this._index--;
			if (this._lineposition == 1)
			{
				this._lineposition = this._maxlineposition;
				this._line--;
				return;
			}
			this._lineposition--;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000769C File Offset: 0x0000589C
		private HtmlNode FindResetterNode(HtmlNode node, string name)
		{
			HtmlNode htmlNode = (HtmlNode)this._lastnodes[name];
			if (htmlNode == null)
			{
				return null;
			}
			if (htmlNode.Closed)
			{
				return null;
			}
			if (htmlNode._streamposition < node._streamposition)
			{
				return null;
			}
			return htmlNode;
		}

		// Token: 0x0600012D RID: 301 RVA: 0x000076DC File Offset: 0x000058DC
		private bool FindResetterNodes(HtmlNode node, string[] names)
		{
			if (names == null)
			{
				return false;
			}
			for (int i = 0; i < names.Length; i++)
			{
				if (this.FindResetterNode(node, names[i]) != null)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0000770C File Offset: 0x0000590C
		private void FixNestedTag(string name, string[] resetters)
		{
			if (resetters == null)
			{
				return;
			}
			HtmlNode htmlNode = (HtmlNode)this._lastnodes[name];
			if (htmlNode != null && !htmlNode.Closed)
			{
				if (this.FindResetterNodes(htmlNode, resetters))
				{
					return;
				}
				HtmlNode htmlNode2 = new HtmlNode(htmlNode.NodeType, this, -1);
				htmlNode2._endnode = htmlNode2;
				htmlNode.CloseNode(htmlNode2);
			}
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00007764 File Offset: 0x00005964
		private void FixNestedTags()
		{
			if (!this._currentnode._starttag)
			{
				return;
			}
			string name = this.CurrentNodeName();
			this.FixNestedTag(name, this.GetResetters(name));
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00007794 File Offset: 0x00005994
		private string[] GetResetters(string name)
		{
			if (name != null)
			{
				if (name == "li")
				{
					return new string[]
					{
						"ul"
					};
				}
				if (name == "tr")
				{
					return new string[]
					{
						"table"
					};
				}
				if (name == "th" || name == "td")
				{
					return new string[]
					{
						"tr",
						"table"
					};
				}
			}
			return null;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00007818 File Offset: 0x00005A18
		private void IncrementPosition()
		{
			if (this._crc32 != null)
			{
				this._crc32.AddToCRC32(this._c);
			}
			this._index++;
			this._maxlineposition = this._lineposition;
			if (this._c == 10)
			{
				this._lineposition = 1;
				this._line++;
				return;
			}
			this._lineposition++;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00007888 File Offset: 0x00005A88
		private bool NewCheck()
		{
			if (this._c != 60)
			{
				return false;
			}
			if (this._index < this._text.Length && this._text[this._index] == '%')
			{
				HtmlDocument.ParseState state = this._state;
				switch (state)
				{
				case HtmlDocument.ParseState.WhichTag:
					this.PushNodeNameStart(true, this._index - 1);
					this._state = HtmlDocument.ParseState.Tag;
					break;
				case HtmlDocument.ParseState.Tag:
					break;
				case HtmlDocument.ParseState.BetweenAttributes:
					this.PushAttributeNameStart(this._index - 1);
					break;
				default:
					if (state == HtmlDocument.ParseState.AttributeAfterEquals)
					{
						this.PushAttributeValueStart(this._index - 1);
					}
					break;
				}
				this._oldstate = this._state;
				this._state = HtmlDocument.ParseState.ServerSideCode;
				return true;
			}
			if (!this.PushNodeEnd(this._index - 1, true))
			{
				this._index = this._text.Length;
				return true;
			}
			this._state = HtmlDocument.ParseState.WhichTag;
			if (this._index - 1 <= this._text.Length - 2 && this._text[this._index] == '!')
			{
				this.PushNodeStart(HtmlNodeType.Comment, this._index - 1);
				this.PushNodeNameStart(true, this._index);
				this.PushNodeNameEnd(this._index + 1);
				this._state = HtmlDocument.ParseState.Comment;
				if (this._index < this._text.Length - 2)
				{
					if (this._text[this._index + 1] == '-' && this._text[this._index + 2] == '-')
					{
						this._fullcomment = true;
					}
					else
					{
						this._fullcomment = false;
					}
				}
				return true;
			}
			this.PushNodeStart(HtmlNodeType.Element, this._index - 1);
			return true;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00007A2C File Offset: 0x00005C2C
		private void Parse()
		{
			int num = 0;
			if (this.OptionComputeChecksum)
			{
				this._crc32 = new Crc32();
			}
			this._lastnodes = new Hashtable();
			this._c = 0;
			this._fullcomment = false;
			this._parseerrors = new List<HtmlParseError>();
			this._line = 1;
			this._lineposition = 1;
			this._maxlineposition = 1;
			this._state = HtmlDocument.ParseState.Text;
			this._oldstate = this._state;
			this._documentnode._innerlength = this._text.Length;
			this._documentnode._outerlength = this._text.Length;
			this._remainderOffset = this._text.Length;
			this._lastparentnode = this._documentnode;
			this._currentnode = this.CreateNode(HtmlNodeType.Text, 0);
			this._currentattribute = null;
			this._index = 0;
			this.PushNodeStart(HtmlNodeType.Text, 0);
			while (this._index < this._text.Length)
			{
				this._c = (int)this._text[this._index];
				this.IncrementPosition();
				switch (this._state)
				{
				case HtmlDocument.ParseState.Text:
					if (this.NewCheck())
					{
					}
					break;
				case HtmlDocument.ParseState.WhichTag:
					if (!this.NewCheck())
					{
						if (this._c == 47)
						{
							this.PushNodeNameStart(false, this._index);
						}
						else
						{
							this.PushNodeNameStart(true, this._index - 1);
							this.DecrementPosition();
						}
						this._state = HtmlDocument.ParseState.Tag;
					}
					break;
				case HtmlDocument.ParseState.Tag:
					if (!this.NewCheck())
					{
						if (HtmlDocument.IsWhiteSpace(this._c))
						{
							this.PushNodeNameEnd(this._index - 1);
							if (this._state == HtmlDocument.ParseState.Tag)
							{
								this._state = HtmlDocument.ParseState.BetweenAttributes;
							}
						}
						else if (this._c == 47)
						{
							this.PushNodeNameEnd(this._index - 1);
							if (this._state == HtmlDocument.ParseState.Tag)
							{
								this._state = HtmlDocument.ParseState.EmptyTag;
							}
						}
						else if (this._c == 62)
						{
							this.PushNodeNameEnd(this._index - 1);
							if (this._state == HtmlDocument.ParseState.Tag)
							{
								if (!this.PushNodeEnd(this._index, false))
								{
									this._index = this._text.Length;
								}
								else if (this._state == HtmlDocument.ParseState.Tag)
								{
									this._state = HtmlDocument.ParseState.Text;
									this.PushNodeStart(HtmlNodeType.Text, this._index);
								}
							}
						}
					}
					break;
				case HtmlDocument.ParseState.BetweenAttributes:
					if (!this.NewCheck() && !HtmlDocument.IsWhiteSpace(this._c))
					{
						if (this._c == 47 || this._c == 63)
						{
							this._state = HtmlDocument.ParseState.EmptyTag;
						}
						else if (this._c == 62)
						{
							if (!this.PushNodeEnd(this._index, false))
							{
								this._index = this._text.Length;
							}
							else if (this._state == HtmlDocument.ParseState.BetweenAttributes)
							{
								this._state = HtmlDocument.ParseState.Text;
								this.PushNodeStart(HtmlNodeType.Text, this._index);
							}
						}
						else
						{
							this.PushAttributeNameStart(this._index - 1);
							this._state = HtmlDocument.ParseState.AttributeName;
						}
					}
					break;
				case HtmlDocument.ParseState.EmptyTag:
					if (!this.NewCheck())
					{
						if (this._c == 62)
						{
							if (!this.PushNodeEnd(this._index, true))
							{
								this._index = this._text.Length;
							}
							else if (this._state == HtmlDocument.ParseState.EmptyTag)
							{
								this._state = HtmlDocument.ParseState.Text;
								this.PushNodeStart(HtmlNodeType.Text, this._index);
							}
						}
						else
						{
							this._state = HtmlDocument.ParseState.BetweenAttributes;
						}
					}
					break;
				case HtmlDocument.ParseState.AttributeName:
					if (!this.NewCheck())
					{
						if (HtmlDocument.IsWhiteSpace(this._c))
						{
							this.PushAttributeNameEnd(this._index - 1);
							this._state = HtmlDocument.ParseState.AttributeBeforeEquals;
						}
						else if (this._c == 61)
						{
							this.PushAttributeNameEnd(this._index - 1);
							this._state = HtmlDocument.ParseState.AttributeAfterEquals;
						}
						else if (this._c == 62)
						{
							this.PushAttributeNameEnd(this._index - 1);
							if (!this.PushNodeEnd(this._index, false))
							{
								this._index = this._text.Length;
							}
							else if (this._state == HtmlDocument.ParseState.AttributeName)
							{
								this._state = HtmlDocument.ParseState.Text;
								this.PushNodeStart(HtmlNodeType.Text, this._index);
							}
						}
					}
					break;
				case HtmlDocument.ParseState.AttributeBeforeEquals:
					if (!this.NewCheck() && !HtmlDocument.IsWhiteSpace(this._c))
					{
						if (this._c == 62)
						{
							if (!this.PushNodeEnd(this._index, false))
							{
								this._index = this._text.Length;
							}
							else if (this._state == HtmlDocument.ParseState.AttributeBeforeEquals)
							{
								this._state = HtmlDocument.ParseState.Text;
								this.PushNodeStart(HtmlNodeType.Text, this._index);
							}
						}
						else if (this._c == 61)
						{
							this._state = HtmlDocument.ParseState.AttributeAfterEquals;
						}
						else
						{
							this._state = HtmlDocument.ParseState.BetweenAttributes;
							this.DecrementPosition();
						}
					}
					break;
				case HtmlDocument.ParseState.AttributeAfterEquals:
					if (!this.NewCheck() && !HtmlDocument.IsWhiteSpace(this._c))
					{
						if (this._c == 39 || this._c == 34)
						{
							this._state = HtmlDocument.ParseState.QuotedAttributeValue;
							this.PushAttributeValueStart(this._index, this._c);
							num = this._c;
						}
						else if (this._c == 62)
						{
							if (!this.PushNodeEnd(this._index, false))
							{
								this._index = this._text.Length;
							}
							else if (this._state == HtmlDocument.ParseState.AttributeAfterEquals)
							{
								this._state = HtmlDocument.ParseState.Text;
								this.PushNodeStart(HtmlNodeType.Text, this._index);
							}
						}
						else
						{
							this.PushAttributeValueStart(this._index - 1);
							this._state = HtmlDocument.ParseState.AttributeValue;
						}
					}
					break;
				case HtmlDocument.ParseState.AttributeValue:
					if (!this.NewCheck())
					{
						if (HtmlDocument.IsWhiteSpace(this._c))
						{
							this.PushAttributeValueEnd(this._index - 1);
							this._state = HtmlDocument.ParseState.BetweenAttributes;
						}
						else if (this._c == 62)
						{
							this.PushAttributeValueEnd(this._index - 1);
							if (!this.PushNodeEnd(this._index, false))
							{
								this._index = this._text.Length;
							}
							else if (this._state == HtmlDocument.ParseState.AttributeValue)
							{
								this._state = HtmlDocument.ParseState.Text;
								this.PushNodeStart(HtmlNodeType.Text, this._index);
							}
						}
					}
					break;
				case HtmlDocument.ParseState.Comment:
					if (this._c == 62 && (!this._fullcomment || (this._text[this._index - 2] == '-' && this._text[this._index - 3] == '-')))
					{
						if (!this.PushNodeEnd(this._index, false))
						{
							this._index = this._text.Length;
						}
						else
						{
							this._state = HtmlDocument.ParseState.Text;
							this.PushNodeStart(HtmlNodeType.Text, this._index);
						}
					}
					break;
				case HtmlDocument.ParseState.QuotedAttributeValue:
					if (this._c == num)
					{
						this.PushAttributeValueEnd(this._index - 1);
						this._state = HtmlDocument.ParseState.BetweenAttributes;
					}
					else if (this._c == 60 && this._index < this._text.Length && this._text[this._index] == '%')
					{
						this._oldstate = this._state;
						this._state = HtmlDocument.ParseState.ServerSideCode;
					}
					break;
				case HtmlDocument.ParseState.ServerSideCode:
					if (this._c == 37 && this._index < this._text.Length && this._text[this._index] == '>')
					{
						HtmlDocument.ParseState oldstate = this._oldstate;
						if (oldstate != HtmlDocument.ParseState.BetweenAttributes)
						{
							if (oldstate == HtmlDocument.ParseState.AttributeAfterEquals)
							{
								this._state = HtmlDocument.ParseState.AttributeValue;
							}
							else
							{
								this._state = this._oldstate;
							}
						}
						else
						{
							this.PushAttributeNameEnd(this._index + 1);
							this._state = HtmlDocument.ParseState.BetweenAttributes;
						}
						this.IncrementPosition();
					}
					break;
				case HtmlDocument.ParseState.PcData:
					if (this._currentnode._namelength + 3 <= this._text.Length - (this._index - 1) && string.Compare(this._text.Substring(this._index - 1, this._currentnode._namelength + 2), "</" + this._currentnode.Name, true) == 0)
					{
						int num2 = (int)this._text[this._index - 1 + 2 + this._currentnode.Name.Length];
						if (num2 == 62 || HtmlDocument.IsWhiteSpace(num2))
						{
							HtmlNode htmlNode = this.CreateNode(HtmlNodeType.Text, this._currentnode._outerstartindex + this._currentnode._outerlength);
							htmlNode._outerlength = this._index - 1 - htmlNode._outerstartindex;
							this._currentnode.AppendChild(htmlNode);
							this.PushNodeStart(HtmlNodeType.Element, this._index - 1);
							this.PushNodeNameStart(false, this._index - 1 + 2);
							this._state = HtmlDocument.ParseState.Tag;
							this.IncrementPosition();
						}
					}
					break;
				}
			}
			if (this._currentnode._namestartindex > 0)
			{
				this.PushNodeNameEnd(this._index);
			}
			this.PushNodeEnd(this._index, false);
			this._lastnodes.Clear();
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00008336 File Offset: 0x00006536
		private void PushAttributeNameEnd(int index)
		{
			this._currentattribute._namelength = index - this._currentattribute._namestartindex;
			this._currentnode.Attributes.Append(this._currentattribute);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00008368 File Offset: 0x00006568
		private void PushAttributeNameStart(int index)
		{
			this._currentattribute = this.CreateAttribute();
			this._currentattribute._namestartindex = index;
			this._currentattribute.Line = this._line;
			this._currentattribute._lineposition = this._lineposition;
			this._currentattribute._streamposition = index;
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000083BB File Offset: 0x000065BB
		private void PushAttributeValueEnd(int index)
		{
			this._currentattribute._valuelength = index - this._currentattribute._valuestartindex;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x000083D5 File Offset: 0x000065D5
		private void PushAttributeValueStart(int index)
		{
			this.PushAttributeValueStart(index, 0);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x000083DF File Offset: 0x000065DF
		private void PushAttributeValueStart(int index, int quote)
		{
			this._currentattribute._valuestartindex = index;
			if (quote == 39)
			{
				this._currentattribute.QuoteType = AttributeValueQuote.SingleQuote;
			}
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00008400 File Offset: 0x00006600
		private bool PushNodeEnd(int index, bool close)
		{
			this._currentnode._outerlength = index - this._currentnode._outerstartindex;
			if (this._currentnode._nodetype == HtmlNodeType.Text || this._currentnode._nodetype == HtmlNodeType.Comment)
			{
				if (this._currentnode._outerlength > 0)
				{
					this._currentnode._innerlength = this._currentnode._outerlength;
					this._currentnode._innerstartindex = this._currentnode._outerstartindex;
					if (this._lastparentnode != null)
					{
						this._lastparentnode.AppendChild(this._currentnode);
					}
				}
			}
			else if (this._currentnode._starttag && this._lastparentnode != this._currentnode)
			{
				if (this._lastparentnode != null)
				{
					this._lastparentnode.AppendChild(this._currentnode);
				}
				this.ReadDocumentEncoding(this._currentnode);
				HtmlNode prevwithsamename = (HtmlNode)this._lastnodes[this._currentnode.Name];
				this._currentnode._prevwithsamename = prevwithsamename;
				this._lastnodes[this._currentnode.Name] = this._currentnode;
				if (this._currentnode.NodeType == HtmlNodeType.Document || this._currentnode.NodeType == HtmlNodeType.Element)
				{
					this._lastparentnode = this._currentnode;
				}
				if (HtmlNode.IsCDataElement(this.CurrentNodeName()))
				{
					this._state = HtmlDocument.ParseState.PcData;
					return true;
				}
				if (HtmlNode.IsClosedElement(this._currentnode.Name) || HtmlNode.IsEmptyElement(this._currentnode.Name))
				{
					close = true;
				}
			}
			if (close || !this._currentnode._starttag)
			{
				if (this.OptionStopperNodeName != null && this._remainder == null && string.Compare(this._currentnode.Name, this.OptionStopperNodeName, true) == 0)
				{
					this._remainderOffset = index;
					this._remainder = this._text.Substring(this._remainderOffset);
					this.CloseCurrentNode();
					return false;
				}
				this.CloseCurrentNode();
			}
			return true;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x000085F6 File Offset: 0x000067F6
		private void PushNodeNameEnd(int index)
		{
			this._currentnode._namelength = index - this._currentnode._namestartindex;
			if (this.OptionFixNestedTags)
			{
				this.FixNestedTags();
			}
		}

		// Token: 0x0600013B RID: 315 RVA: 0x0000861E File Offset: 0x0000681E
		private void PushNodeNameStart(bool starttag, int index)
		{
			this._currentnode._starttag = starttag;
			this._currentnode._namestartindex = index;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00008638 File Offset: 0x00006838
		private void PushNodeStart(HtmlNodeType type, int index)
		{
			this._currentnode = this.CreateNode(type, index);
			this._currentnode._line = this._line;
			this._currentnode._lineposition = this._lineposition;
			if (type == HtmlNodeType.Element)
			{
				this._currentnode._lineposition--;
			}
			this._currentnode._streamposition = index;
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00008698 File Offset: 0x00006898
		private void ReadDocumentEncoding(HtmlNode node)
		{
			if (!this.OptionReadEncoding)
			{
				return;
			}
			if (node._namelength != 4)
			{
				return;
			}
			if (node.Name != "meta")
			{
				return;
			}
			HtmlAttribute htmlAttribute = node.Attributes["http-equiv"];
			if (htmlAttribute == null)
			{
				return;
			}
			if (string.Compare(htmlAttribute.Value, "content-type", true) != 0)
			{
				return;
			}
			HtmlAttribute htmlAttribute2 = node.Attributes["content"];
			if (htmlAttribute2 != null)
			{
				string text = NameValuePairList.GetNameValuePairsValue(htmlAttribute2.Value, "charset");
				if (!string.IsNullOrEmpty(text))
				{
					if (string.Equals(text, "utf8", StringComparison.OrdinalIgnoreCase))
					{
						text = "utf-8";
					}
					try
					{
						this._declaredencoding = Encoding.GetEncoding(text);
					}
					catch (ArgumentException)
					{
						this._declaredencoding = null;
					}
					if (this._onlyDetectEncoding)
					{
						throw new EncodingFoundException(this._declaredencoding);
					}
					if (this._streamencoding != null && this._declaredencoding.WindowsCodePage != this._streamencoding.WindowsCodePage)
					{
						this.AddError(HtmlParseErrorCode.CharsetMismatch, this._line, this._lineposition, this._index, node.OuterHtml, "Encoding mismatch between StreamEncoding: " + this._streamencoding.WebName + " and DeclaredEncoding: " + this._declaredencoding.WebName);
					}
				}
			}
		}

		// Token: 0x0400005F RID: 95
		private int _c;

		// Token: 0x04000060 RID: 96
		private Crc32 _crc32;

		// Token: 0x04000061 RID: 97
		private HtmlAttribute _currentattribute;

		// Token: 0x04000062 RID: 98
		private HtmlNode _currentnode;

		// Token: 0x04000063 RID: 99
		private Encoding _declaredencoding;

		// Token: 0x04000064 RID: 100
		private HtmlNode _documentnode;

		// Token: 0x04000065 RID: 101
		private bool _fullcomment;

		// Token: 0x04000066 RID: 102
		private int _index;

		// Token: 0x04000067 RID: 103
		internal Hashtable _lastnodes = new Hashtable();

		// Token: 0x04000068 RID: 104
		private HtmlNode _lastparentnode;

		// Token: 0x04000069 RID: 105
		private int _line;

		// Token: 0x0400006A RID: 106
		private int _lineposition;

		// Token: 0x0400006B RID: 107
		private int _maxlineposition;

		// Token: 0x0400006C RID: 108
		internal Hashtable _nodesid;

		// Token: 0x0400006D RID: 109
		private HtmlDocument.ParseState _oldstate;

		// Token: 0x0400006E RID: 110
		private bool _onlyDetectEncoding;

		// Token: 0x0400006F RID: 111
		internal Hashtable _openednodes;

		// Token: 0x04000070 RID: 112
		private List<HtmlParseError> _parseerrors = new List<HtmlParseError>();

		// Token: 0x04000071 RID: 113
		private string _remainder;

		// Token: 0x04000072 RID: 114
		private int _remainderOffset;

		// Token: 0x04000073 RID: 115
		private HtmlDocument.ParseState _state;

		// Token: 0x04000074 RID: 116
		private Encoding _streamencoding;

		// Token: 0x04000075 RID: 117
		internal string _text;

		// Token: 0x04000076 RID: 118
		public bool OptionAddDebuggingAttributes;

		// Token: 0x04000077 RID: 119
		public bool OptionAutoCloseOnEnd;

		// Token: 0x04000078 RID: 120
		public bool OptionCheckSyntax = true;

		// Token: 0x04000079 RID: 121
		public bool OptionComputeChecksum;

		// Token: 0x0400007A RID: 122
		public Encoding OptionDefaultStreamEncoding = Encoding.Default;

		// Token: 0x0400007B RID: 123
		public bool OptionExtractErrorSourceText;

		// Token: 0x0400007C RID: 124
		public int OptionExtractErrorSourceTextMaxLength = 100;

		// Token: 0x0400007D RID: 125
		public bool OptionFixNestedTags;

		// Token: 0x0400007E RID: 126
		public bool OptionOutputAsXml;

		// Token: 0x0400007F RID: 127
		public bool OptionOutputOptimizeAttributeValues;

		// Token: 0x04000080 RID: 128
		public bool OptionOutputOriginalCase;

		// Token: 0x04000081 RID: 129
		public bool OptionOutputUpperCase;

		// Token: 0x04000082 RID: 130
		public bool OptionReadEncoding = true;

		// Token: 0x04000083 RID: 131
		public string OptionStopperNodeName;

		// Token: 0x04000084 RID: 132
		public bool OptionUseIdAttribute = true;

		// Token: 0x04000085 RID: 133
		public bool OptionWriteEmptyNodes;

		// Token: 0x04000086 RID: 134
		internal static readonly string HtmlExceptionRefNotChild = "Reference node must be a child of this node";

		// Token: 0x04000087 RID: 135
		internal static readonly string HtmlExceptionUseIdAttributeFalse = "You need to set UseIdAttribute property to true to enable this feature";

		// Token: 0x02000017 RID: 23
		private enum ParseState
		{
			// Token: 0x04000089 RID: 137
			Text,
			// Token: 0x0400008A RID: 138
			WhichTag,
			// Token: 0x0400008B RID: 139
			Tag,
			// Token: 0x0400008C RID: 140
			BetweenAttributes,
			// Token: 0x0400008D RID: 141
			EmptyTag,
			// Token: 0x0400008E RID: 142
			AttributeName,
			// Token: 0x0400008F RID: 143
			AttributeBeforeEquals,
			// Token: 0x04000090 RID: 144
			AttributeAfterEquals,
			// Token: 0x04000091 RID: 145
			AttributeValue,
			// Token: 0x04000092 RID: 146
			Comment,
			// Token: 0x04000093 RID: 147
			QuotedAttributeValue,
			// Token: 0x04000094 RID: 148
			ServerSideCode,
			// Token: 0x04000095 RID: 149
			PcData
		}
	}
}
