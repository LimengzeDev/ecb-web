using System;
using System.Threading.Tasks;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x020000C9 RID: 201
	internal class XmlAsyncCheckWriter : XmlWriter
	{
		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000761 RID: 1889 RVA: 0x00018979 File Offset: 0x00016B79
		internal XmlWriter CoreWriter
		{
			get
			{
				return this.coreWriter;
			}
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00018981 File Offset: 0x00016B81
		public XmlAsyncCheckWriter(XmlWriter writer)
		{
			this.coreWriter = writer;
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x0001899B File Offset: 0x00016B9B
		private void CheckAsync()
		{
			if (!this.lastTask.IsCompleted)
			{
				throw new InvalidOperationException(Res.GetString("Xml_AsyncIsRunningException"));
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000764 RID: 1892 RVA: 0x000189BC File Offset: 0x00016BBC
		public override XmlWriterSettings Settings
		{
			get
			{
				XmlWriterSettings xmlWriterSettings = this.coreWriter.Settings;
				if (xmlWriterSettings != null)
				{
					xmlWriterSettings = xmlWriterSettings.Clone();
				}
				else
				{
					xmlWriterSettings = new XmlWriterSettings();
				}
				xmlWriterSettings.Async = true;
				xmlWriterSettings.ReadOnly = true;
				return xmlWriterSettings;
			}
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x000189F6 File Offset: 0x00016BF6
		public override void WriteStartDocument()
		{
			this.CheckAsync();
			this.coreWriter.WriteStartDocument();
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x00018A09 File Offset: 0x00016C09
		public override void WriteStartDocument(bool standalone)
		{
			this.CheckAsync();
			this.coreWriter.WriteStartDocument(standalone);
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x00018A1D File Offset: 0x00016C1D
		public override void WriteEndDocument()
		{
			this.CheckAsync();
			this.coreWriter.WriteEndDocument();
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00018A30 File Offset: 0x00016C30
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			this.CheckAsync();
			this.coreWriter.WriteDocType(name, pubid, sysid, subset);
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00018A48 File Offset: 0x00016C48
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this.CheckAsync();
			this.coreWriter.WriteStartElement(prefix, localName, ns);
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00018A5E File Offset: 0x00016C5E
		public override void WriteEndElement()
		{
			this.CheckAsync();
			this.coreWriter.WriteEndElement();
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x00018A71 File Offset: 0x00016C71
		public override void WriteFullEndElement()
		{
			this.CheckAsync();
			this.coreWriter.WriteFullEndElement();
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x00018A84 File Offset: 0x00016C84
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this.CheckAsync();
			this.coreWriter.WriteStartAttribute(prefix, localName, ns);
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x00018A9A File Offset: 0x00016C9A
		public override void WriteEndAttribute()
		{
			this.CheckAsync();
			this.coreWriter.WriteEndAttribute();
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x00018AAD File Offset: 0x00016CAD
		public override void WriteCData(string text)
		{
			this.CheckAsync();
			this.coreWriter.WriteCData(text);
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x00018AC1 File Offset: 0x00016CC1
		public override void WriteComment(string text)
		{
			this.CheckAsync();
			this.coreWriter.WriteComment(text);
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00018AD5 File Offset: 0x00016CD5
		public override void WriteProcessingInstruction(string name, string text)
		{
			this.CheckAsync();
			this.coreWriter.WriteProcessingInstruction(name, text);
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00018AEA File Offset: 0x00016CEA
		public override void WriteEntityRef(string name)
		{
			this.CheckAsync();
			this.coreWriter.WriteEntityRef(name);
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x00018AFE File Offset: 0x00016CFE
		public override void WriteCharEntity(char ch)
		{
			this.CheckAsync();
			this.coreWriter.WriteCharEntity(ch);
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00018B12 File Offset: 0x00016D12
		public override void WriteWhitespace(string ws)
		{
			this.CheckAsync();
			this.coreWriter.WriteWhitespace(ws);
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x00018B26 File Offset: 0x00016D26
		public override void WriteString(string text)
		{
			this.CheckAsync();
			this.coreWriter.WriteString(text);
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x00018B3A File Offset: 0x00016D3A
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			this.CheckAsync();
			this.coreWriter.WriteSurrogateCharEntity(lowChar, highChar);
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x00018B4F File Offset: 0x00016D4F
		public override void WriteChars(char[] buffer, int index, int count)
		{
			this.CheckAsync();
			this.coreWriter.WriteChars(buffer, index, count);
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x00018B65 File Offset: 0x00016D65
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			this.CheckAsync();
			this.coreWriter.WriteRaw(buffer, index, count);
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x00018B7B File Offset: 0x00016D7B
		public override void WriteRaw(string data)
		{
			this.CheckAsync();
			this.coreWriter.WriteRaw(data);
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x00018B8F File Offset: 0x00016D8F
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			this.CheckAsync();
			this.coreWriter.WriteBase64(buffer, index, count);
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x00018BA5 File Offset: 0x00016DA5
		public override void WriteBinHex(byte[] buffer, int index, int count)
		{
			this.CheckAsync();
			this.coreWriter.WriteBinHex(buffer, index, count);
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x0600077B RID: 1915 RVA: 0x00018BBB File Offset: 0x00016DBB
		public override WriteState WriteState
		{
			get
			{
				this.CheckAsync();
				return this.coreWriter.WriteState;
			}
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x00018BCE File Offset: 0x00016DCE
		public override void Close()
		{
			this.CheckAsync();
			this.coreWriter.Close();
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x00018BE1 File Offset: 0x00016DE1
		public override void Flush()
		{
			this.CheckAsync();
			this.coreWriter.Flush();
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x00018BF4 File Offset: 0x00016DF4
		public override string LookupPrefix(string ns)
		{
			this.CheckAsync();
			return this.coreWriter.LookupPrefix(ns);
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600077F RID: 1919 RVA: 0x00018C08 File Offset: 0x00016E08
		public override XmlSpace XmlSpace
		{
			get
			{
				this.CheckAsync();
				return this.coreWriter.XmlSpace;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000780 RID: 1920 RVA: 0x00018C1B File Offset: 0x00016E1B
		public override string XmlLang
		{
			get
			{
				this.CheckAsync();
				return this.coreWriter.XmlLang;
			}
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x00018C2E File Offset: 0x00016E2E
		public override void WriteNmToken(string name)
		{
			this.CheckAsync();
			this.coreWriter.WriteNmToken(name);
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x00018C42 File Offset: 0x00016E42
		public override void WriteName(string name)
		{
			this.CheckAsync();
			this.coreWriter.WriteName(name);
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x00018C56 File Offset: 0x00016E56
		public override void WriteQualifiedName(string localName, string ns)
		{
			this.CheckAsync();
			this.coreWriter.WriteQualifiedName(localName, ns);
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x00018C6B File Offset: 0x00016E6B
		public override void WriteValue(object value)
		{
			this.CheckAsync();
			this.coreWriter.WriteValue(value);
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x00018C7F File Offset: 0x00016E7F
		public override void WriteValue(string value)
		{
			this.CheckAsync();
			this.coreWriter.WriteValue(value);
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x00018C93 File Offset: 0x00016E93
		public override void WriteValue(bool value)
		{
			this.CheckAsync();
			this.coreWriter.WriteValue(value);
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x00018CA7 File Offset: 0x00016EA7
		public override void WriteValue(DateTime value)
		{
			this.CheckAsync();
			this.coreWriter.WriteValue(value);
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x00018CBB File Offset: 0x00016EBB
		public override void WriteValue(DateTimeOffset value)
		{
			this.CheckAsync();
			this.coreWriter.WriteValue(value);
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x00018CCF File Offset: 0x00016ECF
		public override void WriteValue(double value)
		{
			this.CheckAsync();
			this.coreWriter.WriteValue(value);
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x00018CE3 File Offset: 0x00016EE3
		public override void WriteValue(float value)
		{
			this.CheckAsync();
			this.coreWriter.WriteValue(value);
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x00018CF7 File Offset: 0x00016EF7
		public override void WriteValue(decimal value)
		{
			this.CheckAsync();
			this.coreWriter.WriteValue(value);
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x00018D0B File Offset: 0x00016F0B
		public override void WriteValue(int value)
		{
			this.CheckAsync();
			this.coreWriter.WriteValue(value);
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x00018D1F File Offset: 0x00016F1F
		public override void WriteValue(long value)
		{
			this.CheckAsync();
			this.coreWriter.WriteValue(value);
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x00018D33 File Offset: 0x00016F33
		public override void WriteAttributes(XmlReader reader, bool defattr)
		{
			this.CheckAsync();
			this.coreWriter.WriteAttributes(reader, defattr);
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x00018D48 File Offset: 0x00016F48
		public override void WriteNode(XmlReader reader, bool defattr)
		{
			this.CheckAsync();
			this.coreWriter.WriteNode(reader, defattr);
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x00018D5D File Offset: 0x00016F5D
		public override void WriteNode(XPathNavigator navigator, bool defattr)
		{
			this.CheckAsync();
			this.coreWriter.WriteNode(navigator, defattr);
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x00018D72 File Offset: 0x00016F72
		protected override void Dispose(bool disposing)
		{
			this.CheckAsync();
			this.coreWriter.Dispose();
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x00018D88 File Offset: 0x00016F88
		public override Task WriteStartDocumentAsync()
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteStartDocumentAsync();
			this.lastTask = result;
			return result;
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x00018DB0 File Offset: 0x00016FB0
		public override Task WriteStartDocumentAsync(bool standalone)
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteStartDocumentAsync(standalone);
			this.lastTask = result;
			return result;
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x00018DD8 File Offset: 0x00016FD8
		public override Task WriteEndDocumentAsync()
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteEndDocumentAsync();
			this.lastTask = result;
			return result;
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x00018E00 File Offset: 0x00017000
		public override Task WriteDocTypeAsync(string name, string pubid, string sysid, string subset)
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteDocTypeAsync(name, pubid, sysid, subset);
			this.lastTask = result;
			return result;
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x00018E2C File Offset: 0x0001702C
		public override Task WriteStartElementAsync(string prefix, string localName, string ns)
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteStartElementAsync(prefix, localName, ns);
			this.lastTask = result;
			return result;
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x00018E58 File Offset: 0x00017058
		public override Task WriteEndElementAsync()
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteEndElementAsync();
			this.lastTask = result;
			return result;
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x00018E80 File Offset: 0x00017080
		public override Task WriteFullEndElementAsync()
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteFullEndElementAsync();
			this.lastTask = result;
			return result;
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x00018EA8 File Offset: 0x000170A8
		protected internal override Task WriteStartAttributeAsync(string prefix, string localName, string ns)
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteStartAttributeAsync(prefix, localName, ns);
			this.lastTask = result;
			return result;
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x00018ED4 File Offset: 0x000170D4
		protected internal override Task WriteEndAttributeAsync()
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteEndAttributeAsync();
			this.lastTask = result;
			return result;
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x00018EFC File Offset: 0x000170FC
		public override Task WriteCDataAsync(string text)
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteCDataAsync(text);
			this.lastTask = result;
			return result;
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x00018F24 File Offset: 0x00017124
		public override Task WriteCommentAsync(string text)
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteCommentAsync(text);
			this.lastTask = result;
			return result;
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x00018F4C File Offset: 0x0001714C
		public override Task WriteProcessingInstructionAsync(string name, string text)
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteProcessingInstructionAsync(name, text);
			this.lastTask = result;
			return result;
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x00018F78 File Offset: 0x00017178
		public override Task WriteEntityRefAsync(string name)
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteEntityRefAsync(name);
			this.lastTask = result;
			return result;
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x00018FA0 File Offset: 0x000171A0
		public override Task WriteCharEntityAsync(char ch)
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteCharEntityAsync(ch);
			this.lastTask = result;
			return result;
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x00018FC8 File Offset: 0x000171C8
		public override Task WriteWhitespaceAsync(string ws)
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteWhitespaceAsync(ws);
			this.lastTask = result;
			return result;
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x00018FF0 File Offset: 0x000171F0
		public override Task WriteStringAsync(string text)
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteStringAsync(text);
			this.lastTask = result;
			return result;
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x00019018 File Offset: 0x00017218
		public override Task WriteSurrogateCharEntityAsync(char lowChar, char highChar)
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteSurrogateCharEntityAsync(lowChar, highChar);
			this.lastTask = result;
			return result;
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x00019044 File Offset: 0x00017244
		public override Task WriteCharsAsync(char[] buffer, int index, int count)
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteCharsAsync(buffer, index, count);
			this.lastTask = result;
			return result;
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x00019070 File Offset: 0x00017270
		public override Task WriteRawAsync(char[] buffer, int index, int count)
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteRawAsync(buffer, index, count);
			this.lastTask = result;
			return result;
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x0001909C File Offset: 0x0001729C
		public override Task WriteRawAsync(string data)
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteRawAsync(data);
			this.lastTask = result;
			return result;
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x000190C4 File Offset: 0x000172C4
		public override Task WriteBase64Async(byte[] buffer, int index, int count)
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteBase64Async(buffer, index, count);
			this.lastTask = result;
			return result;
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x000190F0 File Offset: 0x000172F0
		public override Task WriteBinHexAsync(byte[] buffer, int index, int count)
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteBinHexAsync(buffer, index, count);
			this.lastTask = result;
			return result;
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x0001911C File Offset: 0x0001731C
		public override Task FlushAsync()
		{
			this.CheckAsync();
			Task result = this.coreWriter.FlushAsync();
			this.lastTask = result;
			return result;
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x00019144 File Offset: 0x00017344
		public override Task WriteNmTokenAsync(string name)
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteNmTokenAsync(name);
			this.lastTask = result;
			return result;
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x0001916C File Offset: 0x0001736C
		public override Task WriteNameAsync(string name)
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteNameAsync(name);
			this.lastTask = result;
			return result;
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x00019194 File Offset: 0x00017394
		public override Task WriteQualifiedNameAsync(string localName, string ns)
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteQualifiedNameAsync(localName, ns);
			this.lastTask = result;
			return result;
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x000191C0 File Offset: 0x000173C0
		public override Task WriteAttributesAsync(XmlReader reader, bool defattr)
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteAttributesAsync(reader, defattr);
			this.lastTask = result;
			return result;
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x000191EC File Offset: 0x000173EC
		public override Task WriteNodeAsync(XmlReader reader, bool defattr)
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteNodeAsync(reader, defattr);
			this.lastTask = result;
			return result;
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x00019218 File Offset: 0x00017418
		public override Task WriteNodeAsync(XPathNavigator navigator, bool defattr)
		{
			this.CheckAsync();
			Task result = this.coreWriter.WriteNodeAsync(navigator, defattr);
			this.lastTask = result;
			return result;
		}

		// Token: 0x040002E0 RID: 736
		private readonly XmlWriter coreWriter;

		// Token: 0x040002E1 RID: 737
		private Task lastTask = AsyncHelper.DoneTask;
	}
}
